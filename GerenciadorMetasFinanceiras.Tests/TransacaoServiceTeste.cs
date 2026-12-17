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

namespace GerenciadorMetasFinanceiras.Tests{
    public class TransacaoServiceTeste{
        private readonly Mock<ITransacaoRepository> repositorioTransacaoMockado;
        private readonly Mock<IMetaFinanceiraRepository> repositorioMetaMockado;
        private readonly Mock<IUsuarioRepository> repositorioUsuarioMockado;
        private readonly ILogger<MetaFinanceiraService> loggerMetaFinanceiraNulo;
        private readonly ILogger<TransacaoService> loggerTransacaoNulo;
        private readonly MetaFinanceiraService metaFinanceiraServico;
        private readonly TransacaoService servico;

        public TransacaoServiceTeste(){
            repositorioTransacaoMockado = new Mock<ITransacaoRepository>();
            repositorioMetaMockado = new Mock<IMetaFinanceiraRepository>();
            repositorioUsuarioMockado = new Mock<IUsuarioRepository>();
            loggerMetaFinanceiraNulo = NullLogger<MetaFinanceiraService>.Instance;
            loggerTransacaoNulo = NullLogger<TransacaoService>.Instance;

            metaFinanceiraServico = new MetaFinanceiraService(
                repositorioMetaMockado.Object,
                repositorioUsuarioMockado.Object,
                repositorioTransacaoMockado.Object,
                loggerMetaFinanceiraNulo
            );

            servico = new TransacaoService(
                repositorioTransacaoMockado.Object,
                repositorioMetaMockado.Object,
                metaFinanceiraServico,
                loggerTransacaoNulo
            );
        }

        #region ListarTransacoesPorMeta
        [Fact]
        public void ExportarExtratoCsv_DeveGerarCabecalhoETransacaoETransacaoesComSaldo()
        {
            // Arrange

            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = metaId };
            var transacoes = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 100m){ Id = 1 },
                new Transacao(metaId, TipoTransacao.Retirada, 30m){ Id = 2 }
            };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            byte[] arquivo =servico.ExportarExtratoCsv(metaId, null, null);

            // Assert
            string conteudo = Encoding.UTF8.GetString(arquivo).TrimStart('\uFEFF');
            string[] linhas = conteudo.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            Assert.Equal(3, linhas.Length);
            Assert.Equal("Tipo;Valor;Data;Saldo", linhas[0]);
            Assert.StartsWith("Depósito;100,00;", linhas[1]);
            Assert.EndsWith(";100,00", linhas[1]);
            Assert.StartsWith("Retirada;30,00;", linhas[2]);
            Assert.EndsWith(";70,00", linhas[2]);
        }

        [Fact]
        public void ExportarExtratoCsv_ComCampoInvalido_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ExportarExtratoCsv(1, "tipo", null));
            Assert.Equal("Campo de ordenação inválido. Use: data ou valor.", excecao.Message);
        }

        [Fact]
        public void ListarExtratoPaginado_Pagina2_DeveManterSaldoAcumulado()
        {
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = metaId };
            var transacoes = new List<Transacao>();

            for (int i = 1; i <= 12; i++)
            {
                transacoes.Add(new Transacao(metaId, TipoTransacao.Deposito, 100m) { Id = i });
            }

            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            var resultado = servico.ListarExtratoPaginado(metaId, null, null, 2);

            // Assert
            Assert.Equal(2, resultado.Itens.Count);
            Assert.Equal(1100m, resultado.Itens[0].SaldoApos);
            Assert.Equal(1200m, resultado.Itens[1].SaldoApos);
            Assert.Equal(2, resultado.TotalPaginas);
        }

        [Fact]
        public void ListarExtratoPaginado_PorValorDecrescente_DeveManterSaldoDoMomento()
        {
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = metaId };
            var transacoes = new List<Transacao>{
        new Transacao(metaId, TipoTransacao.Deposito, 100m){ Id = 1 },
        new Transacao(metaId, TipoTransacao.Deposito, 300m){ Id = 2 },
        new Transacao(metaId, TipoTransacao.Deposito, 200m){ Id = 3 }
    };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            var resultado = servico.ListarExtratoPaginado(metaId, "valor", "desc", 1);

            // Assert
            Assert.Equal(300m, resultado.Itens[0].Transacao.Valor);
            Assert.Equal(400m, resultado.Itens[0].SaldoApos);
        }

        [Fact]
        public void ListarExtratoPaginado_ComCampoInvalido_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ListarExtratoPaginado(1, "tipo", null, 1));
            Assert.Equal("Campo de ordenação inválido. Use: data ou valor.", excecao.Message);
        }

        [Fact]
        public void ListarExtratoPaginado_ComPaginaZero_DeveLancarExcecao()
        {
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.ListarExtratoPaginado(1, null, null, 0));
            Assert.Equal("A página deve ser maior ou igual a 1.", excecao.Message);
        }

        [Fact]
        public void ListarExtratoPorMeta_ComDepositosERetiradas_DeveCalcularSaldoAcumulado()
        {
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = metaId };
            var transacoes = new List<Transacao>{
        new Transacao(metaId, TipoTransacao.Deposito, 500m){ Id = 1 },
        new Transacao(metaId, TipoTransacao.Deposito, 300m){ Id = 2 },
        new Transacao(metaId, TipoTransacao.Retirada, 200m){ Id = 3 }
    };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            List<ItemExtrato> extrato = servico.ListarExtratoPorMeta(metaId);

            // Assert
            Assert.Equal(3, extrato.Count);
            Assert.Equal(500m, extrato[0].SaldoApos);
            Assert.Equal(800m, extrato[1].SaldoApos);
            Assert.Equal(600m, extrato[2].SaldoApos);
        }

        [Fact]
        public void ListarExtratoPorMeta_SemTransacoes_DeveRetornarListaVazia()
        {
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1) { Id = metaId };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(new List<Transacao>());

            // Act
            List<ItemExtrato> extrato = servico.ListarExtratoPorMeta(metaId);

            // Assert
            Assert.Empty(extrato);
        }

        [Fact]
        public void ListarTransacoesPorMeta_QuandoTemTransacoes_DeveRetornarLista(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            var transacoesEsperadas = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 5000m){ Id = 1 },
                new Transacao(metaId, TipoTransacao.Retirada, 1000m){ Id = 2 }
            };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoesEsperadas);

            // Act
            var resultado = servico.ListarTransacoesPorMeta(metaId);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(2, resultado.Count);
            Assert.Equal(TipoTransacao.Deposito, resultado[0].Tipo);
            Assert.Equal(TipoTransacao.Retirada, resultado[1].Tipo);
        }

        [Fact]
        public void ListarTransacoesPorMeta_ComMetaNaoExistente_DeveLancarExcecao(){
            // Arrange
            long metaId = 999;
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns((MetaFinanceira?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.ListarTransacoesPorMeta(metaId));
            Assert.Equal("Meta financeira não encontrada.", excecao.Message);
        }

        [Fact]
        public void ListarTransacoesPorMeta_SemTransacoes_DeveRetornarListaVazia(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(new List<Transacao>());

            // Act
            var resultado = servico.ListarTransacoesPorMeta(metaId);

            // Assert
            Assert.NotNull(resultado);
            Assert.Empty(resultado);
        }

        #endregion

        #region RegistrarTransacao

        [Fact]
        public void RegistrarTransacao_DepositoComMetaConcluida_DeveLancarExcecao()
        {
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 1000m, 1) { Id = metaId };
            var transacoes = new List<Transacao>{
       new Transacao(metaId, TipoTransacao.Deposito, 1000m){ Id = 1 }
   };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);
            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 100m));
            Assert.Equal("Esta meta já foi concluída. Não é possível fazer novos depósitos.", excecao.Message);
        }
        [Fact]
        public void RegistrarTransacao_DepositoQueUltrapassaObjetivo_DeveLancarExcecao()
        {
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 1000m, 1) { Id = metaId };
            var transacoes = new List<Transacao>{
       new Transacao(metaId, TipoTransacao.Deposito, 800m){ Id = 1 }
   };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);
            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 500m));
            Assert.Equal("O depósito ultrapassa o valor objetivo da meta. Faltam R$ 200,00 para concluí-lá.", excecao.Message);
        }
        [Fact]
        public void RegistrarTransacao_DepositoQueCompletaObjetivo_DeveRegistrar()
        {
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 1000m, 1) { Id = metaId };
            var transacoes = new List<Transacao>{
       new Transacao(metaId, TipoTransacao.Deposito, 800m){ Id = 1 }
   };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);
            // Act
            var resultado = servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 200m);
            // Assert
            Assert.Equal(200m, resultado.Valor);
            repositorioTransacaoMockado.Verify(r => r.CadastrarTransacao(It.IsAny<Transacao>()), Times.Once);
        }
        [Fact]
        public void RegistrarTransacao_RetiradaComMetaConcluida_DeveRegistrar()
        {
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 1000m, 1) { Id = metaId };
            var transacoes = new List<Transacao>{
       new Transacao(metaId, TipoTransacao.Deposito, 1000m){ Id = 1 }
   };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);
            // Act
            var resultado = servico.RegistrarTransacao(metaId, TipoTransacao.Retirada, 300m);
            // Assert
            Assert.Equal(TipoTransacao.Retirada, resultado.Tipo);
            repositorioTransacaoMockado.Verify(r => r.CadastrarTransacao(It.IsAny<Transacao>()), Times.Once);
        }

        [Fact]
        public void RegistrarTransacao_ComDadosValidos_DeveRegistrarDeposito(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(new List<Transacao>());

            // Act
            var resultado = servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 5000m);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(metaId, resultado.MetaFinanceiraId);
            Assert.Equal(TipoTransacao.Deposito, resultado.Tipo);
            Assert.Equal(5000m, resultado.Valor);
            repositorioTransacaoMockado.Verify(r => r.CadastrarTransacao(It.IsAny<Transacao>()), Times.Once);
        }

        [Fact]
        public void RegistrarTransacao_ComMetaIdZero_DeveLancarExcecao(){
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.RegistrarTransacao(0, TipoTransacao.Deposito, 5000m));
            Assert.Equal("A transação deve estar vinculada a uma meta financeira.", excecao.Message);
        }

        [Fact]
        public void RegistrarTransacao_ComMetaIdNegativo_DeveLancarExcecao(){
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.RegistrarTransacao(-1, TipoTransacao.Deposito, 5000m));
            Assert.Equal("A transação deve estar vinculada a uma meta financeira.", excecao.Message);
        }

        [Fact]
        public void RegistrarTransacao_ComValorZero_DeveLancarExcecao(){
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.RegistrarTransacao(1, TipoTransacao.Deposito, 0m));
            Assert.Equal("O valor da transação deve ser maior que zero.", excecao.Message);
        }

        [Fact]
        public void RegistrarTransacao_ComValorNegativo_DeveLancarExcecao(){
            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.RegistrarTransacao(1, TipoTransacao.Deposito, -100m));
            Assert.Equal("O valor da transação deve ser maior que zero.", excecao.Message);
        }

        [Fact]
        public void RegistrarTransacao_ComMetaNaoExistente_DeveLancarExcecao(){
            // Arrange
            long metaId = 999;
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns((MetaFinanceira?)null);

            // Act & Assert
            var excecao = Assert.Throws<KeyNotFoundException>(() => servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 5000m));
            Assert.Equal("Meta financeira não encontrada.", excecao.Message);
        }

        [Fact]
        public void RegistrarTransacao_RetiradaMaiorQueSaldo_DeveLancarExcecao(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            var transacoes = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 1000m){ Id = 1 }
            };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => servico.RegistrarTransacao(metaId, TipoTransacao.Retirada, 2000m));
            Assert.Equal("O valor da retirada não pode ser maior que o saldo disponível.", excecao.Message);
        }

        [Fact]
        public void RegistrarTransacao_RetiradaIgualAoSaldo_DeveRegistrarComSucesso(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            var transacoes = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 1000m){ Id = 1 }
            };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            var resultado = servico.RegistrarTransacao(metaId, TipoTransacao.Retirada, 1000m);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(metaId, resultado.MetaFinanceiraId);
            Assert.Equal(TipoTransacao.Retirada, resultado.Tipo);
            Assert.Equal(1000m, resultado.Valor);
            repositorioTransacaoMockado.Verify(r => r.CadastrarTransacao(It.IsAny<Transacao>()), Times.Once);
        }

        [Fact]
        public void RegistrarTransacao_RetiradaMenorQueSaldo_DeveRegistrarComSucesso(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            var transacoes = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 5000m){ Id = 1 }
            };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            var resultado = servico.RegistrarTransacao(metaId, TipoTransacao.Retirada, 2000m);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(metaId, resultado.MetaFinanceiraId);
            Assert.Equal(TipoTransacao.Retirada, resultado.Tipo);
            Assert.Equal(2000m, resultado.Valor);
            repositorioTransacaoMockado.Verify(r => r.CadastrarTransacao(It.IsAny<Transacao>()), Times.Once);
        }

        [Fact]
        public void RegistrarTransacao_RetiradaSemSaldo_DeveLancarExcecao(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(new List<Transacao>());

            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => servico.RegistrarTransacao(metaId, TipoTransacao.Retirada, 1000m));
            Assert.Equal("O valor da retirada não pode ser maior que o saldo disponível.", excecao.Message);
        }

        [Fact]
        public void RegistrarTransacao_ComMultiplasTransacoes_DeveCalcularSaldoCorreto(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            var transacoes = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 5000m){ Id = 1 },
                new Transacao(metaId, TipoTransacao.Deposito, 3000m){ Id = 2 },
                new Transacao(metaId, TipoTransacao.Retirada, 1500m){ Id = 3 }
            };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId)).Returns(transacoes);

            // Act
            var resultado = servico.RegistrarTransacao(metaId, TipoTransacao.Retirada, 2000m);

                // Assert
            Assert.NotNull(resultado);
            Assert.Equal(2000m, resultado.Valor);
            repositorioTransacaoMockado.Verify(r => r.CadastrarTransacao(It.IsAny<Transacao>()), Times.Once);
        }

        [Fact]
        public void RegistrarTransacao_ComTipoInvalido_DeveLancarExcecao(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);

            // Act & Assert
            var excecao = Assert.Throws<ArgumentException>(() => servico.RegistrarTransacao(metaId, (TipoTransacao)999, 5000m));
            Assert.Equal("O tipo de transação informado é inválido.", excecao.Message);
        }

        [Fact]
        public void RegistrarTransacao_DepositoAposRetirada_DeveAumentarSaldo(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);

            var transacoes1 = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 10000m){ Id = 1 }
            };
            var transacoes2 = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 10000m){ Id = 1 },
                new Transacao(metaId, TipoTransacao.Retirada, 3000m){ Id = 2 }
            };
            var transacoes3 = new List<Transacao>{
                new Transacao(metaId, TipoTransacao.Deposito, 10000m){ Id = 1 },
                new Transacao(metaId, TipoTransacao.Retirada, 3000m){ Id = 2 },
                new Transacao(metaId, TipoTransacao.Deposito, 5000m){ Id = 3 }
            };

            var sequencia = new Queue<List<Transacao>>();
            sequencia.Enqueue(transacoes1);
            sequencia.Enqueue(transacoes2);
            sequencia.Enqueue(transacoes3);

            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId))
                .Returns(() => sequencia.Count > 0 ? sequencia.Dequeue() : new List<Transacao>());

            // Act
            var primeiroDeposito = servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 10000m);
            var retirada = servico.RegistrarTransacao(metaId, TipoTransacao.Retirada, 3000m);
            var segundoDeposito = servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 5000m);

            // Assert
            Assert.NotNull(segundoDeposito);
            Assert.Equal(metaId, segundoDeposito.MetaFinanceiraId);
            Assert.Equal(TipoTransacao.Deposito, segundoDeposito.Tipo);
            Assert.Equal(5000m, segundoDeposito.Valor);
            repositorioTransacaoMockado.Verify(r => r.CadastrarTransacao(It.IsAny<Transacao>()), Times.Exactly(3));
        }

        [Fact]
        public void RegistrarTransacao_MultiplosCiclosDepositoRetirada_DeveCalcularCorretamente(){
            // Arrange
            long metaId = 1;
            var metaExistente = new MetaFinanceira("Casa", 100000m, 1){ Id = metaId };
            repositorioMetaMockado.Setup(r => r.ConsultarMeta(metaId)).Returns(metaExistente);

            var todasAsTransacoes = new List<Transacao>();
            repositorioTransacaoMockado.Setup(r => r.ListarTransacoesPorMeta(metaId))
                .Returns(() => todasAsTransacoes.ToList());

            // Act - Ciclo 1: Deposita 10000
            var transacao1 = servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 10000m);
            todasAsTransacoes.Add(new Transacao(metaId, TipoTransacao.Deposito, 10000m){ Id = 1 });
            var saldo1 = metaFinanceiraServico.CalcularValorEconomizado(metaId);

            // Ciclo 2: Retirada de 4000
            var transacao2 = servico.RegistrarTransacao(metaId, TipoTransacao.Retirada, 4000m);
            todasAsTransacoes.Add(new Transacao(metaId, TipoTransacao.Retirada, 4000m){ Id = 2 });
            var saldo2 = metaFinanceiraServico.CalcularValorEconomizado(metaId);

            // Ciclo 3: Novo depósito de 5000
            var transacao3 = servico.RegistrarTransacao(metaId, TipoTransacao.Deposito, 5000m);
            todasAsTransacoes.Add(new Transacao(metaId, TipoTransacao.Deposito, 5000m){ Id = 3 });
            var saldoFinal = metaFinanceiraServico.CalcularValorEconomizado(metaId);

            // Assert
            Assert.Equal(10000m, saldo1);
            Assert.Equal(6000m, saldo2);
            Assert.Equal(11000m, saldoFinal);
            repositorioTransacaoMockado.Verify(r => r.CadastrarTransacao(It.IsAny<Transacao>()), Times.Exactly(3));
        }

        #endregion
    }
}
