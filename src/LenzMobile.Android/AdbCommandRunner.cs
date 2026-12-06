using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace LenzMobile.Android
{
    /// <summary>Runs a trusted ADB executable without invoking a command shell.</summary>
    public sealed class AdbCommandRunner
    {
        private readonly string adbPath;

        public AdbCommandRunner(string adbExecutablePath)
        {
            if (string.IsNullOrWhiteSpace(adbExecutablePath))
                throw new ArgumentException("Select the official Android platform-tools adb.exe.", nameof(adbExecutablePath));
            if (!File.Exists(adbExecutablePath))
                throw new FileNotFoundException("ADB executable was not found.", adbExecutablePath);
            adbPath = Path.GetFullPath(adbExecutablePath);
        }

        public string Execute(string arguments, int timeoutMilliseconds = 15000)
        {
            if (timeoutMilliseconds < 1000 || timeoutMilliseconds > 120000)
                throw new ArgumentOutOfRangeException(nameof(timeoutMilliseconds));

            var start = new ProcessStartInfo
            {
                FileName = adbPath,
                Arguments = arguments ?? string.Empty,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = Path.GetDirectoryName(adbPath)
            };

            var stdout = new StringBuilder();
            var stderr = new StringBuilder();
            using (var process = new Process { StartInfo = start })
            {
                process.OutputDataReceived += (sender, e) => { if (e.Data != null) stdout.AppendLine(e.Data); };
                process.ErrorDataReceived += (sender, e) => { if (e.Data != null) stderr.AppendLine(e.Data); };
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                if (!process.WaitForExit(timeoutMilliseconds))
                {
                    try { process.Kill(); } catch { }
                    throw new TimeoutException("ADB did not respond before the timeout.");
                }
                // Drain asynchronous output events before reading their buffers.
                process.WaitForExit();

                string errorOutput = stderr.ToString();
                string standardOutput = stdout.ToString();
                if (process.ExitCode != 0 || HasExplicitFailureResponse(errorOutput) ||
                    HasExplicitFailureResponse(standardOutput))
                    throw new InvalidOperationException("ADB command failed: " +
                        (string.IsNullOrWhiteSpace(errorOutput) ? standardOutput.Trim() : errorOutput.Trim()));
                return standardOutput;
            }
        }

        /// <summary>Detects explicit ADB failure text even when a wrapper exits with code zero.</summary>
        public static bool HasExplicitFailureResponse(string output)
        {
            if (string.IsNullOrWhiteSpace(output)) return false;
            return System.Text.RegularExpressions.Regex.IsMatch(
                output, @"(?im)^\\s*(?:error\\s*:|failed\\s*\\[|adb:\s*error:)",
                System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        }
    }
}
