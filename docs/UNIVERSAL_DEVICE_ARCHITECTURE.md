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


## Universal coverage implementation notes

The brand catalog is a discovery roadmap, not a supported-reset list. The current classifier is deliberately conservative:
- A USB VID/PID pair alone does not prove ADB, a retail model, a chipset, or reset capability.
- ADB is classified from an ADB-specific interface description, not from Google VID 0x18D1 alone.
- Unisoc/Spreadtrum, MediaTek, Qualcomm, and vendor-specific interfaces are discovery hints only.
- TECNO, itel, Infinix, Samsung, Xiaomi/Redmi, OPPO, vivo, Huawei, Google, Motorola, Nokia/HMD, Bontel, Apple, and regional/rebranded devices remain in the shared coverage roadmap.
- Feature phones may expose only charging, MTP, modem, serial, or no data interface. The catalog must preserve an unknown state rather than infer a service protocol.

## Host-app versus laptop capabilities

The Android companion runs on the host phone and can enumerate USB descriptors exposed by Android USB Host mode. It is not the Windows laptop servicing engine and cannot infer the connected phone's complete internal model identity from generic USB descriptors. The Windows desktop application remains responsible for ADB/Fastboot discovery, Windows PnP inventory, exact-model workflow selection, and post-operation reporting.

## Release gate for any reset adapter

A new model adapter remains unavailable until all are recorded:
1. Exact manufacturer and retail model, including regional variant.
2. USB mode and connection state observed on the target hardware.
3. Manufacturer documentation for the exact procedure.
4. Repeatable test on an owner-authorized test device.
5. Explicit owner/data-loss confirmation and exact-device recheck.
6. Independent post-reset verification criteria.
7. Automated tests proving other models and unknown devices are refused.

No family-level, chipset-level, or brand-level match can satisfy this gate.
