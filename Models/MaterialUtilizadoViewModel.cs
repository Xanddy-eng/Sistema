using System;
using System.Collections.Generic;
using System.Text;
namespace ServicosApp.Models
{
    public class MaterialUtilizadoViewModel
    {
        public int Id { get; set; }
        public float QtdUtilizado { get; set; }
        public int ServicoId { get; set; }
        public int MaterialId { get; set; }
        public string MaterialNome { get; set; } = string.Empty;
    }
}