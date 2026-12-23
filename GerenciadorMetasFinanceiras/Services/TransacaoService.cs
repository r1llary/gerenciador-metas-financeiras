using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Enums;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Models;
using GerenciadorMetasFinanceiras.Core.Utils;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;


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

        public List<ItemExtrato> ListarExtratoFiltrado(long metaFinanceiraId, TipoTransacao? tipo, DateTime? dataInicio, DateTime? dataFim)
        {
            return FiltrarExtrato(ListarExtratoPorMeta(metaFinanceiraId), tipo, dataInicio, dataFim);
        }

        public ResultadoPaginado<ItemExtrato> ListarExtratoPaginado(long metaFinanceiraId, string? ordenarPor, string? direcao, int pagina, TipoTransacao? tipo = null, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            try
            {
                if (pagina < 1)
                {
                    throw new ArgumentException("A página deve ser maior ou igual a 1.");
                }
                (string campo, bool crescente) = ValidarOrdenacao(ordenarPor, direcao);
                List<ItemExtrato> extrato = FiltrarExtrato(ListarExtratoPorMeta(metaFinanceiraId), tipo, dataInicio, dataFim);
                List<ItemExtrato> itens = OrdenarExtrato(extrato, campo, crescente)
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
        public byte[] ExportarExtratoCsv(long metaFinanceiraId, string? ordenarPor, string? direcao, TipoTransacao? tipo = null, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            try
            {
                (string campo, bool crescente) = ValidarOrdenacao(ordenarPor, direcao);
                logger.LogDebug("Exportando o extrato da meta financeira {MetaFinanceiraId} para CSV. Ordenação {Campo} {Crescente}.", metaFinanceiraId, campo, crescente);
                List<ItemExtrato> extrato = FiltrarExtrato(ListarExtratoPorMeta(metaFinanceiraId), tipo, dataInicio, dataFim);
                CultureInfo cultura = new CultureInfo("pt-BR");
                StringBuilder csv = new StringBuilder();
                csv.AppendLine("Tipo;Valor;Data;Saldo");
                foreach (ItemExtrato item in OrdenarExtrato(extrato, campo, crescente))
                {
                    string tipoTexto = item.Transacao.Tipo == TipoTransacao.Deposito ? "Depósito" : "Retirada";
                    string valor = item.Transacao.Valor.ToString("F2", cultura);
                    string data = item.Transacao.Data.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    string saldo = item.SaldoApos.ToString("F2", cultura);
                    csv.AppendLine($"{tipoTexto};{valor};{data};{saldo}");
                }
                logger.LogInformation("Exportação do extrato da meta financeira {MetaFinanceiraId} concluída. {Quantidade} registros exportados.", metaFinanceiraId, extrato.Count);
                return UtilitarioCsv.ConverterParaBytes(csv);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao exportar o extrato da meta financeira {MetaFinanceiraId}: {MensagemErro}", metaFinanceiraId, ex.Message);
                throw;
            }
        }

        private static List<ItemExtrato> FiltrarExtrato(List<ItemExtrato> extrato, TipoTransacao? tipo, DateTime? dataInicio, DateTime? dataFim)
        {
            return extrato
                .Where(item => !tipo.HasValue || item.Transacao.Tipo == tipo.Value)
                .Where(item => !dataInicio.HasValue || DataLocal(item.Transacao.Data).Date >= dataInicio.Value.Date)
                .Where(item => !dataFim.HasValue || DataLocal(item.Transacao.Data).Date <= dataFim.Value.Date)
                .ToList();
        }

        private static DateTime DataLocal(DateTime dataUtc)
        {
            TimeZoneInfo fuso = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(dataUtc, DateTimeKind.Utc), fuso);
        }

        private (string campo, bool crescente) ValidarOrdenacao(string? ordenarPor, string? direcao)
        {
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
            return (campo, sentido == "asc");
        }
        private IEnumerable<ItemExtrato> OrdenarExtrato(List<ItemExtrato> extrato, string campo, bool crescente)
        {
            return campo switch
            {
                "valor" => crescente
                    ? extrato.OrderBy(i => i.Transacao.Valor)
                    : extrato.OrderByDescending(i => i.Transacao.Valor),
                _ => crescente
                    ? extrato.OrderBy(i => i.Transacao.Data).ThenBy(i => i.Transacao.Id)
                    : extrato.OrderByDescending(i => i.Transacao.Data).ThenByDescending(i => i.Transacao.Id)
            };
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

                decimal saldoAtual = metaFinanceiraService.CalcularValorEconomizado(metaFinanceiraId);

                if (tipo == TipoTransacao.Retirada && valor > saldoAtual)
                {
                    throw new InvalidOperationException("O valor da retirada não pode ser maior que o saldo disponível.");
                }

                if (tipo == TipoTransacao.Deposito)
                {
                    if (metaFinanceiraService.MetaEstaConcluida(meta.ValorObjetivo, saldoAtual))
                    {
                        throw new InvalidOperationException("Esta meta já foi concluída. Não é possível fazer novos depósitos.");
                    }

                    decimal valorRestante = meta.ValorObjetivo - saldoAtual;

                    if (valor > valorRestante)
                    {
                        string restanteFormatado = valorRestante.ToString("N2", new CultureInfo("pt-BR"));
                        throw new InvalidOperationException($"O depósito ultrapassa o valor objetivo da meta. Faltam R$ {restanteFormatado} para concluí-lá.");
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