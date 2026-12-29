using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MandiWeighment.Printing
{
    internal static class LptPrinter
    {
        internal static void Print(string port, string text)
        {
            string directory = AppDomain.CurrentDomain.BaseDirectory;
            PrintTo(port, text, directory, directory);
        }

        internal static void PrintTo(string port, string text, string printDirectory, string batchDirectory)
        {
            if (string.IsNullOrWhiteSpace(port) || !Regex.IsMatch(port.Trim(), @"^LPT[1-9]$", RegexOptions.IgnoreCase))
                throw new InvalidOperationException("Select an LPT port in Weighbridge Master before printing.");
            string name = port.Trim().ToUpperInvariant();
            string batch = Path.GetFullPath(Path.Combine(batchDirectory, "PRINT_" + name + ".bat"));
            if (!File.Exists(batch))
                throw new FileNotFoundException("The required printer batch file is missing.", batch);
            if (batch.IndexOf('%') >= 0)
                throw new InvalidOperationException("The application directory cannot contain '%' when using printer batch files.");
            Encoding encoding = Encoding.GetEncoding(20127, new EncoderExceptionFallback(), new DecoderExceptionFallback());
            byte[] data = encoding.GetBytes(text);
            Directory.CreateDirectory(printDirectory);
            using (FileStream printLock = new FileStream(Path.Combine(printDirectory, "PRINT.LOCK"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
            {
                File.WriteAllBytes(Path.Combine(printDirectory, "PRINT.VIB"), data);
                ProcessStartInfo start = new ProcessStartInfo
                {
                    FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "cmd.exe"),
                    Arguments = "/d /v:off /s /c \"\"" + batch + "\"\"",
                    WorkingDirectory = printDirectory,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true
                };
                using (Process process = new Process { StartInfo = start })
                {
                    if (!process.Start())
                        throw new InvalidOperationException("Unable to start the printer batch file.");
                    Task<string> errors = process.StandardError.ReadToEndAsync();
                    if (!process.WaitForExit(30000))
                    {
                        process.Kill();
                        process.WaitForExit();
                        throw new TimeoutException("Printing timed out. The printer may have received part of the slip; check it before reprinting.");
                    }
                    string error = errors.GetAwaiter().GetResult().Trim();
                    if (process.ExitCode != 0)
                        throw new InvalidOperationException(name + " batch failed (exit code " + process.ExitCode + "). " + error);
                }
            }
        }
    }
}
