using System.Security.Cryptography;

namespace LoginBridge.Api.Services
{
    public static class PasswordHasher
    {
        public static (string Hash, string Salt) Hasher(string password)
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            string salt = Convert.ToBase64String(saltBytes);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256);
            string hash = Convert.ToBase64String(pbkdf2.GetBytes(32));

            return (hash, salt);
        }

        public static bool Verify(string password, string hash, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256);
            string computedHash = Convert.ToBase64String(pbkdf2.GetBytes(32));
            return computedHash == hash;
        }
    }
}
