using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Services;
using GerenciadorMetasFinanceiras.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text;
using Moq;
using Xunit;

namespace GerenciadorMetasFinanceiras.Tests
{
    public class UsuarioServiceTeste
    {
        private readonly Mock<IUsuarioRepository> repositorioMockado;
        private readonly Mock<IMetaFinanceiraRepository> repositorioMetaFinanceiraMockado;
        private readonly ILogger<UsuarioService> loggerNulo;
        private readonly UsuarioService servico;

        public UsuarioServiceTeste()
        {
            repositorioMockado = new Mock<IUsuarioRepository>();
            repositorioMetaFinanceiraMockado = new Mock<IMetaFinanceiraRepository>();
            loggerNulo = NullLogger<UsuarioService>.Instance;
            servico = new UsuarioService(repositorioMockado.Object, repositorioMetaFinanceiraMockado.Object, loggerNulo);
        }

        #region ListarUsuarios

        [Fact]
        public void ExportarUsuariosCsv_DeveGerarCabecalhoEUsuarios()
        {
            // Arrange
            var resultado = new ResultadoPaginado<Usuario>
            {
                Itens = new List<Usuario>
                 {
                      new Usuario("Ana", "ana@email.com") { Id = 1 } },
                TotalRegistros = 1,
                Pagina = 1,
                TamanhoPagina = int.MaxValue
            };

            repositorioMockado.Setup(r => r.ListarUsuariosPaginado(null, "nome", true, 1, int.MaxValue)).Returns(resultado);

            // Act
            byte[] arquivo = servico.ExportarUsuariosCsv(null, null, null);

            // Assert
            string conteudo = Encoding.UTF8.GetString(arquivo).TrimStart('\uFEFF');
            string[] linhas = conteudo.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            Assert.Equal(2, linhas.Length);
            Assert.Equal("Nome;E-mail;Ativo;Data de criação", linhas[0]);
            Assert.StartsWith("Ana;ana@email.com;Sim;", linhas[1]);

        }

        [Fact]
        public void ExportarUsuariosCsv_ComPontoEVirgulaNoNome_DeveColocarEntreAspas()
        {
            // Arrange
            var resultado = new ResultadoPaginado<Usuario>
            {
                Itens = new List<Usuario>
                 {
                      new Usuario("Silva; Ana", "ana@email.com") { Id = 1 } },
                TotalRegistros = 1,
                Pagina = 1,
                TamanhoPagina = int.MaxValue
            };
         
            repositorioMockado.Setup(r => r.ListarUsuariosPaginado(null, "nome", true, 1, int.MaxValue)).Returns(resultado);

            // Act
            byte[] arquivo = servico.ExportarUsuariosCsv(null, null, null);

            // Assert
            string conteudo = Encoding.UTF8.GetString(arquivo);
            Assert.Contains("\"Silva; Ana\";ana@email.com", conteudo);
        }

        [Fact]
        public void ExportarUsuariosCsv_ComCampoInvalido_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ExportarUsuariosCsv(null, "senha", null));
            Assert.Equal("Campo de ordenação inválido. Use: nome, email ou dataCriacao.", excecao.Message);
        }

        [Fact]
        public void ListarUsuariosPaginado_ComParametrosValidos_DeveRetornarPagina()
        {
            // Arrange
            var resultadoEsperado = new ResultadoPaginado<Usuario>
            {
                Itens = new List<Usuario> { new Usuario("Ana", "ana@email.com") { Id = 1 } },
                TotalRegistros = 11,
                Pagina = 2,
                TamanhoPagina = 10
            };
            repositorioMockado.Setup(r => r.ListarUsuariosPaginado(null, "nome", true, 2, 10)).Returns(resultadoEsperado);

            // Act
            var resultado = servico.ListarUsuariosPaginado(null, null, null, 2);

            // Assert
            Assert.Single(resultado.Itens);
            Assert.Equal(2, resultado.TotalPaginas);
        }

        [Fact]
        public void ListarUsuariosPaginado_ComOrdenacaoDecrescentePorEmail_DeveRepassarParaRepositorio()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ListarUsuariosPaginado(null, "email", false, 1, 10)).Returns(new ResultadoPaginado<Usuario> { Pagina = 1, TamanhoPagina = 10 });

            // Act
            servico.ListarUsuariosPaginado(null, "Email", "DESC", 1);

            // Assert
            repositorioMockado.Verify(r => r.ListarUsuariosPaginado(null, "email", false, 1, 10), Times.Once);
        }

        [Fact]
        public void ListarUsuariosPaginado_ComPaginaZero_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ListarUsuariosPaginado(null, null, null, 0));
            Assert.Equal("A página deve ser maior ou igual a 1.", excecao.Message);
        }

        [Fact]
        public void ListarUsuariosPaginado_ComCampoDeOrdenacaoInvalido_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ListarUsuariosPaginado(null, "senha", null, 1));
            Assert.Equal("Campo de ordenação inválido. Use: nome, email ou dataCriacao.", excecao.Message);
        }

        [Fact]
        public void ListarUsuariosPaginado_ComDirecaoInvalida_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ListarUsuariosPaginado(null, null, "cima", 1));
            Assert.Equal("Direção de ordenação inválida. Use: asc ou desc.", excecao.Message);
        }

        [Fact]
        public void ListarUsuarios_ComBusca_DevePesquisarPeloTermo()
        {
            // Arrange
            var encontrados = new List<Usuario>{
        new Usuario("Ana", "ana@email.com"){ Id = 1 }
    };
            repositorioMockado.Setup(r => r.PesquisarUsuarios("ana")).Returns(encontrados);

            // Act
            var resultado = servico.ListarUsuarios("ana");

            // Assert
            Assert.Single(resultado);
            Assert.Equal("Ana", resultado[0].Nome);
            repositorioMockado.Verify(r => r.ListarUsuarios(), Times.Never);
        }

        [Fact]
        public void ListarUsuarios_ComBuscaVazia_DeveListarTodos()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ListarUsuarios()).Returns(new List<Usuario>());

            // Act
            servico.ListarUsuarios("   ");

            // Assert
            repositorioMockado.Verify(r => r.ListarUsuarios(), Times.Once);
            repositorioMockado.Verify(r => r.PesquisarUsuarios(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void ListarUsuarios_QuandoTemUsuarios_DeveRetornarLista()
        {
            // Arrange
            var usuariosEsperados = new List<Usuario>{
                new Usuario("João", "joao@email.com"){ Id = 1 },
                new Usuario("Maria", "maria@email.com"){ Id = 2 }
            };
            repositorioMockado.Setup(r => r.ListarUsuarios()).Returns(usuariosEsperados);

            // Act
            var resultado = servico.ListarUsuarios();

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(2, resultado.Count);
            Assert.Equal("João", resultado[0].Nome);
            Assert.Equal("Maria", resultado[1].Nome);
        }

        [Fact]
        public void ListarUsuarios_QuandoNaoTemUsuarios_DeveRetornarListaVazia()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ListarUsuarios()).Returns(new List<Usuario>());

            // Act
            var resultado = servico.ListarUsuarios();

            // Assert
            Assert.NotNull(resultado);
            Assert.Empty(resultado);
        }

        #endregion

        #region ConsultarUsuario

        [Fact]
        public void ConsultarUsuario_QuandoUsuarioExiste_DeveRetornarUsuario()
        {
            // Arrange
            var usuarioEsperado = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioEsperado);

            // Act
            var resultado = servico.ConsultarUsuario(1);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(1, resultado.Id);
            Assert.Equal("João", resultado.Nome);
            Assert.Equal("joao@email.com", resultado.Email);
        }

        [Fact]
        public void ConsultarUsuario_QuandoUsuarioNaoExiste_DeveLancarExcecao()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ConsultarUsuario(999)).Returns((Usuario?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.ConsultarUsuario(999));
            Assert.Equal("Usuário não encontrado.", excecao.Message);
        }

        #endregion

        #region CadastrarUsuario

        [Fact]
        public void CadastrarUsuario_ComEmailComEspaco_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarUsuario("João", "joao silva@email.com"));
            Assert.Equal("O e-mail não pode conter espaços.", excecao.Message);
        }

        [Fact]
        public void CadastrarUsuario_ComEmailSemArroba_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarUsuario("João", "joaoemail.com"));
            Assert.Equal("O e-mail informado é inválido.", excecao.Message);
        }

        [Fact]
        public void CadastrarUsuario_ComEmailSemPonto_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarUsuario("João", "joao@email"));
            Assert.Equal("O e-mail informado é inválido.", excecao.Message);
        }

        [Fact]
        public void CadastrarUsuario_ComDadosValidos_DeveCadastrarComSucesso()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ConsultarUsuarioPorEmail("joao@email.com")).Returns((Usuario?)null);

            // Act
            var resultado = servico.CadastrarUsuario("João", "joao@email.com");

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("João", resultado.Nome);
            Assert.Equal("joao@email.com", resultado.Email);
            repositorioMockado.Verify(r => r.CadastrarUsuario(It.IsAny<Usuario>()), Times.Once);
        }

        [Fact]
        public void CadastrarUsuario_ComNomeVazio_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarUsuario("", "joao@email.com"));
            Assert.Equal("O nome do usuário é obrigatório.", excecao.Message);
        }

        [Fact]
        public void CadastrarUsuario_ComNomeApenasEspacos_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarUsuario("   ", "joao@email.com"));
            Assert.Equal("O nome do usuário é obrigatório.", excecao.Message);
        }

        [Fact]
        public void CadastrarUsuario_ComEmailVazio_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarUsuario("João", ""));
            Assert.Equal("O e-mail do usuário é obrigatório.", excecao.Message);
        }

        [Fact]
        public void CadastrarUsuario_ComEmailApenasEspacos_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarUsuario("João", "   "));
            Assert.Equal("O e-mail do usuário é obrigatório.", excecao.Message);
        }

        [Fact]
        public void CadastrarUsuario_ComEmailDuplicado_DeveLancarExcecao()
        {
            // Arrange
            var usuarioExistente = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarUsuarioPorEmail("joao@email.com")).Returns(usuarioExistente);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarUsuario("João", "joao@email.com"));
            Assert.Equal("Já existe um usuário cadastrado com este e-mail.", excecao.Message);
        }

        #endregion

        #region AtualizarUsuario

        [Fact]
        public void AtualizarUsuario_ComDadosValidos_DeveAtualizarComSucesso()
        {
            // Arrange
            var usuarioExistente = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioExistente);
            repositorioMockado.Setup(r => r.ConsultarUsuarioPorEmail("novo@email.com")).Returns((Usuario?)null);

            // Act
            var resultado = servico.AtualizarUsuario(1, "João Silva", "novo@email.com");

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("João Silva", resultado.Nome);
            Assert.Equal("novo@email.com", resultado.Email);
            repositorioMockado.Verify(r => r.AtualizarUsuario(It.IsAny<Usuario>()), Times.Once);
        }

        [Fact]
        public void AtualizarUsuario_ComUsuarioNaoExistente_DeveLancarExcecao()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ConsultarUsuario(999)).Returns((Usuario?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.AtualizarUsuario(999, "João", "joao@email.com"));
            Assert.Equal("Usuário não encontrado.", excecao.Message);
        }

        [Fact]
        public void AtualizarUsuario_ComNomeInvalido_DeveLancarExcecao()
        {
            // Arrange
            var usuarioExistente = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioExistente);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.AtualizarUsuario(1, "", "joao@email.com"));
            Assert.Equal("O nome do usuário é obrigatório.", excecao.Message);
        }

        [Fact]
        public void AtualizarUsuario_ComEmailInvalido_DeveLancarExcecao()
        {
            // Arrange
            var usuarioExistente = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioExistente);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.AtualizarUsuario(1, "João", "   "));
            Assert.Equal("O e-mail do usuário é obrigatório.", excecao.Message);
        }

        [Fact]
        public void AtualizarUsuario_ComEmailDuplicadoDeOutroUsuario_DeveLancarExcecao()
        {
            // Arrange
            var usuarioAtual = new Usuario("João", "joao@email.com") { Id = 1 };
            var usuarioComEmailNovo = new Usuario("Maria", "maria@email.com") { Id = 2 };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioAtual);
            repositorioMockado.Setup(r => r.ConsultarUsuarioPorEmail("maria@email.com")).Returns(usuarioComEmailNovo);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.AtualizarUsuario(1, "João", "maria@email.com"));
            Assert.Equal("Já existe outro usuário cadastrado com este e-mail.", excecao.Message);
        }

        [Fact]
        public void AtualizarUsuario_ComEmailIgualDoMesmoUsuario_DeveAtualizarComSucesso()
        {
            // Arrange
            var usuarioExistente = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioExistente);
            repositorioMockado.Setup(r => r.ConsultarUsuarioPorEmail("joao@email.com")).Returns(usuarioExistente);

            // Act
            var resultado = servico.AtualizarUsuario(1, "João Silva", "joao@email.com");

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("João Silva", resultado.Nome);
            Assert.Equal("joao@email.com", resultado.Email);
            repositorioMockado.Verify(r => r.AtualizarUsuario(It.IsAny<Usuario>()), Times.Once);
        }

        #endregion

        #region ExcluirUsuario

        [Fact]
        public void ExcluirUsuario_SemMetas_DeveExcluirComSucesso()
        {
            // Arrange
            var usuarioExistente = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioExistente);
            repositorioMetaFinanceiraMockado.Setup(r => r.ListarMetas()).Returns(new List<MetaFinanceira>());

            // Act
            servico.ExcluirUsuario(1);

            // Assert
            repositorioMockado.Verify(r => r.ExcluirUsuario(1), Times.Once);
        }

        [Fact]
        public void ExcluirUsuario_ComMetas_DeveLancarExcecao()
        {
            // Arrange
            var usuarioExistente = new Usuario("João", "joao@email.com") { Id = 1 };
            var metas = new List<MetaFinanceira>{
                new MetaFinanceira("Casa", 100000m, 1){ Id = 1 }
            };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioExistente);
            repositorioMetaFinanceiraMockado.Setup(r => r.ListarMetas()).Returns(metas);

            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => servico.ExcluirUsuario(1));
            Assert.Equal("Não é possível excluir um usuário que possui metas financeiras.", excecao.Message);
        }

        [Fact]
        public void ExcluirUsuario_ComUsuarioNaoExistente_DeveLancarExcecao()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ConsultarUsuario(999)).Returns((Usuario?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.ExcluirUsuario(999));
            Assert.Equal("Usuário não encontrado.", excecao.Message);
            repositorioMockado.Verify(r => r.ExcluirUsuario(It.IsAny<long>()), Times.Never);
        }

        [Fact]
        public void ExcluirUsuario_ComMetasDeOutroUsuario_DeveExcluirComSucesso()
        {
            // Arrange
            var usuarioExistente = new Usuario("João", "joao@email.com") { Id = 1 };
            var metasDeOutroUsuario = new List<MetaFinanceira>{
                new MetaFinanceira("Casa", 100000m, 2){ Id = 1 }
            };
            repositorioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuarioExistente);
            repositorioMetaFinanceiraMockado.Setup(r => r.ListarMetas()).Returns(metasDeOutroUsuario);

            // Act
            servico.ExcluirUsuario(1);

            // Assert
            repositorioMockado.Verify(r => r.ExcluirUsuario(1), Times.Once);
        }

        #endregion
    }
}