using System;
using System.Collections.Generic;
using System.Text;
namespace ServicosApp.Models
{
    public class PrestadorViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CpfCnpj { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
