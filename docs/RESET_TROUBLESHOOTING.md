# Safe reset preparation and troubleshooting

This document describes checks LENZ-MOBILE should help an owner complete before a factory reset. It is not a universal reset recipe. Exact model, firmware, USB mode, and manufacturer support determine which actions are available.

## Before connecting
- Confirm the phone belongs to you or you have explicit authorization from its owner.
- Record the exact make and model from the rear label, battery compartment, original box, or purchase record. A brand name alone is not enough.
- Understand that a factory reset permanently erases local user data. Back up photos, files, contacts, authenticator recovery codes, and other important content where possible.
- Confirm you know the Google account previously used on Android. Factory Reset Protection (FRP) may require that account after a reset. A reset does not remove FRP, screen locks, carrier restrictions, or anti-theft protections.
- Charge the phone and use stable power. Avoid interrupting a reset or firmware recovery.
- Use a known-good USB data cable, not a charge-only cable. Connect directly to a laptop USB port where possible; avoid hubs during recovery.
- Install only drivers and utilities from the phone manufacturer or a trusted official distribution.

## Laptop-side connection checks
1. Open LENZ-MOBILE and inspect Windows USB devices.
2. Check Windows Device Manager for the phone, its interface name, and any driver warning.
3. Try a different known-good data cable and USB port if the device is absent or repeatedly disconnects.
4. Close other phone-management tools that may hold the USB interface.
5. Scan ADB and Fastboot separately. They are different interfaces and neither is guaranteed to be available.
6. Record the exact model and any displayed USB hardware ID. A hardware ID usually identifies an interface/chip family, not a complete handset model.

## Understand the connection state
| Detection | What it means | Safe next step |
|---|---|---|
| ADB device | ADB is authorized for this computer | Inspect model and use only supported, documented actions |
| ADB unauthorized | The phone has not authorized this computer | Do not try to bypass it; use an official owner-accessible route |
| ADB offline | ADB connection is not ready | Reconnect, check drivers/cable, then rescan |
| Fastboot detected | Bootloader interface is visible | Identify exact model and verify official manufacturer procedure; detection alone does not authorize erase/unlock |
| MTP/portable device | Media-transfer interface only | This is not reset access |
| Modem/COM/serial | A serial or modem interface is exposed | Do not send guessed AT/service commands |
| MediaTek/Qualcomm service interface | A chipset/service interface may be present | Do not flash or erase without exact approved model-specific files and procedure |
| No USB interface | Windows cannot see a usable data interface | Try cable/port/official driver; laptop-only reset may not be supported |

## Android reset routes
- If ADB is already authorized, LENZ-MOBILE may request a standard recovery reboot after confirmation. The owner must still confirm the wipe in the device's official recovery interface in the current implementation.
- If ADB is unauthorized, do not bypass the authorization prompt or screen lock. Use the manufacturer's documented recovery route or an authorized service centre.
- If Fastboot is visible, do not assume fastboot -w, unlock, flash, or other destructive commands are safe. Support must be verified for the exact model and build.
- If a phone offers an official manufacturer desktop recovery tool, use only the official tool and its documented owner-authorized workflow.

## Bontel and other keypad / feature phones
Bontel, Nokia/HMD, itel, Tecno, and other keypad-phone brands are included in the product's target coverage. Many feature phones do not expose Android ADB or Fastboot. Some expose only charging, storage, modem, or vendor-specific service interfaces.

For each exact model, LENZ-MOBILE must establish:
- Exact model and hardware revision.
- USB interface and required official driver.
- Manufacturer-approved reset method and documentation.
- Whether the method can genuinely be run from a laptop.
- Safe confirmation and a way to verify the result.

Until these facts are verified, the software must not send AT commands, service codes, bootrom commands, or chipset erase/flash operations. If no supported USB service method exists, a laptop-only reset is not possible for that model; use the manufacturer's owner instructions or an authorized service centre.

## After reset
- Allow the first boot to finish; it can take several minutes.
- Complete the normal owner setup.
- If Android requests the previously synced Google account, use that account. LENZ-MOBILE cannot bypass FRP.
- Treat the reset as verified only when there is reliable evidence of the device's post-reset state. A reboot response or device disconnect alone is not proof that data was erased.

## LENZ-MOBILE preflight implementation
ResetPreflightChecklist evaluates ownership/authorization, exact model confirmation, backup or accepted data loss, prior Google-account readiness, power, USB data connection, verified exact-model procedure, and understanding of consequences. It is a readiness gate only: it sends no device commands and performs no wipe.

## Non-goals
LENZ-MOBILE will not bypass screen locks, FRP, Apple Activation Lock, carrier/network locks, or other anti-theft protections. It will not guess model procedures based on brand, USB vendor ID, or chipset family.