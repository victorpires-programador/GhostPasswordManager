# 👻 GhostPassManager

**Gerenciador de senhas local, minimalista e seguro, desenvolvido em C# com .NET 10.**

O **GhostPassManager** foi desenvolvido com o objetivo de proporcionar autonomia e privacidade no armazenamento de credenciais. Diferente de soluções baseadas em nuvem, o aplicativo opera localmente e não depende de servidores externos.

Cada usuário possui seu próprio cofre criptografado, protegido por uma senha mestra utilizada para derivar a chave de criptografia.

## 🛡️ Segurança e Criptografia

O projeto utiliza mecanismos modernos de segurança para proteger as credenciais armazenadas.

### 🔑 Derivação de chave — Argon2id

Utilização do **Argon2id**, algoritmo vencedor da Password Hashing Competition (PHC), para derivar chaves criptográficas a partir da senha mestra.

Por ser um algoritmo resistente a ataques baseados em força bruta, especialmente por exigir recursos de memória, aumenta o custo de tentativas de descoberta da senha.

### 🔐 Criptografia de dados — AES-256-GCM

Implementação do **AES-256-GCM**, algoritmo de criptografia autenticada que oferece:

- **Confidencialidade:** impede a leitura dos dados sem a chave correta.
- **Integridade:** detecta modificações não autorizadas no conteúdo.
- **Autenticidade:** permite verificar se os dados criptografados são legítimos.

### 💾 Armazenamento local

Os dados são armazenados em arquivos binários locais (`.dat`), sem necessidade de banco de dados ou servidor externo.

A estrutura do arquivo utiliza:

- **Salt:** utilizado na derivação da chave.
- **Nonce:** valor único utilizado na operação de criptografia.
- **Tag:** utilizada na autenticação dos dados.
- **Ciphertext:** conteúdo efetivamente criptografado.

## 🚀 Tecnologias utilizadas

| Tecnologia | Aplicação |
|---|---|
| C# | Linguagem de programação |
| .NET 10 | Framework |
| Windows Forms | Interface gráfica |
| System.Text.Json | Serialização dos dados |
| Konscious.Security.Cryptography | Implementação de Argon2id |
| System.Security.Cryptography | Recursos criptográficos e AES-GCM |

## ⚙️ Como executar

**1. Clone o repositório:**

```bash
git clone https://github.com/seu-usuario/GhostPassManager.git
```

**2. Abra o projeto**

Abra o arquivo da solução `.sln` no Visual Studio com suporte ao .NET 10.

**3. Restaure as dependências**

Restaure os pacotes NuGet necessários para a execução do projeto.

**4. Execute**

Compile e execute o projeto pelo Visual Studio.

---

## 🎯 Objetivo do projeto

O GhostPassManager também tem como objetivo aplicar conceitos de:

- Segurança da Informação.
- Criptografia simétrica.
- Derivação de chaves criptográficas.
- Proteção de credenciais.
- Desenvolvimento seguro de software.
- Armazenamento local de dados sensíveis.

**GhostPassManager — Your passwords, your control.** 👻