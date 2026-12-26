using System.Security.Cryptography;
using System.Text;

namespace RentACar.Core.Utilities.Security.Hashing
{
    /// <summary>
    /// Kullanıcı şifreleri (HMACSHA512 + Salt) ve token gibi hassas veriler (SHA-256) için 
    /// kriptografik özet (Hash) işlemlerini yürüten yardımcı sınıftır.
    /// </summary>
    public static class HashingHelper
    {
        public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }


        public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

                return CryptographicOperations.FixedTimeEquals(computedHash, passwordHash);
            }
        }

        public static string CreateSha256Hash(string input)
        {
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = SHA256.HashData(inputBytes);
            return Convert.ToBase64String(hashBytes);
        }
    }
}
