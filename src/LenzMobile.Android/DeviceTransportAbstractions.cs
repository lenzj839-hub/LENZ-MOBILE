using System;
using System.Collections.Generic;
using System.Linq;

namespace LenzMobile.Android
{
    public sealed class DeviceIdentity
    {
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public PhonePlatform Platform { get; set; }
        public string UsbMode { get; set; }
        public string HardwareId { get; set; }
        public bool IsIdentityVerified { get; set; }
    }

    public sealed class DeviceProbeResult
    {
        public DeviceIdentity Identity { get; set; }
        public UsbDeviceClassification UsbClassification { get; set; }
        public string TransportName { get; set; }
        public string Message { get; set; }
        public bool IsConnected { get; set; }
    }

    // Identification plugins must be non-destructive.
    public interface IDeviceTransport
    {
        string Name { get; }
        bool CanInspect(DeviceProbeResult probe);
        DeviceIdentity Identify(DeviceProbeResult probe);
    }

    public sealed class DeviceTransportRegistry
    {
        private readonly IList<IDeviceTransport> transports;
        public DeviceTransportRegistry(IEnumerable<IDeviceTransport> registeredTransports)
        {
            transports = (registeredTransports ?? Enumerable.Empty<IDeviceTransport>())
                .Where(t => t != null && !string.IsNullOrWhiteSpace(t.Name)).ToList();
        }
        public DeviceIdentity Identify(DeviceProbeResult probe)
        {
            if (probe == null) throw new ArgumentNullException(nameof(probe));
            foreach (var transport in transports)
            {
                if (!transport.CanInspect(probe)) continue;
                var identity = transport.Identify(probe);
                if (identity != null) return identity;
            }
            return probe.Identity;
        }
    }

    // Each reset implementation is restricted to one exact model and protocol.
    public interface IVerifiedResetProcedure
    {
        string Manufacturer { get; }
        string Model { get; }
        string ProcedureId { get; }
        string DocumentationUri { get; }
        string ValidationRecord { get; }
        string RequiredUsbMode { get; }
        bool SupportsLaptopOnly { get; }
        void Execute(ResetExecutionAuthorization authorization);
        bool Verify(ResetExecutionAuthorization authorization);
    }

    public sealed class ResetExecutionAuthorization
    {
        public DeviceIdentity Identity { get; private set; }
        public bool OwnerPermissionConfirmed { get; private set; }
        public bool DataLossAccepted { get; private set; }
        public bool ExactModelReconfirmed { get; private set; }
        public string ConfirmationPhrase { get; private set; }
        private ResetExecutionAuthorization() { }
        public static ResetExecutionAuthorization Create(DeviceIdentity identity, bool ownerPermissionConfirmed, bool dataLossAccepted, bool exactModelReconfirmed, string confirmationPhrase)
        {
            if (identity == null || !identity.IsIdentityVerified) throw new InvalidOperationException("A verified exact device identity is required.");
            if (!ownerPermissionConfirmed || !dataLossAccepted || !exactModelReconfirmed) throw new InvalidOperationException("Owner permission, data-loss acceptance, and exact-model reconfirmation are required.");
            if (!string.Equals(confirmationPhrase, "ERASE THIS DEVICE", StringComparison.Ordinal)) throw new InvalidOperationException("The exact laptop-side confirmation phrase is required.");
            return new ResetExecutionAuthorization { Identity = identity, OwnerPermissionConfirmed = true, DataLossAccepted = true, ExactModelReconfirmed = true, ConfirmationPhrase = confirmationPhrase };
        }
    }

    public sealed class VerifiedResetProcedureRegistry
    {
        private readonly IList<IVerifiedResetProcedure> procedures;
        public VerifiedResetProcedureRegistry(IEnumerable<IVerifiedResetProcedure> verifiedProcedures)
        {
            // Fail closed: only procedures with an HTTPS source, a recorded physical
            // validation entry, and an explicit transport mode can be registered.
            // Duplicate manufacturer/model/mode adapters are rejected as ambiguous.
            var candidates = (verifiedProcedures ?? Enumerable.Empty<IVerifiedResetProcedure>())
                .Where(IsCompleteVerifiedProcedure)
                .ToList();

            procedures = candidates
                .GroupBy(p => Key(p.Manufacturer, p.Model, p.RequiredUsbMode), StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() == 1)
                .Select(group => group.Single())
                .ToList();
        }

        private static bool IsCompleteVerifiedProcedure(IVerifiedResetProcedure procedure)
        {
            Uri documentation;
            return procedure != null &&
                !string.IsNullOrWhiteSpace(procedure.Manufacturer) &&
                !string.IsNullOrWhiteSpace(procedure.Model) &&
                !string.IsNullOrWhiteSpace(procedure.ProcedureId) &&
                !string.IsNullOrWhiteSpace(procedure.RequiredUsbMode) &&
                !string.IsNullOrWhiteSpace(procedure.ValidationRecord) &&
                Uri.TryCreate(procedure.DocumentationUri, UriKind.Absolute, out documentation) &&
                documentation.Scheme == Uri.UriSchemeHttps;
        }

        private static string Key(string manufacturer, string model, string usbMode)
        {
            return manufacturer.Trim() + "|" + model.Trim() + "|" + usbMode.Trim();
        }
        public IVerifiedResetProcedure Find(DeviceIdentity identity)
        {
            if (identity == null || !identity.IsIdentityVerified) return null;
            return procedures.FirstOrDefault(p => string.Equals(p.Manufacturer, identity.Manufacturer, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Model, identity.Model, StringComparison.OrdinalIgnoreCase) &&
                (string.IsNullOrWhiteSpace(p.RequiredUsbMode) || string.Equals(p.RequiredUsbMode, identity.UsbMode, StringComparison.OrdinalIgnoreCase)));
        }
    }
}