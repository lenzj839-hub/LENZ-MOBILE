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

        /// <summary>
        /// Explains the supported owner-operated path when the phone is locked and ADB
        /// is not authorized. This method is informational and sends no device command.
        /// </summary>
        public string GetLockedDeviceInstructions(AndroidDevice device)
        {
            string manufacturer = device == null ? "Unknown" : Safe(device.Manufacturer);
            string model = device == null ? "Unknown" : Safe(device.Model);
            string state = device == null ? "Not detected" : Safe(device.State);

            return
                "LENZ-MOBILE — FORGOT SCREEN PASSWORD\r\n\r\n" +
                "DEVICE: " + manufacturer + " " + model + "\r\n" +
                "USB / ADB STATE: " + state + "\r\n\r\n" +
                "WHY THE LAPTOP CANNOT START THE WIPE YET\r\n" +
                "Android blocks ADB commands when USB debugging was not enabled and this computer was not authorized before the phone became locked. A USB cable alone does not grant reset permission. LENZ-MOBILE will not bypass the screen lock or force an undocumented service command.\r\n\r\n" +
                "SUPPORTED OWNER RESET PATH\r\n" +
                "1. Confirm the exact model from the phone label, box, or manufacturer records. The USB name may not identify the exact model.\r\n" +
                "2. On the manufacturer's official support site, find the recovery-mode instructions for that exact model and firmware. Use only its documented physical-button procedure; do not guess key combinations.\r\n" +
                "3. The owner may need to use the phone's physical buttons to enter official recovery, then select Wipe data/factory reset and confirm on the device. Some models require an authorized service centre.\r\n" +
                "4. Before wiping, make sure the owner understands that local data will be erased and knows the Google account previously synced to the phone. Factory Reset Protection (FRP) may require that account after reset.\r\n\r\n" +
                "LENZ-MOBILE STATUS\r\n" +
                "No reset command was sent. This guidance does not unlock the phone, erase data, or bypass Google FRP. Laptop-only reset is unavailable unless the exact model exposes a documented and verified authorized service route.";
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "Not reported" : value.Trim();
        }
    }
}