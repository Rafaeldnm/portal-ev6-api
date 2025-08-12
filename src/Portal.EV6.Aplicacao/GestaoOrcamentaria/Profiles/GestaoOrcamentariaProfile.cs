using AutoMapper;
using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;
using Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Requests;
using Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Responses;

namespace Portal.EV6.Aplicacao.GestaoOrcamentaria.Profiles
{
    public class GestaoOrcamentariaProfile : Profile
    {
        public GestaoOrcamentariaProfile()
        {
            CreateMap<Atividade, AtividadeResponse>();
            CreateMap<CriarAtividadeRequest, Atividade>();
            CreateMap<AtualizarAtividadeRequest, Atividade>();
            CreateMap<Atividade, AtualizarAtividadeRequest>();

            CreateMap<ElementoRequest, Elemento>();
            CreateMap<Elemento, ElementoResponse>()
                .ForMember(dest => dest.Itens, opt => opt.MapFrom(src =>
                    src.Itens.OrderBy(i => i.Id)
                ));

            CreateMap<ItemRequest, Item>();
            CreateMap<Item, ItemResponse>();

            CreateMap<ValorRequest, Valor>();
        }
    }
}
