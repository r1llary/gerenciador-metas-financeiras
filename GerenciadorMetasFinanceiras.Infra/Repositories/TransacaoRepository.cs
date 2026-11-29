
using GerenciadorMetasFinanceiras.Core.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;

namespace GerenciadorMetasFinanceiras.Infra.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {
        private readonly List<Transacao> transacoes = new List<Transacao>();
        private long proximoId = 1;

        public List<Transacao> ListarTransacoesPorMeta(long metaFinanceiraId)
        {
            return transacoes
                .FindAll(t => t.MetaFinanceiraId == metaFinanceiraId);
        }

        public void CadastrarTransacao(Transacao transacao)
        {
            transacao.Id = proximoId;
            proximoId++;

            transacoes.Add(transacao);
        }
    }
}
