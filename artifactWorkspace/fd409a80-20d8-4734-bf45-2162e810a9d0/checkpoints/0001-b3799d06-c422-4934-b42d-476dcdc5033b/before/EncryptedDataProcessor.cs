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
    /// Pattern: a <c>#if NETFRAMEWORK</c> block guards a private field (the legacy RC2
    /// crypto provider) and the private helper methods that use it.  On .NET Standard
    /// the legacy algorithm is replaced by AES-256 so the field declaration and helper
    /// body differ between targets.
    /// </remarks>
    public sealed class EncryptedDataProcessor : IDisposable
    {
        private const int AesKeySizeBytes = 32; // 256-bit
        private const int AesIvSizeBytes = 16;  // 128-bit block

        private bool _encryptionEnabled;

#if NETFRAMEWORK  // (NETCONV_LEGACY_CRYPTO_NETFRAMEWORK)
        // RC2 is available in the full .NET Framework but removed from .NET Standard.
        // It is kept here only for backward compatibility with data encrypted by
        // older versions of this library.
        private RC2CryptoServiceProvider? _legacyCrypto;

        private RC2CryptoServiceProvider EnsureLegacyCrypto()
        {
            if (_legacyCrypto == null)
            {
                _legacyCrypto = new RC2CryptoServiceProvider
                {
                    KeySize = 128,
                    Mode = CipherMode.CBC,
                    Padding = PaddingMode.PKCS7,
                };
                _legacyCrypto.GenerateKey();
                _legacyCrypto.GenerateIV();
            }
            return _legacyCrypto;
        }
#else
        // On .NET Standard / .NET Core we always use AES-256-CBC, which is
        // FIPS-compliant and cross-platform.
        private readonly byte[] _aesKey;
        private readonly byte[] _aesIv;
#endif

        public EncryptedDataProcessor(bool enableEncryption = true)
        {
            _encryptionEnabled = enableEncryption;

#if !NETFRAMEWORK
            _aesKey = new byte[AesKeySizeBytes];
            _aesIv = new byte[AesIvSizeBytes];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(_aesKey);
                rng.GetBytes(_aesIv);
            }
#endif
        }

        /// <summary>
        /// Encrypts <paramref name="plaintext"/> and returns the Base64-encoded ciphertext.
        /// </summary>
        public string Encrypt(string plaintext)
        {
            if (!_encryptionEnabled)
                return plaintext;

            byte[] data = Encoding.UTF8.GetBytes(plaintext);

#if NETFRAMEWORK  // (NETCONV_LEGACY_CRYPTO_NETFRAMEWORK)
            using (ICryptoTransform encryptor = EnsureLegacyCrypto().CreateEncryptor())
            {
                byte[] cipher = encryptor.TransformFinalBlock(data, 0, data.Length);
                return Convert.ToBase64String(cipher);
            }
#else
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
#endif
        }

        /// <summary>
        /// Decrypts a Base64-encoded ciphertext produced by <see cref="Encrypt"/>.
        /// </summary>
        public string Decrypt(string ciphertext)
        {
            if (!_encryptionEnabled)
                return ciphertext;

            byte[] data = Convert.FromBase64String(ciphertext);

#if NETFRAMEWORK  // (NETCONV_LEGACY_CRYPTO_NETFRAMEWORK)
            using (ICryptoTransform decryptor = EnsureLegacyCrypto().CreateDecryptor())
            {
                byte[] plain = decryptor.TransformFinalBlock(data, 0, data.Length);
                return Encoding.UTF8.GetString(plain);
            }
#else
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
#endif
        }

        public void Dispose()
        {
#if NETFRAMEWORK  // (NETCONV_LEGACY_CRYPTO_NETFRAMEWORK)
            _legacyCrypto?.Dispose();
#endif
        }
    }
}
