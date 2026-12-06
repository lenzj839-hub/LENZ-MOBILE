# LENZ-MOBILE

Windows desktop software focused on owner-authorized Android factory-reset assistance, with Android/iPhone diagnostics and supported recovery workflows.

## Main target

Make factory resetting supported Android phones easier and safer from a Windows computer. The software should detect a connected phone, identify it where possible, check authorization and connection state, guide the owner through the correct supported reset route, and verify the phone reconnects after setup. A reset is not guaranteed on every model.

The wider device-coverage plan includes Kenyan keypad/feature phones such as Bontel, Nokia/HMD, itel, Tecno, and other manufacturers. Brand recognition is not the same as verified reset support; each exact model needs a documented and tested procedure.

## Android phone companion (new)

A separate native Android companion is now being added under [mobile/](mobile/). It is intended to let a supported Android phone such as the Samsung Galaxy A12 act as a USB-OTG inspection host, so a laptop is not needed for basic USB identification.

**Current Android scope:** the initial 0.1.0 app scans USB devices through Android's USB Host API, requests normal USB permission, and displays USB IDs and broad manufacturer hints. It is an identification prototype, not a factory-reset tool yet. It does not run ADB/Fastboot, perform wipes, or bypass screen locks/FRP. Exact reset availability remains unverified until a safe, model-specific Android adapter is implemented and physically tested. Some procedures will still require a computer or authorised service centre.

See [Android companion build instructions](mobile/README.md). GitHub Actions builds a debug APK artifact when Android source changes.

## Windows compatibility goals

- Windows 10 x86 (32-bit)
- Windows 10 x64
- Windows 11 x64

The 32-bit Windows target is a first-class requirement.

## Current implementation

- Windows Forms desktop shell targeting .NET Framework 4.8 x86, with ADB/fastboot tool selection, USB and device scanning, diagnostics, guided recovery, and an owner-confirmed Fastboot wipe route restricted to devices whose bootloader is already positively reported as unlocked.
- Security library foundation: PBKDF2-SHA256 password hashing and in-memory sessions.
- USB inventory and conservative family hints for Android, Bontel feature phones, generic feature-phone/modem, Nokia/HMD, MediaTek, Qualcomm, Apple, serial, and unknown interfaces. Detection hints do not prove reset capability.
- Exact-match verified device capability registry; unknown or unverified models are not treated as reset-supported.
- A reset preflight checklist covering ownership, exact model, backup/data-loss acceptance, prior Google account readiness, battery/power, USB connection, verified model procedure, and understanding of consequences.
- Comprehensive reset preparation and troubleshooting guidance in [RESET_TROUBLESHOOTING.md](docs/RESET_TROUBLESHOOTING.md).

**Current Windows limitation:** The standard ADB recovery route only requests entry to official recovery; the owner performs the wipe on the phone. A separate laptop-side `fastboot -w` route is implemented only for a single positively identified Fastboot device whose bootloader is already unlocked, after exact identity re-checks and explicit owner/data-loss confirmation. This route is not available to most ordinary locked-bootloader phones, is not a Samsung Download Mode/Odin procedure, and does not remove FRP. No Bontel or other feature-phone reset profile is currently verified. Code and CI tests do not replace physical validation on each exact model.

## Safety boundaries

LENZ-MOBILE is for devices the user owns or is explicitly authorized to service. It will not bypass screen locks, Google Factory Reset Protection (FRP), Apple Activation Lock, carrier/network locks, or other anti-theft protections. A factory reset erases local user data and may still require the previously synced Google account.

## Repository structure

- `mobile/` — native Android USB-OTG companion (initial USB identification prototype).
- `src/LenzMobile.Security/` — local password hashing and in-memory session foundation.
- `src/LenzMobile.Android/` — ADB discovery, device inspection, USB classification, verified model registry, and reset preflight.
- `src/LenzMobile.Desktop/` — Windows desktop interface.
- `docs/` — architecture, security, reset workflow, feature-phone coverage, and delivery roadmap.

## Documentation

- [Android companion build instructions](mobile/README.md)
- [Reset preparation and troubleshooting](docs/RESET_TROUBLESHOOTING.md)
- [Android factory-reset workflow](docs/FACTORY_RESET.md)
- [Kenyan feature-phone support plan](docs/FEATURE_PHONE_SUPPORT.md)
- [USB connection requirements](docs/USB_CONNECTION.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Security](docs/SECURITY.md)
- [Roadmap](docs/ROADMAP.md)

## Universal device architecture

The desktop app now exposes USB family classification and a multi-brand coverage roadmap. The core includes modular non-destructive transport contracts, exact-model reset adapter contracts, and a laptop-side authorization gate. See [Universal device architecture](docs/UNIVERSAL_DEVICE_ARCHITECTURE.md). Brand coverage is a development roadmap; a reset adapter is enabled only after exact-model documentation and hardware validation.

## USB fingerprint reports

Capture a privacy-conscious local USB inventory report from the Windows desktop app to help identify unfamiliar Android and feature-phone interfaces. See [USB fingerprint reports](docs/USB_FINGERPRINT_REPORT.md).

## Verified reset execution gate

Actual reset adapters are selected only by exact verified model and USB mode, require explicit laptop-side owner confirmation, and must verify the result. See [reset execution gate](docs/RESET_EXECUTION_GATE.md). No generic erase command is sent to unknown devices.


## Software installation and firmware servicing

The software-installation scope covers Android APK installation and official operating-system firmware servicing, with a broad device-coverage catalogue for smartphones and feature phones. These operations require separate, exact-model workflows; brand detection alone is not support. The current build does not yet install APKs onto connected phones or flash firmware. See [Software installation and firmware servicing](docs/SOFTWARE_INSTALLATION.md) for the workflow, validation gates, supported-device strategy, and current limitations.
