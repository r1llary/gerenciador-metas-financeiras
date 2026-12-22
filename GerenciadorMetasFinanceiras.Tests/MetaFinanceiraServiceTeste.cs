using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Enums;
using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Models;
using GerenciadorMetasFinanceiras.Core.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Text;
using Xunit;

namespace GerenciadorMetasFinanceiras.Tests
{
    public class MetaFinanceiraServiceTeste
    {
        private readonly Mock<IMetaFinanceiraRepository> repositorioMockado;
        private readonly Mock<IUsuarioRepository> repositorioUsuarioMockado;
        private readonly Mock<ITransacaoRepository> repositorioTransacaoMockado;
        private readonly ILogger<MetaFinanceiraService> loggerNulo;
        private readonly MetaFinanceiraService servico;

        public MetaFinanceiraServiceTeste()
        {
            repositorioMockado = new Mock<IMetaFinanceiraRepository>();
            repositorioUsuarioMockado = new Mock<IUsuarioRepository>();
            repositorioTransacaoMockado = new Mock<ITransacaoRepository>();
            loggerNulo = NullLogger<MetaFinanceiraService>.Instance;
            servico = new MetaFinanceiraService(repositorioMockado.Object, repositorioUsuarioMockado.Object, repositorioTransacaoMockado.Object, loggerNulo);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(It.IsAny<long>())).Returns(new List<Transacao>());
        }

        #region ListarMetas

        [Fact]
        public void ExportarMetasCsv_DeveGerarCabecalhoEMetasComValorEconomizado()
        {
            // Arrange
            long metaId = 1;
            var resultado = new ResultadoPaginado<MetaFinanceira>
            {
                Itens = new List<MetaFinanceira> { new MetaFinanceira("Viagem", 5000m, 1) { Id = metaId } },
                TotalRegistros = 1,
                Pagina = 1,
                TamanhoPagina = int.MaxValue
            };
            var transacoes = new List<Transacao>
   {
       new Transacao(metaId, TipoTransacao.Deposito, 1000m) { Id = 1 }
   };
            repositorioMockado.Setup(r => r.ListarMetasPaginado(null, "nome", true, 1, int.MaxValue)).Returns(resultado);
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(new Usuario("Ana", "ana@email.com") { Id = 1 });
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);
            // Act
            byte[] arquivo = servico.ExportarMetasCsv(null, null, null);
            // Assert
            string conteudo = Encoding.UTF8.GetString(arquivo).TrimStart('\uFEFF');
            string[] linhas = conteudo.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            Assert.Equal(2, linhas.Length);
            Assert.Equal("Usuario;Nome;Valor objetivo;Valor economizado", linhas[0]);
            Assert.Equal("Ana;Viagem;5000,00;1000,00", linhas[1]);
        }
        [Fact]
        public void ExportarMetasCsv_ComCampoInvalido_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ExportarMetasCsv(null, "usuario", null));
            Assert.Equal("Campo de ordenação inválido. Use: nome ou valorObjetivo.", excecao.Message);
        }

        [Fact]
        public void ListarMetasPaginado_ComParametrosPadrao_DeveRepassarNomeCrescenteETamanho10()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ListarMetasPaginado(null, "nome", true, 1, 10)).Returns(new ResultadoPaginado<MetaFinanceira> { Pagina = 1, TamanhoPagina = 10 });

            // Act
            servico.ListarMetasPaginado(null, null, null, 1);

            // Assert
            repositorioMockado.Verify(r => r.ListarMetasPaginado(null, "nome", true, 1, 10), Times.Once);
        }

        [Fact]
        public void ListarMetasPaginado_PorValorDecrescente_DeveRepassarParaRepositorio()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ListarMetasPaginado(null, "valorobjetivo", false, 1, 10)).Returns(new ResultadoPaginado<MetaFinanceira> { Pagina = 1, TamanhoPagina = 10 });

            // Act
            servico.ListarMetasPaginado(null, "ValorObjetivo", "DESC", 1);

            // Assert
            repositorioMockado.Verify(r => r.ListarMetasPaginado(null, "valorobjetivo", false, 1, 10), Times.Once);
        }

        [Fact]
        public void ListarMetasPaginado_ComPaginaZero_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ListarMetasPaginado(null, null, null, 0));
            Assert.Equal("A página deve ser maior ou igual a 1.", excecao.Message);
        }

        [Fact]
        public void ListarMetasPaginado_ComCampoInvalido_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ListarMetasPaginado(null, "valorEconomizado", null, 1));
            Assert.Equal("Campo de ordenação inválido. Use: nome ou valorObjetivo.", excecao.Message);
        }

        [Fact]
        public void ListarMetasPaginado_ComUsuarioInexistente_DeveLancarExcecao()
        {
            // Arrange
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(999)).Returns((Usuario?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.ListarMetasPaginado(999, null, null, 1));
            Assert.Equal("Usuário não encontrado.", excecao.Message);
        }


        [Fact]
        public void ListarMetas_ComUsuarioId_DeveListarSomenteMetasDoUsuario()
        {
            // Arrange
            var usuario = new Usuario("João", "joao@email.com") { Id = 1 };
            var metasDoUsuario = new List<MetaFinanceira>{
        new MetaFinanceira("Casa", 100000m, 1){ Id = 1 }
    };
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuario);
            repositorioMockado.Setup(r => r.ListarMetasPorUsuario(1)).Returns(metasDoUsuario);

            // Act
            var resultado = servico.ListarMetas(1);

            // Assert
            Assert.Single(resultado);
            Assert.Equal("Casa", resultado[0].Nome);
            repositorioMockado.Verify(r => r.ListarMetas(), Times.Never);
        }

        [Fact]
        public void ListarMetas_ComUsuarioInexistente_DeveLancarExcecao()
        {
            // Arrange
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(999)).Returns((Usuario?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.ListarMetas(999));
            Assert.Equal("Usuário não encontrado.", excecao.Message);
        }

        [Fact]
        public void ListarMetas_QuandoTemMetas_DeveRetornarLista()
        {
            // Arrange
            var metasEsperadas = new List<MetaFinanceira>{
                new MetaFinanceira("Casa", 100000m, 1){ Id = 1 },
                new MetaFinanceira("Carro", 50000m, 1){ Id = 2 }
            };
            repositorioMockado.Setup(r => r.ListarMetas()).Returns(metasEsperadas);

            // Act
            var resultado = servico.ListarMetas();

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(2, resultado.Count);
            Assert.Equal("Casa", resultado[0].Nome);
            Assert.Equal("Carro", resultado[1].Nome);
        }

        [Fact]
        public void ListarMetas_QuandoNaoTemMetas_DeveRetornarListaVazia()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ListarMetas()).Returns(new List<MetaFinanceira>());

            // Act
            var resultado = servico.ListarMetas();

            // Assert
            Assert.NotNull(resultado);
            Assert.Empty(resultado);
        }

        #endregion

        #region ConsultarMeta

        [Fact]
        public void ObterNomeDoUsuario_ComUsuarioExistente_DeveRetornarNome()
        {
            // Arrange
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(new Usuario("Ana", "ana@email.com") { Id = 1 });

            // Act
            var resultado = servico.ObterNomeDoUsuario(1);

            // Assert
            Assert.Equal("Ana", resultado);
        }

        [Fact]
        public void ObterNomeDoUsuario_ComUsuarioInexistente_DeveRetornarTextoPadrao()
        {
            //Arrange
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(99)).Returns((Usuario?)null);

            // Act
            var resultado = servico.ObterNomeDoUsuario(99);

            //Assert
            Assert.Equal("Usuário não encontrado", resultado);
        }

        [Fact]
        public void ConsultarMeta_QuandoMetaExiste_DeveRetornarMeta()
        {
            // Arrange
            var metaEsperada = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaEsperada);

            // Act
            var resultado = servico.ConsultarMeta(1);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(1, resultado.Id);
            Assert.Equal("Casa", resultado.Nome);
            Assert.Equal(100000m, resultado.ValorObjetivo);
        }

        [Fact]
        public void ConsultarMeta_QuandoMetaNaoExiste_DeveLancarExcecao()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ConsultarMeta(999)).Returns((MetaFinanceira?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.ConsultarMeta(999));
            Assert.Equal("Meta financeira não encontrada.", excecao.Message);
        }

        #endregion

        #region CalcularValorEconomizado

        [Fact]
        public void MetaEstaConcluida_ComValorEconomizadoIgualAoObjetivo_DeveRetornarVerdadeiro()
        {
            // Act
            var resultado = servico.MetaEstaConcluida(1000m, 1000m);
            // Assert
            Assert.True(resultado);
        }
        [Fact]
        public void MetaEstaConcluida_ComValorEconomizadoMenorQueObjetivo_DeveRetornarFalso()
        {
            // Act
            var resultado = servico.MetaEstaConcluida(1000m, 999.99m);
            // Assert
            Assert.False(resultado);
        }
        [Fact]
        public void CalcularPercentualProgresso_ComMetadeEconomizada_DeveRetornar50()
        {
            // Act
            var resultado = servico.CalcularPercentualProgresso(1000m, 500m);
            // Assert
            Assert.Equal(50, resultado);
        }
        [Fact]
        public void CalcularPercentualProgresso_QuaseConcluida_DeveArredondarParaBaixo()
        {
            // Act
            var resultado = servico.CalcularPercentualProgresso(1000m, 999m);
            // Assert
            Assert.Equal(99, resultado);
        }
        [Fact]
        public void CalcularPercentualProgresso_AcimaDoObjetivo_DeveLimitarEm100()
        {
            // Act
            var resultado = servico.CalcularPercentualProgresso(1000m, 1200m);
            // Assert
            Assert.Equal(100, resultado);
        }

        [Fact]
        public void CalcularValorEconomizado_ComDepositosERetiradas_DeveCalcularSaldoCorreto()
        {
            // Arrange
            long metaId = 1;
            var transacoes = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 5000m){ Id = 1 },
                new Transacao(metaId, TipoTransacao.Deposito, 3000m){ Id = 2 },
                new Transacao(metaId, TipoTransacao.Retirada, 1500m){ Id = 3 }
            };
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            var resultado = servico.CalcularValorEconomizado(metaId);

            // Assert
            Assert.Equal(6500m, resultado);
        }

        [Fact]
        public void CalcularValorEconomizado_SemTransacoes_DeveRetornarZero()
        {
            // Arrange
            long metaId = 1;
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(new List<Transacao>());

            // Act
            var resultado = servico.CalcularValorEconomizado(metaId);

            // Assert
            Assert.Equal(0m, resultado);
        }

        [Fact]
        public void CalcularValorEconomizado_ApenasDepositos_DeveRetornarSomaDepositos()
        {
            // Arrange
            long metaId = 1;
            var transacoes = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 1000m){ Id = 1 },
                new Transacao(metaId, TipoTransacao.Deposito, 2000m){ Id = 2 }
            };
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            var resultado = servico.CalcularValorEconomizado(metaId);

            // Assert
            Assert.Equal(3000m, resultado);
        }

        #endregion

        #region CadastrarMeta

        [Fact]
        public void CadastrarMeta_ComDadosValidos_DeveCadastrarComSucesso()
        {
            // Arrange
            var usuario = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuario);

            // Act
            var resultado = servico.CadastrarMeta("Casa", 100000m, 1);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Casa", resultado.Nome);
            Assert.Equal(100000m, resultado.ValorObjetivo);
            Assert.Equal(1, resultado.UsuarioId);
            repositorioMockado.Verify(r => r.CadastrarMeta(It.IsAny<MetaFinanceira>()), Times.Once);
        }

        [Fact]
        public void CadastrarMeta_ComNomeVazio_DeveLancarExcecao()
        {
            // Arrange
            var usuario = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuario);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarMeta("", 100000m, 1));
            Assert.Equal("A meta precisa ter um nome e não pode conter apenas espaços.", excecao.Message);
        }

        [Fact]
        public void CadastrarMeta_ComNomeApenasEspacos_DeveLancarExcecao()
        {
            // Arrange
            var usuario = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuario);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarMeta("   ", 100000m, 1));
            Assert.Equal("A meta precisa ter um nome e não pode conter apenas espaços.", excecao.Message);
        }

        [Fact]
        public void CadastrarMeta_ComValorZero_DeveLancarExcecao()
        {
            // Arrange
            var usuario = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuario);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarMeta("Casa", 0m, 1));
            Assert.Equal("O valor da meta deve ser maior que zero.", excecao.Message);
        }

        [Fact]
        public void CadastrarMeta_ComValorNegativo_DeveLancarExcecao()
        {
            // Arrange
            var usuario = new Usuario("João", "joao@email.com") { Id = 1 };
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1)).Returns(usuario);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarMeta("Casa", -100m, 1));
            Assert.Equal("O valor da meta deve ser maior que zero.", excecao.Message);
        }

        [Fact]
        public void CadastrarMeta_ComUsuarioIdZero_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarMeta("Casa", 100000m, 0));
            Assert.Equal("A meta deve estar vinculada a um usuário válido.", excecao.Message);
        }

        [Fact]
        public void CadastrarMeta_ComUsuarioIdNegativo_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarMeta("Casa", 100000m, -1));
            Assert.Equal("A meta deve estar vinculada a um usuário válido.", excecao.Message);
        }

        [Fact]
        public void CadastrarMeta_ComUsuarioNaoExistente_DeveLancarExcecao()
        {
            // Arrange
            repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(999)).Returns((Usuario?)null);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.CadastrarMeta("Casa", 100000m, 999));
            Assert.Equal("O usuário informado não existe.", excecao.Message);
        }

        #endregion

        #region AtualizarMeta

        [Fact]
        public void AtualizarMeta_ComDadosValidos_DeveAtualizarComSucesso()
        {
            // Arrange
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaExistente);

            // Act
            var resultado = servico.AtualizarMeta(1, "Carro", 50000m);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Carro", resultado.Nome);
            Assert.Equal(50000m, resultado.ValorObjetivo);
            repositorioMockado.Verify(r => r.AtualizarMeta(It.IsAny<MetaFinanceira>()), Times.Once);
        }

        [Fact]
        public void AtualizarMeta_ComMetaNaoExistente_DeveLancarExcecao()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ConsultarMeta(999)).Returns((MetaFinanceira?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.AtualizarMeta(999, "Casa", 100000m));
            Assert.Equal("Meta financeira não encontrada.", excecao.Message);
        }

        [Fact]
        public void AtualizarMeta_ComNomeInvalido_DeveLancarExcecao()
        {
            // Arrange
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaExistente);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.AtualizarMeta(1, "", 100000m));
            Assert.Equal("A meta precisa ter um nome e não pode conter apenas espaços.", excecao.Message);
        }

        [Fact]
        public void AtualizarMeta_ComValorInvalido_DeveLancarExcecao()
        {
            // Arrange
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaExistente);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.AtualizarMeta(1, "Casa", -100m));
            Assert.Equal("O valor da meta deve ser maior que zero.", excecao.Message);
        }

        #endregion

        #region AtualizarMetaParcial

        [Fact]
        public void AtualizarMetaParcial_ApenasComNome_DeveAtualizarApenasNome()
        {
            // Arrange
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaExistente);

            // Act
            var resultado = servico.AtualizarMetaParcial(1, "Carro", null);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Carro", resultado.Nome);
            Assert.Equal(100000m, resultado.ValorObjetivo);
            repositorioMockado.Verify(r => r.AtualizarMeta(It.IsAny<MetaFinanceira>()), Times.Once);
        }

        [Fact]
        public void AtualizarMetaParcial_ApenasComValor_DeveAtualizarApenasValor()
        {
            // Arrange
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaExistente);

            // Act
            var resultado = servico.AtualizarMetaParcial(1, null, 50000m);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Casa", resultado.Nome);
            Assert.Equal(50000m, resultado.ValorObjetivo);
            repositorioMockado.Verify(r => r.AtualizarMeta(It.IsAny<MetaFinanceira>()), Times.Once);
        }

        [Fact]
        public void AtualizarMetaParcial_SemParametros_DeveMantermValores()
        {
            // Arrange
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaExistente);

            // Act
            var resultado = servico.AtualizarMetaParcial(1, null, null);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Casa", resultado.Nome);
            Assert.Equal(100000m, resultado.ValorObjetivo);
            repositorioMockado.Verify(r => r.AtualizarMeta(It.IsAny<MetaFinanceira>()), Times.Once);
        }

        #endregion

        #region ExcluirMeta

        [Fact]
        public void ExcluirMeta_SemTransacoes_DeveExcluirComSucesso()
        {
            // Arrange
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(1)).Returns(new List<Transacao>());

            // Act
            servico.ExcluirMeta(1);

            // Assert
            repositorioMockado.Verify(r => r.ExcluirMeta(1), Times.Once);
        }

        [Fact]
        public void ExcluirMeta_ComTransacoes_DeveLancarExcecao()
        {
            // Arrange
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            var transacoes = new List<Transacao>{
                new Transacao(1, TipoTransacao.Deposito, 1000m){ Id = 1 }
            };
            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(1)).Returns(transacoes);

            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => servico.ExcluirMeta(1));
            Assert.Equal("Não é possível excluir uma meta financeira que possui transações registradas.", excecao.Message);
        }

        [Fact]
        public void ExcluirMeta_ComMetaNaoExistente_DeveLancarExcecao()
        {
            // Arrange
            repositorioMockado.Setup(r => r.ConsultarMeta(999)).Returns((MetaFinanceira?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.ExcluirMeta(999));
            Assert.Equal("Meta financeira não encontrada.", excecao.Message);
            repositorioMockado.Verify(r => r.ExcluirMeta(It.IsAny<long>()), Times.Never);
        }

        [Fact]
        public void ExcluirMeta_ComMultiplasMetas_DeveExcluirApenasUm()
        {
            // Arrange
            var meta1 = new MetaFinanceira("Casa", 100000m, 1) { Id = 1 };
            var meta2 = new MetaFinanceira("Carro", 50000m, 1) { Id = 2 };
            var meta3 = new MetaFinanceira("Viagem", 20000m, 1) { Id = 3 };

            var todasAsMetas = new List<MetaFinanceira> { meta1, meta2, meta3 };

            repositorioMockado.Setup(r => r.ConsultarMeta(1)).Returns(meta1);
            repositorioMockado.Setup(r => r.ConsultarMeta(2)).Returns(meta2);
            repositorioMockado.Setup(r => r.ConsultarMeta(3)).Returns(meta3);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(1)).Returns(new List<Transacao>());
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(2)).Returns(new List<Transacao>());
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(3)).Returns(new List<Transacao>());

            // Act
            servico.ExcluirMeta(1);
            servico.ExcluirMeta(2);
            servico.ExcluirMeta(3);

            // Assert
            repositorioMockado.Verify(r => r.ExcluirMeta(1), Times.Once);
            repositorioMockado.Verify(r => r.ExcluirMeta(2), Times.Once);
            repositorioMockado.Verify(r => r.ExcluirMeta(3), Times.Once);
        }

        [Fact]
        public void AtualizarMeta_ComValorMenorQueEconomizado_DeveLancarExcecao()
        {
            // Arrange
            long metaId = 1;
            var meta = new MetaFinanceira("Viagem", 5000m, 1) { Id = metaId };
            repositorioMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(meta);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId))
                .Returns(new List<Transacao> { new Transacao(metaId, TipoTransacao.Deposito, 1000m) { Id = 1 } });
            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => servico.AtualizarMeta(metaId, "Viagem", 500m));
            Assert.Contains("não pode ser menor que o valor já economizado", excecao.Message);
            repositorioMockado.Verify(r => r.AtualizarMeta(It.IsAny<MetaFinanceira>()), Times.Never);
        }
        [Fact]
        public void AtualizarMeta_ComValorIgualAoEconomizado_DevePermitirAtualizacao()
        {
            // Arrange
            long metaId = 1;
            var meta = new MetaFinanceira("Viagem", 5000m, 1) { Id = metaId };
            repositorioMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(meta);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId))
                .Returns(new List<Transacao> { new Transacao(metaId, TipoTransacao.Deposito, 1000m) { Id = 1 } });
            // Act
            servico.AtualizarMeta(metaId, "Viagem", 1000m);
            // Assert
            repositorioMockado.Verify(r => r.AtualizarMeta(It.IsAny<MetaFinanceira>()), Times.Once);
        }

        #endregion
    }
}