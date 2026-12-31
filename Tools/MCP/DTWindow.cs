using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DISMTools.Mcp
{
    /// <summary>
    /// An error reported by DISMTools or by the connection to it
    /// </summary>
    internal sealed class DTException : Exception
    {
        public DTException(string code, string message, bool retryable = false) : base(message)
        {
            Code = code;
            Retryable = retryable;
        }

        public string Code { get; }

        /// <summary>
        /// Whether the same call can work later
        /// </summary>
        public bool Retryable { get; }

        /// <summary>
        /// The windows to choose from, when the code is instance_required
        /// </summary>
        public List<InstanceInfo>? Instances { get; set; }
    }

    /// <summary>
    /// Talks to a DISMTools window. Every call uses its own connection, so nothing breaks when the window is closed between calls
    /// </summary>
    internal sealed class DTWindow
    {
        private const int ProtocolVersion = 1;
        private const string PipeNamePrefix = "DISMTools.Mcp.";
        private const int ConnectTimeoutMs = 2000;
        private const int AnswerTimeoutMs = 15000;
        /// <summary>
        /// For methods that read the services, which DISMTools has to load from the registry of the image
        /// </summary>
        public const int LongAnswerTimeoutMs = 90000;
        private const int MaxAnswerBytes = 1024 * 1024 + 4096;

        // DISMTools expects names such as startType, and refuses the ones that it does not know
        private static readonly JsonSerializerOptions RequestJson = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private readonly string pipeName;
        private readonly int processId;

        private DTWindow(string pipeName, int processId)
        {
            this.pipeName = pipeName;
            this.processId = processId;
        }

        public string Instance => processId.ToString(CultureInfo.InvariantCulture);

        /// <summary>
        /// The DISMTools program this helper was installed with. The helper is in tools\mcp, below it
        /// </summary>
        public static string ProgramPath { get; } = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\DISMTools.exe"));

        /// <summary>
        /// Finds the windows of this Windows session that have the MCP server turned on
        /// </summary>
        public static List<DTWindow> FindAll()
        {
            var windows = new SortedDictionary<int, DTWindow>();
            string prefix;
            using (Process current = Process.GetCurrentProcess())
                prefix = PipeNamePrefix + current.SessionId.ToString(CultureInfo.InvariantCulture) + ".";
            foreach (string name in NativeMethods.GetPipeNames())
            {
                if (!name.StartsWith(prefix, StringComparison.Ordinal)) continue;
                if (!int.TryParse(name.Substring(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int processId)) continue;
                windows[processId] = new DTWindow(name, processId);
            }
            return new List<DTWindow>(windows.Values);
        }

        /// <summary>
        /// Calls a method of the window
        /// </summary>
        public async Task<JsonElement> CallAsync(string method, CancellationToken cancellationToken, object? parameters = null, int answerTimeoutMs = AnswerTimeoutMs)
        {
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            using (var pipe = new NamedPipeClientStream(".", pipeName, PipeAccessRights.ReadWrite, PipeOptions.Asynchronous,
                                                        TokenImpersonationLevel.Impersonation, HandleInheritability.None))
            {
                timeout.CancelAfter(answerTimeoutMs);
                try
                {
                    await pipe.ConnectAsync(ConnectTimeoutMs, timeout.Token).ConfigureAwait(false);
                    CheckServer(pipe);
                    // Pipe reads do not always stop when their token is cancelled in .NET Framework, but they do when the pipe is closed
                    using (timeout.Token.Register(pipe.Dispose))
                    {
                        await RequestAsync(pipe, 1, "hello", new { protocol = ProtocolVersion, client = "DISMTools.Mcp", clientVersion = Program.Version }).ConfigureAwait(false);
                        return await RequestAsync(pipe, 2, method, parameters).ConfigureAwait(false);
                    }
                }
                catch (DTException)
                {
                    throw;
                }
                catch (Exception) when (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }
                catch (Exception ex) when (timeout.IsCancellationRequested || ex is TimeoutException)
                {
                    throw new DTException("not_running", "The DISMTools window did not answer in time.");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ObjectDisposedException)
                {
                    throw new DTException("not_running", "Could not connect to the DISMTools window: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Makes sure that the other end of the pipe is DISMTools, and not a program that uses its pipe name
        /// </summary>
        private void CheckServer(NamedPipeClientStream pipe)
        {
            int serverId = NativeMethods.GetServerProcessId(pipe.SafePipeHandle);
            string serverPath = "";
            if (serverId == processId)
            {
                try
                {
                    serverPath = NativeMethods.GetProcessPath(serverId);
                }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    Console.Error.WriteLine("Could not get the program of process " + serverId + ": " + ex.Message);
                }
            }
            if (!string.Equals(serverPath, ProgramPath, StringComparison.OrdinalIgnoreCase))
                throw new DTException("not_running", "The pipe does not belong to the copy of DISMTools that this helper was installed with.");
        }

        private static async Task<JsonElement> RequestAsync(Stream pipe, int id, string method, object? parameters)
        {
            byte[] request = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { id, method, @params = parameters }, RequestJson) + "\n");
            await pipe.WriteAsync(request, 0, request.Length).ConfigureAwait(false);
            string line = await ReadLineAsync(pipe).ConfigureAwait(false);
            JsonElement answer;
            try
            {
                using (JsonDocument document = JsonDocument.Parse(line)) answer = document.RootElement.Clone();
            }
            catch (JsonException)
            {
                throw new DTException("internal_error", "DISMTools sent an answer that is not valid.");
            }
            if (answer.TryGetProperty("error", out JsonElement error))
                throw new DTException(error.GetProperty("code").GetString() ?? "internal_error", error.GetProperty("message").GetString() ?? "",
                                      error.TryGetProperty("retryable", out JsonElement retryable) && retryable.ValueKind == JsonValueKind.True);
            return answer.GetProperty("result");
        }

        private static async Task<string> ReadLineAsync(Stream pipe)
        {
            var received = new MemoryStream();
            var buffer = new byte[4096];
            while (true)
            {
                // There is one answer for each request, so nothing can follow the line break
                int count = await pipe.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
                if (count == 0) throw new IOException("DISMTools closed the connection.");
                received.Write(buffer, 0, count);
                if (buffer[count - 1] == (byte)'\n') return Encoding.UTF8.GetString(received.GetBuffer(), 0, (int)received.Length - 1);
                if (received.Length > MaxAnswerBytes) throw new DTException("internal_error", "The answer of DISMTools is too long.");
            }
        }
    }
}
