using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Models;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using System.Text;
using System.Globalization;

namespace GerenciadorMetasFinanceiras.Core.Services
{
    public class UsuarioService{

        private const int TamanhoPagina = 10;
        private readonly IUsuarioRepository usuarioRepository;
        private readonly IMetaFinanceiraRepository metaFinanceiraRepository;
        private readonly ILogger<UsuarioService> logger;
        

        public UsuarioService(IUsuarioRepository usuarioRepository, IMetaFinanceiraRepository metaFinanceiraRepository, ILogger<UsuarioService> logger){
            this.usuarioRepository = usuarioRepository;
            this.metaFinanceiraRepository = metaFinanceiraRepository;
            this.logger = logger;
        }

        private static void ValidarNomeEEmail(string nome, string email){
            if (string.IsNullOrWhiteSpace(nome)){
                throw new ArgumentException("O nome do usuário é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(email)){
                throw new ArgumentException("O e-mail do usuário é obrigatório.");
            }

            if(email.Contains(' ')){
                throw new ArgumentException("O e-mail não pode conter espaços.");
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("O e-mail informado é inválido.");
            }
        }

        public List<Usuario> ListarUsuarios(string? busca = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(busca))
                {
                    logger.LogDebug("Consultando usuários no banco de dados.");

                    List<Usuario> usuarios = usuarioRepository.ListarUsuarios();

                    logger.LogInformation("Consulta de usuários concluída. {Quantidade} registros retornados.", usuarios.Count);

                    return usuarios;
                }

                logger.LogDebug("Pesquisando usuários pelo termo informado.");

                List<Usuario> encontrados = usuarioRepository.PesquisarUsuarios(busca.Trim());

                logger.LogInformation("Pesquisa de usuários concluída. {Quantidade} registros encontrados.", encontrados.Count);

                return encontrados;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao listar usuários: {MensagemErro}", ex.Message);
                throw;
            }
        }

        public ResultadoPaginado<Usuario> ListarUsuariosPaginado(string? busca, string? ordenarPor, string? direcao, int pagina)
        {
            try
            {
                if (pagina < 1)
                {
                    throw new ArgumentException("A página deve ser maior ou igual a 1.");
                }

                (string campo, bool crescente) = ValidarOrdenacao(ordenarPor, direcao);

                logger.LogDebug("Listando usuários paginados. Página {Pagina}, Ordenação: {Campo} {Crescente}", pagina, campo, crescente);

                ResultadoPaginado<Usuario> resultado = usuarioRepository.ListarUsuariosPaginado(busca?.Trim(), campo, crescente , pagina, TamanhoPagina);

                logger.LogInformation("Listagem de usuários paginados concluída. {Quantidade} de {Total} registros retornados.", resultado.Itens.Count, resultado.TotalRegistros);

                return resultado;

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao listar usuários paginados: {MensagemErro}", ex.Message);
                throw;
            }
        }

        private (string campo, bool crescente) ValidarOrdenacao(string? ordenarPor, string? direcao)
        {
            string campo = string.IsNullOrWhiteSpace(ordenarPor) ? "nome" : ordenarPor.Trim().ToLower();
            if (campo != "nome" && campo != "email" && campo != "datacriacao")
            {
                throw new ArgumentException("Campo de ordenação inválido. Use: nome, email ou dataCriacao.");
            }
            string sentido = string.IsNullOrWhiteSpace(direcao) ? "asc" : direcao.Trim().ToLower();

            if (sentido != "asc" && sentido != "desc")
            {
                throw new ArgumentException("Direção de ordenação inválida. Use: asc ou desc.");
            }
            return (campo, sentido == "asc");
        }

        public byte[] ExportarUsuariosCsv(string? busca, string? ordenarPor, string? direcao)
        {
            try
            {
                (string campo, bool crescente) = ValidarOrdenacao(ordenarPor, direcao);
                logger.LogDebug("Exportando usuários para CSV. Ordenação: {Campo} {Crescente}", campo, crescente);
                List<Usuario> usuarios = usuarioRepository.ListarUsuariosPaginado(busca?.Trim(), campo, crescente, 1, int.MaxValue).Itens;
                StringBuilder csv = new StringBuilder();
                csv.AppendLine("Nome;E-mail;Ativo;Data de criação");
                foreach (Usuario usuario in usuarios)
                {
                    string nome = EscaparCampoCsv(usuario.Nome);
                    string email = EscaparCampoCsv(usuario.Email);
                    string ativo = usuario.Ativo ? "Sim" : "Não";
                    string dataCriacao = usuario.DataCriacao.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    csv.AppendLine($"{nome};{email};{ativo};{dataCriacao}");
                }

                byte[] marcadorUtf8 = Encoding.UTF8.GetPreamble();
                byte[] conteudo = Encoding.UTF8.GetBytes(csv.ToString());
                logger.LogInformation("Exportação de usuários para CSV concluída. {Quantidade} registros exportados.", usuarios.Count);
                return marcadorUtf8.Concat(conteudo).ToArray();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao exportar usuários para CSV: {MensagemErro}", ex.Message);
                throw;
            }

        }

        private string EscaparCampoCsv(string valor)
        {
            if (valor.Contains(';') || valor.Contains('"') || valor.Contains('\n') || valor.Contains('\r'))
            {
               return $"\"{valor.Replace("\"", "\"\"")}\"";
            }
            return valor;
        }
        public Usuario ConsultarUsuario(long id){
            try{
                logger.LogDebug("Consultando usuário {UsuarioId} no banco de dados.", id);

                Usuario? usuario = usuarioRepository.ConsultarUsuario(id);

                if (usuario == null){
                    throw new KeyNotFoundException("Usuário não encontrado.");
                }

                logger.LogInformation("Usuário {UsuarioId} consultado com sucesso.", id);

                return usuario;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao consultar usuário {UsuarioId}: {MensagemErro}", id, ex.Message);
                throw;
            }
        }

       
        public Usuario CadastrarUsuario(string nome, string email){
            try{
                logger.LogDebug("Iniciando cadastro de usuário.");

                ValidarNomeEEmail(nome, email);

                Usuario? usuarioExistente = usuarioRepository.ConsultarUsuarioPorEmail(email);

                if (usuarioExistente != null){
                    throw new ArgumentException("Já existe um usuário cadastrado com este e-mail.");
                }

                Usuario usuario = new Usuario(nome, email);

                logger.LogDebug("Gravando novo usuário no banco de dados.");

                usuarioRepository.CadastrarUsuario(usuario);

                logger.LogInformation("Usuário {UsuarioId} cadastrado com sucesso.", usuario.Id);

                return usuario;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao cadastrar usuário: {MensagemErro}", ex.Message);
                throw;
            }
        }

        public Usuario AtualizarUsuario(long id, string nome, string email){
            try{
                logger.LogDebug("Iniciando atualização do usuário {UsuarioId}.", id);

                Usuario? usuario = usuarioRepository.ConsultarUsuario(id);

                if (usuario == null){
                    throw new KeyNotFoundException("Usuário não encontrado.");
                }

                ValidarNomeEEmail(nome, email);

                Usuario? usuarioComEmail = usuarioRepository.ConsultarUsuarioPorEmail(email);

                if (usuarioComEmail != null && usuarioComEmail.Id != id){
                    throw new ArgumentException("Já existe outro usuário cadastrado com este e-mail.");
                }

                usuario.AtualizarNome(nome);
                usuario.AtualizarEmail(email);

                logger.LogDebug("Gravando atualização do usuário {UsuarioId} no banco de dados.", id);

                usuarioRepository.AtualizarUsuario(usuario);

                logger.LogInformation("Usuário {UsuarioId} atualizado com sucesso.", id);

                return usuario;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao atualizar usuário {UsuarioId}: {MensagemErro}", id, ex.Message);
                throw;
            }
        }

        public bool ExcluirUsuario(long id){
            try{
                logger.LogDebug("Iniciando exclusão do usuário {UsuarioId}.", id);

                Usuario? usuario = usuarioRepository.ConsultarUsuario(id);

                if (usuario == null){
                    throw new KeyNotFoundException("Usuário não encontrado.");
                }

                foreach (MetaFinanceira meta in metaFinanceiraRepository.ListarMetas()){
                    if (meta.UsuarioId == id){
                        throw new InvalidOperationException("Não é possível excluir um usuário que possui metas financeiras.");
                    }
                }

                logger.LogDebug("Excluindo usuário {UsuarioId} do banco de dados.", id);

                usuarioRepository.ExcluirUsuario(id);

                logger.LogInformation("Usuário {UsuarioId} excluído com sucesso.", id);

                return true;
            }
            catch (Exception ex){
                logger.LogError(ex, "Erro ao excluir usuário {UsuarioId}: {MensagemErro}", id, ex.Message);
                throw;
            }
        }
    }
}