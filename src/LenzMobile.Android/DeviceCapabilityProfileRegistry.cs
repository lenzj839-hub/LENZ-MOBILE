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
    /// Default-deny exact-match registry. Profiles are accepted only when their
    /// identity, platform, transport, method, and HTTPS documentation are complete.
    /// Ambiguous duplicate manufacturer/model entries are rejected altogether.
    /// </summary>
    public sealed class DeviceCapabilityProfileRegistry
    {
        private readonly IList<DeviceCapabilityProfile> profiles;

        public DeviceCapabilityProfileRegistry(IEnumerable<DeviceCapabilityProfile> verifiedProfiles)
        {
            var candidates = (verifiedProfiles ?? Enumerable.Empty<DeviceCapabilityProfile>())
                .Where(IsCompleteVerifiedProfile)
                .ToList();

            profiles = candidates
                .GroupBy(p => Key(p.Manufacturer, p.Model), StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() == 1)
                .Select(group => group.Single())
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

        private static bool IsCompleteVerifiedProfile(DeviceCapabilityProfile profile)
        {
            Uri documentation;
            return profile != null && profile.IsVerified &&
                !string.IsNullOrWhiteSpace(profile.Manufacturer) &&
                !string.IsNullOrWhiteSpace(profile.Model) &&
                profile.Platform != PhonePlatform.Unknown &&
                !string.IsNullOrWhiteSpace(profile.RequiredUsbMode) &&
                !string.IsNullOrWhiteSpace(profile.ApprovedResetMethod) &&
                Uri.TryCreate(profile.ManufacturerDocumentation, UriKind.Absolute, out documentation) &&
                documentation.Scheme == Uri.UriSchemeHttps;
        }

        private static string Key(string manufacturer, string model)
        {
            return manufacturer.Trim() + "|" + model.Trim();
        }
    }
}