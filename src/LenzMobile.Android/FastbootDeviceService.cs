using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace LenzMobile.Android
{
    public sealed class FastbootDevice
    {
        public string Serial { get; set; }
        public string Details { get; set; }
    }

    /// <summary>
    /// Performs non-destructive fastboot discovery only. No unlock, erase, flash, or reboot command exists here.
    /// </summary>
    public sealed class FastbootDeviceService
    {
        private readonly string fastbootPath;

        public FastbootDeviceService(string executablePath)
        {
            if (string.IsNullOrWhiteSpace(executablePath) || !File.Exists(executablePath))
                throw new FileNotFoundException("Select the official platform-tools fastboot.exe.", executablePath);
            fastbootPath = Path.GetFullPath(executablePath);
        }

        public IList<FastbootDevice> ListDevices()
        {
            var start = new ProcessStartInfo
            {
                FileName = fastbootPath,
                Arguments = "devices -l",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = Path.GetDirectoryName(fastbootPath)
            };

            var output = new StringBuilder();
            var errors = new StringBuilder();
            using (var process = new Process { StartInfo = start })
            {
                process.OutputDataReceived += (s, e) => { if (e.Data != null) output.AppendLine(e.Data); };
                process.ErrorDataReceived += (s, e) => { if (e.Data != null) errors.AppendLine(e.Data); };
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                if (!process.WaitForExit(15000))
                {
                    try { process.Kill(); } catch { }
                    throw new TimeoutException("Fastboot discovery timed out.");
                }
                process.WaitForExit();
                if (process.ExitCode != 0)
                    throw new InvalidOperationException("Fastboot discovery failed: " + errors.ToString().Trim());
            }

            var devices = new List<FastbootDevice>();
            foreach (string line in output.ToString().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                Match match = Regex.Match(line.Trim(), @"^([A-Za-z0-9._:-]+)\s+fastboot(?:\s+(.*))?$");
                if (!match.Success) continue;
                devices.Add(new FastbootDevice { Serial = match.Groups[1].Value, Details = match.Groups[2].Value });
            }
            return devices;
        }
    }
}
