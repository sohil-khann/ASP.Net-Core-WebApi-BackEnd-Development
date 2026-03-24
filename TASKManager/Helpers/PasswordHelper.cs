using System.Security.Cryptography;
using System.Text;

namespace TASKManager.Helpers
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)                    
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        public static bool VerifyPassword(string password, string savedHash)
        {
            var passwordHash = HashPassword(password);
            return passwordHash == savedHash;
        }
    }
}
