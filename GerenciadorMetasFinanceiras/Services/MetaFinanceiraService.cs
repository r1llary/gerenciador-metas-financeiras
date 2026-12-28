
using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Enums;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Models;
using GerenciadorMetasFinanceiras.Core.Utils;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;


namespace GerenciadorMetasFinanceiras.Core.Services
{
    public class MetaFinanceiraService
    {
        private const int TamanhoPagina = 10;
        private readonly IMetaFinanceiraRepository repository;
        private readonly IUsuarioRepository usuarioRepository;
        private readonly ITransacaoRepository transacaoRepository;
        private readonly ILogger<MetaFinanceiraService> logger;

        public MetaFinanceiraService(IMetaFinanceiraRepository repository,IUsuarioRepository usuarioRepository,ITransacaoRepository transacaoRepository,ILogger<MetaFinanceiraService> logger){
            this.repository = repository;
            this.usuarioRepository = usuarioRepository;
            this.transacaoRepository = transacaoRepository;
            this.logger = logger;
        }

        private static void ValidarNomeEValor(string nome,decimal valorObjetivo){
            if (string.IsNullOrWhiteSpace(nome)){
                throw new ArgumentException( "A meta precisa ter um nome e não pode conter apenas espaços.");
            }

            if (valorObjetivo <= 0){
                throw new ArgumentException( "O valor da meta deve ser maior que zero.");
            }
        }

        private void ValidarObjetivoNaoMenorQueEconomizado(long metaFinanceiraId, decimal valorObjetivo)
        {
            decimal valorEconomizado = CalcularValorEconomizado(metaFinanceiraId);

            if (valorObjetivo < valorEconomizado)
            {
                throw new InvalidOperationException($"O valor objetivo não pode ser menor que o valor já economizado (R$ {valorEconomizado:N2}).");
            }
        }

        public List<MetaFinanceira> ListarMetas(long? usuarioId = null)
        {
            try
            {
                if (usuarioId == null)
                {
                    logger.LogDebug("Consultando metas financeiras no banco de dados.");

                    List<MetaFinanceira> metas = repository.ListarMetas();

                    logger.LogInformation("Consulta de metas financeiras concluída. {Quantidade} registros retornados.", metas.Count);

                    return metas;
                }

                logger.LogDebug("Consultando metas financeiras do usuário {UsuarioId}.", usuarioId);

                Usuario? usuario = usuarioRepository.ConsultarUsuario(usuarioId.Value);

                if (usuario == null)
                {
                    throw new KeyNotFoundException("Usuário não encontrado.");
                }

                List<MetaFinanceira> metasDoUsuario = repository.ListarMetasPorUsuario(usuarioId.Value);

                logger.LogInformation("Consulta de metas do usuário {UsuarioId} concluída. {Quantidade} registros retornados.", usuarioId, metasDoUsuario.Count);

                return metasDoUsuario;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao listar metas financeiras: {MensagemErro}", ex.Message);
                throw;
            }
        }
        public ResultadoPaginado<MetaFinanceira> ListarMetasPaginado(long? usuarioId, string? ordenarPor, string? direcao, int pagina)
        {
            try
            {
                if (pagina < 1)
                {
                    throw new ArgumentException("A página deve ser maior ou igual a 1.");
                }
                (string campo, bool crescente) = ValidarOrdenacao(ordenarPor, direcao);
                ValidarUsuarioInformado(usuarioId);
                logger.LogDebug("Listando metas paginadas. Página {Pagina}, ordenação {Campo} {Crescente}.", pagina, campo, crescente);
                ResultadoPaginado<MetaFinanceira> resultado = repository.ListarMetasPaginado(usuarioId, campo, crescente, pagina, TamanhoPagina);
                logger.LogInformation("Listagem paginada de metas concluída. {Quantidade} de {Total} registros retornados.", resultado.Itens.Count, resultado.TotalRegistros);
                return resultado;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao listar metas paginadas: {MensagemErro}", ex.Message);
                throw;
            }
        }

        private ResultadoPaginado<MetaFinanceira> ListarMetasPaginadoPorSituacao(long? usuarioId, string campo, bool crescente, int pagina, bool concluida)
        {
            ResultadoPaginado<MetaFinanceira> todas = repository.ListarMetasPaginado(usuarioId, campo, crescente, 1, int.MaxValue);
            List<MetaFinanceira> filtradas = todas.Itens
                .Where(meta => MetaEstaConcluida(meta.ValorObjetivo, CalcularValorEconomizado(meta.Id)) == concluida)
                .ToList();
            List<MetaFinanceira> itens = filtradas
                .Skip((pagina - 1) * TamanhoPagina)
                .Take(TamanhoPagina)
                .ToList();
            return new ResultadoPaginado<MetaFinanceira>
            {
                Itens = itens,
                TotalRegistros = filtradas.Count,
                Pagina = pagina,
                TamanhoPagina = TamanhoPagina
            };
        }

        public byte[] ExportarMetasCsv(long? usuarioId, string? ordenarPor, string? direcao)
        {
            try
            {
                (string campo, bool crescente) = ValidarOrdenacao(ordenarPor, direcao);
                ValidarUsuarioInformado(usuarioId);
                logger.LogDebug("Exportando metas para CSV. Ordenação {Campo} {Crescente}.", campo, crescente);
                List<MetaFinanceira> metas = repository.ListarMetasPaginado(usuarioId, campo, crescente, 1, int.MaxValue).Itens;
                CultureInfo cultura = new CultureInfo("pt-BR");
                StringBuilder csv = new StringBuilder();
                csv.AppendLine("Usuario;Nome;Valor objetivo;Valor economizado");
                foreach (MetaFinanceira meta in metas)
                {
                    string usuario = UtilitarioCsv.EscaparCampo(ObterNomeDoUsuario(meta.UsuarioId));
                    string nome = UtilitarioCsv.EscaparCampo(meta.Nome);
                    string valorObjetivo = meta.ValorObjetivo.ToString("F2", cultura);
                    string valorEconomizado = CalcularValorEconomizado(meta.Id).ToString("F2", cultura);

                    csv.AppendLine($"{usuario};{nome};{valorObjetivo};{valorEconomizado}");
                }
                logger.LogInformation("Exportação de metas para CSV concluída. {Quantidade} registros exportados.", metas.Count);
                return UtilitarioCsv.ConverterParaBytes(csv);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao exportar metas para CSV: {MensagemErro}", ex.Message);
                throw;
            }
        }
        private (string campo, bool crescente) ValidarOrdenacao(string? ordenarPor, string? direcao)
        {
            string campo = string.IsNullOrWhiteSpace(ordenarPor) ? "nome" : ordenarPor.Trim().ToLower();
            if (campo != "nome" && campo != "valorobjetivo")
            {
                throw new ArgumentException("Campo de ordenação inválido. Use: nome ou valorObjetivo.");
            }
            string sentido = string.IsNullOrWhiteSpace(direcao) ? "asc" : direcao.Trim().ToLower();
            if (sentido != "asc" && sentido != "desc")
            {
                throw new ArgumentException("Direção de ordenação inválida. Use: asc ou desc.");
            }
            return (campo, sentido == "asc");
        }
        private void ValidarUsuarioInformado(long? usuarioId)
        {
            if (usuarioId != null)
            {
                Usuario? usuario = usuarioRepository.ConsultarUsuario(usuarioId.Value);
                if (usuario == null)
                {
                    throw new KeyNotFoundException("Usuário não encontrado.");
                }
            }
        }

        public MetaFinanceira ConsultarMeta(long id){
            try{
                logger.LogDebug( "Consultando meta financeira {MetaFinanceiraId} no banco de dados.",id);

                MetaFinanceira? meta = repository.ConsultarMeta(id);

                if (meta == null){
                    throw new KeyNotFoundException("Meta financeira não encontrada.");
                }   

                logger.LogInformation( "Meta financeira {MetaFinanceiraId} consultada com sucesso.", id);

                return meta;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao consultar meta financeira {MetaFinanceiraId}: {MensagemErro}", id, ex.Message);
                throw;
            }
        }

        public decimal CalcularValorEconomizado(long metaFinanceiraId){
            List<Transacao> transacoes = transacaoRepository.ListarTransacoesPorMeta(metaFinanceiraId);

            decimal saldo = 0m;

            foreach (Transacao transacao in transacoes){
                if (transacao.Tipo == TipoTransacao.Deposito){
                    saldo += transacao.Valor;
                }
                else if (transacao.Tipo == TipoTransacao.Retirada){
                    saldo -= transacao.Valor;
                }
            }
            return saldo;
        }

        public bool MetaEstaConcluida(decimal valorObjetivo, decimal valorEconomizado)
        {
            return valorEconomizado >= valorObjetivo;
        }

        public int CalcularPercentualProgresso(decimal valorObjetivo, decimal valorEconomizado)
        {
            if (valorObjetivo <=0)
            {
                return 0;
            }
            decimal percentual = Math.Floor(valorEconomizado / valorObjetivo * 100);

            return (int)Math.Min(percentual, 100);
        }

        public string ObterNomeDoUsuario(long usuarioId)
        {
            Usuario? usuario = usuarioRepository.ConsultarUsuario(usuarioId);
            return usuario?.Nome ?? "Usuário não encontrado";
        }

        public MetaFinanceira CadastrarMeta(string nome,decimal valorObjetivo,long usuarioId){
            try{
                logger.LogDebug("Iniciando cadastro de meta financeira para o usuário {UsuarioId}.", usuarioId);

                ValidarNomeEValor(nome, valorObjetivo);

                if (usuarioId <= 0){
                    throw new ArgumentException( "A meta deve estar vinculada a um usuário válido.");
                }

                Usuario? usuario = usuarioRepository.ConsultarUsuario(usuarioId);

                if (usuario == null){
                    throw new ArgumentException( "O usuário informado não existe.");
                }

                MetaFinanceira meta = new MetaFinanceira(nome,valorObjetivo,usuarioId);

                logger.LogDebug("Gravando meta financeira do usuário {UsuarioId} no banco de dados.", usuarioId);

                repository.CadastrarMeta(meta);

                logger.LogInformation("Meta financeira {MetaFinanceiraId} cadastrada para o usuário {UsuarioId}.", meta.Id, usuarioId);

                return meta;
            }
            catch (Exception ex){

                logger.LogError(ex, "Erro ao cadastrar meta financeira para o usuário {UsuarioId}: {MensagemErro}", usuarioId, ex.Message);
                throw;
            }
        }

        public MetaFinanceira AtualizarMeta(long id,string nome,decimal valorObjetivo){
            try{
                logger.LogDebug( "Iniciando atualização da meta financeira {MetaFinanceiraId}.",id);

                MetaFinanceira? metaExistente = repository.ConsultarMeta(id);

                if (metaExistente == null){
                    throw new KeyNotFoundException("Meta financeira não encontrada.");
                }

                ValidarNomeEValor(nome, valorObjetivo);
                ValidarObjetivoNaoMenorQueEconomizado(id, valorObjetivo);

                metaExistente.AtualizarDados(nome, valorObjetivo);

                logger.LogDebug("Gravando atualização da meta financeira {MetaFinanceiraId} no banco de dados.", id);

                repository.AtualizarMeta(metaExistente);

                logger.LogInformation("Meta financeira {MetaFinanceiraId} atualizada com sucesso.", id);

                return metaExistente;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao atualizar meta financeira {MetaFinanceiraId}: {MensagemErro}", id, ex.Message);
                throw;
            }
        }

        public MetaFinanceira AtualizarMetaParcial(long id,string? nome,decimal? valorObjetivo){
            try{
                logger.LogDebug( "Iniciando atualização parcial da meta financeira {MetaFinanceiraId}.",id);

                MetaFinanceira? metaExistente = repository.ConsultarMeta(id);

                if (metaExistente == null){
                    throw new KeyNotFoundException("Meta financeira não encontrada.");
                }

                string nomeAtualizado = nome ?? metaExistente.Nome;

                decimal valorObjetivoAtualizado = valorObjetivo ?? metaExistente.ValorObjetivo;

                ValidarNomeEValor(nomeAtualizado,valorObjetivoAtualizado);
                ValidarObjetivoNaoMenorQueEconomizado(id, valorObjetivoAtualizado);

                metaExistente.AtualizarDados(nomeAtualizado,valorObjetivoAtualizado);

                logger.LogDebug("Gravando atualização parcial da meta financeira {MetaFinanceiraId} no banco de dados.", id);

                repository.AtualizarMeta(metaExistente);

                logger.LogInformation("Meta financeira {MetaFinanceiraId} atualizada parcialmente com sucesso.", id);

                return metaExistente;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao atualizar parcialmente meta financeira {MetaFinanceiraId}: {MensagemErro}", id, ex.Message);
                throw;
            }
        }

        public bool ExcluirMeta(long id){
            try{

                logger.LogDebug("Iniciando exclusão da meta financeira {MetaFinanceiraId}.", id);

                MetaFinanceira? meta = repository.ConsultarMeta(id);

                if (meta == null){
                    throw new KeyNotFoundException("Meta financeira não encontrada.");
                }

                List<Transacao> transacoes = transacaoRepository.ListarTransacoesPorMeta(id);

                if (transacoes.Count > 0){
                    throw new InvalidOperationException("Não é possível excluir uma meta financeira que possui transações registradas.");
                }

                logger.LogDebug("Excluindo meta financeira {MetaFinanceiraId} do banco de dados.", id);

                repository.ExcluirMeta(id);

                logger.LogInformation("Meta financeira {MetaFinanceiraId} excluída com sucesso.", id);

                return true;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao excluir meta financeira {MetaFinanceiraId}: {MensagemErro}", id, ex.Message);
                throw;
            }
        }
    }
}
