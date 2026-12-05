# Delivery roadmap

## Phase 0 — Foundation

- [x] Define Windows architecture goals and safety boundaries.
- [x] Document architecture and local authentication design.
- [x] Add security library project, password hashing, and in-memory session manager.
- [ ] Add persistent local account store and complete login service.
- [ ] Add solution/project files, reproducible build, and unit tests.

## Phase 1 — Device connection and reset preparation

- [x] Add ADB command runner with process timeout.
- [x] List connected ADB devices and distinguish authorized/unauthorized/offline states.
- [x] Enrich every authorized Android ADB device with standard manufacturer/model/product properties without brand-specific code.
- [x] Read basic model, manufacturer, and product properties for authorized devices.
- [x] Request reboot into standard Android recovery.
- [x] Document safe manual factory-reset confirmation and FRP warning.
- [x] Add Windows USB inventory and conservative family hints, including Bontel.
- [x] Add exact-match verified device capability registry.
- [x] Add reusable reset safety preflight checklist.
- [x] Add comprehensive connection and reset troubleshooting guide.
- [ ] Add automated tests for USB classification and preflight evaluation.

## Phase 2 — Factory reset workflow (primary milestone)

- [ ] Integrate preflight checklist into the desktop UI with clear blockers.
- [ ] Re-check selected device identity immediately before any supported action.
- [ ] Build a manufacturer-neutral Android recovery workflow with exact-model capability checks and model-specific owner instructions.
- [ ] Expand Android identity coverage across Samsung, Google Pixel, Xiaomi/Redmi, Oppo, Vivo, Huawei, Motorola, Tecno, itel, Infinix, Nokia/HMD, Transsion brands, and other ADB-compatible manufacturers.
- [ ] Research and validate individual keypad/feature-phone models across Bontel, Nokia/HMD, itel, Tecno, and other manufacturers; support each documented USB/serial service interface without assuming brand-wide compatibility.
- [ ] Add only manufacturer-approved feature-phone service profiles, validated on real hardware.
- [ ] Add a supported recovery/service workflow for each exact verified model and USB mode; require explicit owner confirmation.
- [ ] Detect reconnection and verify observable post-reset state.
- [ ] Report success only when verified; otherwise show inconclusive/failure.

## Phase 3 — iPhone support

- [ ] Detect supported Apple drivers/interfaces.
- [ ] Add read-only device diagnostics.
- [ ] Provide only manufacturer-supported restore guidance.
- [ ] Never bypass Activation Lock or passcodes.

## Phase 4 — Quality and releases

- [ ] Automated tests on x86 and x64 configurations.
- [ ] Test Windows 10 x86, Windows 10 x64, and Windows 11 x64.
- [ ] Verify ADB executable compatibility on Windows 10 32-bit.
- [ ] Package dependencies with licensing and attribution.
- [ ] Produce signed installers and checksums.
- [ ] Publish release notes and known limitations.

## Release gate

A feature is not complete because its UI exists. It is complete only when implementation, tests, failure handling, safety checks, and documentation are present.
