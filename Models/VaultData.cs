using System;
using System.Collections.Generic;
using System.Text;

namespace GhostPasswordManager.Models
{
    public class VaultData
    {
        // Identificação do cofre
        public Guid Id { get; set; } = Guid.NewGuid();

        // Controle de versão
        public int VersaoFormato { get; set; } = 1;

        // Datas de controle
        public DateTime CriadoEmUtc { get; set; } = DateTime.UtcNow;
        public DateTime AtualizadoEmUtc { get; set; } = DateTime.UtcNow;

        // Credenciais armazenadas
        public List<Credencial> Credenciais { get; set; } = new();
    }
}
