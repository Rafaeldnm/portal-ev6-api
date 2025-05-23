namespace Portal.EV6.DataTransfer.GestaoInvestimentos
{
    public class InvestimentoRequestDto
    {
        public int CategoriaId { get; set; }
        public decimal Valor { get; set; }
        public int Ano { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }

    public class InvestimentoResponseDto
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

    public class InvestimentoUpdateDto
    {
        public int? CategoriaId { get; set; }
        public decimal? Valor { get; set; }
        public int? Ano { get; set; }
        public string? Descricao { get; set; }
    }

    public class InvestimentoSumarioDto
    {
        public int Ano { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal? ValorTotalCorrigido { get; set; }
        public Dictionary<string, decimal> ValoresPorCategoria { get; set; } = new();
        public Dictionary<string, decimal?> ValoresCorrigidosPorCategoria { get; set; } = new();
    }
}
