
using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Enums;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using Microsoft.Extensions.Logging;


namespace GerenciadorMetasFinanceiras.Core.Services
{
    public class MetaFinanceiraService
    {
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

        public List<MetaFinanceira> ListarMetas(){
            try{
                logger.LogDebug("Consultando metas financeiras no banco de dados.");

                List<MetaFinanceira> metas = repository.ListarMetas();

                logger.LogInformation( "Consulta de metas financeiras concluída. {Quantidade} registros retornados.", metas.Count);

                return metas;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao listar metas financeiras: {MensagemErro}", ex.Message);
                throw;
            }
        }

        public MetaFinanceira? ConsultarMeta(long id){
            try{
                logger.LogDebug( "Consultando meta financeira {MetaFinanceiraId} no banco de dados.",id);

                MetaFinanceira? meta = repository.ConsultarMeta(id);

                if (meta == null){
                    logger.LogWarning( "Meta financeira {MetaFinanceiraId} não encontrada.",id);

                    return null;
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

        public MetaFinanceira? AtualizarMeta(long id,string nome,decimal valorObjetivo){
            try{
                logger.LogDebug( "Iniciando atualização da meta financeira {MetaFinanceiraId}.",id);

                MetaFinanceira? metaExistente = repository.ConsultarMeta(id);

                if (metaExistente == null){
                    logger.LogWarning( "Meta financeira {MetaFinanceiraId} não encontrada para atualização.", id);

                    return null;
                }

                ValidarNomeEValor(nome, valorObjetivo);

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

        public MetaFinanceira? AtualizarMetaParcial(long id,string? nome,decimal? valorObjetivo){
            try{
                logger.LogDebug( "Iniciando atualização parcial da meta financeira {MetaFinanceiraId}.",id);

                MetaFinanceira? metaExistente = repository.ConsultarMeta(id);

                if (metaExistente == null){
                    logger.LogWarning( "Meta financeira {MetaFinanceiraId} não encontrada para atualização parcial.", id);
                    return null;
                }

                string nomeAtualizado = nome ?? metaExistente.Nome;

                decimal valorObjetivoAtualizado = valorObjetivo ?? metaExistente.ValorObjetivo;

                ValidarNomeEValor(nomeAtualizado,valorObjetivoAtualizado);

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
                    logger.LogWarning("Meta financeira {MetaFinanceiraId} não encontrada para exclusão.", id);

                    return false;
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
