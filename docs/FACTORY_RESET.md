# Android factory-reset workflow

Factory reset is the primary product objective of LENZ-MOBILE.

## Intended user journey

1. User connects a phone by USB.
2. LENZ-MOBILE runs ADB device discovery and displays the connection state.
3. User selects a device and approves USB debugging on the phone, if required by the supported workflow.
4. The app reads basic device identity properties and checks that the selected serial is still connected and authorized.
5. The app explains data loss, backup requirements, power requirements, and Google Factory Reset Protection (FRP).
6. After explicit owner confirmation, the app can request a reboot into the device's standard recovery environment.
7. The owner confirms the factory reset using the phone's own recovery interface.
8. The phone reboots. LENZ-MOBILE can later detect reconnection and report the observed state; it must not claim success merely because a reboot command returned.

## Current code

The `LenzMobile.Android` library currently provides:

- `AdbCommandRunner`: runs a selected ADB executable without invoking cmd.exe or PowerShell and applies a process timeout.
- `AndroidDeviceService.ListDevices()`: lists ADB device serials and states such as device, unauthorized, and offline.
- `AndroidDeviceService.InspectAuthorizedDevice(serial)`: reads model, manufacturer, and product properties from an authorized device.
- `AndroidDeviceService.RebootToRecovery(serial)`: asks the selected authorized device to enter standard recovery. This does not erase data.
- `FactoryResetGuide.GetRecoveryInstructions(device)`: returns a checklist and explains that the actual wipe must be confirmed on the phone.

## Why the wipe is confirmed on-device

Android recovery interfaces and reset mechanisms vary by manufacturer, model, bootloader state, Android release, and security configuration. ADB shell access is not a universal or reliable factory-reset API. LENZ-MOBILE must not pretend one command works on every Android phone. The current safe implementation uses the supported recovery route and leaves the destructive confirmation to the owner on the device.

## Required checks before a reset

- User owns the phone or has explicit authorization.
- Correct device is selected; show model and a partially masked serial.
- User has backed up important data or explicitly accepts data loss.
- User knows the Google account previously synced to the device; FRP may require it after reset.
- Battery/power and USB connection are adequate.
- Recovery route is supported for the detected device.
- Final confirmation is explicit and separate from device selection.

## Post-reset verification

A reset is only reported as complete after observable evidence supports it. Distinguish these states:

- Recovery reboot requested.
- Device disappeared from ADB during reboot.
- Device reconnected.
- Device is in Android setup / initial provisioning, if reliably detectable.
- Verification unavailable or inconclusive.

Never infer that user data was erased solely from an ADB reboot response.

## Not supported

- FRP or Google account verification bypass.
- Apple Activation Lock or passcode bypass.
- Unauthorized access to a device.
- Claims that every model can be reset remotely or without its owner.
- Hidden or unattended destructive reset commands.
