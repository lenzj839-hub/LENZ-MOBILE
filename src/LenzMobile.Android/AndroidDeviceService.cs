using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LenzMobile.Android
{
    /// <summary>Read-only Android discovery and device information via official ADB.</summary>
    public sealed class AndroidDeviceService
    {
        private readonly AdbCommandRunner adb;

        public AndroidDeviceService(AdbCommandRunner runner)
        {
            adb = runner ?? throw new ArgumentNullException(nameof(runner));
        }

        public IList<AndroidDevice> ListDevices()
        {
            string output = adb.Execute("devices -l");
            var devices = new List<AndroidDevice>();
            string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                if (line.StartsWith("List of devices", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("*", StringComparison.Ordinal))
                    continue;

                Match match = Regex.Match(line.Trim(), @"^(\S+)\s+(device|unauthorized|offline|no permissions)(?:\s+(.*))?$");
                if (!match.Success) continue;

                string details = match.Groups[3].Value;
                var device = new AndroidDevice
                {
                    Serial = match.Groups[1].Value,
                    State = match.Groups[2].Value,
                    Model = ReadDetail(details, "model"),
                    Product = ReadDetail(details, "product"),
                    Manufacturer = string.Empty
                };

                // Enrich every authorized Android device using standard read-only
                // Android properties. This is manufacturer-neutral: Samsung, Google,
                // Xiaomi, Tecno, itel, Nokia/HMD, Motorola, Oppo, Vivo and others
                // use the same ADB property interface when it is available.
                if (device.IsAuthorized)
                {
                    try
                    {
                        device.Manufacturer = ReadProperty(device.Serial, "ro.product.manufacturer");
                        string propertyModel = ReadProperty(device.Serial, "ro.product.model");
                        string propertyProduct = ReadProperty(device.Serial, "ro.product.name");
                        if (!string.IsNullOrWhiteSpace(propertyModel)) device.Model = propertyModel;
                        if (!string.IsNullOrWhiteSpace(propertyProduct)) device.Product = propertyProduct;
                        device.AndroidVersion = ReadProperty(device.Serial, "ro.build.version.release");
                        device.SdkVersion = ReadProperty(device.Serial, "ro.build.version.sdk");
                        device.BuildFingerprint = ReadProperty(device.Serial, "ro.build.fingerprint");
                        device.SecurityPatch = ReadProperty(device.Serial, "ro.build.version.security_patch");
                    }
                    catch
                    {
                        // Keep the ADB-list details; failed enrichment must not hide
                        // a device or be mistaken for a reset capability.
                    }
                }

                devices.Add(device);
            }
            return devices;
        }

        public AndroidDevice InspectAuthorizedDevice(string serial)
        {
            ValidateSerial(serial);
            string state = adb.Execute("-s " + serial + " get-state").Trim();
            if (state != "device")
                throw new InvalidOperationException("The selected device is not authorized. Check its screen and approve USB debugging if you own it.");

            return new AndroidDevice
            {
                Serial = serial,
                State = state,
                Model = ReadProperty(serial, "ro.product.model"),
                Manufacturer = ReadProperty(serial, "ro.product.manufacturer"),
                Product = ReadProperty(serial, "ro.product.name"),
                AndroidVersion = ReadProperty(serial, "ro.build.version.release"),
                SdkVersion = ReadProperty(serial, "ro.build.version.sdk"),
                BuildFingerprint = ReadProperty(serial, "ro.build.fingerprint"),
                SecurityPatch = ReadProperty(serial, "ro.build.version.security_patch")
            };
        }

        public void RebootToRecovery(string serial)
        {
            ValidateSerial(serial);
            string state = adb.Execute("-s " + serial + " get-state").Trim();
            if (state != "device")
                throw new InvalidOperationException("Device is not authorized. No action was taken.");

            // This only requests the standard recovery environment. It does not wipe data.
            adb.Execute("-s " + serial + " reboot recovery", 20000);
        }

        private string ReadProperty(string serial, string property)
        {
            return adb.Execute("-s " + serial + " shell getprop " + property).Trim();
        }

        private static string ReadDetail(string details, string key)
        {
            Match match = Regex.Match(details ?? string.Empty, @"(?:^|\s)" + Regex.Escape(key) + @":([^\s]+)");
            return match.Success ? match.Groups[1].Value.Replace('_', ' ') : string.Empty;
        }

        private static void ValidateSerial(string serial)
        {
            if (string.IsNullOrWhiteSpace(serial) || !Regex.IsMatch(serial, @"^[A-Za-z0-9._:-]+$"))
                throw new ArgumentException("Invalid ADB device serial.", nameof(serial));
        }
    }
}
