using System;
using System.Security.Cryptography;


namespace HotelManagement_BusinessLayer
{
    public static class clsPasswordHasher
    {

        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static string GenerateSalt()
        {
            byte[] salt = new byte[SaltSize];

            RandomNumberGenerator rng = RandomNumberGenerator.Create();
            try
            {
                rng.GetBytes(salt);
            }
            finally
            {
                rng.Dispose();
            }

            return Convert.ToBase64String(salt);

        }

        public static string HashPassword(string password, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            byte[] hash;

            Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
            try
            {
                hash = pbkdf2.GetBytes(HashSize);
            }
            finally
            {
                pbkdf2.Dispose();
            }

            return Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string storedHash, string salt)
        {
            string computed = HashPassword(password, salt);
            return string.Equals(computed, storedHash, StringComparison.Ordinal);
        }
    }   
    
}