using AutoMapper;
using Portal.EV6.Dominio.Entidades;
using Portal.EV6.DataTransfer.Autenticacao;

namespace Portal.EV6.Aplicacao.Autenticacoes.Profiles
{
    public class AutenticacoesProfile : Profile
    {
        public AutenticacoesProfile()
        {
            CreateMap<Usuario, UsuarioResponseDto>();
            CreateMap<RegistroRequestDto, Usuario>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DataCriacao, opt => opt.Ignore())
                .ForMember(dest => dest.DataAtualizacao, opt => opt.Ignore());
        }
    }
}
