using System;

namespace LenzMobile.Android
{
    public enum FactoryResetAvailability
    {
        MoreIdentificationRequired,
        OwnerMustCompleteOnPhone,
        NoVerifiedLaptopRoute
    }

    public sealed class FactoryResetAvailabilityResult
    {
        public FactoryResetAvailability Availability { get; internal set; }
        public string Manufacturer { get; internal set; }
        public string Model { get; internal set; }
        public string ConnectionState { get; internal set; }
        public string Summary { get; internal set; }
        public string NextStep { get; internal set; }
        public bool LaptopCanPerformWipe { get; internal set; }
    }

    /// <summary>
    /// Reports only reset routes that are actually implemented in this build.
    /// ADB recovery reboot is a hand-off: the owner completes the wipe in recovery.
    /// An unauthorized ADB connection is not treated as a laptop reset route.
    /// </summary>
    public sealed class ResetAvailabilityService
    {
        public FactoryResetAvailabilityResult Check(AndroidDevice device)
        {
            if (device == null) throw new ArgumentNullException(nameof(device));

            var result = new FactoryResetAvailabilityResult
            {
                Manufacturer = Clean(device.Manufacturer),
                Model = Clean(device.Model),
                ConnectionState = Clean(device.State),
                LaptopCanPerformWipe = false
            };

            if (string.IsNullOrWhiteSpace(device.Manufacturer) ||
                string.IsNullOrWhiteSpace(device.Model))
            {
                result.Availability = FactoryResetAvailability.MoreIdentificationRequired;
                result.Summary = "Factory-reset availability cannot be confirmed because the exact manufacturer and model are not known.";
                result.NextStep = "Collect a fuller device identity and USB hardware fingerprint. Do not promise a reset yet.";
                return result;
            }

            if (device.IsAuthorized)
            {
                result.Availability = FactoryResetAvailability.OwnerMustCompleteOnPhone;
                result.Summary = "A limited, owner-confirmed Android recovery route is available through this already-authorized ADB connection. LENZ-MOBILE can request recovery reboot, but it does not perform the wipe.";
                result.NextStep = "With the owner's permission, request recovery reboot. The owner must select and confirm Wipe data/factory reset on the phone, then complete setup.";
                return result;
            }

            result.Availability = FactoryResetAvailability.NoVerifiedLaptopRoute;
            result.Summary = "The phone is visible to ADB but this computer is not authorized. No laptop reset method is currently verified for this connection.";
            result.NextStep = "Use the exact model's official owner-operated recovery instructions or an authorized manufacturer service route. Do not attempt lock or account bypass.";
            return result;
        }

        private static string Clean(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "Not identified" : value.Trim();
        }
    }
}
