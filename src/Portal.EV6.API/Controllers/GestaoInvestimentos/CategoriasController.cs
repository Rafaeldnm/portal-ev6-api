using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.EV6.Aplicacao.GestaoInvestimentos.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Requests;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Responses;

namespace Portal.EV6.API.Controllers.GestaoInvestimentos
{
    [ApiController]
    [Route("api/gestao-investimentos/categorias")]
    [Authorize]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriasAppServico categoriasAppServico;

        public CategoriasController(ICategoriasAppServico categoriaService)
        {
            categoriasAppServico = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaResponse>>> ObterTodas()
        {
            try
            {
                var categorias = await categoriasAppServico.ObterTodasAsync();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaResponse>> ObterPorId(int id)
        {
            try
            {
                var categoria = await categoriasAppServico.ObterPorIdAsync(id);
                if (categoria == null) return NotFound();
                return Ok(categoria);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaResponse>> Adicionar([FromBody] CategoriaInserirRequest request)
        {
            var categoria = await categoriasAppServico.AdicionarAsync(request);

            return Ok(categoria);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<CategoriaResponse>> Atualizar(int id, CategoriaEditarRequest request)
        {
            try
            {
                var categoria = await categoriasAppServico.AtualizarAsync(id, request);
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
                var resultado = await categoriasAppServico.ExcluirAsync(id);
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
