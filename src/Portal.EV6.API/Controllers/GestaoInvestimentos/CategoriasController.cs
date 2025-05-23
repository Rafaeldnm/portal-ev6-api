using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoInvestimentos;

namespace Portal.EV6.API.Controllers.GestaoInvestimentos
{
    [ApiController]
    [Route("api/gestao-investimentos/categorias")]
    [Authorize]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> ObterTodas()
        {
            try
            {
                var categorias = await _categoriaService.ObterTodasAsync();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaResponseDto>> ObterPorId(int id)
        {
            try
            {
                var categoria = await _categoriaService.ObterPorIdAsync(id);
                if (categoria == null) return NotFound();
                return Ok(categoria);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaResponseDto>> Adicionar(CategoriaRequestDto categoriaDto)
        {
            try
            {
                var categoria = await _categoriaService.AdicionarAsync(categoriaDto);
                return CreatedAtAction(nameof(ObterPorId), new { id = categoria.Id }, categoria);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CategoriaResponseDto>> Atualizar(int id, CategoriaUpdateDto categoriaDto)
        {
            try
            {
                var categoria = await _categoriaService.AtualizarAsync(id, categoriaDto);
                if (categoria == null) return NotFound();
                return Ok(categoria);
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
                var resultado = await _categoriaService.ExcluirAsync(id);
                if (!resultado) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
