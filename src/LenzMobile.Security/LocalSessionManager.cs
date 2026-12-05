using System;
using System.Security.Cryptography;
using System.Text;

namespace LenzMobile.Security
{
    /// <summary>
    /// In-memory session state for a single local application process.
    /// Session IDs must never be persisted, logged, or sent to a server.
    /// </summary>
    public sealed class LocalSessionManager
    {
        private readonly object sync = new object();
        private string sessionId;
        private DateTime expiresUtc;

        public bool IsAuthenticated
        {
            get
            {
                lock (sync)
                {
                    ExpireIfNeeded();
                    return sessionId != null;
                }
            }
        }

        public string StartSession(TimeSpan lifetime)
        {
            if (lifetime <= TimeSpan.Zero || lifetime > TimeSpan.FromHours(12))
                throw new ArgumentOutOfRangeException(nameof(lifetime));

            lock (sync)
            {
                byte[] token = new byte[32];
                using (var random = RandomNumberGenerator.Create())
                    random.GetBytes(token);
                sessionId = Convert.ToBase64String(token).TrimEnd('=').Replace('+', '-').Replace('/', '_');
                expiresUtc = DateTime.UtcNow.Add(lifetime);
                return sessionId;
            }
        }

        public bool Validate(string candidateSessionId)
        {
            if (string.IsNullOrEmpty(candidateSessionId))
                return false;

            lock (sync)
            {
                ExpireIfNeeded();
                return sessionId != null &&
                       string.Equals(sessionId, candidateSessionId, StringComparison.Ordinal);
            }
        }

        public void Logout()
        {
            lock (sync)
            {
                sessionId = null;
                expiresUtc = DateTime.MinValue;
            }
        }

        private void ExpireIfNeeded()
        {
            if (sessionId != null && DateTime.UtcNow >= expiresUtc)
            {
                sessionId = null;
                expiresUtc = DateTime.MinValue;
            }
        }
    }
}
