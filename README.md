# 👻 GhostPassManager

**Gerenciador de credenciais local, minimalista e seguro, desenvolvido em C# com .NET 10.**

O GhostPassManager é um projeto voltado ao armazenamento local e à proteção de credenciais. Sua proposta é oferecer autonomia e privacidade, sem depender de servidores externos, sincronização em nuvem ou bancos de dados remotos.

O aplicativo utiliza cofres individuais protegidos por uma senha mestra, da qual é derivada a chave criptográfica utilizada para proteger os dados.

> 🚧 **Status: Em desenvolvimento.** A estrutura inicial de interface, modelos e componentes de segurança está sendo construída. A integração e os testes de segurança ainda estão pendentes.

---

## 🛡️ Segurança e Criptografia

O projeto utiliza algoritmos criptográficos consolidados para estruturar a proteção dos dados armazenados.

### 🔑 Derivação de chave — Argon2id

Utilização do **Argon2id** para derivar uma chave criptográfica a partir da senha mestra do usuário.

Configuração inicial planejada:

- Memória: 64 MiB.
- Iterações: 3.
- Paralelismo: 1.
- Chave resultante: 256 bits.
- Salt aleatório individual por cofre.

### 🔐 Criptografia — AES-256-GCM

Utilização do **AES-256-GCM**, algoritmo de criptografia autenticada, proporcionando:

- **Confidencialidade:** protege os dados contra leitura não autorizada.
- **Integridade:** detecta modificações no conteúdo criptografado.
- **Autenticidade:** verifica a autenticidade dos dados durante a descriptografia.

### 💾 Armazenamento local

Os cofres são planejados para serem armazenados em arquivos binários locais (`.dat`), sem necessidade de um servidor de banco de dados.

Estrutura prevista:

| Componente | Finalidade |
|---|---|
| Magic | Identificação do formato |
| Version | Versão da estrutura |
| Salt | Derivação da chave |
| Nonce | Operação de criptografia |
| Tag | Autenticação dos dados |
| Ciphertext | Conteúdo criptografado |

O conteúdo das credenciais será serializado em JSON antes da criptografia.

---

## 🧰 Funcionalidades planejadas

### Gerenciamento de credenciais
- Cadastro de sites e serviços.
- Armazenamento de usuário, e-mail e senha.
- Informações de recuperação de contas.
- E-mails e telefones alternativos.
- Códigos de recuperação.
- Edição, exclusão e pesquisa de credenciais.

### Geradores
- Gerador de senhas aleatórias.
- Personalização do comprimento e dos caracteres.
- Gerador de nomes de usuário baseado no nome informado.

### Segurança
- Cofres individuais por usuário.
- Autenticação por senha mestra.
- Bloqueio automático por inatividade.
- Proteção da área de transferência.
- Armazenamento exclusivamente criptografado.

### Backup
- Exportação de cofres criptografados.
- Restauração de backups.

---

## 🏗️ Arquitetura do projeto

O projeto está sendo organizado em camadas para separar interface, modelos, segurança, armazenamento e regras de negócio.

```text
GhostPasswordManager/
│
├── Forms/
│   ├── frmLogin.cs
│   ├── frmCriarCofre.cs
│   └── frmMenu.cs
│
├── Models/
│   ├── Credencial.cs
│   └── VaultData.cs
│
├── Security/
│   ├── KeyDerivation.cs
│   └── EncryptionService.cs
│
├── Storage/
│   └── VaultStorage.cs
│
├── Services/
│   └── VaultService.cs
│
└── Program.cs
```

### Responsabilidades das camadas

| Camada | Responsabilidade |
|---|---|
| Forms | Interface gráfica e interação com o usuário |
| Models | Representação dos dados |
| Security | Derivação de chaves e criptografia |
| Storage | Leitura e gravação dos arquivos `.dat` |
| Services | Coordenação das operações do cofre |

---

## 🚀 Tecnologias utilizadas

| Tecnologia | Aplicação |
|---|---|
| C# | Linguagem de programação |
| .NET 10 | Framework |
| Windows Forms | Interface gráfica |
| System.Text.Json | Serialização |
| TopSecret.Cryptography.Argon2 | Argon2id |
| System.Security.Cryptography | AES-256-GCM e recursos criptográficos |

---

## ⚙️ Como executar

**1. Clone o repositório:**

```bash
git clone https://github.com/seu-usuario/GhostPassManager.git
```

**2. Abra o projeto**

Abra o arquivo `GhostPasswordManager.sln` no Visual Studio.

**3. Restaure as dependências**

```bash
dotnet restore
```

**4. Execute o projeto**

Compile e execute pelo Visual Studio.

---

## 🎯 Objetivo do projeto

Além de desenvolver uma ferramenta funcional, o GhostPassManager tem como objetivo aplicar conceitos de:

- Segurança da Informação.
- Criptografia simétrica.
- Derivação de chaves criptográficas.
- Proteção de credenciais.
- Desenvolvimento seguro de software.
- Arquitetura em camadas.
- Armazenamento local de dados sensíveis.

---

**GhostPassManager — Your passwords, your control.** 👻