
using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Enums;
using GerenciadorMetasFinanceiras.Core.Interfaces;

namespace GerenciadorMetasFinanceiras.Core.Services
{
    public class TransacaoService
    {
        private readonly ITransacaoRepository transacaoRepository;
        private readonly IMetaFinanceiraRepository metaFinanceiraRepository;
        private readonly MetaFinanceiraService metaFinanceiraService;

        public TransacaoService(
            ITransacaoRepository transacaoRepository,
            IMetaFinanceiraRepository metaFinanceiraRepository,
            MetaFinanceiraService metaFinanceiraService)
        {
            this.transacaoRepository = transacaoRepository;
            this.metaFinanceiraRepository = metaFinanceiraRepository;
            this.metaFinanceiraService = metaFinanceiraService;
        }

        public List<Transacao> ListarTransacoesPorMeta(long metaFinanceiraId)
        {
            MetaFinanceira? meta =
                metaFinanceiraRepository.ConsultarMeta(metaFinanceiraId);

            if (meta == null)
            {
                throw new KeyNotFoundException(
                    "Meta financeira não encontrada.");
            }

            return transacaoRepository.ListarTransacoesPorMeta(metaFinanceiraId);
        }

        public Transacao RegistrarTransacao(
            long metaFinanceiraId,
            TipoTransacao tipo,
            decimal valor)
        {
            if (metaFinanceiraId <= 0)
            {
                throw new ArgumentException(
                    "A transação deve estar vinculada a uma meta financeira.");
            }

            if (!Enum.IsDefined(typeof(TipoTransacao), tipo))
            {
                throw new ArgumentException(
                    "O tipo de transação informado é inválido.");
            }

            if (valor <= 0)
            {
                throw new ArgumentException(
                    "O valor da transação deve ser maior que zero.");
            }

            MetaFinanceira? meta =
                metaFinanceiraRepository.ConsultarMeta(metaFinanceiraId);

            if (meta == null)
            {
                throw new KeyNotFoundException(
                    "Meta financeira não encontrada.");
            }

            if (tipo == TipoTransacao.Retirada)
            {
                decimal saldoAtual =
                    metaFinanceiraService.CalcularValorEconomizado(metaFinanceiraId);

                if (valor > saldoAtual)
                {
                    throw new InvalidOperationException(
                        "O valor da retirada não pode ser maior que o saldo disponível.");
                }
            }

            Transacao transacao = new Transacao(
                metaFinanceiraId,
                tipo,
                valor
            );

            transacaoRepository.CadastrarTransacao(transacao);

            return transacao;
        }
    }
}
