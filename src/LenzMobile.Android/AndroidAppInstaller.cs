using System;
using System.IO;
using System.Text.RegularExpressions;

namespace LenzMobile.Android
{
    /// <summary>
    /// Installs a user-selected APK to one already-authorized Android device.
    /// This does not unlock devices or bypass Android's package/signature checks.
    /// </summary>
    public sealed class AndroidAppInstaller
    {
        private readonly AdbCommandRunner adb;

        public AndroidAppInstaller(AdbCommandRunner runner)
        {
            adb = runner ?? throw new ArgumentNullException(nameof(runner));
        }

        public string InstallOrUpdate(string serial, string apkPath)
        {
            if (string.IsNullOrWhiteSpace(serial) ||
                !Regex.IsMatch(serial, @"^[A-Za-z0-9._:-]+$"))
                throw new ArgumentException("Select a valid, exact ADB device serial.", nameof(serial));

            if (string.IsNullOrWhiteSpace(apkPath) || !File.Exists(apkPath))
                throw new FileNotFoundException("The selected APK file was not found.", apkPath);

            string fullPath = Path.GetFullPath(apkPath);
            if (!string.Equals(Path.GetExtension(fullPath), ".apk", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Only Android .apk packages can be installed by this workflow.");

            var file = new FileInfo(fullPath);
            if (file.Length <= 0 || file.Length > 2L * 1024 * 1024 * 1024)
                throw new InvalidOperationException("The APK is empty or exceeds the 2 GB safety limit.");

            string state = adb.Execute("-s " + serial + " get-state").Trim();
            if (!string.Equals(state, "device", StringComparison.Ordinal))
                throw new InvalidOperationException("The selected phone is not ADB-authorized. Unlock it and approve this computer's USB debugging prompt if you own it. No APK was installed.");

            string quotedPath = QuoteArgument(fullPath);
            string output = adb.Execute("-s " + serial + " install -r " + quotedPath, 120000).Trim();
            if (output.IndexOf("Success", StringComparison.OrdinalIgnoreCase) < 0)
                throw new InvalidOperationException("ADB did not confirm APK installation. Result: " + output);

            return output;
        }

        private static string QuoteArgument(string value)
        {
            if (value.IndexOf('\r') >= 0 || value.IndexOf('\n') >= 0 || value.IndexOf('"') >= 0)
                throw new ArgumentException("The APK path contains unsupported characters.", nameof(value));
            return "\"" + value + "\"";
        }
    }
}
