using System.Collections.Generic;
using System.Threading.Tasks;
using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;

namespace Portal.EV6.Dominio.GestaoOrcamentaria.Interfaces
{
    public interface IAtividadeRepositorio
    {
        Task<IEnumerable<Atividade>> ObterTodosAsync();
        Task<Atividade?> ObterPorIdAsync(int id);
        Task<Atividade> AdicionarAsync(Atividade atividade);
        Task<Atividade> AtualizarAsync(Atividade atividade);
        Task<bool> ExcluirAsync(int id);
        Task<bool> ExisteAsync(int id);
    }
}
