using System;
using System.Security.Cryptography;
using System.Text;

namespace LendingSystem.Data
{
    // The encryption and authentication keys are independent halves of a random 64-byte secret.
    internal static class CustomerPrivacy
    {
        private const string Prefix = "cab1:";
        private static byte[] Key(int offset)
        {
            var secret = Environment.GetEnvironmentVariable("CASHABAY_CUSTOMER_KEY");
            if (String.IsNullOrWhiteSpace(secret))
                throw new InvalidOperationException("Set CASHABAY_CUSTOMER_KEY before accessing protected records.");
            byte[] bytes = Convert.FromBase64String(secret);
            if (bytes.Length != 64) throw new InvalidOperationException("Expected a 64-byte customer key.");
            var key = new byte[32];
            Buffer.BlockCopy(bytes, offset, key, 0, 32);
            return key;
        }

        private static byte[] Sign(string context, byte[] data, int length)
        {
            var binding = Encoding.UTF8.GetBytes(context);
            using (var mac = new HMACSHA256(Key(32)))
            {
                mac.TransformBlock(binding, 0, binding.Length, binding, 0);
                mac.TransformFinalBlock(data, 0, length);
                return mac.Hash;
            }
        }

        public static object Protect(string context, string value)
        {
            if (value == null) return DBNull.Value;
            if (value.Length == 0) return value;
            if (String.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CASHABAY_CUSTOMER_KEY")))
            {
                if (value.StartsWith(Prefix, StringComparison.Ordinal)) throw new ArgumentException("Reserved field prefix.");
                return value;
            }
            using (var aes = Aes.Create())
            {
                aes.Key = Key(0);
                aes.GenerateIV();
                byte[] plain = Encoding.UTF8.GetBytes(value);
                using (var encryptor = aes.CreateEncryptor())
                {
                    byte[] cipher = encryptor.TransformFinalBlock(plain, 0, plain.Length);
                    byte[] payload = new byte[16 + cipher.Length + 32];
                    aes.IV.CopyTo(payload, 0);
                    cipher.CopyTo(payload, 16);
                    Sign(context, payload, payload.Length - 32).CopyTo(payload, payload.Length - 32);
                    return Prefix + Convert.ToBase64String(payload);
                }
            }
        }

        public static string Reveal(string context, string value)
        {
            if (!value.StartsWith(Prefix, StringComparison.Ordinal)) return value;
            var payload = Convert.FromBase64String(value.Substring(Prefix.Length));
            if (payload.Length < 64) throw new CryptographicException("Incomplete customer record.");
            var expected = Sign(context, payload, payload.Length - 32);
            int diff = 0;
            for (int i = 0; i < 32; i++) diff |= expected[i] ^ payload[payload.Length - 32 + i];
            if (diff != 0) throw new CryptographicException("Check the customer key and record integrity.");
            using (var aes = Aes.Create())
            {
                aes.Key = Key(0);
                var iv = new byte[16];
                Buffer.BlockCopy(payload, 0, iv, 0, 16);
                using (var decryptor = aes.CreateDecryptor(aes.Key, iv))
                    return Encoding.UTF8.GetString(decryptor.TransformFinalBlock(payload, 16, payload.Length - 48));
            }
        }
    }
}
