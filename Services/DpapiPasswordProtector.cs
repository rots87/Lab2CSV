using System;
using System.Security.Cryptography;
using System.Text;

namespace Lab2CSV.Services
{
    public static class DpapiPasswordProtector
    {
        private const string UnsupportedPlatformMessage = "DPAPI solo está disponible en Windows.";

        public static string Encrypt(string plain)
        {
            EnsureWindows();
            byte[] protectedBytes = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(plain),
                optionalEntropy: null,
                DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(protectedBytes);
        }

        public static string Decrypt(string base64)
        {
            EnsureWindows();
            byte[] plainBytes = ProtectedData.Unprotect(
                Convert.FromBase64String(base64),
                optionalEntropy: null,
                DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plainBytes);
        }

        private static void EnsureWindows()
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException(UnsupportedPlatformMessage);
        }
    }
}
