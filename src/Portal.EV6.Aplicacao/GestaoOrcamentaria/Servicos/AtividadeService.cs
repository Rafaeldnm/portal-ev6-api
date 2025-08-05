using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Portal.EV6.Aplicacao.GestaoOrcamentaria.Servicos.Interfaces;
using Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Requests;
using Portal.EV6.DataTransfer.GestaoOrcamentaria.Atividades.Responses;
using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;
using Portal.EV6.Dominio.GestaoOrcamentaria.Interfaces;

namespace Portal.EV6.Aplicacao.GestaoOrcamentaria.Servicos
{
    public class AtividadeService : IAtividadeService
    {
        private readonly IAtividadeRepositorio atividadesRepositorio;
        private readonly IMapper mapper;

        public AtividadeService(IAtividadeRepositorio atividadeRepositorio, IMapper mapper)
        {
            atividadesRepositorio = atividadeRepositorio;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<AtividadeResponse>> ObterTodosAsync()
        {
            var atividades = await atividadesRepositorio.ObterTodosAsync();
            return mapper.Map<IEnumerable<AtividadeResponse>>(atividades);
        }

        public async Task<AtividadeResponse?> ObterPorIdAsync(int id)
        {
            var atividade = await atividadesRepositorio.ObterPorIdAsync(id);
            if (atividade == null)
                return null;

            return mapper.Map<AtividadeResponse>(atividade);
        }

        public async Task<AtividadeResponse> AdicionarAsync(CriarAtividadeRequest request)
        {
            var atividade = mapper.Map<Atividade>(request);
            var atividadeCriada = await atividadesRepositorio.AdicionarAsync(atividade);
            return mapper.Map<AtividadeResponse>(atividadeCriada);
        }

        public async Task<AtividadeResponse> AtualizarAsync(AtualizarAtividadeRequest request)
        {
            var atividadeExistente = await atividadesRepositorio.ObterPorIdAsync(request.Id);
            if (atividadeExistente == null)
                return null!;

            mapper.Map(request, atividadeExistente);
            var atividadeAtualizada = await atividadesRepositorio.AtualizarAsync(atividadeExistente);
            return mapper.Map<AtividadeResponse>(atividadeAtualizada);
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            return await atividadesRepositorio.ExcluirAsync(id);
        }
    }
}
