using System;

namespace LenzMobile.Android
{
    /// <summary>
    /// Supplies a safe, owner-operated recovery workflow. It never sends a wipe command.
    /// </summary>
    public sealed class FactoryResetGuide
    {
        public string GetRecoveryInstructions(AndroidDevice device)
        {
            if (device == null || !device.IsAuthorized)
                throw new InvalidOperationException("An authorized Android device must be selected first.");

            return
                "LENZ-MOBILE — ANDROID RECOVERY RESET\r\n\r\n" +
                "DEVICE: " + Safe(device.Manufacturer) + " " + Safe(device.Model) + "\r\n" +
                "ANDROID: " + Safe(device.AndroidVersion) + " | API: " + Safe(device.SdkVersion) + "\r\n\r\n" +
                "BEFORE YOU WIPE\r\n" +
                "• Confirm this is the owner's correct phone and the exact model.\r\n" +
                "• Back up anything important. The wipe permanently deletes local user data.\r\n" +
                "• Make sure the owner knows the Google account previously synced to this phone. FRP may require it after reset.\r\n" +
                "• Keep the phone charged and do not interrupt the reset.\r\n\r\n" +
                "ON THE PHONE — OFFICIAL RECOVERY MENU\r\n" +
                "1. Wait for the phone's recovery menu to appear. If Android displays 'No command', use the manufacturer's documented recovery-menu key action; do not try random key combinations.\r\n" +
                "2. Use the volume keys to highlight 'Wipe data/factory reset' (wording may differ). On touch-enabled recovery, use the on-screen controls.\r\n" +
                "3. Press the power key or the on-screen confirmation control. Read the warning carefully.\r\n" +
                "4. Confirm the wipe only if the owner still authorizes it. Wait until recovery reports completion.\r\n" +
                "5. Select 'Reboot system now'. The first startup may take several minutes.\r\n\r\n" +
                "IMPORTANT\r\n" +
                "LENZ-MOBILE only requested a standard recovery reboot. It did NOT erase data and cannot bypass screen locks, Google FRP, or other anti-theft protections. The owner performs and confirms the wipe on the phone. A recovery reboot or USB disconnect is not proof of a completed reset.";
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "Not reported" : value.Trim();
        }
    }
}