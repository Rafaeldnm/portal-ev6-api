namespace Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Requests
{
    public class InvestimentoAtualizarRequest
    {
        public int? CategoriaId { get; set; }
        public decimal? Valor { get; set; }
        public int? Ano { get; set; }
        public string? Descricao { get; set; }
    }
}
