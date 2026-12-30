using System;
using System.Security.Cryptography;

namespace GhostPasswordManager.Security
{
    public static class EncryptionService
    {
        // Configurações do AES-GCM
        private const int KeySize = 32;   // 256 bits
        private const int NonceSize = 12; // 96 bits
        private const int TagSize = 16;   // 128 bits

        // Criptografa os dados
        public static (byte[] Ciphertext, byte[] Nonce, byte[] Tag)
            Encrypt(byte[] plaintext, byte[] key, byte[]? associatedData = null)
        {
            ArgumentNullException.ThrowIfNull(plaintext);
            ValidateKey(key);

            // Gera um Nonce novo para cada criptografia
            byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);

            byte[] ciphertext = new byte[plaintext.Length];
            byte[] tag = new byte[TagSize];

            using (var aes = new AesGcm(key, TagSize))
            {
                aes.Encrypt(
                    nonce,
                    plaintext,
                    ciphertext,
                    tag,
                    associatedData ?? Array.Empty<byte>()
                );
            }

            return (ciphertext, nonce, tag);
        }

        // Descriptografa os dados
        public static byte[] Decrypt(
            byte[] ciphertext,
            byte[] nonce,
            byte[] tag,
            byte[] key,
            byte[]? associatedData = null)
        {
            ArgumentNullException.ThrowIfNull(ciphertext);
            ArgumentNullException.ThrowIfNull(nonce);
            ArgumentNullException.ThrowIfNull(tag);

            ValidateKey(key);

            if (nonce.Length != NonceSize)
                throw new ArgumentException("Nonce inválido.");

            if (tag.Length != TagSize)
                throw new ArgumentException("Tag inválida.");

            byte[] plaintext = new byte[ciphertext.Length];

            try
            {
                using (var aes = new AesGcm(key, TagSize))
                {
                    aes.Decrypt(
                        nonce,
                        ciphertext,
                        tag,
                        plaintext,
                        associatedData ?? Array.Empty<byte>()
                    );
                }

                return plaintext;
            }
            catch
            {
                CryptographicOperations.ZeroMemory(plaintext);
                throw;
            }
        }

        // Valida o tamanho da chave
        private static void ValidateKey(byte[] key)
        {
            ArgumentNullException.ThrowIfNull(key);

            if (key.Length != KeySize)
                throw new ArgumentException(
                    "A chave deve possuir exatamente 32 bytes."
                );
        }
    }
}