# Windows desktop application (initial build)

The first desktop shell is a lightweight Windows Forms application targeting .NET Framework 4.8 and x86. It is designed to run on 32-bit Windows 10 and also on 64-bit Windows 10/11 as a 32-bit process.

## Build

Open `LENZ-MOBILE.sln` in Visual Studio with the .NET Framework 4.8 Developer Pack installed, select **Debug | x86** or **Release | x86**, then build.

The desktop app asks the operator to select the official Android platform-tools `adb.exe`; `fastboot.exe` must be in the same folder for the Fastboot workflow. It does not silently download tools or install drivers.

## Current desktop features

- Select a local `adb.exe`.
- Scan USB-connected devices exposed by ADB.
- Inspect Windows Plug-and-Play USB inventory from the laptop, including detected USB interface names and status.
- Display serial and ADB state, including unauthorized/offline states.
- Request a standard recovery reboot only when ADB reports the device as authorized.
- Inspect Fastboot serial, product and bootloader unlock state.
- Offer an owner-confirmed `fastboot -w` wipe only when exactly one Fastboot device is connected and its bootloader is positively reported as already unlocked; identity is rechecked before the command.
- Require laptop-side confirmation before destructive actions, and distinguish command acceptance from verified reset completion.
- Keep a visible log and report errors rather than claiming success.

## Important locked-phone limitation

A locked Android phone often reports ADB as `unauthorized` unless USB debugging was enabled and this computer was previously approved. The desktop app cannot legitimately approve that trust prompt from the laptop. If the phone exposes no usable USB recovery/bootloader interface, the laptop cannot issue a reset command merely because a cable is connected.

The guided ADB recovery route does **not** wipe data from the laptop; the owner confirms the wipe in official recovery. The separate Fastboot route can invoke `fastboot -w` only for already-unlocked bootloaders. It is not universal, is not applicable to Samsung Download Mode/Odin or feature phones, and does not bypass FRP. Physical validation on exact models remains required.
