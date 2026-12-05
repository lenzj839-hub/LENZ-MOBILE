# Architecture

## Design principles

- **32-bit first:** build and test an x86 configuration for Windows 10 32-bit; also provide x64 builds for Windows 10/11 64-bit.
- **Offline by default:** core diagnostics and local user authentication must work without an internet connection.
- **Least privilege:** request administrator rights only when a specific operation requires them, and explain why.
- **Provider isolation:** Android and Apple integrations stay behind separate provider interfaces.
- **Read-only first:** discovery and diagnostics must not modify a connected phone.

## Proposed solution layout

```text
LENZ-MOBILE/
├── docs/
│   ├── ARCHITECTURE.md
│   ├── SECURITY.md
│   └── ROADMAP.md
├── src/
│   ├── LenzMobile.App/
│   ├── LenzMobile.Core/
│   ├── LenzMobile.Security/
│   ├── LenzMobile.Android/
│   └── LenzMobile.Apple/
├── tests/
│   ├── LenzMobile.Core.Tests/
│   └── LenzMobile.Security.Tests/
└── README.md
```

## Runtime strategy

The initial Windows implementation should target .NET Framework 4.8 with explicit x86 and x64 configurations. Keep core libraries free of UI dependencies. Detect process architecture at startup and never load a native provider whose bitness does not match the process.

## Device-provider contracts

The core should expose small interfaces such as `IDeviceProvider`, `IDeviceDiscovery`, `IDeviceDiagnostics`, and `IRecoveryPreflight`. Discovery must be read-only.

Android integration should use official Android Debug Bridge tooling. Apple support depends on compatible Apple drivers and supported device interfaces being installed on Windows. Feature coverage may vary by device and OS version.

## Recovery safety

Use an explicit allow-list of supported operations. Each operation must declare whether it reads, writes, resets, or may erase data. Destructive actions require a separate confirmation, device identity re-check, connection/power preflight, and backup warning. Never implement FRP, Activation Lock, passcode, or anti-theft bypasses.
