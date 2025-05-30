using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.EV6.Aplicacao.Autenticacoes.Servicos.Interfaces;
using Portal.EV6.DataTransfer.Autenticacao;
using System.Security.Claims;

namespace Portal.EV6.API.Controllers
{
    [ApiController]
    [Route("api/autenticacao")]
    public class AutenticacaoController : ControllerBase
    {
        private readonly IAutenticacaoService _autenticacaoService;

        public AutenticacaoController(IAutenticacaoService autenticacaoService)
        {
            _autenticacaoService = autenticacaoService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<UsuarioResponseDto>> Login([FromBody] LoginRequestDto loginDto)
        {
            try
            {
                var resultado = await _autenticacaoService.LoginAsync(loginDto);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost("registro")]
        [AllowAnonymous]
        public async Task<ActionResult<UsuarioResponseDto>> Registro([FromBody] RegistroRequestDto registroDto)
        {
            try
            {
                var resultado = await _autenticacaoService.RegistrarAsync(registroDto);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("usuario-atual")]
        [Authorize]
        public async Task<ActionResult<UsuarioResponseDto>> ObterUsuarioAtual()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var userInt))
                {
                    return Unauthorized();
                }

                var resultado = await _autenticacaoService.ObterUsuarioAtualAsync(userInt);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("perfil")]
        [Authorize]
        public async Task<ActionResult<UsuarioResponseDto>> AtualizarPerfil([FromBody] AtualizarPerfilRequestDto perfilDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var userInt))
                {
                    return Unauthorized();
                }

                var resultado = await _autenticacaoService.AtualizarPerfilAsync(userInt, perfilDto);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("senha")]
        [Authorize]
        public async Task<ActionResult> AtualizarSenha([FromBody] AtualizarSenhaRequestDto senhaDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out var userInt))
                {
                    return Unauthorized();
                }

                var sucesso = await _autenticacaoService.AtualizarSenhaAsync(userInt, senhaDto);
                if (!sucesso)
                {
                    return BadRequest(new { mensagem = "Falha ao atualizar senha" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
