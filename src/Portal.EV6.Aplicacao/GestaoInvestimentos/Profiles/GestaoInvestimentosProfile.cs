using AutoMapper;
using Portal.EV6.DataTransfer.GestaoInvestimentos;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Requests;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Categorias.Responses;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Requests;
using Portal.EV6.DataTransfer.GestaoInvestimentos.Investimentos.Responses;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;

namespace Portal.EV6.Aplicacao.GestaoInvestimentos.Profiles
{
    public class GestaoInvestimentosProfile : Profile
    {
        public GestaoInvestimentosProfile()
        {
            // Mapeamentos de Categoria
            CreateMap<CategoriaInserirRequest, Categoria>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null && !(srcMember is string str && string.IsNullOrEmpty(str))));
            
            CreateMap<Categoria, CategoriaResponse>();
            
            CreateMap<CategoriaEditarRequest, Categoria>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Mapeamentos de Investimento
            CreateMap<InvestimentoInserirRequest, Investimento>();
            
            CreateMap<Investimento, InvestimentoResponse>()
                .ForMember(dest => dest.CategoriaNome, 
                    opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nome : string.Empty));
            
            CreateMap<InvestimentoAtualizarRequest, Investimento>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
