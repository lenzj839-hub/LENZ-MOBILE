using System;
using System.Collections.Generic;
using System.Linq;

namespace LenzMobile.Android
{
    public enum UsbDeviceFamily
    {
        Unknown,
        AndroidAdb,
        AndroidFastboot,
        AndroidMtp,
        MediaTekPreloader,
        UnisocOrSpreadtrum,
        QualcommEmergencyDownload,
        BontelFeaturePhone,
        NokiaOrHmd,
        AndroidVendorDevice,
        FeaturePhoneOrModem,
        AppleMobile,
        UsbSerial,
        GenericUsb
    }

    public sealed class UsbDeviceClassification
    {
        public UsbDeviceFamily Family { get; set; }
        public string Explanation { get; set; }
        public bool IsResetCapable { get; set; }

        public override string ToString()
        {
            return Family + " — " + Explanation;
        }
    }

    /// <summary>
    /// Conservative hints based on Windows PnP display names and hardware IDs.
    /// A classification is not proof of model identity or reset capability.
    /// </summary>
    public static class UsbDeviceClassifier
    {
        public static UsbDeviceClassification Classify(string name, string deviceId)
        {
            string value = ((name ?? "") + " " + (deviceId ?? "")).ToLowerInvariant();

            if (ContainsAny(value, "apple mobile device", "vid_05ac"))
                return Result(UsbDeviceFamily.AppleMobile, "Apple USB interface detected; use Apple-supported restore workflows only.", false);

            if (ContainsAny(value, "android composite adb", "android adb", "google adb interface"))
                return Result(UsbDeviceFamily.AndroidAdb, "Possible Android ADB interface. ADB authorization is still required.", false);

            if (ContainsAny(value, "fastboot", "bootloader", "android bootloader"))
                return Result(UsbDeviceFamily.AndroidFastboot, "Possible Android bootloader/Fastboot interface. Model-specific support must be checked.", false);

            if (ContainsAny(value, "mtp usb device", "portable device", "android mtp"))
                return Result(UsbDeviceFamily.AndroidMtp, "Phone storage/media interface. This does not provide reset access.", false);

            if (ContainsAny(value, "mediatek preloader", "mtk usb port", "vid_0e8d"))
                return Result(UsbDeviceFamily.MediaTekPreloader, "Possible MediaTek service/preloader interface. Requires exact model identification and approved service procedure.", false);

            if (ContainsAny(value, "unisoc", "spreadtrum", "spd usb", "sprd"))
                return Result(UsbDeviceFamily.UnisocOrSpreadtrum, "Possible Unisoc/Spreadtrum USB interface. Exact model and approved procedure are still required.", false);

            if (ContainsAny(value, "qualcomm hs-usb qdloader", "9008", "vid_05c6"))
                return Result(UsbDeviceFamily.QualcommEmergencyDownload, "Possible Qualcomm emergency-download interface. Do not flash or erase without an exact, verified manufacturer procedure.", false);

            // Bontel is a target brand in the Kenyan feature-phone category.
            // Brand detection is only a hint; it never enables a reset operation.
            if (value.Contains("bontel"))
                return Result(UsbDeviceFamily.BontelFeaturePhone, "Bontel-branded device detected. Confirm the exact model; no reset capability is implied until a model-specific procedure is verified.", false);

            if (ContainsAny(value, "nokia", "hmd global", "vid_0421"))
                return Result(UsbDeviceFamily.NokiaOrHmd, "Possible Nokia/HMD USB device. Exact model and supported service method are not yet established.", false);
            if (ContainsAny(value, "samsung", "tecno", "itel", "infinix", "xiaomi", "redmi", "oppo", "vivo", "huawei", "pixel", "motorola", "safaricom neon", "realme", "sony", "xperia", "asus", "oneplus", "zte", "tcl", "alcatel"))
                return Result(UsbDeviceFamily.AndroidVendorDevice, "Recognized Android brand hint. Confirm the exact model and USB protocol before selecting a reset workflow.", false);

            if (ContainsAny(value, "usb modem", "modem", "at interface", "serial port", "com port"))
                return Result(UsbDeviceFamily.FeaturePhoneOrModem, "Possible feature-phone modem or serial interface. Manufacturer-specific support is required.", false);

            if (ContainsAny(value, "usb serial", "usb-to-serial", "vid_0403", "vid_1a86", "vid_10c4"))
                return Result(UsbDeviceFamily.UsbSerial, "USB serial adapter/interface. It may not be a phone.", false);

            if (value.Contains("usb"))
                return Result(UsbDeviceFamily.GenericUsb, "USB device detected; phone identity and reset support are unknown.", false);

            return Result(UsbDeviceFamily.Unknown, "No reliable phone-family match from the available Windows description.", false);
        }

        private static bool ContainsAny(string value, params string[] candidates)
        {
            return candidates.Any(value.Contains);
        }

        private static UsbDeviceClassification Result(UsbDeviceFamily family, string explanation, bool resetCapable)
        {
            return new UsbDeviceClassification { Family = family, Explanation = explanation, IsResetCapable = resetCapable };
        }
    }
}