using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;
using Portal.EV6.Dominio.GestaoOrcamentaria.Interfaces;
using Portal.EV6.Infra.Data;

namespace Portal.EV6.Infra.GestaoOrcamentaria.Repositorios
{
    public class AtividadeRepositorio : IAtividadeRepositorio
    {
        private readonly PortalEV6ContextGestaoOrcamentaria _context;

        public AtividadeRepositorio(PortalEV6ContextGestaoOrcamentaria context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Atividade>> ObterTodosAsync()
        {
            return await _context.Set<Atividade>()
                .Include(a => a.Elementos)
                    .ThenInclude(e => e.Itens)
                .ToListAsync();
        }

        public async Task<Atividade?> ObterPorIdAsync(int id)
        {
            return await _context.Set<Atividade>()
                .Include(a => a.Elementos)
                    .ThenInclude(e => e.Itens)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Atividade> AdicionarAsync(Atividade atividade)
        {
            _context.Set<Atividade>().Add(atividade);
            Console.WriteLine(_context.ChangeTracker.DebugView.ShortView);
            await _context.SaveChangesAsync();
            return atividade;
        }

        public async Task<Atividade> AtualizarAsync(Atividade atividade)
        {
            _context.Set<Atividade>().Update(atividade);
            await _context.SaveChangesAsync();
            return atividade;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var atividade = await ObterPorIdAsync(id);
            if (atividade == null)
                return false;

            _context.Set<Atividade>().Remove(atividade);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            return await _context.Set<Atividade>().AnyAsync(a => a.Id == id);
        }
    }
}
