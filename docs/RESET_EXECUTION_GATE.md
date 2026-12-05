# Reset execution gate

The reset engine has two separate stages:

1. **Assessment** — `UniversalResetCoordinator` checks exact model, registered capability, owner permission, data-loss acceptance, authorization state, and required USB mode.
2. **Execution** — `ResetExecutionService` looks up a registered `IVerifiedResetProcedure` for the exact verified identity and USB mode. It refuses to run if there is no matching adapter or if the adapter is not laptop-capable.

Before execution, `ResetExecutionAuthorization.Create` requires all of the following:

- Identity marked as verified, including the exact manufacturer and model.
- Owner or authorized technician permission.
- Explicit acceptance that local data will be erased.
- Exact model reconfirmed immediately before execution.
- The laptop-side phrase `ERASE THIS DEVICE`.

After an adapter runs, its `Verify` method must confirm the expected result. A command returning successfully is not enough to declare a factory reset successful.

## Current implementation status

The orchestration and safety gates are implemented. There are currently no model-specific reset adapters registered as validated. Therefore LENZ-MOBILE will not yet issue a destructive reset command for an arbitrary connected phone. The next requirement is to validate a concrete model and USB mode against manufacturer documentation and a test device, then add that adapter and its verification checks.

This design deliberately avoids sending the same erase command to every Android, feature phone, or chipset. Unknown models remain research targets, not assumed-compatible devices.
