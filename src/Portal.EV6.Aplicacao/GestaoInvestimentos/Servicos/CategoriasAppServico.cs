using AutoMapper;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Requests;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Responses;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;
using Portal.EV6.Dominio.GestaoInvestimentos.Interfaces;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos
{
    public class CategoriasAppServico : ICategoriasAppServico
    {
        private readonly ICategoriaRepositorio categoriasRepositorio;
        private readonly IMapper mapper;

        public CategoriasAppServico(ICategoriaRepositorio categoriaRepositorio, IMapper mapper)
        {
            categoriasRepositorio = categoriaRepositorio;
            this.mapper = mapper;
        }

        public async Task<CategoriaResponse> AdicionarAsync(CategoriaInserirRequest request)
        {
            try
            {
                if (await categoriasRepositorio.ExisteNomeAsync(request.Nome))
                {
                    throw new InvalidOperationException("Já existe uma categoria com este nome.");
                }

                var categoria = mapper.Map<Categoria>(request);

                await categoriasRepositorio.AdicionarAsync(categoria);

                var response = mapper.Map<CategoriaResponse>(categoria);

                return response;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var categoria = await categoriasRepositorio.ObterPorIdAsync(id);
            if (categoria == null) return false;

            if (categoria.Investimentos.Any())
            {
                throw new InvalidOperationException("Não é possível excluir uma categoria que possui investimentos.");
            }

            return await categoriasRepositorio.ExcluirAsync(id);
        }

        public async Task<CategoriaResponse?> ObterPorIdAsync(int id)
        {
            var categoria = await categoriasRepositorio.ObterPorIdAsync(id);
            return categoria != null ? mapper.Map<CategoriaResponse>(categoria) : null;
        }

        public async Task<IEnumerable<CategoriaResponse>> ObterTodasAsync()
        {
            var categorias = await categoriasRepositorio.ObterTodosAsync();
            return mapper.Map<IEnumerable<CategoriaResponse>>(categorias);
        }

        public async Task<CategoriaResponse?> AtualizarAsync(int id, CategoriaEditarRequest request)
        {
            var categoria = await categoriasRepositorio.ObterPorIdAsync(id);
            if (categoria == null) return null;

            if (request.Nome != null && 
                request.Nome != categoria.Nome && 
                await categoriasRepositorio.ExisteNomeAsync(request.Nome))
            {
                throw new InvalidOperationException("Já existe uma categoria com este nome.");
            }

            mapper.Map(request, categoria);
            categoria.AtualizarDataAtualizacao();

            await categoriasRepositorio.AtualizarAsync(categoria);
            return mapper.Map<CategoriaResponse>(categoria);
        }
    }
}
