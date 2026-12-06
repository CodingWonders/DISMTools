Imports System.Threading

Namespace Elements.Contemporaneus.ImageOperations

    ''' <summary>
    ''' Runs a process on behalf of an image operation and returns its exit code
    ''' </summary>
    ''' <param name="FilePath">The path of the file to run</param>
    ''' <param name="CommandArguments">The command-line arguments to pass to the file to run</param>
    ''' <param name="WorkingDirectory">The working directory of the process. Can be empty</param>
    ''' <param name="DoNotRedirect">Determines whether to show the process in its own window instead of redirecting its output to the DISM output view</param>
    ''' <param name="Cancellation">A token that, when cancelled, makes the host ask the process to stop gracefully (Ctrl+C). The host never kills the process</param>
    ''' <param name="ProgressReporter">Receives the percentage (0-100) of the progress bar that the process writes to its output, such as the one of DISM. Can be Nothing. Not called when the output is not redirected</param>
    ''' <returns>The exit code of the process</returns>
    Public Delegate Function ProcessExecutorDelegate(FilePath As String, CommandArguments As String, WorkingDirectory As String, DoNotRedirect As Boolean, Cancellation As CancellationToken, ProgressReporter As Action(Of Double)) As Integer

End Namespace
