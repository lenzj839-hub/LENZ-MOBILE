# USB connection design

USB is the primary and required connection path for LENZ-MOBILE's phone-service workflow. The Windows application communicates with a phone connected directly by a USB data cable.

## Intended workflow

1. The owner connects the phone to the PC with a USB data cable.
2. LENZ-MOBILE checks whether Windows can see the USB device and whether the required driver and transport are available.
3. For Android devices, it detects the available supported mode (for example, authorized ADB, recovery, or fastboot) without assuming every model exposes every mode.
4. It identifies the device and selects only a documented, model-appropriate recovery/reset procedure.
5. Before any destructive action, it explains data loss, backup implications, battery/power requirements, and account-verification consequences, then requires explicit owner confirmation.
6. It reports the actual result and does not claim success unless the device state can be verified.

## Connection requirements

- A USB **data** cable is required; charge-only cables will not work.
- A compatible Windows USB driver may be required for some manufacturers and modes.
- USB debugging and owner approval may be required for ADB operations. ADB authorization is not the same as recovery/fastboot access.
- A phone that cannot boot normally may still expose a manufacturer-specific recovery or bootloader interface, but this varies by model.
- No Wi-Fi or cloud service should be required for the basic USB connection and local workflow.

## Compatibility and safety

USB connection does not guarantee that every phone can be reset by the same command. LENZ-MOBILE must detect the model and mode, explain unsupported states, and use manufacturer-documented procedures. It must not bypass screen locks, Google FRP, Apple Activation Lock, account verification, or bootloader security. A factory reset erases user data and does not remove anti-theft account protection.

## Current implementation status

The Android library currently contains Windows Plug-and-Play USB inventory inspection, ADB device discovery, non-destructive Fastboot device discovery, authorized-device inspection, and a request to reboot an authorized device into recovery. It does not yet include the Windows desktop interface, a complete USB-driver detection layer, universal recovery/fastboot support, or an automated data-wipe implementation. The reset confirmation and wipe step remain to be implemented safely per supported device.
