# Feature-phone support (Kenya)

LENZ-MOBILE is intended to cover common Kenyan handset types, not smartphones alone. The target-brand list includes Bontel, Nokia/HMD, itel, Tecno, and other manufacturers. These are coverage targets, not a claim that every model can already be reset over USB.

## Bontel and other keypad phones

Bontel is explicitly included as a feature-phone brand. The Windows USB classifier recognizes the text "Bontel" when it appears in a Plug-and-Play device name or hardware ID description and labels it as a Bontel feature phone. Many phones will not expose their retail brand in Windows, so operators may still need to confirm the exact model printed on the handset or its label.

A Bontel brand match is identification assistance only. It does not establish the exact model, chipset, service interface, authorization, or a safe reset method. No Bontel reset command or laptop-only reset capability is currently enabled.

## Why this needs a separate engineering path

Many keypad phones do not run Android and do not expose ADB or Fastboot. Depending on model and generation, Windows may see:
- A basic USB charging interface with no data connection.
- A media-transfer or removable-storage interface.
- A USB modem, AT/serial interface, or virtual COM port.
- A manufacturer-specific service interface.
- No usable USB interface at all.

A visible USB device name or hardware ID is only a detection clue. It does not prove the model, establish authorization, or mean a factory reset can be performed from a laptop.

## Planned support workflow

1. Read the Windows Plug-and-Play name, status, and hardware ID.
2. Identify a likely family/interface conservatively; show "unknown" when evidence is weak.
3. Ask the operator to confirm the exact model printed on the handset or its label if Windows cannot identify it.
4. Check a maintained model capability profile for a documented, manufacturer-approved reset procedure.
5. Show only the procedure supported for that exact model and connection mode.
6. Require laptop-side confirmation and verify the reported result.

## Important limits

- Do not apply Android ADB/Fastboot commands to a feature phone.
- Do not send undocumented AT commands, service codes, bootrom commands, or chipset flashing commands.
- Do not guess MediaTek/Qualcomm/Bontel/Nokia/itel/Tecno service procedures from a USB vendor ID alone.
- Some feature phones can only be reset from their built-in settings/recovery menu or by an authorized service centre. If the phone is locked and exposes no supported USB service interface, laptop-only reset may not be possible.
- Resetting does not remove SIM/network restrictions or other account/security protections.

## Current implementation

The code includes a Bontel feature-phone family hint in the Windows USB classifier, alongside Android ADB/Fastboot/MTP, MediaTek preloader, Qualcomm emergency-download, Nokia/HMD, generic feature-phone/modem, Apple, serial-adapter, and unknown USB interfaces. These are identification hints only.

The exact-match verified capability-profile registry refuses to return reset support for an unverified or unknown model. No Bontel-specific reset profile or feature-phone reset operation is implemented yet. Add a model profile only after validating it against reliable manufacturer documentation and real hardware.
