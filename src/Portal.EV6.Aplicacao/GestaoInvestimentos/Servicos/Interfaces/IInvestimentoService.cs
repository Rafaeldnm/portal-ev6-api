using Portal.EV6.DataTransfer.GestaoInvestimentos;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces
{
    public interface IInvestimentoService
    {
        Task<IEnumerable<InvestimentoResponseDto>> ObterTodosAsync();
        Task<IEnumerable<InvestimentoResponseDto>> ObterPorCategoriaAsync(int categoriaId);
        Task<InvestimentoResponseDto?> ObterPorIdAsync(int id);
        Task<InvestimentoResponseDto> AdicionarAsync(InvestimentoRequestDto investimentoDto);
        Task<InvestimentoResponseDto?> AtualizarAsync(int id, InvestimentoUpdateDto investimentoDto);
        Task<bool> ExcluirAsync(int id);
        Task<IEnumerable<InvestimentoResponseDto>> ObterPorAnoAsync(int ano);
        Task<InvestimentoSumarioDto> ObterSumarioPorAnoAsync(int ano);
        Task<Dictionary<int, InvestimentoSumarioDto>> ObterSumarioGeralAsync();
        Task AtualizarValoresCorrigidosAsync();
    }
}
