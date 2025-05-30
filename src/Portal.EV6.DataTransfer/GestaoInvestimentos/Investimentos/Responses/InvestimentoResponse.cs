namespace Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Responses
{
    public class InvestimentoResponse
    {
        public int Id { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public decimal? ValorCorrigido { get; set; }
        public int Ano { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}
