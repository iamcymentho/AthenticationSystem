using Microsoft.Extensions.Configuration;
using MyBank.Application.Interfaces;

namespace MyBank.Infrastructure.Services
{
    public class EncryptionService : IEncryptionService
    {
        private readonly IConfiguration _configuration;
        private readonly string _encryptionKey;

        public EncryptionService(IConfiguration configuration)
        {
            _configuration = configuration;
            _encryptionKey = _configuration["EncryptionSettings:Key"] ?? "your-32-character-encryption-key!!";
        }

        public async Task<string> EncryptAsync(string plainText)
        {
            try
            {
                // Simple AES encryption implementation
                using var aes = System.Security.Cryptography.Aes.Create();
                aes.Key = System.Text.Encoding.UTF8.GetBytes(_encryptionKey.PadRight(32).Substring(0, 32));
                aes.GenerateIV();

                using var encryptor = aes.CreateEncryptor();
                using var ms = new MemoryStream();
                using var cs = new System.Security.Cryptography.CryptoStream(ms, encryptor, System.Security.Cryptography.CryptoStreamMode.Write);

                var plainBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
                await cs.WriteAsync(plainBytes, 0, plainBytes.Length);
                cs.FlushFinalBlock();

                var encrypted = ms.ToArray();
                var result = new byte[aes.IV.Length + encrypted.Length];
                Array.Copy(aes.IV, 0, result, 0, aes.IV.Length);
                Array.Copy(encrypted, 0, result, aes.IV.Length, encrypted.Length);

                return Convert.ToBase64String(result);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Encryption failed", ex);
            }
        }

        public async Task<string> DecryptAsync(string encryptedText)
        {
            try
            {
                var encryptedBytes = Convert.FromBase64String(encryptedText);

                using var aes = System.Security.Cryptography.Aes.Create();
                aes.Key = System.Text.Encoding.UTF8.GetBytes(_encryptionKey.PadRight(32).Substring(0, 32));

                var iv = new byte[16];
                var encrypted = new byte[encryptedBytes.Length - 16];
                Array.Copy(encryptedBytes, 0, iv, 0, 16);
                Array.Copy(encryptedBytes, 16, encrypted, 0, encrypted.Length);

                aes.IV = iv;

                using var decryptor = aes.CreateDecryptor();
                using var ms = new MemoryStream(encrypted);
                using var cs = new System.Security.Cryptography.CryptoStream(ms, decryptor, System.Security.Cryptography.CryptoStreamMode.Read);
                using var reader = new StreamReader(cs);

                return await reader.ReadToEndAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Decryption failed", ex);
            }
        }
    }
}
