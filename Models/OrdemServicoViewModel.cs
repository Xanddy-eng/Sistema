using System;
using System.Collections.Generic;
using System.Text;
namespace ServicosApp.Models
{
    public class OrdemServicoViewModel
    {
        public int Id { get; set; }
        public int NumeroOS { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataConclusao { get; set; }
        public bool Urgente { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
    }
}