using System;
using System.Collections.Generic;
using System.Text;
namespace ServicosApp.Models
{
    public class MaterialViewModel
    {
        public int Id { get; set; }
        public string TipoDeMaterial { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public int QtdEstoque { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVenda { get; set; }
    }
}