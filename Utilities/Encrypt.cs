using System.Security.Cryptography;
using System.Text;

namespace ReparacionVehiculos.Utilities
{
    public class Encrypt
    {
        public bool VerifyPassword(string password, byte[] storedHash)
        {
            using var sha = SHA256.Create();
            var hashInput = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return storedHash.SequenceEqual(hashInput);
        }

        public byte[] HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }
}
