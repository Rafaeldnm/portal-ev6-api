using AutoMapper;
using Portal.EV6.DataTransfer.GestaoInvestimentos;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Profiles
{
    public class GestaoInvestimentosProfile : Profile
    {
        public GestaoInvestimentosProfile()
        {
            // Mapeamentos de Categoria
            CreateMap<CategoriaRequestDto, Categoria>();
            
            CreateMap<Categoria, CategoriaResponseDto>();
            
            CreateMap<CategoriaUpdateDto, Categoria>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Mapeamentos de Investimento
            CreateMap<InvestimentoRequestDto, Investimento>();
            
            CreateMap<Investimento, InvestimentoResponseDto>()
                .ForMember(dest => dest.CategoriaNome, 
                    opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nome : string.Empty));
            
            CreateMap<InvestimentoUpdateDto, Investimento>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
