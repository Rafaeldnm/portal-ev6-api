using Portal.EV6.DataTransfer.GestaoInvestimentos;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Requests;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Responses;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces
{
    public interface IInvestimentosAppServico
    {
        Task<IEnumerable<InvestimentoResponse>> ObterTodosAsync();
        Task<IEnumerable<InvestimentoResponse>> ObterPorCategoriaAsync(int categoriaId);
        Task<InvestimentoResponse?> ObterPorIdAsync(int id);
        Task<InvestimentoResponse> AdicionarAsync(InvestimentoInserirRequest request);
        Task<InvestimentoResponse?> AtualizarAsync(int id, InvestimentoAtualizarRequest request);
        Task<bool> ExcluirAsync(int id);
        Task<IEnumerable<InvestimentoResponse>> ObterPorAnoAsync(int ano);
        Task<InvestimentoSumarioResponse> ObterSumarioPorAnoAsync(int ano);
        Task<Dictionary<int, InvestimentoSumarioResponse>> ObterSumarioGeralAsync();
        Task AtualizarValoresCorrigidosAsync();
    }
}
