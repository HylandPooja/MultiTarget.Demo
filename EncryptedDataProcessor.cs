using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace MultiTarget.Demo
{
    /// <summary>
    /// Processes data that may optionally be encrypted at rest.
    /// </summary>
    /// <remarks>
    /// Uses AES-256-CBC which is FIPS-compliant and cross-platform.
    /// </remarks>
    public sealed class EncryptedDataProcessor : IDisposable
    {
        private const int AesKeySizeBytes = 32; // 256-bit
        private const int AesIvSizeBytes = 16;  // 128-bit block

        private bool _encryptionEnabled;

        private readonly byte[] _aesKey;
        private readonly byte[] _aesIv;

        public EncryptedDataProcessor(bool enableEncryption = true)
        {
            _encryptionEnabled = enableEncryption;

            _aesKey = new byte[AesKeySizeBytes];
            _aesIv = new byte[AesIvSizeBytes];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(_aesKey);
                rng.GetBytes(_aesIv);
            }
        }

        /// <summary>
        /// Encrypts <paramref name="plaintext"/> and returns the Base64-encoded ciphertext.
        /// </summary>
        public string Encrypt(string plaintext)
        {
            if (!_encryptionEnabled)
                return plaintext;

            byte[] data = Encoding.UTF8.GetBytes(plaintext);

            using (var aes = Aes.Create())
            {
                aes.Key = _aesKey;
                aes.IV = _aesIv;

                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(data, 0, data.Length);
                    cs.FlushFinalBlock();
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// <summary>
        /// Decrypts a Base64-encoded ciphertext produced by <see cref="Encrypt"/>.
        /// </summary>
        public string Decrypt(string ciphertext)
        {
            if (!_encryptionEnabled)
                return ciphertext;

            byte[] data = Convert.FromBase64String(ciphertext);

            using (var aes = Aes.Create())
            {
                aes.Key = _aesKey;
                aes.IV = _aesIv;

                using (var ms = new MemoryStream(data))
                using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (var sr = new StreamReader(cs, Encoding.UTF8))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
