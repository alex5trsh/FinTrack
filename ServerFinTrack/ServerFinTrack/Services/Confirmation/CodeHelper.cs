using System.Security.Cryptography;
using System.Text;

namespace ServerFinTrack.Services.Confirmation
{
    public static class CodeHelper
    {
        public static string GenerateCode()
        {
            var bytes = new byte[4];
            RandomNumberGenerator.Fill(bytes);

            var value = BitConverter.ToUInt32(bytes, 0) % 900000 + 100000;
            return value.ToString();
        }

        public static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }

        public static bool Verify(string input, string hash)
        {
            return Hash(input) == hash;
        }
    }
}
