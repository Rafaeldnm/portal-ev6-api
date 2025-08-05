using System.Collections.Generic;
using System.Threading.Tasks;
using Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Requests;
using Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Responses;

namespace Portal.EV6.Aplicacao.GestaoOrcamentaria.Servicos.Interfaces
{
    public interface IAtividadeService
    {
        Task<IEnumerable<AtividadeResponse>> ObterTodosAsync();
        Task<AtividadeResponse?> ObterPorIdAsync(int id);
        Task<AtividadeResponse> AdicionarAsync(CriarAtividadeRequest request);
        Task<AtividadeResponse> AtualizarAsync(AtualizarAtividadeRequest request);
        Task<bool> ExcluirAsync(int id);
    }
}
