using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace LenzMobile.Android
{
    public sealed class FastbootResetPreflight
    {
        public FastbootResetPreflight() { }

        public FastbootResetPreflight(string serial, string product, bool bootloaderUnlocked)
        {
            Serial = serial;
            Product = product;
            BootloaderUnlocked = bootloaderUnlocked;
        }

        public string Serial { get; internal set; }
        public string Product { get; internal set; }
        public bool BootloaderUnlocked { get; internal set; }
    }

    public sealed class FastbootResetResult
    {
        public bool CommandAccepted { get; internal set; }
        public bool RebootCommandAccepted { get; internal set; }
        public string Message { get; internal set; }
    }

    /// <summary>
    /// Owner-authorized fastboot wipe for devices whose bootloader is already unlocked.
    /// Never unlocks a bootloader, flashes firmware, or bypasses account protection.
    /// </summary>
    public sealed class FastbootFactoryResetService
    {
        private readonly string fastbootPath;

        public FastbootFactoryResetService(string executablePath)
        {
            if (string.IsNullOrWhiteSpace(executablePath) || !File.Exists(executablePath))
                throw new FileNotFoundException("Select the official Android platform-tools fastboot.exe.", executablePath);
            fastbootPath = Path.GetFullPath(executablePath);
        }

        public FastbootResetPreflight Inspect(string serial)
        {
            ValidateSerial(serial);
            string unlocked = Run("-s " + serial + " getvar unlocked", 15000);
            string product = Run("-s " + serial + " getvar product", 15000);
            if (!Regex.IsMatch(unlocked, @"(?im)^\s*(?:\(bootloader\)\s*)?unlocked:\s*yes\s*$"))
                throw new InvalidOperationException("Bootloader unlock state was not positively reported as unlocked. No wipe command was sent.");
            Match match = Regex.Match(product, @"(?im)^\s*(?:\(bootloader\)\s*)?product:\s*(\S+)\s*$");
            if (!match.Success)
                throw new InvalidOperationException("Fastboot did not report an exact product identifier. No wipe command was sent.");

            return new FastbootResetPreflight { Serial = serial, Product = match.Groups[1].Value, BootloaderUnlocked = true };
        }

        public FastbootResetResult Wipe(FastbootResetPreflight preflight, string confirmedSerial,
            string confirmedProduct, bool ownerPermission, bool dataLossAccepted, string confirmationPhrase)
        {
            if (preflight == null || !preflight.BootloaderUnlocked)
                throw new InvalidOperationException("A successful unlocked-bootloader preflight is required.");
            ValidateSerial(confirmedSerial);
            if (!string.Equals(preflight.Serial, confirmedSerial, StringComparison.Ordinal))
                throw new InvalidOperationException("Connected fastboot serial changed. No command was sent.");
            if (!string.Equals(preflight.Product, confirmedProduct, StringComparison.Ordinal))
                throw new InvalidOperationException("Product identifier was not reconfirmed exactly. No command was sent.");
            if (!ownerPermission || !dataLossAccepted ||
                !string.Equals(confirmationPhrase, "ERASE THIS DEVICE", StringComparison.Ordinal))
                throw new InvalidOperationException("Owner permission, data-loss acceptance and exact confirmation phrase are required.");

            // Recheck device identity and unlock state immediately before destructive action.
            FastbootResetPreflight current = Inspect(confirmedSerial);
            if (!string.Equals(current.Product, preflight.Product, StringComparison.Ordinal) || !current.BootloaderUnlocked)
                throw new InvalidOperationException("Fastboot identity or unlock state changed. No wipe command was sent.");

            string output = Run("-s " + confirmedSerial + " -w", 120000);
            try
            {
                // Reboot only after the wipe command exits successfully. If reboot fails,
                // preserve the truthful result: the wipe command was accepted, but the
                // device may still be sitting in Fastboot and needs manual handling.
                string rebootOutput = Run("-s " + confirmedSerial + " reboot", 30000);
                return new FastbootResetResult
                {
                    CommandAccepted = true,
                    RebootCommandAccepted = true,
                    Message = "Fastboot accepted the standard -w userdata/cache wipe command and accepted the reboot request. This does not prove every partition was erased or remove Google FRP. Confirm that the phone starts and the owner completes setup. " + output.Trim() + " " + rebootOutput.Trim()
                };
            }
            catch (Exception rebootError)
            {
                return new FastbootResetResult
                {
                    CommandAccepted = true,
                    RebootCommandAccepted = false,
                    Message = "Fastboot accepted the standard -w userdata/cache wipe command, but the automatic reboot request failed. The phone may still be in Fastboot; inspect it and use the normal on-device reboot option. Do not repeat the wipe without checking the device. This does not prove every partition was erased or remove Google FRP. Reboot error: " + rebootError.Message + " " + output.Trim()
                };
            }
        }

        private string Run(string arguments, int timeout)
        {
            var start = new ProcessStartInfo
            {
                FileName = fastbootPath, Arguments = arguments, UseShellExecute = false,
                CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
                WorkingDirectory = Path.GetDirectoryName(fastbootPath)
            };
            var stdout = new StringBuilder();
            var stderr = new StringBuilder();
            using (var process = new Process { StartInfo = start })
            {
                process.OutputDataReceived += (s, e) => { if (e.Data != null) stdout.AppendLine(e.Data); };
                process.ErrorDataReceived += (s, e) => { if (e.Data != null) stderr.AppendLine(e.Data); };
                process.Start(); process.BeginOutputReadLine(); process.BeginErrorReadLine();
                if (!process.WaitForExit(timeout))
                {
                    try { process.Kill(); } catch { }
                    throw new TimeoutException("Fastboot operation timed out. Check the phone before retrying.");
                }
                process.WaitForExit();
                string combined = stdout.ToString() + Environment.NewLine + stderr.ToString();
                if (process.ExitCode != 0 || HasExplicitFailureResponse(combined))
                    throw new InvalidOperationException("Fastboot operation failed: " + combined.Trim());
                return combined;
            }
        }

        /// <summary>
        /// Some platform-tools/device combinations can emit a FAILED response even
        /// when the process exit code is unreliable. Never treat that output as success.
        /// </summary>
        public static bool HasExplicitFailureResponse(string output)
        {
            if (string.IsNullOrWhiteSpace(output)) return false;
            return Regex.IsMatch(output, @"(?im)^\s*(?:FAILED(?:\s*\(|\s*:)?|error\s*:)", RegexOptions.CultureInvariant);
        }

        private static void ValidateSerial(string serial)
        {
            if (string.IsNullOrWhiteSpace(serial) || !Regex.IsMatch(serial, @"^[A-Za-z0-9._:-]+$"))
                throw new ArgumentException("Invalid fastboot serial.", nameof(serial));
        }
    }
}