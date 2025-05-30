using Portal.EV6.Dominio.GestaoInvestimentos.Enums;

namespace Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Requests
{
    public class CategoriaEditarRequest
    {
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public TipoValorEnum? TipoValor { get; set; }
    }
}
