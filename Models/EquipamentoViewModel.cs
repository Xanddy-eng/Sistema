using System;
using System.Collections.Generic;
using System.Text;
namespace ServicosApp.Models
{
    public class EquipamentoViewModel
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Identificacao { get; set; } = string.Empty;
        public int NumeroPatrimonio { get; set; }
        public string Status { get; set; } = string.Empty;
        public int LocalId { get; set; }
        public string LocalNome { get; set; } = string.Empty;
    }
}