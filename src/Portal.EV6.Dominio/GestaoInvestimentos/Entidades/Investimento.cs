namespace Portal.EV6.Dominio.GestaoInvestimentos.Entidades
{
    public class Investimento
    {
        public int Id { get; set; }
        public int CategoriaId { get; set; }
        public decimal Valor { get; set; }
        public int Ano { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal? ValorCorrigido { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        
        public virtual Categoria Categoria { get; set; } = null!;

        public Investimento()
        {
            DataCriacao = DateTime.UtcNow;
        }

        public void AtualizarDataAtualizacao()
        {
            DataAtualizacao = DateTime.UtcNow;
        }

        public void AtualizarValorCorrigido(decimal valor)
        {
            ValorCorrigido = valor;
            AtualizarDataAtualizacao();
        }
    }
}
