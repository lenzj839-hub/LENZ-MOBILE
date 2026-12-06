using System.Collections.Generic;
using System.Linq;
namespace LenzMobile.Android
{
    public sealed class BrandSupportEntry
    {
        public string Brand { get; set; }
        public PhonePlatform Platform { get; set; }
        public string DeviceCategory { get; set; }
        public string DetectionState { get; set; }
        public string NextStep { get; set; }
    }
    public static class DeviceSupportCatalog
    {
        private static readonly IList<BrandSupportEntry> Entries = new List<BrandSupportEntry>
        {
            Entry("Samsung", PhonePlatform.Android, "Smartphones and feature phones"),
            Entry("Tecno", PhonePlatform.Android, "Smartphones and feature phones"),
            Entry("itel", PhonePlatform.Android, "Smartphones and feature phones"),
            Entry("Infinix", PhonePlatform.Android, "Smartphones"),
            Entry("Xiaomi / Redmi", PhonePlatform.Android, "Smartphones"),
            Entry("OPPO", PhonePlatform.Android, "Smartphones"),
            Entry("vivo", PhonePlatform.Android, "Smartphones"),
            Entry("Huawei", PhonePlatform.Android, "Smartphones"),
            Entry("Google Pixel", PhonePlatform.Android, "Smartphones"),
            Entry("Motorola", PhonePlatform.Android, "Smartphones"),
            Entry("Realme", PhonePlatform.Android, "Smartphones"),
            Entry("Sony Xperia", PhonePlatform.Android, "Smartphones"),
            Entry("ASUS", PhonePlatform.Android, "Smartphones"),
            Entry("OnePlus", PhonePlatform.Android, "Smartphones"),
            Entry("ZTE", PhonePlatform.Android, "Smartphones and feature phones"),
            Entry("TCL / Alcatel", PhonePlatform.Android, "Smartphones and feature phones"),
            Entry("itel / TECNO / Infinix rebrands", PhonePlatform.Android, "Exact OEM and model identification required"),
            Entry("Nokia / HMD", PhonePlatform.Android, "Android and feature phones"),
            Entry("Bontel", PhonePlatform.FeaturePhone, "Feature phones and keypad phones"),
            Entry("Safaricom Neon", PhonePlatform.Android, "Android smartphones"),
            Entry("Generic / rebranded", PhonePlatform.Unknown, "Exact model identification required"),
            Entry("Apple", PhonePlatform.Apple, "Official restore workflows"),
            Entry("Other / regional brands", PhonePlatform.Unknown, "Exact model and platform identification required")
        };
        public static IList<BrandSupportEntry> GetCoverageRoadmap()
        {
            return Entries.Select(e => new BrandSupportEntry { Brand=e.Brand, Platform=e.Platform, DeviceCategory=e.DeviceCategory,
                DetectionState="Brand target catalogued; exact model and USB protocol still need identification.",
                NextStep="Collect a non-destructive USB fingerprint, then validate a model-specific procedure." }).ToList();
        }
        private static BrandSupportEntry Entry(string brand, PhonePlatform platform, string category)
        { return new BrandSupportEntry { Brand=brand, Platform=platform, DeviceCategory=category, DetectionState="Target brand", NextStep="Identify exact model and supported USB interface." }; }
    }
}