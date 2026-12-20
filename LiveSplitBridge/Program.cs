using System;
using System.IO;
using System.IO.Pipes;
using System.Text;

// The Unix BizHawk process cannot use Wine's \\.\pipe namespace. Forward only
// the autosplitter commands, preserving their order while LiveSplit starts.
internal static class Program
{
    private static int Main(string[] args)
    {
        var name = args.Length == 1 && args[0].StartsWith("test-") ? args[0] : "LiveSplit";
        try
        {
            using (var pipe = new NamedPipeClientStream(".", name, PipeDirection.Out))
            {
                pipe.Connect(60000);
                using (var writer = new StreamWriter(pipe, Encoding.ASCII) { AutoFlush = true, NewLine = "\r\n" })
                {
                    string line;
                    while ((line = Console.ReadLine()) != null)
                        if (line == "starttimer" || line == "split" || line == "reset") writer.WriteLine(line);
                }
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }
}
