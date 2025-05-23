using Microsoft.EntityFrameworkCore;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;
using Portal.EV6.Dominio.GestaoInvestimentos.Interfaces;
using Portal.EV6.Infra.Data;

namespace Portal.EV6.Infra.Repositorios
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly PortalEV6Context _context;

        public CategoriaRepositorio(PortalEV6Context context)
        {
            _context = context;
        }

        public async Task<Categoria> AdicionarAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null) return false;

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            return await _context.Categorias.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> ExisteNomeAsync(string nome)
        {
            return await _context.Categorias.AnyAsync(c => c.Nome == nome);
        }

        public async Task<IEnumerable<Categoria>> ObterTodosAsync()
        {
            return await _context.Categorias.Include(c => c.Investimentos).ToListAsync();
        }

        public async Task<Categoria?> ObterPorIdAsync(int id)
        {
            return await _context.Categorias.Include(c => c.Investimentos).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Categoria> AtualizarAsync(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }
    }
}
