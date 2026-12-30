using System;
using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace GhostPasswordManager.Storage
{
    public static class VaultStorage
    {
        // Identificação do formato do arquivo
        private static readonly byte[] Magic =
            Encoding.ASCII.GetBytes("GHOSTPM1");

        private const int FormatVersion = 1;

        // Tamanhos dos componentes criptográficos
        private const int SaltSize = 16;
        private const int NonceSize = 12;
        private const int TagSize = 16;

        // Limite de tamanho do conteúdo criptografado
        private const int MaxCiphertextSize = 50 * 1024 * 1024;

        // Tamanho fixo do cabeçalho
        private const int HeaderSize = 60;


        // Gera os dados autenticados do cabeçalho (AAD)
        public static byte[] CreateAssociatedData(byte[] salt)
        {
            if (salt == null || salt.Length != SaltSize)
                throw new ArgumentException("Salt inválido.");

            byte[] aad = new byte[Magic.Length + 4 + SaltSize];

            Buffer.BlockCopy(
                Magic, 0, aad, 0, Magic.Length);

            BinaryPrimitives.WriteInt32LittleEndian(
                aad.AsSpan(Magic.Length, 4),
                FormatVersion);

            Buffer.BlockCopy(
                salt, 0, aad, Magic.Length + 4, SaltSize);

            return aad;
        }


        // Cria um novo arquivo sem sobrescrever um existente
        public static void CreateNew(
            string filePath,
            byte[] salt,
            byte[] nonce,
            byte[] tag,
            byte[] ciphertext)
        {
            WriteFile(
                filePath, salt, nonce, tag, ciphertext,
                overwrite: false);
        }


        // Atualiza um arquivo existente ou cria caso não exista
        public static void Save(
            string filePath,
            byte[] salt,
            byte[] nonce,
            byte[] tag,
            byte[] ciphertext)
        {
            WriteFile(
                filePath, salt, nonce, tag, ciphertext,
                overwrite: true);
        }


        // Grava os dados no formato binário
        private static void WriteFile(
            string filePath,
            byte[] salt,
            byte[] nonce,
            byte[] tag,
            byte[] ciphertext,
            bool overwrite)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Caminho inválido.");

            ValidateData(salt, nonce, tag, ciphertext);

            string fullPath = Path.GetFullPath(filePath);
            string directory = Path.GetDirectoryName(fullPath)
                ?? throw new ArgumentException("Diretório inválido.");

            Directory.CreateDirectory(directory);

            string tempPath = Path.Combine(
                directory,
                $".{Path.GetFileName(fullPath)}.{Guid.NewGuid():N}.tmp"
            );

            try
            {
                using (var stream = new FileStream(
                    tempPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    using (var writer = new BinaryWriter(
                        stream, Encoding.UTF8, leaveOpen: true))
                    {
                        writer.Write(Magic);
                        writer.Write(FormatVersion);

                        writer.Write(salt);
                        writer.Write(nonce);
                        writer.Write(tag);

                        writer.Write(ciphertext.Length);
                        writer.Write(ciphertext);

                        writer.Flush();
                    }

                    stream.Flush(flushToDisk: true);
                }

                // Substituição somente após a gravação completa
                if (overwrite)
                    File.Move(tempPath, fullPath, overwrite: true);
                else
                    File.Move(tempPath, fullPath);
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }


        // Lê um arquivo de cofre
        public static (
            byte[] Salt,
            byte[] Nonce,
            byte[] Tag,
            byte[] Ciphertext
        ) Load(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Arquivo de cofre não encontrado.");

            var fileInfo = new FileInfo(filePath);

            if (fileInfo.Length < HeaderSize ||
                fileInfo.Length > HeaderSize + MaxCiphertextSize)
            {
                throw new InvalidDataException(
                    "Tamanho do arquivo inválido.");
            }

            using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            using var reader = new BinaryReader(stream);

            byte[] magic = ReadExact(reader, Magic.Length);

            if (!CryptographicOperations.FixedTimeEquals(
                magic, Magic))
            {
                throw new InvalidDataException(
                    "Arquivo não reconhecido.");
            }

            int version = reader.ReadInt32();

            if (version != FormatVersion)
                throw new InvalidDataException(
                    "Versão de cofre não suportada.");

            byte[] salt = ReadExact(reader, SaltSize);
            byte[] nonce = ReadExact(reader, NonceSize);
            byte[] tag = ReadExact(reader, TagSize);

            int ciphertextLength = reader.ReadInt32();

            if (ciphertextLength < 0 ||
                ciphertextLength > MaxCiphertextSize ||
                stream.Length - stream.Position != ciphertextLength)
            {
                throw new InvalidDataException(
                    "Conteúdo do arquivo inválido.");
            }

            byte[] ciphertext = ReadExact(
                reader, ciphertextLength);

            return (salt, nonce, tag, ciphertext);
        }


        // Lê a quantidade exata de bytes
        private static byte[] ReadExact(
            BinaryReader reader, int count)
        {
            byte[] data = reader.ReadBytes(count);

            if (data.Length != count)
                throw new InvalidDataException(
                    "Arquivo incompleto ou corrompido.");

            return data;
        }


        // Valida os componentes criptográficos
        private static void ValidateData(
            byte[] salt,
            byte[] nonce,
            byte[] tag,
            byte[] ciphertext)
        {
            if (salt == null || salt.Length != SaltSize)
                throw new ArgumentException("Salt inválido.");

            if (nonce == null || nonce.Length != NonceSize)
                throw new ArgumentException("Nonce inválido.");

            if (tag == null || tag.Length != TagSize)
                throw new ArgumentException("Tag inválida.");

            if (ciphertext == null ||
                ciphertext.Length > MaxCiphertextSize)
            {
                throw new ArgumentException(
                    "Ciphertext inválido.");
            }
        }
    }
}