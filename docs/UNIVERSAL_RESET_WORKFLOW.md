# Universal reset workflow

LENZ-MOBILE is designed as one Windows application with multiple verified device-specific workflows. "Universal" describes the detection, assessment, guidance, and reporting framework; it does not mean one erase command works on every phone.

## Workflow stages

1. Discover — inventory Windows USB Plug-and-Play interfaces and supported ADB/Fastboot interfaces.
2. Identify — establish the exact manufacturer and model. USB VID/PID and chipset-family hints are not sufficient on their own.
3. Assess — look up an exact, verified capability profile and check owner authorization, data-loss acknowledgement, USB mode, and device authorization.
4. Select — show only the procedure registered for that exact model. Unknown models remain unsupported rather than receiving a guessed command.
5. Confirm — re-check device identity and require a fresh laptop-side confirmation before any destructive action.
6. Execute — invoke only a separately implemented, documented, model-specific adapter. The assessment layer itself sends no commands.
7. Verify — reconnect and check only observable evidence. Report success only when the procedure's verification criteria pass.

## Device families

- Android ADB: available only when the device exposes ADB and this computer is authorized.
- Android recovery / bootloader: availability and allowed operations vary by exact model and vendor.
- MediaTek preloader and Qualcomm EDL: detection is not permission or proof that an erase procedure is supported. No generic flashing/erase path is enabled.
- Feature phones, including Bontel, Nokia/HMD, itel, and Tecno keypad models: exact model and official service documentation are required. A COM port or modem interface alone does not establish a safe reset method.
- Apple devices: only official restore workflows; Activation Lock and passcodes are not bypassed.

## Current implementation status

UniversalResetCoordinator is the common decision layer. It checks exact identity, registered verified profiles, USB mode, device authorization, owner authorization, and data-loss acknowledgement. It does not execute reset commands. The verified profile registry is intentionally empty until a model-specific procedure has been documented and tested on real hardware.

A device may therefore be detected but not reset by LENZ-MOBILE. This is an intentional safety result, not a detection failure.

## Factory-reset availability check

The desktop Action Centre includes **Check Factory Reset Availability** for a selected ADB-visible device. It reports the exact identity available to ADB and distinguishes:
- More identification required: manufacturer/model is incomplete.
- Owner must complete on phone: ADB is already authorized, so the app can request standard recovery reboot; the owner must perform and confirm the wipe in recovery.
- No verified laptop route: the device is visible but this computer is not ADB-authorized. No laptop reset command is offered.

This check does not claim that the laptop itself can erase the phone. The current build's verified model-specific laptop adapter registry remains empty. The unlocked-Fastboot path is a separate, narrowly gated route and must be assessed independently.
