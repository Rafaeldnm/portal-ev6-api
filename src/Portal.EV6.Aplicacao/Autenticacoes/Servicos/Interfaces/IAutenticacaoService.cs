using Portal.EV6.DataTransfer.Autenticacao;

namespace Portal.EV6.Aplicacao.Autenticacoes.Servicos.Interfaces
{
    public interface IAutenticacaoService
    {
        Task<UsuarioResponseDto> LoginAsync(LoginRequestDto loginDto);
        Task<UsuarioResponseDto> RegistrarAsync(RegistroRequestDto registroDto);
        Task<UsuarioResponseDto> ObterUsuarioAtualAsync(int userId);
        Task<UsuarioResponseDto> AtualizarPerfilAsync(int userId, AtualizarPerfilRequestDto perfilDto);
        Task<bool> AtualizarSenhaAsync(int userId, AtualizarSenhaRequestDto senhaDto);
    }
}
