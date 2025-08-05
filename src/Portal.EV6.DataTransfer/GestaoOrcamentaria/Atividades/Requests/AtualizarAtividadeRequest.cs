using System.Collections.Generic;

namespace Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Requests
{
    public class AtualizarAtividadeRequest
    {
        public int Id { get; set; }
        public string NomeAtividade { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Ficha { get; set; } = string.Empty;
        public decimal OrcamentoInicial { get; set; }
        public decimal OrcamentoAtualizado { get; set; }
        public decimal PrevisaoGastosAno { get; set; }
        public decimal DiferencaPrevista { get; set; }
        public string Classificacao { get; set; } = string.Empty;
        public string Historico { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public decimal GastoTotalAno { get; set; }
        public List<ElementoRequest> Elementos { get; set; } = new List<ElementoRequest>();
    }
 
}
