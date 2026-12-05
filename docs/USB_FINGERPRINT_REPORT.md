# USB Fingerprint Reports

LENZ-MOBILE can export a local JSON snapshot of the USB Plug-and-Play devices visible to Windows.

## Capture a report

1. Start LENZ-MOBILE on the Windows laptop.
2. Connect the phone using a USB data cable.
3. Select **Inspect Windows USB**.
4. Select **Export USB fingerprint report**.
5. Save the JSON file locally.

The report records the capture time, device count, Windows device name and status, LENZ-MOBILE's conservative interface classification, and VID/PID values when Windows exposes them.

## Privacy

The exporter removes the final Plug-and-Play instance segment from hardware IDs where possible. This reduces exposure of per-device serial-like identifiers while retaining useful vendor/product information. Device names can still contain identifying text, so review a report before sharing it publicly.

## What the report proves

A fingerprint is evidence about what Windows enumerated at capture time. It is not proof of the exact phone model, chipset, reset support, or permission to issue service commands. Some feature phones expose only generic USB or modem interfaces; others expose no useful service interface.

## How reports help expand support

Compare reports from known device models and connection modes. Record the exact retail model, chipset if independently confirmed, Windows driver/interface, VID/PID, and the circumstances under which the interface appeared. Only promote a device to a verified reset profile after the exact model and procedure have been validated on hardware with an authorized owner.

No destructive command is included in the fingerprint exporter.
