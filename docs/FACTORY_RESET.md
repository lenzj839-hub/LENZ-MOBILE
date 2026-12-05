# Android factory-reset workflow

Factory reset is the primary product objective of LENZ-MOBILE.

## Intended user journey

1. User connects a phone by USB.
2. LENZ-MOBILE inventories Windows USB interfaces and scans ADB/Fastboot separately.
3. The app identifies the connection state and exact model where possible.
4. The owner completes the safety preflight: authorization, correct model, backup or accepted data loss, prior Google-account readiness, power, stable USB, and verified model-specific procedure.
5. The app re-checks the selected device before any supported action.
6. For an already-authorized ADB device, the app may request entry to standard recovery after confirmation.
7. The owner confirms the wipe in the device's official recovery interface in the current implementation.
8. The app observes reconnection and reports only what can be verified.

## Current code

The LenzMobile.Android library provides:
- AdbCommandRunner: executes a selected ADB binary without invoking cmd.exe or PowerShell and applies a timeout.
- AndroidDeviceService: lists ADB states, inspects authorized device properties, and requests a standard recovery reboot.
- FastbootDeviceService: discovers connected Fastboot devices.
- FastbootFactoryResetService: performs a tightly gated `fastboot -w` only when the device is already in Fastboot mode, reports its bootloader as unlocked, and passes identity and owner-confirmation checks.
- UsbDeviceScanner and UsbDeviceClassifier: inventory Windows USB interfaces and provide conservative family hints, including Bontel.
- DeviceCapabilityProfileRegistry: returns support only for exact, verified model profiles.
- ResetPreflightChecklist: evaluates safety blockers before a reset workflow is considered ready.
- FactoryResetGuide: supplies an expanded owner-operated recovery checklist and explicitly explains that the recovery route did not wipe data.\n- Desktop completion checkpoint: records whether the owner reports completing the on-device wipe, clearly labelled as an owner report rather than verified erasure.

See RESET_TROUBLESHOOTING.md for cable, driver, USB state, Android, Bontel, feature-phone, and post-reset guidance.

## Forgotten screen password (ADB not authorized)

A locked phone commonly appears as `unauthorized` or is absent from ADB. If USB debugging was not enabled and this computer was not authorized before the lockout, Android does not permit LENZ-MOBILE to send an ADB recovery command. Connecting a USB cable does not grant that permission.

The desktop app now allows the operator to open a dedicated forgotten-password guide for an unauthorized ADB device. It explains the official owner-operated recovery route, requires exact-model manufacturer instructions for physical recovery keys, warns about permanent data loss and the previously synced Google account/FRP, and records that no reset command was sent. It does not unlock the screen or erase data.

**Important product constraint:** a universal laptop-only reset of arbitrary locked Android phones is not technically available through standard ADB. A model-specific, manufacturer-documented service interface may exist for some devices, but it must be independently validated and must not defeat screen-lock or anti-theft protections. Otherwise the owner must use the official on-device recovery process or an authorized service centre.

## Why the wipe is not automated universally

Android recovery and service methods vary by manufacturer, exact model, firmware, bootloader state, and security configuration. ADB authorization does not create a universal factory-reset API. Feature phones may expose no USB service interface at all. LENZ-MOBILE must never infer a destructive method from a brand name or chipset ID.

## Required safety checks

- Ownership or explicit authorization.
- Exact device and model confirmation.
- Backup completed or permanent data loss explicitly accepted.
- Previous Google account known where FRP applies.
- Adequate battery and stable power.
- Known-good USB data cable and reliable connection.
- Exact-model procedure verified against manufacturer documentation and hardware testing.
- Explicit confirmation separate from device selection.

## Post-reset verification

Distinguish recovery reboot requested, device disconnected, device reconnected, setup state observed, and verification unavailable. A reboot response or USB disconnect alone is not proof that user data was erased.

## Not supported

- FRP or Google account verification bypass.
- Apple Activation Lock or passcode bypass.
- Unauthorized access to a device.
- Universal or guessed Fastboot, AT, bootrom, or chipset erase commands.
- Claims that every phone can be reset from a laptop.
- Hidden or unattended destructive reset commands.


## Unlocked-bootloader fastboot wipe

A separate desktop action is available for devices that are already in Fastboot mode and whose own bootloader reports `unlocked: yes`. The operator must have official Android platform-tools with `fastboot.exe` beside `adb.exe`, and exactly one fastboot device must be connected.

LENZ-MOBILE reads the fastboot serial, product identifier and unlock state, then rechecks them immediately before invoking the standard `fastboot -w` operation. The owner must confirm permission, data loss and type `ERASE THIS DEVICE`. The application never unlocks the bootloader, flashes firmware, or attempts to defeat FRP/account verification.

After `fastboot -w` exits successfully, LENZ-MOBILE requests `fastboot reboot` automatically. The result reports the wipe-command and reboot-command outcomes separately. If the reboot request fails, the app tells the operator to inspect the phone and use its normal reboot option; it warns not to repeat the wipe blindly. A successful fastboot command response is **not** proof that every device partition was erased or that setup has completed. OEM implementations differ; some devices do not support this workflow, and a locked bootloader is refused. Verify the phone's reboot and owner-led setup. Do not use this feature on a phone you do not own or lack permission to service.

This feature is Android Fastboot only. It does not apply to Bontel or other feature phones, MediaTek preloader/EDL modes, or ordinary USB modem modes. Those require separate, documented, exact-model procedures and must remain disabled until validated.
