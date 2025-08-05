using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Portal.EV6.Aplicacao.GestaoOrcamentaria.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Requests;
using Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Responses;

namespace Portal.EV6.API.Controllers.GestaoOrcamentaria
{
    [ApiController]
    [Route("api/[controller]")]
    public class AtividadesController : ControllerBase
    {
        private readonly IAtividadeService _atividadeService;

        public AtividadesController(IAtividadeService atividadeService)
        {
            _atividadeService = atividadeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AtividadeResponse>>> GetAll()
        {
            var atividades = await _atividadeService.ObterTodosAsync();
            return Ok(atividades);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AtividadeResponse>> Recuperar(int id)
        {
            var atividade = await _atividadeService.ObterPorIdAsync(id);
            if (atividade == null)
                return NotFound();

            return Ok(atividade);
        }

        [HttpPost]
        public async Task<ActionResult<AtividadeResponse>> Create([FromBody] CriarAtividadeRequest request)
        {
            var atividadeCriada = await _atividadeService.AdicionarAsync(request);
            return CreatedAtAction(nameof(Recuperar), new { id = atividadeCriada.Id }, atividadeCriada);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AtividadeResponse>> Update(int id, [FromBody] AtualizarAtividadeRequest request)
        {
            if (id != request.Id)
                return BadRequest("ID do recurso não corresponde ao ID da rota.");

            var atividadeAtualizada = await _atividadeService.AtualizarAsync(request);
            if (atividadeAtualizada == null)
                return NotFound();

            return Ok(atividadeAtualizada);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var sucesso = await _atividadeService.ExcluirAsync(id);
            if (!sucesso)
                return NotFound();

            return NoContent();
        }
    }
}
