using Portal.EV6.DataTransfer.GestaoInvestimentos;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaResponseDto>> ObterTodasAsync();
        Task<CategoriaResponseDto?> ObterPorIdAsync(int id);
        Task<CategoriaResponseDto> AdicionarAsync(CategoriaRequestDto categoriaDto);
        Task<CategoriaResponseDto?> AtualizarAsync(int id, CategoriaUpdateDto categoriaDto);
        Task<bool> ExcluirAsync(int id);
    }
}
