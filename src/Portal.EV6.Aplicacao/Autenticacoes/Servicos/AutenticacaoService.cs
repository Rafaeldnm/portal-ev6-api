using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Portal.EV6.Aplicacao.Autenticacoes.Servicos.Interfaces;
using Portal.EV6.DataTransfer.Autenticacao;
using Portal.EV6.Dominio.Entidades;
using Portal.EV6.Dominio.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace Portal.EV6.Aplicacao.Autenticacoes.Servicos
{
    public class AutenticacaoService : IAutenticacaoService
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AutenticacaoService(
            IUsuarioRepositorio usuarioRepositorio,
            IMapper mapper,
            IConfiguration configuration)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<UsuarioResponseDto> LoginAsync(LoginRequestDto loginDto)
        {
            var usuario = await _usuarioRepositorio.ObterPorEmailAsync(loginDto.Email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(loginDto.Senha, usuario.Senha))
            {
                throw new Exception("Email ou senha inválidos");
            }

            var usuarioResponse = _mapper.Map<UsuarioResponseDto>(usuario);
            usuarioResponse.Token = GerarToken(usuario);

            return usuarioResponse;
        }

        public async Task<UsuarioResponseDto> RegistrarAsync(RegistroRequestDto registroDto)
        {
            if (registroDto.Senha != registroDto.ConfirmarSenha)
            {
                throw new Exception("As senhas não conferem");
            }

            if (await _usuarioRepositorio.ExisteEmailAsync(registroDto.Email))
            {
                throw new Exception("Email já cadastrado");
            }

            var usuario = _mapper.Map<Usuario>(registroDto);
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(registroDto.Senha);
            usuario.Perfil = "user"; // Perfil padrão para novos usuários

            await _usuarioRepositorio.AdicionarAsync(usuario);

            var usuarioResponse = _mapper.Map<UsuarioResponseDto>(usuario);
            usuarioResponse.Token = GerarToken(usuario);

            return usuarioResponse;
        }

        public async Task<UsuarioResponseDto> ObterUsuarioAtualAsync(int userId)
        {
            var usuario = await _usuarioRepositorio.ObterPorIdAsync(userId);
            if (usuario == null)
            {
                throw new Exception("Usuário não encontrado");
            }

            return _mapper.Map<UsuarioResponseDto>(usuario);
        }

        public async Task<UsuarioResponseDto> AtualizarPerfilAsync(int userId, AtualizarPerfilRequestDto perfilDto)
        {
            var usuario = await _usuarioRepositorio.ObterPorIdAsync(userId);
            if (usuario == null)
            {
                throw new Exception("Usuário não encontrado");
            }

            usuario.Nome = perfilDto.Nome;
            await _usuarioRepositorio.AtualizarAsync(usuario);

            return _mapper.Map<UsuarioResponseDto>(usuario);
        }

        public async Task<bool> AtualizarSenhaAsync(int userId, AtualizarSenhaRequestDto senhaDto)
        {
            var usuario = await _usuarioRepositorio.ObterPorIdAsync(userId);
            if (usuario == null)
            {
                throw new Exception("Usuário não encontrado");
            }

            if (!BCrypt.Net.BCrypt.Verify(senhaDto.SenhaAtual, usuario.Senha))
            {
                throw new Exception("Senha atual incorreta");
            }

            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(senhaDto.NovaSenha);
            await _usuarioRepositorio.AtualizarAsync(usuario);

            return true;
        }

        private string GerarToken(Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Secret"] ?? throw new Exception("JWT Secret não configurado"));
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Email, usuario.Email),
                    new Claim(ClaimTypes.Name, usuario.Nome),
                    new Claim(ClaimTypes.Role, usuario.Perfil)
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
