using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Xml;

namespace StarterScriptLibraryClient
{
    /// <summary>
    /// Gets the index of the Starter Script Library (JSON) and writes it to standard output as XML, so that
    /// DISMTools does not need to reference System.Text.Json.
    /// </summary>
    internal static class Program
    {
        private const string IndexUri = "https://raw.githubusercontent.com/CodingWonders/StarterScriptLibrary/refs/heads/main/ScriptIndex.json";

        private const int ExitSuccess = 0;
        private const int ExitDownloadFailed = 1;
        private const int ExitInvalidIndex = 2;

        private sealed class ScriptIndex
        {
            public List<ScriptItem> Scripts { get; set; }
        }

        private sealed class ScriptItem
        {
            public string Language { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public bool Customizable { get; set; }
            public string FileName { get; set; }
        }

        private static int Main()
        {
            byte[] json;
            try
            {
                json = DownloadIndex();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Could not download the script index: " + ex.GetBaseException().Message);
                return ExitDownloadFailed;
            }

            byte[] xml;
            try
            {
                xml = ConvertToXml(json);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Could not read the script index: " + ex.Message);
                return ExitInvalidIndex;
            }

            // Write the bytes directly, so that the code page of the console does not alter them
            using (Stream output = Console.OpenStandardOutput())
            {
                output.Write(xml, 0, xml.Length);
            }
            return ExitSuccess;
        }

        private static byte[] DownloadIndex()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) })
            {
                return client.GetByteArrayAsync(IndexUri).GetAwaiter().GetResult();
            }
        }

        private static byte[] ConvertToXml(byte[] json)
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            ScriptIndex index;
            using (var stream = new MemoryStream(json))
            {
                // Unlike the overloads that take bytes, this one accepts a byte order mark
                index = JsonSerializer.Deserialize<ScriptIndex>(stream, options);
            }
            if (index == null || index.Scripts == null)
            {
                throw new InvalidDataException("The index does not contain a list of scripts.");
            }

            using (var buffer = new MemoryStream())
            {
                var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true };
                using (XmlWriter writer = XmlWriter.Create(buffer, settings))
                {
                    writer.WriteStartElement("StarterScriptLibrary");
                    foreach (ScriptItem script in index.Scripts.Where(item => item != null))
                    {
                        writer.WriteStartElement("Script");
                        writer.WriteAttributeString("language", CleanText(script.Language));
                        writer.WriteAttributeString("customizable", XmlConvert.ToString(script.Customizable));
                        writer.WriteAttributeString("fileName", CleanText(script.FileName));
                        writer.WriteElementString("Name", CleanText(script.Name));
                        writer.WriteElementString("Description", CleanText(script.Description));
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                }
                return buffer.ToArray();
            }
        }

        /// <summary>
        /// Removes characters that XML does not allow, which would make the writer fail.
        /// </summary>
        private static string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";

            var result = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                if (XmlConvert.IsXmlChar(text[i]))
                {
                    result.Append(text[i]);
                }
                else if (i + 1 < text.Length && XmlConvert.IsXmlSurrogatePair(text[i + 1], text[i]))
                {
                    result.Append(text[i]).Append(text[i + 1]);
                    i++;
                }
            }
            return result.ToString();
        }
    }
}
