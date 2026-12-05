# LENZ-MOBILE

Windows desktop software focused on owner-authorized Android factory-reset assistance, with Android/iPhone diagnostics and supported recovery workflows.

## Main target

Make factory resetting supported Android phones easier and safer from a Windows computer. The software should detect a connected phone, identify it where possible, check authorization and connection state, guide the owner through the correct supported reset route, and verify the phone reconnects after setup. A reset is not guaranteed on every model.

The wider device-coverage plan includes Kenyan keypad/feature phones such as Bontel, Nokia/HMD, itel, Tecno, and other manufacturers. Brand recognition is not the same as verified reset support; each exact model needs a documented and tested procedure.

## Windows compatibility goals

- Windows 10 x86 (32-bit)
- Windows 10 x64
- Windows 11 x64

The 32-bit Windows target is a first-class requirement.

## Current implementation

- Windows Forms desktop shell targeting .NET Framework 4.8 x86, with ADB path selection, USB device scanning, device-state display, and a laptop-confirmed recovery reboot request for already-authorized ADB devices.
- Security library foundation: PBKDF2-SHA256 password hashing and in-memory sessions.
- USB inventory and conservative family hints for Android, Bontel feature phones, generic feature-phone/modem, Nokia/HMD, MediaTek, Qualcomm, Apple, serial, and unknown interfaces. Detection hints do not prove reset capability.
- Exact-match verified device capability registry; unknown or unverified models are not treated as reset-supported.
- A reset preflight checklist covering ownership, exact model, backup/data-loss acceptance, prior Google account readiness, battery/power, USB connection, verified model procedure, and understanding of consequences.
- Comprehensive reset preparation and troubleshooting guidance in [RESET_TROUBLESHOOTING.md](docs/RESET_TROUBLESHOOTING.md).

**Current limitation:** The Android code can inspect authorized ADB devices and request entry to standard recovery. The owner must still confirm the wipe in the phone's official recovery interface. The preflight checklist is a readiness gate only; it does not wipe data. No Bontel or other feature-phone reset profile is currently verified.

## Safety boundaries

LENZ-MOBILE is for devices the user owns or is explicitly authorized to service. It will not bypass screen locks, Google Factory Reset Protection (FRP), Apple Activation Lock, carrier/network locks, or other anti-theft protections. A factory reset erases local user data and may still require the previously synced Google account.

## Repository structure

- `src/LenzMobile.Security/` — local password hashing and in-memory session foundation.
- `src/LenzMobile.Android/` — ADB discovery, device inspection, USB classification, verified model registry, and reset preflight.
- `src/LenzMobile.Desktop/` — Windows desktop interface.
- `docs/` — architecture, security, reset workflow, feature-phone coverage, and delivery roadmap.

## Documentation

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
