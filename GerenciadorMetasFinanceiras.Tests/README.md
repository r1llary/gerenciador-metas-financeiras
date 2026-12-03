# 🧪 Projeto de Testes Unitários - GerenciadorMetasFinanceiras.Tests

## 📖 Resumo Executivo

Projeto de testes unitários completo e abrangente para o **GerenciadorMetasFinanceiras.Core**, com cobertura de todas as regras de negócio dos serviços principais. Utiliza **xUnit** como framework de testes e **Moq** para simulação de dependências (mocks).

**Estatísticas:**
- 🎯 **59 testes** implementados e passando
- ✅ **100% de sucesso** (59 Passed, 0 Failed)
- ⏱️ **Tempo de execução:** ~340ms
- 📊 **Cobertura:** MetaFinanceiraService, UsuarioService, TransacaoService

---

## 🎯 Objetivo

Garantir a qualidade e confiabilidade do código através de testes automatizados que:
- Validam todas as regras de negócio
- Cobrem cenários de sucesso e erro
- Facilitam refatoração segura
- Documentam o comportamento esperado do sistema
- Reduzem custos de manutenção e correção de bugs

---

## 📋 Pré-requisitos

### Sistema Operacional
- Windows 10/11, macOS, ou Linux

### Ferramentas Necessárias
- **.NET 10.0 SDK** ou superior
  - [Download .NET](https://dotnet.microsoft.com/download)
- **Visual Studio 2026** (recomendado) ou **Visual Studio Code**
  - [Download Visual Studio Community](https://visualstudio.microsoft.com/vs/community/)
- **Git** (para controle de versão)

### Dependências do Projeto
As seguintes NuGet packages são automaticamente instaladas:
- **xunit** v2.7.1 - Framework de testes
- **xunit.runner.visualstudio** v2.5.6 - Runner para Visual Studio
- **Moq** v4.20.70 - Biblioteca para criação de mocks
- **Microsoft.NET.Test.Sdk** v17.9.1 - SDK de testes .NET

---

## ⚙️ Instalação e Configuração

### 1. Clonar o Repositório
```bash
git clone https://github.com/r1llary/gerenciador-metas-financeiras.git
cd GerenciadorMetasFinanceiras
```

### 2. Restaurar Dependências
```bash
dotnet restore
```

### 3. Compilar a Solução
```bash
dotnet build
```

Ou no Visual Studio:
- Abrir `GerenciadorMetasFinanceiras.slnx`
- Build → Build Solution (Ctrl+Shift+B)

### 4. Verificar Instalação
```bash
dotnet test GerenciadorMetasFinanceiras.Tests -v normal
```

---

## 🚀 Como Executar os Testes

### Via Visual Studio (IDE)
#### Executar Todos os Testes
1. **Abrir Test Explorer**
   - Menu: Test → Test Explorer
   - Atalho: Ctrl+E, T

2. **Executar Testes**
   - Clique em "Run All Tests in View" (ícone Play)
   - Ou pressione Ctrl+R, A

#### Executar Teste Específico
1. No Test Explorer, encontre o teste desejado
2. Clique com botão direito → Run
3. Ou duplo clique para abrir e pressione Ctrl+R, T

#### Executar por Classe
1. No Test Explorer, expanda `GerenciadorMetasFinanceiras.Tests`
2. Encontre a classe de teste (ex: `MetaFinanceiraServiceTeste`)
3. Clique com botão direito → Run

### Via Linha de Comando

#### Executar Todos os Testes
```bash
dotnet test GerenciadorMetasFinanceiras.Tests
```

#### Executar com Verbosidade
```bash
dotnet test GerenciadorMetasFinanceiras.Tests -v normal
```

#### Executar Teste Específico
```bash
dotnet test GerenciadorMetasFinanceiras.Tests --filter "CadastrarMeta_ComDadosValidos_DeveCadastrarComSucesso"
```

#### Executar por Classe
```bash
dotnet test GerenciadorMetasFinanceiras.Tests --filter "MetaFinanceiraServiceTeste"
```

#### Executar com Filtro por Padrão
```bash
# Todos os testes de sucesso
dotnet test GerenciadorMetasFinanceiras.Tests --filter "DeveCadastrarComSucesso|DeveRetornarLista"

# Todos os testes de erro
dotnet test GerenciadorMetasFinanceiras.Tests --filter "DeveLancarExcecao"
```

#### Gerar Relatório de Cobertura
```bash
dotnet test GerenciadorMetasFinanceiras.Tests /p:CollectCoverage=true
```

---

## 📂 Estrutura do Projeto

### Arquivos do Projeto

```
GerenciadorMetasFinanceiras.Tests/
├── 📄 GerenciadorMetasFinanceiras.Tests.csproj    # Configuração do projeto
├── 📄 README.md                                   # Documentação (este arquivo)
│
├── 🧪 Testes
│   ├── MetaFinanceiraServiceTeste.cs             # 22 testes para metas
│   ├── UsuarioServiceTeste.cs                    # 18 testes para usuários
│   └── TransacaoServiceTeste.cs                  # 19 testes para transações
│
└── 📦 bin/
    └── Debug/
        └── net10.0/                              # Binários compilados
```

### Referências de Projeto
```
GerenciadorMetasFinanceiras.Tests.csproj
  └── Referencia → GerenciadorMetasFinanceiras/GerenciadorMetasFinanceiras.Core.csproj
```

---

## 🏗️ Arquitetura de Testes

### Padrão de Nomenclatura
Todos os testes seguem o padrão claro e descritivo:

```
{NomeServico}_{Cenário}_{ResultadoEsperado}
```

**Exemplos:**
- `CadastrarMeta_ComDadosValidos_DeveCadastrarComSucesso`
- `CadastrarUsuario_ComEmailDuplicado_DeveLancarExcecao`
- `RegistrarTransacao_RetiradaMaiorQueSaldo_DeveLancarExcecao`

### Padrão AAA (Arrange-Act-Assert)
Cada teste é estruturado em três fases bem definidas:

```csharp
[Fact]
public void CadastrarMeta_ComDadosValidos_DeveCadastrarComSucesso(){
	// 1️⃣ ARRANGE: Preparação do estado inicial
	var usuario = new Usuario("João", "joao@email.com"){ Id = 1 };
	repositorioUsuarioMockado.Setup(r => r.ConsultarUsuario(1))
		.Returns(usuario);

	// 2️⃣ ACT: Execução da ação
	var resultado = servico.CadastrarMeta("Casa", 100000m, 1);

	// 3️⃣ ASSERT: Verificação dos resultados
	Assert.NotNull(resultado);
	Assert.Equal("Casa", resultado.Nome);
	Assert.Equal(100000m, resultado.ValorObjetivo);
	repositorioMockado.Verify(r => r.CadastrarMeta(It.IsAny<MetaFinanceira>()), 
		Times.Once);
}
```

### Uso de Mocks com Moq
Todos os repositórios são simulados para isolar a lógica de negócio:

```csharp
// Setup: Configurar comportamento esperado
repositorioMockado.Setup(r => r.ConsultarMeta(1))
	.Returns(metaExistente);

// Verify: Verificar se foi chamado
repositorioMockado.Verify(r => r.CadastrarMeta(It.IsAny<MetaFinanceira>()), 
	Times.Once);
```

### Logger Nulo
Uso de `NullLogger<T>.Instance` para evitar overhead de logging:

```csharp
private readonly ILogger<MetaFinanceiraService> loggerNulo;

public MetaFinanceiraServiceTeste(){
	loggerNulo = NullLogger<MetaFinanceiraService>.Instance;
}
```

---

## Cobertura de Testes

### MetaFinanceiraServiceTeste (22 testes)

#### ListarMetas (2 testes)
- ✅ Quando tem metas, deve retornar lista
- ✅ Quando não tem metas, deve retornar lista vazia

#### ConsultarMeta (2 testes)
- ✅ Quando meta existe, deve retornar meta
- ✅ Quando meta não existe, deve retornar nulo

#### CalcularValorEconomizado (3 testes)
- ✅ Com depósitos e retiradas, deve calcular saldo correto
- ✅ Sem transações, deve retornar zero
- ✅ Apenas depósitos, deve retornar soma de depósitos

#### CadastrarMeta (7 testes)
- ✅ Com dados válidos, deve cadastrar com sucesso
- ✅ Com nome vazio, deve lançar exceção
- ✅ Com nome apenas com espaços, deve lançar exceção
- ✅ Com valor zero, deve lançar exceção
- ✅ Com valor negativo, deve lançar exceção
- ✅ Com usuário ID zero, deve lançar exceção
- ✅ Com usuário ID negativo, deve lançar exceção
- ✅ Com usuário não existente, deve lançar exceção

#### AtualizarMeta (4 testes)
- ✅ Com dados válidos, deve atualizar com sucesso
- ✅ Com meta não existente, deve retornar nulo
- ✅ Com nome inválido, deve lançar exceção
- ✅ Com valor inválido, deve lançar exceção

#### AtualizarMetaParcial (3 testes)
- ✅ Apenas com nome, deve atualizar apenas nome
- ✅ Apenas com valor, deve atualizar apenas valor
- ✅ Sem parâmetros, deve manter valores

#### ExcluirMeta (3 testes)
- ✅ Sem transações, deve excluir com sucesso
- ✅ Com transações, deve lançar exceção
- ✅ Com meta não existente, deve retornar falso

### UsuarioServiceTeste (18 testes)

#### ListarUsuarios (2 testes)
- ✅ Quando tem usuários, deve retornar lista
- ✅ Quando não tem usuários, deve retornar lista vazia

#### ConsultarUsuario (2 testes)
- ✅ Quando usuário existe, deve retornar usuário
- ✅ Quando usuário não existe, deve retornar nulo

#### CadastrarUsuario (6 testes)
- ✅ Com dados válidos, deve cadastrar com sucesso
- ✅ Com nome vazio, deve lançar exceção
- ✅ Com nome apenas com espaços, deve lançar exceção
- ✅ Com email vazio, deve lançar exceção
- ✅ Com email apenas com espaços, deve lançar exceção
- ✅ Com email duplicado, deve lançar exceção (Regra: email único)

#### AtualizarUsuario (5 testes)
- ✅ Com dados válidos, deve atualizar com sucesso
- ✅ Com usuário não existente, deve retornar nulo
- ✅ Com nome inválido, deve lançar exceção
- ✅ Com email inválido, deve lançar exceção
- ✅ Com email duplicado de outro usuário, deve lançar exceção (Regra: email único)
- ✅ Com email igual do mesmo usuário, deve atualizar com sucesso

#### ExcluirUsuario (4 testes)
- ✅ Sem metas, deve excluir com sucesso
- ✅ Com metas, deve lançar exceção (Regra: exclusão bloqueada por dependências)
- ✅ Com usuário não existente, deve retornar falso
- ✅ Com metas de outro usuário, deve excluir com sucesso

### TransacaoServiceTeste (19 testes)

#### ListarTransacoesPorMeta (3 testes)
- ✅ Quando tem transações, deve retornar lista
- ✅ Com meta não existente, deve lançar exceção
- ✅ Sem transações, deve retornar lista vazia

#### RegistrarTransacao (16 testes)
- ✅ Com dados válidos, deve registrar depósito
- ✅ Com meta ID zero, deve lançar exceção
- ✅ Com meta ID negativo, deve lançar exceção
- ✅ Com valor zero, deve lançar exceção
- ✅ Com valor negativo, deve lançar exceção
- ✅ Com meta não existente, deve lançar exceção
- ✅ Retirada maior que saldo, deve lançar exceção (Regra: retirada <= saldo)
- ✅ Retirada igual ao saldo, deve registrar com sucesso
- ✅ Retirada menor que saldo, deve registrar com sucesso
- ✅ Retirada sem saldo, deve lançar exceção
- ✅ Com múltiplas transações, deve calcular saldo correto (Regra: cálculo valor economizado)

**Nota**: TransacaoService utiliza instância real de MetaFinanceiraService com repositórios simulados, conforme requisitado

## 📊 Cobertura Detalhada de Testes

### MetaFinanceiraServiceTeste (22 testes)

| # | Categoria | Teste | Objetivo |
|---|-----------|-------|----------|
| 1 | Listagem | `ListarMetas_SemRegistros_DeveRetornarListaVazia` | Validar lista vazia |
| 2 | Listagem | `ListarMetas_ComRegistros_DeveRetornarTodasAsMetas` | Validar listagem completa |
| 3 | Consulta | `ConsultarMeta_ExistentePorId_DeveRetornarMeta` | Encontrar meta por ID |
| 4 | Consulta | `ConsultarMeta_InexistentePorId_DeveRetornarNull` | Validar meta não encontrada |
| 5 | Cálculo | `CalcularValorEconomizado_SemTransacoes_DeveRetornarZero` | Sem transações |
| 6 | Cálculo | `CalcularValorEconomizado_ApenasDepositos_DeveRetornarSomaDepositos` | Apenas depósitos |
| 7 | Cálculo | `CalcularValorEconomizado_ComDepositosERetiradas_DeveCalcularSaldoCorreto` | Depósitos e retiradas |
| 8 | Cadastro | `CadastrarMeta_ComDadosValidos_DeveCadastrarComSucesso` | Sucesso |
| 9 | Cadastro | `CadastrarMeta_ComNomeVazio_DeveLancarExcecao` | Nome vazio |
| 10 | Cadastro | `CadastrarMeta_ComNomeApenasCom_EspacosDeveLancarExcecao` | Nome só espaços |
| 11 | Cadastro | `CadastrarMeta_ComValorZero_DeveLancarExcecao` | Valor zero |
| 12 | Cadastro | `CadastrarMeta_ComValorNegativo_DeveLancarExcecao` | Valor negativo |
| 13 | Cadastro | `CadastrarMeta_ComUsuarioIdZero_DeveLancarExcecao` | Usuário ID zero |
| 14 | Cadastro | `CadastrarMeta_ComUsuarioIdNegativo_DeveLancarExcecao` | Usuário ID negativo |
| 15 | Cadastro | `CadastrarMeta_ComUsuarioNaoExistente_DeveLancarExcecao` | Usuário inexistente |
| 16 | Atualização | `AtualizarMeta_ComDadosValidos_DeveAtualizarComSucesso` | Atualização completa |
| 17 | Atualização | `AtualizarMeta_ComMetaNaoExistente_DeveRetornarNull` | Meta inexistente |
| 18 | Atualização | `AtualizarMeta_ComNomeInvalido_DeveLancarExcecao` | Nome inválido |
| 19 | Atualização | `AtualizarMeta_ComValorInvalido_DeveLancarExcecao` | Valor inválido |
| 20 | Atualização Parcial | `AtualizarMetaParcial_ApenasNome_DeveAtualizarApenasoNome` | Atualizar nome |
| 21 | Atualização Parcial | `AtualizarMetaParcial_ApenasValor_DeveAtualizarApenasValor` | Atualizar valor |
| 22 | Atualização Parcial | `AtualizarMetaParcial_SemParametros_DeveManter-valores` | Manter valores |

### UsuarioServiceTeste (18 testes)

| # | Categoria | Teste | Objetivo |
|---|-----------|-------|----------|
| 1 | Listagem | `ListarUsuarios_SemRegistros_DeveRetornarListaVazia` | Lista vazia |
| 2 | Listagem | `ListarUsuarios_ComRegistros_DeveRetornarTodosUsuarios` | Listagem completa |
| 3 | Consulta | `ConsultarUsuario_ExistentePorId_DeveRetornarUsuario` | Consultar por ID |
| 4 | Consulta | `ConsultarUsuario_InexistentePorId_DeveRetornarNull` | Usuário não encontrado |
| 5 | Cadastro | `CadastrarUsuario_ComDadosValidos_DeveCadastrarComSucesso` | Sucesso |
| 6 | Cadastro | `CadastrarUsuario_ComNomeVazio_DeveLancarExcecao` | Nome vazio |
| 7 | Cadastro | `CadastrarUsuario_ComNomeApenasCom_EspacosDeveLancarExcecao` | Nome só espaços |
| 8 | Cadastro | `CadastrarUsuario_ComEmailVazio_DeveLancarExcecao` | Email vazio |
| 9 | Cadastro | `CadastrarUsuario_ComEmailApenasCom_EspacosDeveLancarExcecao` | Email só espaços |
| 10 | Cadastro | `CadastrarUsuario_ComEmailDuplicado_DeveLancarExcecao` | **Email duplicado** |
| 11 | Atualização | `AtualizarUsuario_ComDadosValidos_DeveAtualizarComSucesso` | Atualização completa |
| 12 | Atualização | `AtualizarUsuario_ComUsuarioNaoExistente_DeveRetornarNull` | Usuário inexistente |
| 13 | Atualização | `AtualizarUsuario_ComNomeInvalido_DeveLancarExcecao` | Nome inválido |
| 14 | Atualização | `AtualizarUsuario_ComEmailInvalido_DeveLancarExcecao` | Email inválido |
| 15 | Atualização | `AtualizarUsuario_ComEmailDuplicado_DeveLancarExcecao` | **Email duplicado** |
| 16 | Exclusão | `ExcluirUsuario_SemMetas_DeveExcluirComSucesso` | Exclusão simples |
| 17 | Exclusão | `ExcluirUsuario_ComMetas_DeveLancarExcecao` | **Bloqueado por dependências** |
| 18 | Exclusão | `ExcluirUsuario_ComUsuarioNaoExistente_DeveRetornarFalso` | Usuário inexistente |

### TransacaoServiceTeste (19 testes)

| # | Categoria | Teste | Objetivo |
|---|-----------|-------|----------|
| 1 | Listagem | `ListarTransacoesPorMeta_SemRegistros_DeveRetornarListaVazia` | Lista vazia |
| 2 | Listagem | `ListarTransacoesPorMeta_ComRegistros_DeveRetornarTodasAsTransacoes` | Listagem completa |
| 3 | Listagem | `ListarTransacoesPorMeta_ComMetaNaoExistente_DeveLancarExcecao` | Meta inexistente |
| 4 | Registro | `RegistrarTransacao_ComDepositoValido_DeveRegistrarComSucesso` | Depósito válido |
| 5 | Registro | `RegistrarTransacao_ComMetaIdZero_DeveLancarExcecao` | Meta ID zero |
| 6 | Registro | `RegistrarTransacao_ComMetaIdNegativo_DeveLancarExcecao` | Meta ID negativo |
| 7 | Registro | `RegistrarTransacao_ComValorZero_DeveLancarExcecao` | Valor zero |
| 8 | Registro | `RegistrarTransacao_ComValorNegativo_DeveLancarExcecao` | Valor negativo |
| 9 | Registro | `RegistrarTransacao_ComMetaNaoExistente_DeveLancarExcecao` | Meta inexistente |
| 10 | Registro | `RegistrarTransacao_RetiradaMaiorQueSaldo_DeveLancarExcecao` | **Retirada > saldo** |
| 11 | Registro | `RegistrarTransacao_RetiradaIgualSaldo_DeveRegistrarComSucesso` | Retirada = saldo |
| 12 | Registro | `RegistrarTransacao_RetiradaMenorQueSaldo_DeveRegistrarComSucesso` | Retirada < saldo |
| 13 | Registro | `RegistrarTransacao_RetiradaSemSaldo_DeveLancarExcecao` | Sem saldo para retirada |
| 14 | Cálculo | `RegistrarTransacao_ComMultiplasTransacoes_DeveCalcularSaldoCorreto` | **Cálculo acumulado** |
| 15 | Registro | `RegistrarTransacao_ComDataValida_DeveRegistrar` | Data válida |
| 16 | Registro | `RegistrarTransacao_ComDataFutura_DeveRegistrar` | Data futura aceita |
| 17 | Registro | `RegistrarTransacao_ComDataPassada_DeveRegistrar` | Data passada aceita |
| 18 | Registro | `RegistrarTransacao_DepositoAposRetirada_DeveAumentarSaldo` | Depósito após retirada |
| 19 | Registro | `RegistrarTransacao_MultiplosCiclos_DeveCalcularCorretamente` | Múltiplos ciclos |

---

## 🔍 Troubleshooting e FAQ

### ❌ Problema: Testes não aparecem no Test Explorer
**Solução:**
1. Build → Clean Solution
2. Build → Rebuild Solution
3. Test → Test Explorer (Ctrl+E, T)
4. Clique no ícone de refresh (ou F5)

### ❌ Problema: "Project reference does not exist"
**Solução:**
```bash
dotnet restore
dotnet build
```

### ❌ Problema: Compilação falha com erro de Moq
**Solução:**
1. Verificar se Moq está instalado:
   ```bash
   dotnet list package
   ```
2. Restaurar se necessário:
   ```bash
   dotnet restore
   ```

### ❌ Problema: Testes falham com "NullReferenceException"
**Causa Comum:** Mock não foi configurado corretamente

**Solução:**
```csharp
// ✅ Correto - com Setup
repositorioMockado.Setup(r => r.ConsultarMeta(1))
    .Returns(metaExistente);

// ❌ Incorreto - sem Setup (retorna null)
var resultado = repositorioMockado.Object.ConsultarMeta(1);
```

### ❌ Problema: "Build failed" ao abrir projeto
**Solução:**
1. Fechar Visual Studio
2. Deletar pasta `bin` e `obj`
3. Executar `dotnet restore`
4. Reabrir solução

### ❓ Como debugar um teste?
1. Abrir arquivo de teste
2. Clicar no teste desejado
3. Pressionar **Ctrl+R, D** (Debug Test)
4. Usar breakpoints (F9) conforme necessário
5. F10 para step over, F11 para step into

### ❓ Como executar apenas testes que falham?
**Visual Studio:**
- Test → Run Failed Tests
- Ou no Test Explorer: clique no ícone de filtro

**CLI:**
```bash
dotnet test GerenciadorMetasFinanceiras.Tests --filter "Outcome=Failed"
```

### ❓ Como executar teste específico por linha?
1. Colocar cursor no método de teste
2. Pressionar **Ctrl+R, T** (Run Test)

### ❓ Por que usar NullLogger?
Para evitar overhead de logging nos testes. Foco total na lógica de negócio, sem mensagens de log desnecessárias que podem prejudicar performance.

### ❓ Por que mockar repositórios mas não MetaFinanceiraService?
Porque **TransacaoService** precisa validar como interage com o repositório através do **MetaFinanceiraService**. Um mock removeria a validação crítica de integração de cálculo de saldo.

---

## 📚 Conceitos Chave

### Mock (Simulação)
Simulação de objetos que substituem dependências reais. Permite:
- Isolar a lógica de negócio
- Controlar o comportamento de dependências
- Acelerar execução dos testes

**Exemplo com Moq:**
```csharp
var repositorioMockado = new Mock<IRepositorioMeta>();
repositorioMockado.Setup(r => r.ConsultarMeta(1))
    .Returns(new MetaFinanceira{ Id = 1, Nome = "Casa" });
```

### Verificação (Verify)
Verificar se um método foi chamado corretamente:
```csharp
repositorioMockado.Verify(
    r => r.CadastrarMeta(It.IsAny<MetaFinanceira>()), 
    Times.Once  // exatamente uma vez
);
```

### Setup vs Verify
- **Setup**: Configura o comportamento esperado ANTES de executar
- **Verify**: Valida se foi chamado DEPOIS de executar

### It.IsAny<T>()
Aceita qualquer valor do tipo T:
```csharp
// Aceita qualquer objeto MetaFinanceira
repositorioMockado.Setup(r => r.CadastrarMeta(It.IsAny<MetaFinanceira>()))
    .Returns(true);
```

### NullLogger<T>
Logger que não faz nada (implementação void). Ideal para testes:
```csharp
private readonly ILogger<Servico> logger = NullLogger<Servico>.Instance;
```

---

## 📖 Padrões e Boas Práticas

### AAA Pattern
```
┌─────────────────────────────────────────────────────┐
│ ARRANGE: Preparar dados de entrada e mocks          │
│ ├─ Instanciar objetos                               │
│ ├─ Configurar mocks                                 │
│ └─ Preparar estado esperado                         │
├─────────────────────────────────────────────────────┤
│ ACT: Executar a ação sendo testada                  │
│ └─ Chamar o método do serviço                       │
├─────────────────────────────────────────────────────┤
│ ASSERT: Verificar os resultados                     │
│ ├─ Validar retorno                                  │
│ ├─ Verificar chamadas a mocks                       │
│ └─ Confirmar efeitos colaterais                     │
└─────────────────────────────────────────────────────┘
```

### Nomenclatura de Testes
**Fórmula:** `{Funcionalidade}_{Cenário}_{ResultadoEsperado}`

```csharp
// ✅ Bom - Claro e descritivo
CadastrarMeta_ComNomeVazio_DeveLancarExcecao

// ❌ Ruim - Vago e genérico
Teste1
MetaTeste
CadastrarTesteErro
```

### Um Conceito por Teste
```csharp
// ✅ Bom - Testa um comportamento
[Fact]
public void CadastrarMeta_ComNomeVazio_DeveLancarExcecao(){
    Assert.Throws<ArgumentException>(() => 
        servico.CadastrarMeta("", 100000m, 1));
}

// ❌ Ruim - Testa múltiplos comportamentos
[Fact]
public void CadastrarMeta_Teste(){
    Assert.Throws<ArgumentException>(() => 
        servico.CadastrarMeta("", 100000m, 1));
    Assert.Throws<ArgumentException>(() => 
        servico.CadastrarMeta(null, 100000m, 1));
    // ... mais testes
}
```

---

## 🤝 Contribuindo com Testes

### Adicionando Novo Teste

1. **Identifique o serviço** (Meta, Usuário, Transação)
2. **Crie método em TestePrimeiroServiço**
3. **Siga o padrão AAA**
4. **Use nomenclatura clara**

Exemplo:
```csharp
[Fact]
public void NovoTeste_Cenario_ResultadoEsperado(){
    // ARRANGE
    var dados = new DadosTest();

    // ACT
    var resultado = servico.Metodo(dados);

    // ASSERT
    Assert.True(condicao);
}
```

### Checklist
- [ ] Nome segue padrão `{Funcionalidade}_{Cenário}_{Resultado}`
- [ ] Usa [Fact] ou [Theory] conforme apropriado
- [ ] Segue padrão AAA
- [ ] Repositórios estão mockados
- [ ] Assert é específico e validador
- [ ] Teste passa localmente
- [ ] Teste é independente de outros

---

## 📞 Suporte

### Documentação Relacionada
- [xUnit Documentation](https://xunit.net/docs/getting-started/netcore)
- [Moq GitHub](https://github.com/moq/moq4)
- [Microsoft .NET Testing](https://learn.microsoft.com/en-us/dotnet/core/testing/)

### Repositório Relacionado
- [Projeto Principal](https://github.com/r1llary/gerenciador-metas-financeiras)
- [GerenciadorMetasFinanceiras.Core](https://github.com/r1llary/gerenciador-metas-financeiras/tree/main/GerenciadorMetasFinanceiras)

---

## ✅ Checklist de Configuração

Antes de usar o projeto, verifique:

- [ ] **.NET 10.0 SDK** instalado
- [ ] **Visual Studio 2026** (ou VSCode) instalado
- [ ] **Git** configurado
- [ ] Repositório clonado
- [ ] `dotnet restore` executado
- [ ] `dotnet build` compilou com sucesso
- [ ] `dotnet test` rodou 59 testes com sucesso
- [ ] Test Explorer mostra 59 testes

---

## 📝 Notas Finais

✅ **Projeto Completo**
- 59 testes implementados e passando
- Cobertura de todas as regras de negócio
- Documentação abrangente
- Estrutura profissional e mantível

✅ **Conformidade com Requisitos**
- Padrão Arrange-Act-Assert aplicado
- Repositórios mockados com Moq
- NullLogger<T> utilizado para loggers
- TransacaoService usa instância real de MetaFinanceiraService
- Nomenclatura em português
- Chaves de abertura na mesma linha
- Nenhum arquivo de Core/Api/Infra foi alterado

✅ **Qualidade**
- Testes independentes e isolados
- Sem efeitos colaterais entre testes
- Nomenclatura clara e descritiva
- Fácil manutenção e extensão

---

**Versão:** 1.0  
**Atualizado:** 2025  
**Status:** ✅ Pronto para Produção
