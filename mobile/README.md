# LENZ-MOBILE Android companion

This is a separate native Android companion for using a phone such as the Samsung Galaxy A12 as a USB-OTG inspection host.

## Current build scope (0.3.0)

- Lists USB devices exposed by Android's USB Host API.
- Requests Android's normal per-device USB permission.
- Displays USB vendor/product IDs, supplied manufacturer/product strings, device class/subclass/protocol, USB release descriptor, interface classes, endpoint directions/types, and packet sizes.
- Separates a device-supplied retail model string from a verified exact model; it never upgrades a string hint into a verified model.
- Recognizes additional broad family hints including Unisoc/Spreadtrum, MediaTek, and Qualcomm when descriptor strings or known vendor IDs support the hint.
- Shows why reset is unavailable in this Android companion instead of implying that USB permission enables reset.
- Responds to USB attach/detach events.
- Shares a plain-text USB fingerprint report so an exact device identity can be reviewed when building and validating reset support.
- Provides a forgotten-screen-lock reset workflow entry point and official Google account-recovery links.
- Labels reset availability as **not available** in this Android companion because no validated Android-side reset adapter is included.

## Requirements

- Android 8.0 (API 26) or newer.
- A phone that supports USB host / OTG mode.
- A USB-OTG adapter and a data-capable cable.
- The host phone must be powered sufficiently; some combinations need a powered OTG hub.

The Samsung Galaxy A12 (SM-A125F) runs Android 12 and is within the app's declared Android version range. Actual OTG behaviour depends on the handset, adapter, cable, and connected device.

## Build

From this directory, with JDK 17, Android SDK platform 35, and Gradle 8.9:

```sh
gradle :app:assembleDebug
```

The APK is written to `app/build/outputs/apk/debug/app-debug.apk`.

GitHub Actions builds the APK on pushes that change `mobile/**`, and publishes it as the `LENZ-MOBILE-Android-debug` workflow artifact.

## Security and honest capability reporting

USB identification is not proof of exact phone model or reset capability. Manufacturer/product strings can be generic or misleading; VID/PID identifies a USB descriptor pair, not a verified retail handset or supported wipe method. USB permission only authorizes this app to communicate with the USB device through Android's USB Host API; it does not grant access to another phone's protected bootloader, recovery, private data, or vendor service modes.

This initial Android build does **not**:
- remove or bypass screen locks, Google FRP, account verification, or anti-theft protections;
- execute ADB/Fastboot or vendor flashing protocols;
- factory-reset connected phones;
- claim a wipe succeeded based on USB detection.

Only add a reset workflow after documenting the manufacturer-supported procedure, confirming owner authorization, and validating it on the exact supported model. Some devices will still require a computer or authorised service centre.


## Planned software servicing

The product roadmap includes installing Android APKs and installing official firmware/OS packages on supported devices. The current Android companion does not yet install apps onto connected phones and does not flash firmware. APK installation to a connected Android phone requires an authorised ADB host workflow or an explicit on-device package-installer flow; USB-OTG enumeration permission alone is not sufficient. Firmware requires a separately validated adapter for the exact model and variant. See [Software installation and firmware servicing](../docs/SOFTWARE_INSTALLATION.md).
