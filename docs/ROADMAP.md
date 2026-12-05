# Delivery roadmap

## Phase 0 — Foundation

- [x] Define Windows architecture goals and safety boundaries.
- [x] Document architecture and local authentication design.
- [x] Add security library project, password hashing, and in-memory session manager.
- [ ] Add persistent local account store and complete login service.
- [ ] Add solution/project files, reproducible build, and unit tests.

## Phase 1 — Android connection and reset preparation

- [x] Add ADB command runner with process timeout.
- [x] List connected ADB devices and distinguish authorized/unauthorized/offline states.
- [x] Read basic model, manufacturer, and product properties for authorized devices.
- [x] Request reboot into standard Android recovery.
- [x] Document safe manual factory-reset confirmation and FRP warning.
- [x] Add initial Windows USB inventory and conservative family hints (detection only).
- [ ] Add supported-model capability profiles and driver diagnostics for Android and Kenyan feature phones.
- [ ] Add explicit pre-reset confirmation UI and device identity re-check.

## Phase 2 — Factory reset workflow (primary milestone)

- [ ] Build Windows desktop UI for device selection and reset preparation.
- [ ] Implement backup, battery, ownership, and Google-account preflight checklist.
- [ ] Add manufacturer/model-specific supported recovery guidance for Android smartphones.
- [ ] Add manufacturer-approved service/reset profiles for supported keypad/feature phones (Nokia/HMD, itel, Tecno, and other common models).
- [ ] Request recovery reboot only after explicit confirmation.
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
