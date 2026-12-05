using System;
using System.Collections.Generic;

namespace LenzMobile.Android
{
    /// <summary>
    /// Evaluates non-technical safety checks before a verified model-specific reset.
    /// This class never sends commands to a device and never erases data.
    /// </summary>
    public sealed class ResetPreflightChecklist
    {
        public bool OwnsDeviceOrHasAuthorization { get; set; }
        public bool CorrectDeviceAndModelConfirmed { get; set; }
        public bool BackupCompletedOrDataLossAccepted { get; set; }
        public bool PreviousGoogleAccountKnownOrNotApplicable { get; set; }
        public bool BatteryAndPowerAdequate { get; set; }
        public bool StableUsbDataConnection { get; set; }
        public bool ExactModelProcedureVerified { get; set; }
        public bool ResetConsequencesUnderstood { get; set; }

        public IList<string> GetBlockingItems()
        {
            var blockers = new List<string>();
            if (!OwnsDeviceOrHasAuthorization) blockers.Add("Confirm ownership or explicit permission to service this device.");
            if (!CorrectDeviceAndModelConfirmed) blockers.Add("Confirm the correct connected device and exact model.");
            if (!BackupCompletedOrDataLossAccepted) blockers.Add("Back up important data or explicitly accept permanent local data loss.");
            if (!PreviousGoogleAccountKnownOrNotApplicable) blockers.Add("Confirm access to the previously synced Google account, or establish that it does not apply. FRP may still require it.");
            if (!BatteryAndPowerAdequate) blockers.Add("Charge the phone sufficiently and ensure reliable power.");
            if (!StableUsbDataConnection) blockers.Add("Use a known-good USB data cable and a stable laptop USB port.");
            if (!ExactModelProcedureVerified) blockers.Add("No exact-model, documented reset procedure has been verified. Do not guess commands.");
            if (!ResetConsequencesUnderstood) blockers.Add("Read and understand the reset consequences, including account locks and data loss.");
            return blockers;
        }

        public bool IsReady { get { return GetBlockingItems().Count == 0; } }

        public string BuildReport()
        {
            IList<string> blockers = GetBlockingItems();
            if (blockers.Count == 0)
                return "Safety preflight complete. This does not prove the connected device can be reset. Continue only with the verified procedure for this exact model and connection mode.";
            return "RESET NOT READY — resolve these items first:\r\n\r\n- " +
                string.Join("\r\n- ", blockers) +
                "\r\n\r\nNo reset command has been sent and no data has been erased.";
        }
    }
}