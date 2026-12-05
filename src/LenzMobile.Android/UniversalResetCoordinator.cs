using System;
using System.Collections.Generic;

namespace LenzMobile.Android
{
    public enum ResetSupportStatus
    {
        DeviceNotIdentified,
        NoVerifiedProcedure,
        OwnerActionRequired,
        AuthorizedLaptopWorkflowAvailable
    }

    public sealed class ResetRequest
    {
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public PhonePlatform Platform { get; set; }
        public string UsbMode { get; set; }
        public bool DeviceIsAuthorized { get; set; }
        public bool OwnerAuthorizationConfirmed { get; set; }
        public bool DataLossAccepted { get; set; }
    }

    public sealed class ResetAssessment
    {
        public ResetSupportStatus Status { get; internal set; }
        public string Summary { get; internal set; }
        public string VerifiedMethod { get; internal set; }
        public string ManufacturerDocumentation { get; internal set; }
        public IList<string> BlockingReasons { get; private set; }

        public ResetAssessment()
        {
            BlockingReasons = new List<string>();
        }

        public bool CanStartLaptopWorkflow
        {
            get { return Status == ResetSupportStatus.AuthorizedLaptopWorkflowAvailable && BlockingReasons.Count == 0; }
        }
    }

    /// <summary>
    /// Safe decision layer for the universal reset workflow.
    /// It never sends device commands and never treats a USB chipset/interface hint as proof
    /// that a model supports factory reset. Execution must be implemented separately for
    /// each verified manufacturer/model procedure.
    /// </summary>
    public sealed class UniversalResetCoordinator
    {
        private readonly DeviceCapabilityProfileRegistry registry;

        public UniversalResetCoordinator(DeviceCapabilityProfileRegistry profileRegistry)
        {
            registry = profileRegistry ?? throw new ArgumentNullException(nameof(profileRegistry));
        }

        public ResetAssessment Assess(ResetRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var result = new ResetAssessment();
            if (string.IsNullOrWhiteSpace(request.Manufacturer) ||
                string.IsNullOrWhiteSpace(request.Model) ||
                request.Platform == PhonePlatform.Unknown)
            {
                result.Status = ResetSupportStatus.DeviceNotIdentified;
                result.Summary = "Identify the exact manufacturer, model, and platform before selecting a reset procedure.";
                result.BlockingReasons.Add("Exact device identity is missing.");
                return result;
            }

            if (!request.OwnerAuthorizationConfirmed)
                result.BlockingReasons.Add("The owner or authorized technician has not confirmed permission to reset this device.");

            if (!request.DataLossAccepted)
                result.BlockingReasons.Add("Data-loss consequences have not been acknowledged.");

            DeviceCapabilityProfile profile = registry.FindExact(request.Manufacturer, request.Model);
            if (profile == null)
            {
                result.Status = ResetSupportStatus.NoVerifiedProcedure;
                result.Summary = "No verified reset procedure exists for this exact model. Detection alone is not reset support.";
                result.BlockingReasons.Add("No exact-match, documented, hardware-validated reset profile is registered.");
                return result;
            }

            result.VerifiedMethod = profile.ApprovedResetMethod;
            result.ManufacturerDocumentation = profile.ManufacturerDocumentation;

            if (!profile.LaptopOnlyResetSupported)
            {
                result.Status = ResetSupportStatus.OwnerActionRequired;
                result.Summary = "This model has a verified procedure, but it does not support a laptop-only reset.";
                result.BlockingReasons.Add("The documented procedure requires owner action on the device or an authorized service process.");
                return result;
            }

            if (!request.DeviceIsAuthorized)
                result.BlockingReasons.Add("The connected device is not authorized for the documented laptop workflow.");

            if (!string.IsNullOrWhiteSpace(profile.RequiredUsbMode) &&
                !string.Equals(profile.RequiredUsbMode, request.UsbMode, StringComparison.OrdinalIgnoreCase))
                result.BlockingReasons.Add("The device is not in the USB mode required by its verified profile.");

            if (result.BlockingReasons.Count > 0)
            {
                result.Status = ResetSupportStatus.OwnerActionRequired;
                result.Summary = "A verified procedure exists, but one or more safety or connection requirements are not met.";
                return result;
            }

            result.Status = ResetSupportStatus.AuthorizedLaptopWorkflowAvailable;
            result.Summary = "The exact model has a verified laptop workflow. Reconfirm identity and consent immediately before execution.";
            return result;
        }
    }
}
