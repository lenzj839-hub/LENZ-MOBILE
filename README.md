# LENZ-MOBILE

Cross-platform Android and iPhone diagnostics and authorized recovery software for Windows 10 (32-bit and 64-bit) and Windows 11.

## Project status

This repository is at its foundation stage. Device operations are not implemented yet. The first milestone establishes a safe Windows-compatible architecture, local offline account security, documentation, and a testable build structure.

## Compatibility goals

- Windows 10 x86 (32-bit)
- Windows 10 x64
- Windows 11 x64
- Android diagnostics over ADB
- iPhone diagnostics through supported Apple device interfaces and required Apple drivers/software

The application must detect host architecture before selecting compatible components and remain lightweight.

## Safety boundaries

LENZ-MOBILE is for owner-authorized diagnostics, backups, software repair, and recovery. It will not bypass Factory Reset Protection (FRP), Google account verification, Apple Activation Lock, passcodes, or other anti-theft protections. It must never claim that a reset is guaranteed to succeed. Destructive operations require explicit confirmation and clear data-loss warnings.

## Planned milestones

1. Windows desktop foundation, architecture detection, local offline authentication, logging, and tests.
2. Android connection detection and read-only diagnostics using official ADB tooling.
3. iPhone detection and read-only diagnostics using supported Apple drivers and interfaces.
4. Owner-authorized backup and recovery workflows with preflight checks and confirmation.
5. Packaging, signed release process, and compatibility testing on x86 and x64 Windows.

See [Architecture](docs/ARCHITECTURE.md), [Security and authentication](docs/SECURITY.md), and [Roadmap](docs/ROADMAP.md).
