using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace LenzMobile.Android
{
    public sealed class UsbFingerprint
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string Classification { get; set; }
        public string HardwareId { get; set; }
        public string VendorId { get; set; }
        public string ProductId { get; set; }
    }

    public sealed class UsbFingerprintReport
    {
        public string Application { get; set; }
        public string ReportVersion { get; set; }
        public DateTime CapturedAtUtc { get; set; }
        public int DeviceCount { get; set; }
        public IList<UsbFingerprint> Devices { get; set; }

        public static UsbFingerprintReport Create(IList<UsbInterface> devices)
        {
            var fingerprints = (devices ?? new List<UsbInterface>()).Select(device =>
            {
                string id = device.DeviceId ?? string.Empty;
                return new UsbFingerprint
                {
                    Name = device.Name ?? string.Empty,
                    Status = device.Status ?? string.Empty,
                    Classification = device.Classification.ToString(),
                    HardwareId = RemoveInstanceTail(id),
                    VendorId = ReadHardwareToken(id, "VID_"),
                    ProductId = ReadHardwareToken(id, "PID_")
                };
            }).ToList();

            return new UsbFingerprintReport
            {
                Application = "LENZ-MOBILE",
                ReportVersion = "1.0",
                CapturedAtUtc = DateTime.UtcNow,
                DeviceCount = fingerprints.Count,
                Devices = fingerprints
            };
        }

        public static void SaveJson(string path, IList<UsbInterface> devices)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("A report path is required.", "path");
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            string json = serializer.Serialize(Create(devices));
            File.WriteAllText(path, json, new UTF8Encoding(false));
        }

        private static string RemoveInstanceTail(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return string.Empty;
            string[] parts = id.Split('\\');
            if (parts.Length >= 3) return string.Join("\\", parts.Take(parts.Length - 1));
            return id;
        }

        private static string ReadHardwareToken(string id, string token)
        {
            if (string.IsNullOrWhiteSpace(id)) return string.Empty;
            int start = id.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (start < 0 || start + token.Length + 4 > id.Length) return string.Empty;
            return id.Substring(start + token.Length, 4).ToUpperInvariant();
        }
    }
}
