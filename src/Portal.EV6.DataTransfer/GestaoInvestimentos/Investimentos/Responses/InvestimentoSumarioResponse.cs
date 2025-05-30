namespace Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Responses
{
    public class InvestimentoSumarioResponse
    {
        public int Ano { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal? ValorTotalCorrigido { get; set; }
        public Dictionary<string, decimal> ValoresPorCategoria { get; set; } = new();
        public Dictionary<string, decimal?> ValoresCorrigidosPorCategoria { get; set; } = new();
    }
}
