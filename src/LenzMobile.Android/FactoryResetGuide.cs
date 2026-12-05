using System;

namespace LenzMobile.Android
{
    public sealed class FactoryResetGuide
    {
        /// <summary>
        /// Creates the safety checklist. This method never wipes a device.
        /// The actual wipe is performed by the device owner's standard recovery UI.
        /// </summary>
        public string GetRecoveryInstructions(AndroidDevice device)
        {
            if (device == null || !device.IsAuthorized)
                throw new InvalidOperationException("An authorized Android device must be selected first.");

            return
                "FACTORY RESET — FINAL CHECK\n\n" +
                "Selected device: " + Safe(device.Manufacturer) + " " + Safe(device.Model) + "\n" +
                "Serial: " + Safe(device.Serial) + "\n\n" +
                "1. Back up photos, files, contacts, and any other data you need. A factory reset erases local user data.\n" +
                "2. Make sure you know the Google account previously used on this phone. After reset, Android may require that account through Factory Reset Protection.\n" +
                "3. Charge the phone and keep it connected to reliable power.\n" +
                "4. In the phone's official recovery menu, use the volume and power keys to select 'Wipe data/factory reset'. Wording differs by manufacturer.\n" +
                "5. Read the on-device warning and confirm only if you own or are authorized to reset this device.\n" +
                "6. Select 'Reboot system now' after the reset completes. Initial startup can take several minutes.\n\n" +
                "LENZ-MOBILE only requested entry to recovery. It has NOT erased data. Confirm the wipe on the phone itself.";
        }

        private static string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
        }
    }
}
