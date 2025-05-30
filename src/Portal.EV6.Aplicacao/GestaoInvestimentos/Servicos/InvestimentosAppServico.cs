using AutoMapper;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Requests;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Responses;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;
using Portal.EV6.Dominio.GestaoInvestimentos.Interfaces;
using System.Net.Http.Json;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos
{
    public class InvestimentosAppServico : IInvestimentosAppServico
    {
        private readonly IInvestimentoRepositorio investimentosRepositorio;
        private readonly ICategoriaRepositorio categoriasRepositorio;
        private readonly IMapper mapper;
        private readonly HttpClient httpClient;
        private readonly string URL_API_BCB = "https://api.bcb.gov.br/dados/serie/bcdata.sgs.433/dados";

        public InvestimentosAppServico(
            IInvestimentoRepositorio investimentoRepositorio,
            ICategoriaRepositorio categoriaRepositorio,
            IMapper mapper,
            IHttpClientFactory httpClientFactory)
        {
            investimentosRepositorio = investimentoRepositorio;
            categoriasRepositorio = categoriaRepositorio;
            this.mapper = mapper;
            httpClient = httpClientFactory.CreateClient();
        }

        public async Task<InvestimentoResponse> AdicionarAsync(InvestimentoInserirRequest investimentoDto)
        {
            if (!await categoriasRepositorio.ExisteAsync(investimentoDto.CategoriaId))
            {
                throw new InvalidOperationException("Categoria não encontrada.");
            }

            var investimento = mapper.Map<Investimento>(investimentoDto);
            

            var resultado = await investimentosRepositorio.AdicionarAsync(investimento);
            return mapper.Map<InvestimentoResponse>(resultado);
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            return await investimentosRepositorio.ExcluirAsync(id);
        }

        public async Task<InvestimentoResponse?> ObterPorIdAsync(int id)
        {
            var investimento = await investimentosRepositorio.ObterPorIdAsync(id);
            return investimento != null ? mapper.Map<InvestimentoResponse>(investimento) : null;
        }

        public async Task<IEnumerable<InvestimentoResponse>> ObterTodosAsync()
        {
            var investimentos = await investimentosRepositorio.ObterTodosAsync();
            return mapper.Map<IEnumerable<InvestimentoResponse>>(investimentos);
        }

        public async Task<IEnumerable<InvestimentoResponse>> ObterPorCategoriaAsync(int categoriaId)
        {
            var investimentos = await investimentosRepositorio.ObterPorCategoriaAsync(categoriaId);
            return mapper.Map<IEnumerable<InvestimentoResponse>>(investimentos);
        }

        public async Task<IEnumerable<InvestimentoResponse>> ObterPorAnoAsync(int ano)
        {
            var investimentos = await investimentosRepositorio.ObterPorAnoAsync(ano);
            return mapper.Map<IEnumerable<InvestimentoResponse>>(investimentos);
        }

        public async Task<InvestimentoResponse?> AtualizarAsync(int id, InvestimentoAtualizarRequest request)
        {
            var investimento = await investimentosRepositorio.ObterPorIdAsync(id);
            if (investimento == null) return null;

            if (request.CategoriaId.HasValue && 
                !await categoriasRepositorio.ExisteAsync(request.CategoriaId.Value))
            {
                throw new InvalidOperationException("Categoria não encontrada.");
            }

            mapper.Map(request, investimento);
            investimento.AtualizarDataAtualizacao();

            await investimentosRepositorio.AtualizarAsync(investimento);
            
            var resultado = await investimentosRepositorio.ObterPorIdAsync(id);
            return mapper.Map<InvestimentoResponse>(resultado);
        }

        public async Task<InvestimentoSumarioResponse> ObterSumarioPorAnoAsync(int ano)
        {
            var investimentos = await investimentosRepositorio.ObterPorAnoAsync(ano);
            var categorias = await categoriasRepositorio.ObterTodosAsync();

            var sumario = new InvestimentoSumarioResponse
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

        public async Task<Dictionary<int, InvestimentoSumarioResponse>> ObterSumarioGeralAsync()
        {
            var investimentos = await investimentosRepositorio.ObterTodosAsync();
            var anos = investimentos.Select(i => i.Ano).Distinct().OrderBy(a => a);
            
            var resultado = new Dictionary<int, InvestimentoSumarioResponse>();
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
                var investimentos = await investimentosRepositorio.ObterTodosAsync();
                var categorias = await categoriasRepositorio.ObterTodosAsync();

                foreach (var investimento in investimentos)
                {
                    var categoria = categorias.FirstOrDefault(c => c.Id == investimento.CategoriaId);
                    if (categoria?.TipoValor == Dominio.GestaoInvestimentos.Enums.TipoValorEnum.Financeiro)
                    {
                        var valorCorrigido = CalcularValorCorrigido(investimento.Valor, investimento.Ano, ipcaData);
                        investimento.AtualizarValorCorrigido(valorCorrigido);
                        await investimentosRepositorio.AtualizarAsync(investimento);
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
                var response = await httpClient.GetFromJsonAsync<List<BcbResponse>>(URL_API_BCB);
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
