namespace Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Requests
{
    public class InvestimentoInserirRequest
    {
        public int CategoriaId { get; set; }
        public decimal Valor { get; set; }
        public int Ano { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }
}
