using System;

namespace LenzMobile.Security
{
    /// <summary>Versioned PBKDF2 password verifier. Never contains the user's password.</summary>
    public sealed class PasswordHash
    {
        public int Version { get; set; }
        public string Algorithm { get; set; }
        public int Iterations { get; set; }
        public byte[] Salt { get; set; }
        public byte[] DerivedKey { get; set; }
    }
}
