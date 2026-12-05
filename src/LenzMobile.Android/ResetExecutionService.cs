using System;

namespace LenzMobile.Android
{
    public sealed class ResetExecutionResult
    {
        public bool Started { get; internal set; }
        public bool Verified { get; internal set; }
        public string ProcedureId { get; internal set; }
        public string Message { get; internal set; }
    }

    /// <summary>
    /// Executes only a registered, exact-model, laptop-capable reset adapter.
    /// This service contains no generic erase command. A model-specific adapter must
    /// implement the documented procedure and post-reset verification.
    /// </summary>
    public sealed class ResetExecutionService
    {
        private readonly VerifiedResetProcedureRegistry registry;

        public ResetExecutionService(VerifiedResetProcedureRegistry procedureRegistry)
        {
            registry = procedureRegistry ?? throw new ArgumentNullException(nameof(procedureRegistry));
        }

        public ResetExecutionResult Execute(DeviceIdentity identity, ResetExecutionAuthorization authorization)
        {
            if (identity == null) throw new ArgumentNullException(nameof(identity));
            if (authorization == null) throw new ArgumentNullException(nameof(authorization));
            if (!identity.IsIdentityVerified)
                throw new InvalidOperationException("The exact device identity has not been verified.");
            if (!ReferenceEquals(identity, authorization.Identity))
                throw new InvalidOperationException("The authorization was issued for a different device identity.");
            if (!authorization.OwnerPermissionConfirmed || !authorization.DataLossAccepted ||
                !authorization.ExactModelReconfirmed ||
                !string.Equals(authorization.ConfirmationPhrase, "ERASE THIS DEVICE", StringComparison.Ordinal))
                throw new InvalidOperationException("The complete laptop-side reset authorization is missing.");

            IVerifiedResetProcedure procedure = registry.Find(identity);
            if (procedure == null)
                throw new InvalidOperationException("No validated reset adapter matches this exact model and USB mode. No command was sent.");
            if (!procedure.SupportsLaptopOnly)
                throw new InvalidOperationException("This model's registered procedure does not support laptop-only execution. No command was sent.");

            var result = new ResetExecutionResult { ProcedureId = procedure.ProcedureId };
            procedure.Execute(authorization);
            result.Started = true;
            result.Verified = procedure.Verify(authorization);
            result.Message = result.Verified
                ? "The model-specific procedure completed and its verification check passed."
                : "The procedure returned, but reset verification did not pass. Do not report the device as reset.";
            return result;
        }
    }
}
