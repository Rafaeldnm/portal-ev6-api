namespace Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Requests
{
    public class ElementoRequest
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Ficha { get; set; } = string.Empty;
        public string Recurso { get; set; } = string.Empty;
        public decimal OrcamentoInicial { get; set; }
        public decimal OrcamentoAtualizado { get; set; }
        public decimal DiferencaPrevistaAno { get; set; }
        public List<ItemRequest> Itens { get; set; } = new List<ItemRequest>();
    }
}
