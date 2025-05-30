using Portal.EV6.DataTransfer.GestaoInvestimentos;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Requests;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Responses;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces
{
    public interface ICategoriasAppServico
    {
        Task<IEnumerable<CategoriaResponse>> ObterTodasAsync();
        Task<CategoriaResponse?> ObterPorIdAsync(int id);
        Task<CategoriaResponse> AdicionarAsync(CategoriaInserirRequest categoriaDto);
        Task<CategoriaResponse?> AtualizarAsync(int id, CategoriaEditarRequest categoriaDto);
        Task<bool> ExcluirAsync(int id);
    }
}
