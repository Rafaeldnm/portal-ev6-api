using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;

namespace Portal.EV6.Dominio.GestaoInvestimentos.Interfaces
{
    public interface IInvestimentoRepositorio
    {
        Task<IEnumerable<Investimento>> ObterTodosAsync();
        Task<IEnumerable<Investimento>> ObterPorCategoriaAsync(int categoriaId);
        Task<Investimento?> ObterPorIdAsync(int id);
        Task<Investimento> AdicionarAsync(Investimento investimento);
        Task<Investimento> AtualizarAsync(Investimento investimento);
        Task<bool> ExcluirAsync(int id);
        Task<bool> ExisteAsync(int id);
        Task<IEnumerable<Investimento>> ObterPorAnoAsync(int ano);
        Task<decimal> ObterTotalInvestidoPorCategoriaAsync(int categoriaId);
        Task<decimal> ObterTotalInvestidoPorAnoAsync(int ano);
    }
}
