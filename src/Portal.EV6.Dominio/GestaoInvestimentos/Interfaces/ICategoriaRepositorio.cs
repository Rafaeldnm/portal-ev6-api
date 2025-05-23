using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;

namespace Portal.EV6.Dominio.GestaoInvestimentos.Interfaces
{
    public interface ICategoriaRepositorio
    {
        Task<IEnumerable<Categoria>> ObterTodosAsync();
        Task<Categoria?> ObterPorIdAsync(int id);
        Task<Categoria> AdicionarAsync(Categoria categoria);
        Task<Categoria> AtualizarAsync(Categoria categoria);
        Task<bool> ExcluirAsync(int id);
        Task<bool> ExisteAsync(int id);
        Task<bool> ExisteNomeAsync(string nome);
    }
}
