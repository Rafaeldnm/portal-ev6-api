using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;

namespace Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Responses
{
    public class AtividadeResponse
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
        public List<ElementoResponse> Elementos { get; set; } = new List<ElementoResponse>();
    }

    public class ElementoResponse
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Ficha { get; set; } = string.Empty;
        public string Recurso { get; set; } = string.Empty;
        public decimal OrcamentoInicial { get; set; }
        public decimal OrcamentoAtualizado { get; set; }
        public decimal PrevisaoGastosAno { get; set; }
        public decimal DiferencaPrevistaAno { get; set; }
        public virtual ICollection<ItemResponse> Itens { get; set; } = new List<ItemResponse>();
    }

    public class ItemResponse
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string TipoGasto { get; set; } = string.Empty; 
        public string Classificacao { get; set; } = string.Empty; 
        public string Historico { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public string Fonte { get; set; } = string.Empty;
        public Valor Valor { get; set; } = new Valor();
    }
}
