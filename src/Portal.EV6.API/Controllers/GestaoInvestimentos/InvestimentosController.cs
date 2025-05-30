using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoInvestimentos;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Requests;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Responses;

namespace Portal.EV6.API.Controllers.GestaoInvestimentos
{
    [ApiController]
    [Route("api/gestao-investimentos/investimentos")]
    [Authorize]
    public class InvestimentosController : ControllerBase
    {
        private readonly IInvestimentosAppServico investimentosAppServico;

        public InvestimentosController(IInvestimentosAppServico investimentosAppServico)
        {
            this.investimentosAppServico = investimentosAppServico;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvestimentoResponse>>> ObterTodos()
        {
            try
            {
                var investimentos = await investimentosAppServico.ObterTodosAsync();
                return Ok(investimentos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InvestimentoResponse>> ObterPorId(int id)
        {
            try
            {
                var investimento = await investimentosAppServico.ObterPorIdAsync(id);
                if (investimento == null) return NotFound();
                return Ok(investimento);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("categoria/{categoriaId}")]
        public async Task<ActionResult<IEnumerable<InvestimentoResponse>>> ObterPorCategoria(int categoriaId)
        {
            try
            {
                var investimentos = await investimentosAppServico.ObterPorCategoriaAsync(categoriaId);
                return Ok(investimentos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("ano/{ano}")]
        public async Task<ActionResult<IEnumerable<InvestimentoResponse>>> ObterPorAno(int ano)
        {
            try
            {
                var investimentos = await investimentosAppServico.ObterPorAnoAsync(ano);
                return Ok(investimentos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("sumario/ano/{ano}")]
        public async Task<ActionResult<InvestimentoSumarioResponse>> ObterSumarioPorAno(int ano)
        {
            try
            {
                var sumario = await investimentosAppServico.ObterSumarioPorAnoAsync(ano);
                return Ok(sumario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("sumario/geral")]
        public async Task<ActionResult<Dictionary<int, InvestimentoSumarioResponse>>> ObterSumarioGeral()
        {
            try
            {
                var sumario = await investimentosAppServico.ObterSumarioGeralAsync();
                return Ok(sumario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<InvestimentoResponse>> Adicionar(InvestimentoInserirRequest request)
        {
            try
            {
                var investimento = await investimentosAppServico.AdicionarAsync(request);
                return CreatedAtAction(nameof(ObterPorId), new { id = investimento.Id }, investimento);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InvestimentoResponse>> Atualizar(int id, InvestimentoAtualizarRequest request)
        {
            try
            {
                var investimento = await investimentosAppServico.AtualizarAsync(id, request);
                if (investimento == null) return NotFound();
                return Ok(investimento);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Excluir(int id)
        {
            try
            {
                var resultado = await investimentosAppServico.ExcluirAsync(id);
                if (!resultado) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost("atualizar-valores-corrigidos")]
        public async Task<ActionResult> AtualizarValoresCorrigidos()
        {
            try
            {
                await investimentosAppServico.AtualizarValoresCorrigidosAsync();
                return Ok(new { mensagem = "Valores corrigidos atualizados com sucesso" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
