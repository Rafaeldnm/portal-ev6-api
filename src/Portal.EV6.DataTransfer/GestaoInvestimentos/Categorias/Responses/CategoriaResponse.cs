using Portal.EV6.Dominio.GestaoInvestimentos.Enums;

namespace Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Responses
{
    public class CategoriaResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        [System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
        public TipoValorEnum TipoValor { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}
