using System;
using System.Collections.Generic;
using System.Text;
namespace ServicosApp.Models
{
    public class ServicoViewModel
    {
        public int Id { get; set; }
        public string TipoServico { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal ValorMaoDeObra { get; set; }
        public string Status { get; set; } = string.Empty;
        public int OrdemServicoId { get; set; }
        public int NumeroOS { get; set; }
        public int PrestadorId { get; set; }
        public string PrestadorNome { get; set; } = string.Empty;
        public int LocalId { get; set; }
        public string LocalNome { get; set; } = string.Empty;
        public int? EquipamentoId { get; set; }
        public string EquipamentoIdentificacao { get; set; } = string.Empty;
    }
}