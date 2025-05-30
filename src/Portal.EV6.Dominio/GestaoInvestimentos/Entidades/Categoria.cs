using Portal.EV6.Dominio.GestaoInvestimentos.Enums;

namespace Portal.EV6.Dominio.GestaoInvestimentos.Entidades
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public TipoValorEnum TipoValor { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual ICollection<Investimento> Investimentos { get; set; } = new List<Investimento>();

        public Categoria()
        {
            DataCriacao = DateTime.UtcNow;
        }

        public void AtualizarDataAtualizacao()
        {
            DataAtualizacao = DateTime.UtcNow;
        }
    }
}
