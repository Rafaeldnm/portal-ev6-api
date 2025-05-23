using Portal.EV6.Dominio.GestaoInvestimentos.Enums;

namespace Portal.EV6.DataTransfer.GestaoInvestimentos
{
    public class CategoriaRequestDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public TipoValor TipoValor { get; set; }
    }

    public class CategoriaResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public TipoValor TipoValor { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }

    public class CategoriaUpdateDto
    {
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public TipoValor? TipoValor { get; set; }
    }
}
