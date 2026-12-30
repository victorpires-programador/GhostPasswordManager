using System;
using System.Collections.Generic;
using System.Text;

namespace GhostPasswordManager.Models
{
    public class Credencial
    {
        // Identificação
        public Guid Id { get; set; } = Guid.NewGuid();

        // Informações do serviço
        public string Servico { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;

        // Dados de acesso
        public string NomeUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;

        // Recuperação da conta
        public string EmailRecuperacao { get; set; } = string.Empty;
        public string TelefoneRecuperacao { get; set; } = string.Empty;
        public List<string> CodigosRecuperacao { get; set; } = new();

        // Informações adicionais
        public string Observacoes { get; set; } = string.Empty;

        // Controle de registros
        public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
        public DateTime AtualizadoEmUtc { get; set; } = DateTime.UtcNow;
    }
}
