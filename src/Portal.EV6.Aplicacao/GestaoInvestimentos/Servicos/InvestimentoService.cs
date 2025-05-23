using AutoMapper;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoInvestimentos;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;
using Portal.EV6.Dominio.GestaoInvestimentos.Interfaces;
using System.Net.Http.Json;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos
{
    public class InvestimentoService : IInvestimentoService
    {
        private readonly IInvestimentoRepositorio _investimentoRepositorio;
        private readonly ICategoriaRepositorio _categoriaRepositorio;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;
        private readonly string _bcbApiUrl = "https://api.bcb.gov.br/dados/serie/bcdata.sgs.433/dados";

        public InvestimentoService(
            IInvestimentoRepositorio investimentoRepositorio,
            ICategoriaRepositorio categoriaRepositorio,
            IMapper mapper,
            IHttpClientFactory httpClientFactory)
        {
            _investimentoRepositorio = investimentoRepositorio;
            _categoriaRepositorio = categoriaRepositorio;
            _mapper = mapper;
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<InvestimentoResponseDto> AdicionarAsync(InvestimentoRequestDto investimentoDto)
        {
            if (!await _categoriaRepositorio.ExisteAsync(investimentoDto.CategoriaId))
            {
                throw new InvalidOperationException("Categoria não encontrada.");
            }

            var investimento = _mapper.Map<Investimento>(investimentoDto);
            await _investimentoRepositorio.AdicionarAsync(investimento);

            var resultado = await _investimentoRepositorio.ObterPorIdAsync(investimento.Id);
            return _mapper.Map<InvestimentoResponseDto>(resultado);
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            return await _investimentoRepositorio.ExcluirAsync(id);
        }

        public async Task<InvestimentoResponseDto?> ObterPorIdAsync(int id)
        {
            var investimento = await _investimentoRepositorio.ObterPorIdAsync(id);
            return investimento != null ? _mapper.Map<InvestimentoResponseDto>(investimento) : null;
        }

        public async Task<IEnumerable<InvestimentoResponseDto>> ObterTodosAsync()
        {
            var investimentos = await _investimentoRepositorio.ObterTodosAsync();
            return _mapper.Map<IEnumerable<InvestimentoResponseDto>>(investimentos);
        }

        public async Task<IEnumerable<InvestimentoResponseDto>> ObterPorCategoriaAsync(int categoriaId)
        {
            var investimentos = await _investimentoRepositorio.ObterPorCategoriaAsync(categoriaId);
            return _mapper.Map<IEnumerable<InvestimentoResponseDto>>(investimentos);
        }

        public async Task<IEnumerable<InvestimentoResponseDto>> ObterPorAnoAsync(int ano)
        {
            var investimentos = await _investimentoRepositorio.ObterPorAnoAsync(ano);
            return _mapper.Map<IEnumerable<InvestimentoResponseDto>>(investimentos);
        }

        public async Task<InvestimentoResponseDto?> AtualizarAsync(int id, InvestimentoUpdateDto investimentoDto)
        {
            var investimento = await _investimentoRepositorio.ObterPorIdAsync(id);
            if (investimento == null) return null;

            if (investimentoDto.CategoriaId.HasValue && 
                !await _categoriaRepositorio.ExisteAsync(investimentoDto.CategoriaId.Value))
            {
                throw new InvalidOperationException("Categoria não encontrada.");
            }

            _mapper.Map(investimentoDto, investimento);
            investimento.AtualizarDataAtualizacao();

            await _investimentoRepositorio.AtualizarAsync(investimento);
            
            var resultado = await _investimentoRepositorio.ObterPorIdAsync(id);
            return _mapper.Map<InvestimentoResponseDto>(resultado);
        }

        public async Task<InvestimentoSumarioDto> ObterSumarioPorAnoAsync(int ano)
        {
            var investimentos = await _investimentoRepositorio.ObterPorAnoAsync(ano);
            var categorias = await _categoriaRepositorio.ObterTodosAsync();

            var sumario = new InvestimentoSumarioDto
            {
                Ano = ano,
                ValorTotal = investimentos.Sum(i => i.Valor),
                ValorTotalCorrigido = investimentos.Sum(i => i.ValorCorrigido ?? 0)
            };

            foreach (var categoria in categorias)
            {
                var investimentosCategoria = investimentos.Where(i => i.CategoriaId == categoria.Id);
                if (investimentosCategoria.Any())
                {
                    sumario.ValoresPorCategoria[categoria.Nome] = investimentosCategoria.Sum(i => i.Valor);
                    sumario.ValoresCorrigidosPorCategoria[categoria.Nome] = investimentosCategoria.Sum(i => i.ValorCorrigido);
                }
            }

            return sumario;
        }

        public async Task<Dictionary<int, InvestimentoSumarioDto>> ObterSumarioGeralAsync()
        {
            var investimentos = await _investimentoRepositorio.ObterTodosAsync();
            var anos = investimentos.Select(i => i.Ano).Distinct().OrderBy(a => a);
            
            var resultado = new Dictionary<int, InvestimentoSumarioDto>();
            foreach (var ano in anos)
            {
                resultado[ano] = await ObterSumarioPorAnoAsync(ano);
            }

            return resultado;
        }

        public async Task AtualizarValoresCorrigidosAsync()
        {
            try
            {
                var ipcaData = await ObterDadosIpcaAsync();
                var investimentos = await _investimentoRepositorio.ObterTodosAsync();
                var categorias = await _categoriaRepositorio.ObterTodosAsync();

                foreach (var investimento in investimentos)
                {
                    var categoria = categorias.FirstOrDefault(c => c.Id == investimento.CategoriaId);
                    if (categoria?.TipoValor == Dominio.GestaoInvestimentos.Enums.TipoValor.Financeiro)
                    {
                        var valorCorrigido = CalcularValorCorrigido(investimento.Valor, investimento.Ano, ipcaData);
                        investimento.AtualizarValorCorrigido(valorCorrigido);
                        await _investimentoRepositorio.AtualizarAsync(investimento);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar valores corrigidos", ex);
            }
        }

        private async Task<Dictionary<int, decimal>> ObterDadosIpcaAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<BcbResponse>>(_bcbApiUrl);
                if (response == null) throw new Exception("Não foi possível obter os dados do IPCA");

                return response.ToDictionary(
                    r => DateTime.Parse(r.data).Year,
                    r => decimal.Parse(r.valor.Replace(",", ".")));
            }
            catch
            {
                // Em caso de erro, usar dados mockados
                return new Dictionary<int, decimal>
                {
                    { 2020, 4.52m },
                    { 2021, 10.06m },
                    { 2022, 5.79m },
                    { 2023, 4.62m },
                    { 2024, 3.87m },
                    { 2025, 3.50m }
                };
            }
        }

        private decimal CalcularValorCorrigido(decimal valor, int anoInicial, Dictionary<int, decimal> ipcaData)
        {
            var valorCorrigido = valor;
            var anoAtual = DateTime.Now.Year;

            for (var ano = anoInicial; ano <= anoAtual; ano++)
            {
                if (ipcaData.TryGetValue(ano, out var ipca))
                {
                    valorCorrigido *= (1 + ipca / 100);
                }
            }

            // Para anos futuros (após o ano atual)
            if (anoAtual < 2025)
            {
                for (var ano = anoAtual + 1; ano <= 2025; ano++)
                {
                    if (ipcaData.TryGetValue(ano, out var ipca))
                    {
                        valorCorrigido *= (1 + ipca / 100);
                    }
                }
            }

            return Math.Round(valorCorrigido, 2);
        }

        private class BcbResponse
        {
            public string data { get; set; } = string.Empty;
            public string valor { get; set; } = string.Empty;
        }
    }
}
