# Delivery roadmap

## Phase 0 — Foundation

- [x] Define Windows architecture goals and safety boundaries.
- [x] Document architecture and local authentication design.
- [ ] Add solution/project files and reproducible build.
- [ ] Implement local accounts, password hashing, sessions, logout, and timeout.
- [ ] Add unit tests and security review checklist.

## Phase 1 — Windows host and device discovery

- [ ] Detect Windows version, process bitness, and available resources.
- [ ] Detect ADB installation and Android USB driver availability.
- [ ] Detect supported Apple device drivers/interfaces.
- [ ] List connected devices without changing them.
- [ ] Export a redacted diagnostics report.

## Phase 2 — Diagnostics

- [ ] Android model, manufacturer, OS version, connection state, and ADB authorization status.
- [ ] Apple device information where the installed supported interface exposes it.
- [ ] Clear errors for unsupported devices, missing drivers, and unauthorized USB debugging.

## Phase 3 — Authorized recovery

- [ ] Backup and preflight checklist before operations that can erase data.
- [ ] Workflows limited to documented, manufacturer-supported procedures.
- [ ] Re-check device identity and connection immediately before an operation.
- [ ] Explicit consent and final data-loss confirmation for destructive actions.
- [ ] No FRP, Google verification, Activation Lock, passcode, or anti-theft bypass.

## Phase 4 — Quality and releases

- [ ] Automated tests on x86 and x64 configurations.
- [ ] Test Windows 10 x86, Windows 10 x64, and Windows 11 x64.
- [ ] Package dependencies with licensing and attribution.
- [ ] Produce signed installers and checksums.
- [ ] Publish release notes and known limitations.

## Release gate

A feature is not complete because its UI exists. It is complete only when implementation, tests, failure handling, safety checks, and documentation are present.
