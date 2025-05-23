using Portal.EV6.Dominio.Entidades;

namespace Portal.EV6.Dominio.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Task<Usuario?> ObterPorIdAsync(int id);
        Task<Usuario?> ObterPorEmailAsync(string email);
        Task<bool> ExisteEmailAsync(string email);
        Task AdicionarAsync(Usuario usuario);
        Task AtualizarAsync(Usuario usuario);
        Task<IEnumerable<Usuario>> ObterTodosAsync();
    }
}
