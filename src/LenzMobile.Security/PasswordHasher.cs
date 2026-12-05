using System;
using System.Security.Cryptography;

namespace LenzMobile.Security
{
    /// <summary>Creates and verifies password hashes. Callers must persist only PasswordHash.</summary>
    public sealed class PasswordHasher
    {
        public const int CurrentVersion = 1;
        public const int DefaultIterations = 210000;
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const string CurrentAlgorithm = "PBKDF2-HMAC-SHA256";

        public PasswordHash Create(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("A password is required.", nameof(password));

            byte[] salt = new byte[SaltSize];
            using (var random = RandomNumberGenerator.Create())
                random.GetBytes(salt);

            return new PasswordHash
            {
                Version = CurrentVersion,
                Algorithm = CurrentAlgorithm,
                Iterations = DefaultIterations,
                Salt = salt,
                DerivedKey = Derive(password, salt, DefaultIterations)
            };
        }

        public bool Verify(string password, PasswordHash record)
        {
            if (string.IsNullOrEmpty(password) || !IsValidRecord(record))
                return false;

            byte[] candidate = Derive(password, record.Salt, record.Iterations);
            return FixedTimeEquals(candidate, record.DerivedKey);
        }

        private static bool IsValidRecord(PasswordHash record)
        {
            return record != null &&
                   record.Version == CurrentVersion &&
                   record.Algorithm == CurrentAlgorithm &&
                   record.Iterations >= 100000 &&
                   record.Iterations <= 2000000 &&
                   record.Salt != null && record.Salt.Length == SaltSize &&
                   record.DerivedKey != null && record.DerivedKey.Length == KeySize;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            // HashAlgorithmName overload is supported by .NET Framework 4.7.2+.
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(KeySize);
            }
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length)
                return false;

            int difference = 0;
            for (int i = 0; i < left.Length; i++)
                difference |= left[i] ^ right[i];

            return difference == 0;
        }
    }
}
