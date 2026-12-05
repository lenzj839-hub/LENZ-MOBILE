# LENZ-MOBILE

Windows desktop software focused on owner-authorized Android factory-reset assistance, with Android/iPhone diagnostics and supported recovery workflows.

## Main target

Make factory resetting supported Android phones easier and safer from a Windows computer. The software should detect a connected phone, identify it where possible, check authorization and connection state, guide the owner through the correct supported reset route, and verify the phone reconnects after setup. A reset is not guaranteed on every model.

The wider device-coverage plan also includes Kenyan keypad/feature phones, including Bontel, Nokia/HMD, itel, and Tecno. Brand recognition is not the same as verified reset support; each exact model needs a documented and tested procedure.

## Windows compatibility goals

- Windows 10 x86 (32-bit)
- Windows 10 x64
- Windows 11 x64

The application must detect host architecture and select compatible components. The 32-bit Windows target is a first-class requirement, not an afterthought.

## Current implementation

- Initial Windows Forms desktop shell targeting .NET Framework 4.8 x86, with ADB path selection, USB device scanning, device-state display, and a laptop-confirmed recovery reboot request for already-authorized ADB devices. See [Desktop app build notes](docs/DESKTOP_APP.md).
- .NET Framework 4.8 security library foundation: PBKDF2-SHA256 password hashing and in-memory sessions.
- USB inventory and conservative family hints for Android, Bontel feature phones, possible generic feature-phone/modem, Nokia/HMD, MediaTek, Qualcomm, Apple, serial, and unknown interfaces. These hints do not prove reset capability.
- Exact-match verified device capability registry; unknown or unverified smartphone/keypad models are not treated as reset-supported.
- Android ADB provider foundation: connected-device listing, authorization-state detection, basic model/manufacturer inspection, and request to reboot into standard recovery.
- Factory-reset safety guide: backup warning, Google-account/FRP warning, and manual recovery-menu instructions.

**Important:** The current Android code does not execute the wipe itself. It can request entry to recovery; the owner must confirm “Wipe data/factory reset” on the phone's official recovery screen. No app UI, installer, complete account persistence, automated reset, or verified device test exists yet.

## Safety boundaries

LENZ-MOBILE is for devices the user owns or is explicitly authorized to service. It will not bypass Factory Reset Protection (FRP), Google account verification, Apple Activation Lock, screen locks, or other anti-theft protections. A factory reset erases local user data and may still require the previously synced Google account during setup. Never promise a guaranteed reset.

## Repository structure

- `src/LenzMobile.Security/` — local password hashing and in-memory sessions.
- `src/LenzMobile.Android/` — ADB discovery, device inspection, recovery reboot, and reset guidance.
- `docs/` — architecture, security, factory-reset flow, and delivery roadmap.

## Planned milestones

1. Finish Windows desktop shell, architecture detection, persistent local accounts, and tests.
2. Complete Android detection and reset preflight for supported models.
3. Build a guided factory-reset workflow with clear owner confirmation and post-reset verification.
4. Add supported iPhone diagnostics and manufacturer-supported recovery guidance.
5. Package and test x86/x64 releases on Windows 10 and Windows 11.

See [Kenyan feature-phone support plan](docs/FEATURE_PHONE_SUPPORT.md), [Architecture](docs/ARCHITECTURE.md), [Security](docs/SECURITY.md), [Factory-reset workflow](docs/FACTORY_RESET.md), and [Roadmap](docs/ROADMAP.md).

## USB connection

USB data-cable connection is the primary phone connection method. See [USB connection requirements](docs/USB_CONNECTION.md) for cable, driver, device-mode, compatibility, and safety details.
