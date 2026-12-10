using System;
using System.Collections.Generic;
using System.Text;
namespace ServicosApp.Models
{
    public class LocalViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Rua { get; set; } = string.Empty;
        public int Numero { get; set; }
        public string Bairro { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
    }
}
