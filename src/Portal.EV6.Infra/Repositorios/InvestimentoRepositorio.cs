using Microsoft.EntityFrameworkCore;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;
using Portal.EV6.Dominio.GestaoInvestimentos.Interfaces;
using Portal.EV6.Infra.Data;

namespace Portal.EV6.Infra.Repositorios
{
    public class InvestimentoRepositorio : IInvestimentoRepositorio
    {
        private readonly PortalEV6Context _context;

        public InvestimentoRepositorio(PortalEV6Context context)
        {
            _context = context;
        }

        public async Task<Investimento> AdicionarAsync(Investimento investimento)
        {
            _context.Investimentos.Add(investimento);
            await _context.SaveChangesAsync();
            return investimento;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var investimento = await _context.Investimentos.FindAsync(id);
            if (investimento == null) return false;

            _context.Investimentos.Remove(investimento);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            return await _context.Investimentos.AnyAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Investimento>> ObterTodosAsync()
        {
            return await _context.Investimentos
                .Include(i => i.Categoria)
                .ToListAsync();
        }

        public async Task<IEnumerable<Investimento>> ObterPorCategoriaAsync(int categoriaId)
        {
            return await _context.Investimentos
                .Include(i => i.Categoria)
                .Where(i => i.CategoriaId == categoriaId)
                .ToListAsync();
        }

        public async Task<Investimento?> ObterPorIdAsync(int id)
        {
            return await _context.Investimentos
                .Include(i => i.Categoria)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Investimento> AtualizarAsync(Investimento investimento)
        {
            _context.Investimentos.Update(investimento);
            await _context.SaveChangesAsync();
            return investimento;
        }

        public async Task<IEnumerable<Investimento>> ObterPorAnoAsync(int ano)
        {
            return await _context.Investimentos
                .Include(i => i.Categoria)
                .Where(i => i.Ano == ano)
                .ToListAsync();
        }

        public async Task<decimal> ObterTotalInvestidoPorCategoriaAsync(int categoriaId)
        {
            return await _context.Investimentos
                .Where(i => i.CategoriaId == categoriaId)
                .SumAsync(i => i.Valor);
        }

        public async Task<decimal> ObterTotalInvestidoPorAnoAsync(int ano)
        {
            return await _context.Investimentos
                .Where(i => i.Ano == ano)
                .SumAsync(i => i.Valor);
        }
    }
}
