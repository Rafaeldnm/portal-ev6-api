using AutoMapper;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoInvestimentos;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;
using Portal.EV6.Dominio.GestaoInvestimentos.Interfaces;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepositorio _categoriaRepositorio;
        private readonly IMapper _mapper;

        public CategoriaService(ICategoriaRepositorio categoriaRepositorio, IMapper mapper)
        {
            _categoriaRepositorio = categoriaRepositorio;
            _mapper = mapper;
        }

        public async Task<CategoriaResponseDto> AdicionarAsync(CategoriaRequestDto categoriaDto)
        {
            if (await _categoriaRepositorio.ExisteNomeAsync(categoriaDto.Nome))
            {
                throw new InvalidOperationException("Já existe uma categoria com este nome.");
            }

            var categoria = _mapper.Map<Categoria>(categoriaDto);
            await _categoriaRepositorio.AdicionarAsync(categoria);

            return _mapper.Map<CategoriaResponseDto>(categoria);
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var categoria = await _categoriaRepositorio.ObterPorIdAsync(id);
            if (categoria == null) return false;

            if (categoria.Investimentos.Any())
            {
                throw new InvalidOperationException("Não é possível excluir uma categoria que possui investimentos.");
            }

            return await _categoriaRepositorio.ExcluirAsync(id);
        }

        public async Task<CategoriaResponseDto?> ObterPorIdAsync(int id)
        {
            var categoria = await _categoriaRepositorio.ObterPorIdAsync(id);
            return categoria != null ? _mapper.Map<CategoriaResponseDto>(categoria) : null;
        }

        public async Task<IEnumerable<CategoriaResponseDto>> ObterTodasAsync()
        {
            var categorias = await _categoriaRepositorio.ObterTodosAsync();
            return _mapper.Map<IEnumerable<CategoriaResponseDto>>(categorias);
        }

        public async Task<CategoriaResponseDto?> AtualizarAsync(int id, CategoriaUpdateDto categoriaDto)
        {
            var categoria = await _categoriaRepositorio.ObterPorIdAsync(id);
            if (categoria == null) return null;

            if (categoriaDto.Nome != null && 
                categoriaDto.Nome != categoria.Nome && 
                await _categoriaRepositorio.ExisteNomeAsync(categoriaDto.Nome))
            {
                throw new InvalidOperationException("Já existe uma categoria com este nome.");
            }

            _mapper.Map(categoriaDto, categoria);
            categoria.AtualizarDataAtualizacao();

            await _categoriaRepositorio.AtualizarAsync(categoria);
            return _mapper.Map<CategoriaResponseDto>(categoria);
        }
    }
}
