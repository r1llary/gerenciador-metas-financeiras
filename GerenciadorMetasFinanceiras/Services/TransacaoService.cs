using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Enums;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Models;
using Microsoft.Extensions.Logging;


namespace GerenciadorMetasFinanceiras.Core.Services
{
    public class TransacaoService
    {
        private const int TamanhoPagina = 10;
        private readonly ITransacaoRepository transacaoRepository;
        private readonly IMetaFinanceiraRepository metaFinanceiraRepository;
        private readonly MetaFinanceiraService metaFinanceiraService;
        private readonly ILogger<TransacaoService> logger;

        public TransacaoService(ITransacaoRepository transacaoRepository, IMetaFinanceiraRepository metaFinanceiraRepository, MetaFinanceiraService metaFinanceiraService, ILogger<TransacaoService> logger){
            this.transacaoRepository = transacaoRepository;
            this.metaFinanceiraRepository = metaFinanceiraRepository;
            this.metaFinanceiraService = metaFinanceiraService;
            this.logger = logger;
        }

        public List<Transacao> ListarTransacoesPorMeta(long metaFinanceiraId){
            try{
                logger.LogDebug("Consultando transações da meta financeira {MetaFinanceiraId}.", metaFinanceiraId);

                MetaFinanceira? meta = metaFinanceiraRepository.ConsultarMeta(metaFinanceiraId);

                if (meta == null){
                    throw new KeyNotFoundException("Meta financeira não encontrada.");
                }

                List<Transacao> transacoes = transacaoRepository.ListarTransacoesPorMeta(metaFinanceiraId);

                logger.LogInformation("Consulta de transações da meta financeira {MetaFinanceiraId} concluída. {Quantidade} registros retornados.", metaFinanceiraId, transacoes.Count);

                return transacoes;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao listar transações da meta financeira {MetaFinanceiraId}: {MensagemErro}", metaFinanceiraId, ex.Message);
                throw;
            }
        }

        public List<ItemExtrato> ListarExtratoPorMeta(long metaFinanceiraId)
        {
            try
            {
                List<Transacao> transacoes = ListarTransacoesPorMeta(metaFinanceiraId)
                    .OrderBy(t => t.Data)
                    .ThenBy(t => t.Id)
                    .ToList();

                List<ItemExtrato> extrato = new List<ItemExtrato>();
                decimal saldo = 0;

                foreach (Transacao transacao in transacoes)
                {
                    if (transacao.Tipo == TipoTransacao.Deposito)
                    {
                        saldo += transacao.Valor;
                    }
                    else
                    {
                        saldo -= transacao.Valor;
                    }

                    extrato.Add(new ItemExtrato
                    {
                        Transacao = transacao,
                        SaldoApos = saldo
                    });
                }

                return extrato;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao montar o extrato da meta financeira {MetaFinanceiraId}: {MensagemErro}", metaFinanceiraId, ex.Message);
                throw;
            }
        }

        public ResultadoPaginado<ItemExtrato> ListarExtratoPaginado(long metaFinanceiraId, string? ordenarPor, string? direcao, int pagina)
        {
            try
            {
                if (pagina < 1)
                {
                    throw new ArgumentException("A página deve ser maior ou igual a 1.");
                }

                string campo = string.IsNullOrWhiteSpace(ordenarPor) ? "data" : ordenarPor.Trim().ToLower();

                if (campo != "data" && campo != "valor")
                {
                    throw new ArgumentException("Campo de ordenação inválido. Use: data ou valor.");
                }

                string sentido = string.IsNullOrWhiteSpace(direcao) ? "asc" : direcao.Trim().ToLower();

                if (sentido != "asc" && sentido != "desc")
                {
                    throw new ArgumentException("Direção de ordenação inválida. Use: asc ou desc.");
                }

                List<ItemExtrato> extrato = ListarExtratoPorMeta(metaFinanceiraId);

                IEnumerable<ItemExtrato> ordenado = campo switch
                {
                    "valor" => sentido == "asc"
                        ? extrato.OrderBy(i => i.Transacao.Valor)
                        : extrato.OrderByDescending(i => i.Transacao.Valor),
                    _ => sentido == "asc"
                        ? extrato.OrderBy(i => i.Transacao.Data).ThenBy(i => i.Transacao.Id)
                        : extrato.OrderByDescending(i => i.Transacao.Data).ThenByDescending(i => i.Transacao.Id)
                };

                List<ItemExtrato> itens = ordenado
                    .Skip((pagina - 1) * TamanhoPagina)
                    .Take(TamanhoPagina)
                    .ToList();

                return new ResultadoPaginado<ItemExtrato>
                {
                    Itens = itens,
                    TotalRegistros = extrato.Count,
                    Pagina = pagina,
                    TamanhoPagina = TamanhoPagina
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao listar o extrato paginado da meta financeira {MetaFinanceiraId}: {MensagemErro}", metaFinanceiraId, ex.Message);
                throw;
            }
        }

        public Transacao RegistrarTransacao(long metaFinanceiraId, TipoTransacao tipo, decimal valor){
            try{
                logger.LogDebug("Iniciando registro de transação do tipo {TipoTransacao} na meta financeira {MetaFinanceiraId}.", tipo, metaFinanceiraId);

                if (metaFinanceiraId <= 0){
                    throw new ArgumentException("A transação deve estar vinculada a uma meta financeira.");
                }

                if (!Enum.IsDefined(typeof(TipoTransacao), tipo)){
                    throw new ArgumentException("O tipo de transação informado é inválido.");
                }

                if (valor <= 0){
                    throw new ArgumentException("O valor da transação deve ser maior que zero.");
                }

                MetaFinanceira? meta = metaFinanceiraRepository.ConsultarMeta(metaFinanceiraId);

                if (meta == null){
                    throw new KeyNotFoundException("Meta financeira não encontrada.");
                }

                if (tipo == TipoTransacao.Retirada){
                    decimal saldoAtual = metaFinanceiraService.CalcularValorEconomizado(metaFinanceiraId);

                    if (valor > saldoAtual){
                        throw new InvalidOperationException("O valor da retirada não pode ser maior que o saldo disponível.");
                    }
                }

                Transacao transacao = new Transacao(metaFinanceiraId, tipo, valor);

                logger.LogDebug("Gravando transação na meta financeira {MetaFinanceiraId} no banco de dados.", metaFinanceiraId);

                transacaoRepository.CadastrarTransacao(transacao);

                logger.LogInformation("Transação {TransacaoId} do tipo {TipoTransacao} registrada na meta financeira {MetaFinanceiraId}.", transacao.Id, tipo, metaFinanceiraId);

                return transacao;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao registrar transação na meta financeira {MetaFinanceiraId}: {MensagemErro}", metaFinanceiraId, ex.Message);
                throw;
            }
        }
    }
}