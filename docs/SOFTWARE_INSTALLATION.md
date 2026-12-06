# Software installation and firmware servicing

LENZ-MOBILE's software-servicing scope covers two distinct jobs:

1. **Application packages (APK/app installation):** install or update an application on a supported Android phone.
2. **Operating-system firmware:** reinstall or update the phone's official operating system using the manufacturer's supported package and procedure.

These are separate workflows. A successful APK installation does not reinstall Android, and firmware flashing is not a generic app-install operation.

## Device coverage: every phone is an identification target, not an automatic flash target

The product is intended to recognise and build support for major Android brands and feature phones commonly encountered in Kenya, including Samsung, TECNO, itel, Infinix, Xiaomi/Redmi/POCO, OPPO, realme, vivo, Huawei, Google Pixel, Motorola, Nokia/HMD, Safaricom Neon, Bontel and other generic feature phones.

The list is a coverage target. It does **not** mean every model can currently be installed, flashed, or reset. Each exact model, hardware revision, region/carrier variant, bootloader state, USB mode and firmware build must have a validated workflow before LENZ-MOBILE enables a write operation.

## APK installation workflow

### Supported safe routes to implement

- **On the phone itself:** hand the selected APK to Android's official package installer. Android controls the user confirmation and per-source install permission.
- **From a Windows service computer to a connected Android phone (implemented):** the desktop Action Centre now has `INSTALL / UPDATE APK`. It selects one listed ADB device, requires that device to be in the authorized `device` state, asks the operator to confirm the exact serial/model and APK filename, then runs the standard `adb install -r` operation. Android's package/signature and compatibility checks remain in force. MTP/file-transfer permission is not ADB authorization. The operator must still verify that the app appears and opens on the phone.
- **Multiple connected phones:** require the operator to select one exact serial; never broadcast installation to all devices.
- **Feature phones / iPhone:** APK installation is not applicable. Use the manufacturer's official app store, signed package format, or supported management process where one exists.

### Required checks

1. Confirm the exact target serial/model and connection state.
2. Verify the APK file exists, is parseable, and has a valid Android package manifest.
3. Display package name, version, signer/certificate fingerprint and requested permissions when available.
4. Check Android version/API compatibility and available storage.
5. Ask the owner to confirm the target and installation.
6. Install only the selected package to the selected target.
7. Capture the installer/ADB exit status and verify the package is present afterward.

Do not silently downgrade, replace a different signer, grant runtime permissions, disable Play Protect, or install to an ambiguous target. An app package must not be represented as safe solely because it is an APK.

## Firmware / operating-system installation workflow

Firmware is model- and variant-specific. The desktop now has a non-destructive `VERIFY FIRMWARE PACKAGE` preflight: it checks exact model text, requires an HTTPS source reference, and calculates the selected file's SHA-256 against the checksum supplied by the operator. A matching hash proves only that the local file matches that supplied checksum; it does not authenticate the website, verify the manufacturer's signature, prove region compatibility, or make the package safe to flash. Use only an official manufacturer source.

Before enabling a firmware operation:

1. Read the full model/product code, hardware revision, region/carrier variant and current build where the device exposes them.
2. Identify the exact supported transport and mode (for example, manufacturer recovery, Samsung Download Mode/Odin, or a documented vendor service tool). Do not infer a transport from the brand name alone.
3. Verify the firmware package is intended for that exact variant and is signed/accepted by the manufacturer's normal verification chain.
4. Verify the download checksum/signature against a trusted manufacturer source.
5. Check battery/power, cable stability, storage, package completeness and required drivers.
6. Explain that firmware installation may erase all user data and may make the device unusable if interrupted or mismatched.
7. Obtain explicit owner authorization and a final confirmation naming the exact model and firmware build.
8. Execute only the registered model-specific adapter; log each stage and stop safely on identity mismatch, disconnect or unexpected response.
9. Verify the final build and boot state after restart.

Never use generic fastboot erase, random scatter/XML/EDL files, unknown bootrom commands, patched images, cross-region guesses, or instructions that bypass bootloader, account, activation or anti-theft protections. Do not unlock a bootloader as a shortcut; unlocking commonly erases data and changes the security state.

## What the current build actually does

- The Android companion currently scans USB devices and shares a USB fingerprint report. It does not yet install APKs onto a connected phone or flash firmware.
- The Windows desktop includes a guarded APK install/update action for one selected, already-authorized ADB device. It uses the official ADB installer and reports success only when ADB returns its success response; the operator must verify the app on the phone.
- The Windows desktop includes a non-destructive firmware package preflight that checks exact model text and a supplied SHA-256 checksum. It does not verify manufacturer signatures or flash firmware.
- No model-specific firmware flashing adapters are currently registered. The current build does not flash or reinstall Android.
- USB brand hints are not exact model identification and do not prove installation or firmware support.

## Adapter registry acceptance criteria

Every installer/firmware adapter must declare:

- exact supported model/product and hardware/region variants;
- required host OS, drivers, USB IDs and transport mode;
- permitted package types and verified source/checksum rules;
- preflight checks and owner-consent text;
- every write-capable operation and its expected result;
- interruption/disconnect handling and recovery instructions;
- physical test evidence on the exact model, plus automated tests for all non-hardware logic.

An unregistered or unverified model must remain **IDENTIFIED — INSTALL/FLASH NOT VERIFIED**. The app should still provide non-destructive identification and link to the manufacturer's official support route.

## Honest coverage promise

The goal is broad support across phones, including Android smartphones and Kenyan feature phones. The safe engineering approach is a growing catalogue of exact-model adapters, not one destructive command claimed to work on every handset. Some models will require their official service centre or manufacturer tool. LENZ-MOBILE will never claim a firmware install or app install succeeded until the target reports and post-operation verification support that result.
