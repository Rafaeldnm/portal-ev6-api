using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoInvestimentos;

namespace Portal.EV6.API.Controllers.GestaoInvestimentos
{
    [ApiController]
    [Route("api/gestao-investimentos/investimentos")]
    [Authorize]
    public class InvestimentosController : ControllerBase
    {
        private readonly IInvestimentoService _investimentoService;

        public InvestimentosController(IInvestimentoService investimentoService)
        {
            _investimentoService = investimentoService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvestimentoResponseDto>>> ObterTodos()
        {
            try
            {
                var investimentos = await _investimentoService.ObterTodosAsync();
                return Ok(investimentos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InvestimentoResponseDto>> ObterPorId(int id)
        {
            try
            {
                var investimento = await _investimentoService.ObterPorIdAsync(id);
                if (investimento == null) return NotFound();
                return Ok(investimento);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("categoria/{categoriaId}")]
        public async Task<ActionResult<IEnumerable<InvestimentoResponseDto>>> ObterPorCategoria(int categoriaId)
        {
            try
            {
                var investimentos = await _investimentoService.ObterPorCategoriaAsync(categoriaId);
                return Ok(investimentos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("ano/{ano}")]
        public async Task<ActionResult<IEnumerable<InvestimentoResponseDto>>> ObterPorAno(int ano)
        {
            try
            {
                var investimentos = await _investimentoService.ObterPorAnoAsync(ano);
                return Ok(investimentos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("sumario/ano/{ano}")]
        public async Task<ActionResult<InvestimentoSumarioDto>> ObterSumarioPorAno(int ano)
        {
            try
            {
                var sumario = await _investimentoService.ObterSumarioPorAnoAsync(ano);
                return Ok(sumario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("sumario/geral")]
        public async Task<ActionResult<Dictionary<int, InvestimentoSumarioDto>>> ObterSumarioGeral()
        {
            try
            {
                var sumario = await _investimentoService.ObterSumarioGeralAsync();
                return Ok(sumario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<InvestimentoResponseDto>> Adicionar(InvestimentoRequestDto investimentoDto)
        {
            try
            {
                var investimento = await _investimentoService.AdicionarAsync(investimentoDto);
                return CreatedAtAction(nameof(ObterPorId), new { id = investimento.Id }, investimento);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InvestimentoResponseDto>> Atualizar(int id, InvestimentoUpdateDto investimentoDto)
        {
            try
            {
                var investimento = await _investimentoService.AtualizarAsync(id, investimentoDto);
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
                var resultado = await _investimentoService.ExcluirAsync(id);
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
                await _investimentoService.AtualizarValoresCorrigidosAsync();
                return Ok(new { mensagem = "Valores corrigidos atualizados com sucesso" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
