using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Requests
{
    public class ItemRequest
    {
        public string Descricao { get; set; } = string.Empty;
        public string TipoGasto { get; set; } = string.Empty;
        public string Classificacao { get; set; } = string.Empty;
        public string Historico { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public string Fonte { get; set; } = string.Empty;
        public ValorRequest Valor { get; set; } = new ValorRequest();
    }
}
