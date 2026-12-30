using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using TopSecret.Cryptography;

namespace GhostPasswordManager.Security
{
    public static class KeyDerivation
    {
        // Configurações criptográficas
        private const int SaltSize = 16;
        private const int KeySize = 32;

        private const int MemorySize = 65536;
        private const int Iterations = 3;
        private const int DegreeOfParallelism = 1;

        // Gera um Salt aleatório
        public static byte[] GenerateSalt()
        {
            return RandomNumberGenerator.GetBytes(SaltSize);
        }

        // Deriva a chave utilizando Argon2id
        public static async Task<byte[]> DeriveKeyAsync(
            string masterPassword,
            byte[] salt)
        {
            if (string.IsNullOrEmpty(masterPassword))
                throw new ArgumentException(
                    "A senha mestra não pode ser vazia.");

            ArgumentNullException.ThrowIfNull(salt);

            if (salt.Length != SaltSize)
                throw new ArgumentException(
                    "O Salt possui tamanho inválido.");

            byte[] passwordBytes =
                Encoding.UTF8.GetBytes(masterPassword);

            try
            {
                using var argon2 = new Argon2id(passwordBytes)
                {
                    Salt = salt,
                    MemorySize = MemorySize,
                    Iterations = Iterations,
                    DegreeOfParallelism = DegreeOfParallelism
                };

                return await argon2
                    .GetBytesAsync(KeySize)
                    .ConfigureAwait(false);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(passwordBytes);
            }
        }
    }
}
