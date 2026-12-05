using System;
using System.Collections.Generic;
using System.Management;

namespace LenzMobile.Android
{
    public sealed class UsbInterface
    {
        public string Name { get; set; }
        public string DeviceId { get; set; }
        public string Status { get; set; }
        public UsbDeviceClassification Classification { get { return UsbDeviceClassifier.Classify(Name, DeviceId); } }

        public override string ToString()
        {
            return (string.IsNullOrWhiteSpace(Name) ? "USB device" : Name) +
                " | " + (string.IsNullOrWhiteSpace(Status) ? "Unknown status" : Status) +
                " | " + Classification;
        }
    }

    /// <summary>
    /// Reads Windows Plug-and-Play USB inventory. It does not send commands to a phone,
    /// change device state, install drivers, or bypass device authorization.
    /// </summary>
    public sealed class UsbDeviceScanner
    {
        public IList<UsbInterface> ListUsbInterfaces()
        {
            var results = new List<UsbInterface>();
            const string query = "SELECT Name, PNPDeviceID, Status FROM Win32_PnPEntity WHERE PNPDeviceID LIKE 'USB%'";
            using (var searcher = new ManagementObjectSearcher(query))
            using (var collection = searcher.Get())
            {
                foreach (ManagementObject item in collection)
                {
                    using (item)
                    {
                        results.Add(new UsbInterface
                        {
                            Name = Convert.ToString(item["Name"]),
                            DeviceId = Convert.ToString(item["PNPDeviceID"]),
                            Status = Convert.ToString(item["Status"])
                        });
                    }
                }
            }
            return results;
        }
    }
}
