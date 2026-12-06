using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace LenzMobile.Android
{
    public sealed class FirmwarePackageVerificationResult
    {
        public string Model { get; internal set; }
        public string FilePath { get; internal set; }
        public string Sha256 { get; internal set; }
        public string SourceUrl { get; internal set; }
        public long FileSizeBytes { get; internal set; }
        public bool ChecksumMatched { get; internal set; }
        public string Summary { get; internal set; }
    }

    /// <summary>
    /// Non-destructive firmware package preflight. It checks exact model text,
    /// an HTTPS source reference and a SHA-256 checksum supplied by the operator.
    /// It does not authenticate the source or flash the package.
    /// </summary>
    public sealed class FirmwarePackageVerifier
    {
        public FirmwarePackageVerificationResult Verify(
            string connectedModel, string declaredTargetModel, string packagePath,
            string expectedSha256, string officialSourceUrl)
        {
            if (string.IsNullOrWhiteSpace(connectedModel) ||
                string.IsNullOrWhiteSpace(declaredTargetModel) ||
                !string.Equals(connectedModel.Trim(), declaredTargetModel.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Firmware target model does not exactly match the selected phone. No firmware operation is available.");

            if (string.IsNullOrWhiteSpace(packagePath) || !File.Exists(packagePath))
                throw new FileNotFoundException("Firmware package was not found.", packagePath);

            if (string.IsNullOrWhiteSpace(expectedSha256) ||
                !Regex.IsMatch(expectedSha256.Trim(), @"^[A-Fa-f0-9]{64}$"))
                throw new ArgumentException("Enter the complete 64-character SHA-256 checksum from the official firmware source.", nameof(expectedSha256));

            Uri source;
            if (!Uri.TryCreate(officialSourceUrl, UriKind.Absolute, out source) ||
                !string.Equals(source.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Record the official firmware source as an HTTPS URL.", nameof(officialSourceUrl));

            var info = new FileInfo(packagePath);
            if (info.Length <= 0 || info.Length > 8L * 1024 * 1024 * 1024)
                throw new InvalidOperationException("Firmware package is empty or exceeds the 8 GB preflight limit.");

            string actual;
            using (var stream = File.OpenRead(info.FullName))
            using (var sha = SHA256.Create())
                actual = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty).ToLowerInvariant();

            bool matched = string.Equals(actual, expectedSha256.Trim(), StringComparison.OrdinalIgnoreCase);
            if (!matched)
                throw new InvalidOperationException("Firmware SHA-256 does not match the supplied official checksum. Do not flash this package.");

            return new FirmwarePackageVerificationResult
            {
                Model = connectedModel.Trim(),
                FilePath = info.FullName,
                Sha256 = actual,
                SourceUrl = source.AbsoluteUri,
                FileSizeBytes = info.Length,
                ChecksumMatched = true,
                Summary = "File checksum matches the operator-supplied checksum and the declared target model text matches the selected device. This is package preflight only, not proof of manufacturer signature, region compatibility, or flash readiness."
            };
        }
    }
}
