# Universal device architecture

LENZ-MOBILE uses one desktop application with a modular protocol layer. Each transport performs safe identification. Each reset adapter is isolated to an exact manufacturer/model and USB mode.

## Layers

1. Windows USB Plug-and-Play inventory.
2. USB family classification (ADB, Fastboot, MTP, modem/serial, vendor service, unknown).
3. Non-destructive vendor/protocol transport plugins.
4. Exact manufacturer, model, platform and USB-mode verification.
5. Exact-model capability and procedure registry.
6. Laptop-side authorization gate.
7. Model-specific procedure adapter.
8. Procedure-specific post-reset verification and result report.

## Extension contracts

IDeviceTransport is the plugin contract for non-destructive inspection. IVerifiedResetProcedure is the contract for an exact-model reset adapter. A procedure must provide a stable ID, documentation URI and validation record. ResetExecutionAuthorization requires verified identity, owner permission, data-loss acknowledgement, exact-model reconfirmation and the exact phrase ERASE THIS DEVICE.

## Target brands

Samsung, Tecno, itel, Infinix, Xiaomi/Redmi, OPPO, vivo, Huawei, Google Pixel, Motorola, Nokia/HMD, Bontel, Safaricom Neon, generic/rebranded Android devices and Apple official restore workflows.

This is a coverage roadmap, not a claim that every listed model already has a working reset adapter. The catalog supports systematic expansion without pretending that brand detection proves reset capability.

## Compatibility

The core targets C# 7.3 and .NET Framework 4.8. The desktop target remains x86 for 32-bit Windows and supported 64-bit Windows installations.
