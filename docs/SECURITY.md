# Security and local authentication

## Authentication status

This repository documents the intended design. A working sign-in implementation has not yet been added; do not treat this document as proof that accounts or sessions are already implemented.

## Components

1. **Local account store:** stores a random per-user salt and password verifier, never the plaintext password.
2. **Password hasher:** PBKDF2-HMAC-SHA-256 with a unique cryptographically random salt and configurable work factor. Store algorithm, iteration count, salt, derived-key version, and verifier.
3. **Login service:** validates input, derives a verifier, compares it in constant time, and returns a generic failure message.
4. **Session manager:** creates an unpredictable, short-lived in-memory session identifier after successful authentication. It is not a password or network bearer token.
5. **Logout/timeout:** invalidates the session and clears sensitive in-memory state.
6. **Protected local data:** use Windows DPAPI for secrets that must persist under the same Windows user profile, with current-user-only file permissions.

## Login request flow

```text
User enters credentials
        |
        v
Input validation -> load local account record
        |
        v
PBKDF2-HMAC-SHA-256 using stored salt and parameters
        |
        v
Constant-time verifier comparison
     /       \
 mismatch   match
   |          |
 generic    create random
 failure    in-memory session
              |
          open workspace
```

This is a local-only flow. There is no server request, OAuth exchange, JWT, refresh token, or remote identity provider in the planned offline foundation.

## Credential and token handling

- Never log, display, transmit, or commit passwords, verifiers, salts, recovery codes, or session identifiers.
- Never store plaintext passwords or reversible password encryption.
- Generate salts and session identifiers with a cryptographically secure random generator.
- Keep session identifiers in memory only for the initial offline version. Invalidate on logout, lock, timeout, and application exit.
- Never put session identifiers in URLs, logs, crash reports, or diagnostic exports.
- DPAPI protects persisted secrets; it does not replace password hashing.
- Protect account files with current-user-only permissions and validate their format.
- Rate-limit repeated local login attempts with progressive delay.
- Document account recovery/reset without bypassing phone security.

## Threat model and limits

Local authentication helps prevent casual access by another person using the same Windows account. It cannot protect data from an administrator, malware running as the same user, offline disk tampering, or someone with full access to the Windows profile. Phone anti-theft protections remain separate and must not be bypassed.

## Implementation acceptance checks

- No plaintext password is persisted or logged.
- Different accounts receive different salts.
- Wrong passwords never create sessions.
- Logout and timeout invalidate sessions.
- Corrupted account records fail safely.
- Hash parameters are versioned and upgradeable.
- Tests cover success, wrong password, empty input, corrupted records, rate limiting, expiry, and logout.
