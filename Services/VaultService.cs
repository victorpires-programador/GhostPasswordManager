using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

using GhostPasswordManager.Models;
using GhostPasswordManager.Security;
using GhostPasswordManager.Storage;

namespace GhostPasswordManager.Services
{
    public sealed class VaultService : IDisposable
    {
        // Estado do cofre aberto
        private byte[]? _key;
        private byte[]? _salt;
        private string? _filePath;

        // Dados disponíveis enquanto o cofre estiver aberto
        public VaultData? CurrentVault { get; private set; }

        public bool IsOpen => _key != null &&
                              _salt != null &&
                              CurrentVault != null;


        // CRIAR UM NOVO COFRE
        public async Task<string> CreateVaultAsync(
            string masterPassword,
            string vaultDirectory)
        {
            EnsureClosed();

            if (string.IsNullOrWhiteSpace(masterPassword))
                throw new ArgumentException("Senha mestra inválida.");

            if (string.IsNullOrWhiteSpace(vaultDirectory))
                throw new ArgumentException("Diretório inválido.");

            string directory = Path.GetFullPath(vaultDirectory);

            Directory.CreateDirectory(directory);

            // Nome aleatório para o arquivo
            string path = Path.Combine(
                directory,
                $"{Guid.NewGuid():N}.dat"
            );

            byte[] salt = KeyDerivation.GenerateSalt();

            byte[]? key = null;
            byte[]? plaintext = null;

            try
            {
                // Derivar chave com Argon2id
                key = await KeyDerivation.DeriveKeyAsync(
                    masterPassword,
                    salt
                ).ConfigureAwait(false);

                // Criar estrutura inicial do cofre
                VaultData vault = new VaultData();

                // Serializar em JSON
                plaintext = JsonSerializer.SerializeToUtf8Bytes(vault);

                // Autenticar os metadados
                byte[] aad = VaultStorage.CreateAssociatedData(salt);

                // Criptografar com AES-GCM
                var encrypted = EncryptionService.Encrypt(
                    plaintext,
                    key,
                    aad
                );

                // Salvar arquivo
                VaultStorage.CreateNew(
                    path,
                    salt,
                    encrypted.Nonce,
                    encrypted.Tag,
                    encrypted.Ciphertext
                );

                // Manter a sessão aberta
                _key = key;
                key = null;

                _salt = salt;
                _filePath = path;
                CurrentVault = vault;

                return path;
            }
            finally
            {
                if (key != null)
                    CryptographicOperations.ZeroMemory(key);

                if (plaintext != null)
                    CryptographicOperations.ZeroMemory(plaintext);
            }
        }


        // ABRIR UM COFRE EXISTENTE
        public async Task OpenVaultAsync(
            string masterPassword,
            string filePath)
        {
            EnsureClosed();

            if (string.IsNullOrWhiteSpace(masterPassword))
                throw new ArgumentException("Senha mestra inválida.");

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Caminho inválido.");

            string fullPath = Path.GetFullPath(filePath);

            // Ler arquivo criptografado
            var stored = VaultStorage.Load(fullPath);

            byte[]? key = null;
            byte[]? plaintext = null;

            try
            {
                // Derivar novamente a chave
                key = await KeyDerivation.DeriveKeyAsync(
                    masterPassword,
                    stored.Salt
                ).ConfigureAwait(false);

                // Recriar os dados autenticados
                byte[] aad = VaultStorage.CreateAssociatedData(
                    stored.Salt
                );

                // Descriptografar
                try
                {
                    plaintext = EncryptionService.Decrypt(
                        stored.Ciphertext,
                        stored.Nonce,
                        stored.Tag,
                        key,
                        aad
                    );
                }
                catch (CryptographicException ex)
                {
                    throw new CryptographicException(
                        "Não foi possível autenticar o cofre. " +
                        "A senha mestra está incorreta ou o arquivo foi alterado.",
                        ex
                    );
                }

                // Converter JSON para VaultData
                VaultData? vault =
                    JsonSerializer.Deserialize<VaultData>(plaintext);

                if (vault == null)
                    throw new InvalidDataException(
                        "Conteúdo do cofre inválido."
                    );

                if (vault.VersaoFormato != 1)
                    throw new NotSupportedException(
                        "Versão do cofre não suportada."
                    );

                vault.Credenciais ??= new();

                // Manter sessão aberta
                _key = key;
                key = null;

                _salt = stored.Salt;
                _filePath = fullPath;

                CurrentVault = vault;
            }
            finally
            {
                if (key != null)
                    CryptographicOperations.ZeroMemory(key);

                if (plaintext != null)
                    CryptographicOperations.ZeroMemory(plaintext);
            }
        }


        // SALVAR ALTERAÇÕES DO COFRE
        public void SaveVault()
        {
            EnsureOpen();

            CurrentVault!.AtualizadoEmUtc = DateTime.UtcNow;

            byte[]? plaintext = null;

            try
            {
                // Serializar dados atuais
                plaintext = JsonSerializer.SerializeToUtf8Bytes(
                    CurrentVault
                );

                // Autenticar metadados
                byte[] aad = VaultStorage.CreateAssociatedData(
                    _salt!
                );

                // Criptografar novamente
                var encrypted = EncryptionService.Encrypt(
                    plaintext,
                    _key!,
                    aad
                );

                // Atualizar arquivo
                VaultStorage.Save(
                    _filePath!,
                    _salt!,
                    encrypted.Nonce,
                    encrypted.Tag,
                    encrypted.Ciphertext
                );
            }
            finally
            {
                if (plaintext != null)
                    CryptographicOperations.ZeroMemory(plaintext);
            }
        }


        // BLOQUEAR O COFRE
        public void CloseVault()
        {
            if (_key != null)
                CryptographicOperations.ZeroMemory(_key);

            if (_salt != null)
                CryptographicOperations.ZeroMemory(_salt);

            _key = null;
            _salt = null;
            _filePath = null;

            CurrentVault = null;
        }


        // VERIFICAR SE O COFRE ESTÁ FECHADO
        private void EnsureClosed()
        {
            if (_key != null || CurrentVault != null)
                throw new InvalidOperationException(
                    "Já existe um cofre aberto nesta sessão."
                );
        }


        // VERIFICAR SE O COFRE ESTÁ ABERTO
        private void EnsureOpen()
        {
            if (!IsOpen || string.IsNullOrEmpty(_filePath))
                throw new InvalidOperationException(
                    "Nenhum cofre está aberto."
                );
        }


        // DESCARTAR RECURSOS
        public void Dispose()
        {
            CloseVault();
        }
    }
}