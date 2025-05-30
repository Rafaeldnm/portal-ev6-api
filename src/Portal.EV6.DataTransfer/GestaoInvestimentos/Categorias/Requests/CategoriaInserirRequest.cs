using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Requests
{
    public class CategoriaInserirRequest
    {
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public string? TipoValor { get; set; }
    }
}
