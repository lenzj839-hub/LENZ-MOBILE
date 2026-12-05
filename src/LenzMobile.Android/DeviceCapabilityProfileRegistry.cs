using System;
using System.Collections.Generic;
using System.Linq;

namespace LenzMobile.Android
{
    public enum PhonePlatform
    {
        Android,
        FeaturePhone,
        Apple,
        Unknown
    }

    public sealed class DeviceCapabilityProfile
    {
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public PhonePlatform Platform { get; set; }
        public string RequiredUsbMode { get; set; }
        public string ApprovedResetMethod { get; set; }
        public string ManufacturerDocumentation { get; set; }
        public bool LaptopOnlyResetSupported { get; set; }
        public bool IsVerified { get; set; }
    }

    /// <summary>
    /// Exact-match registry. It deliberately contains no guessed reset profiles.
    /// Add a profile only after validating it against reliable manufacturer documentation
    /// and real hardware. Unknown models must remain unsupported.
    /// </summary>
    public sealed class DeviceCapabilityProfileRegistry
    {
        private readonly IList<DeviceCapabilityProfile> profiles;

        public DeviceCapabilityProfileRegistry(IEnumerable<DeviceCapabilityProfile> verifiedProfiles)
        {
            profiles = (verifiedProfiles ?? Enumerable.Empty<DeviceCapabilityProfile>())
                .Where(p => p != null && p.IsVerified &&
                    !string.IsNullOrWhiteSpace(p.Manufacturer) &&
                    !string.IsNullOrWhiteSpace(p.Model) &&
                    !string.IsNullOrWhiteSpace(p.ApprovedResetMethod) &&
                    !string.IsNullOrWhiteSpace(p.ManufacturerDocumentation))
                .ToList();
        }

        public DeviceCapabilityProfile FindExact(string manufacturer, string model)
        {
            if (string.IsNullOrWhiteSpace(manufacturer) || string.IsNullOrWhiteSpace(model))
                return null;

            return profiles.FirstOrDefault(p =>
                string.Equals(p.Manufacturer.Trim(), manufacturer.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Model.Trim(), model.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public string DescribeSupport(string manufacturer, string model)
        {
            var profile = FindExact(manufacturer, model);
            if (profile == null)
                return "No verified reset profile exists for this exact model. LENZ-MOBILE will not guess a reset command.";
            if (!profile.LaptopOnlyResetSupported)
                return "A verified profile exists, but a laptop-only reset is not supported for this model. Follow the documented owner-operated or authorized service procedure.";
            return "A verified model-specific laptop reset procedure is available. Review the manufacturer documentation and obtain owner confirmation before proceeding.";
        }
    }
}
