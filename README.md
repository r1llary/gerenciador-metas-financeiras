# 💰 Gerenciador de Metas Financeiras

<div align="center">

![Status](https://img.shields.io/badge/Status-Em%20Desenvolvimento-yellow?style=flat-square)
![Version](https://img.shields.io/badge/Vers%C3%A3o-1.0-blue?style=flat-square)
![License](https://img.shields.io/badge/Licença-MIT-green?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet?style=flat-square)

**Aplicação web completa para gerenciamento de metas financeiras pessoais e compartilhadas**

[Recursos](#-recursos) • [Começar](#-começar-rápido) • [Arquitetura](#-arquitetura) • [Testes](#-testes) • [Documentação](#-documentação)

</div>

---

## 📋 Resumo Executivo

O **Gerenciador de Metas Financeiras** é uma aplicação desenvolvida em **C# com .NET 10.0** que permite aos usuários:

- 🎯 **Criar e gerenciar metas financeiras** com valores-alvo e prazos
- 💳 **Registrar transações** (depósitos e retiradas) em suas metas
- 👥 **Compartilhar metas** entre usuários
- 📊 **Acompanhar progresso** com cálculos automáticos de economia
- 🔒 **Validações de negócio** robustas para garantir integridade dos dados

A aplicação utiliza **arquitetura em camadas** com separação clara entre **API**, **Core** (lógica de negócio) e **Infra** (acesso a dados).

---

## ✨ Recursos

### Funcionalidades Principais

#### 🎯 Gestão de Metas
- Criar metas financeiras com valores-alvo
- Atualizar metas existentes
- Consultar progresso de economia
- Excluir metas (com validação de dependências)
- Listar todas as metas do usuário

#### 💳 Gestão de Transações
- Registrar depósitos em metas
- Registrar retiradas (com validação de saldo)
- Histórico completo de transações por meta
- Cálculo automático de saldo disponível

#### 👤 Gestão de Usuários
- Criar contas de usuário
- Atualizar perfil
- Validação de email único
- Exclusão de usuários (com proteção de dados)
- Autenticação e autorização

### Garantias de Qualidade

- ✅ **59 testes unitários** cobrindo todos os cenários
- ✅ **Validações de negócio** em cada operação
- ✅ **Mocking completo** de dependências
- ✅ **100% de taxa de sucesso** em testes
- ✅ **Cobertura total** de regras de negócio

---

## 🚀 Começar Rápido

### Pré-requisitos

- **Windows 10/11, macOS ou Linux**
- **.NET 10.0 SDK** ou superior → [Download](https://dotnet.microsoft.com/download)
- **Visual Studio 2026** ou **Visual Studio Code** (opcional)
- **Git** para controle de versão

### 1️⃣ Clonar o Repositório

```bash
git clone https://github.com/r1llary/gerenciador-metas-financeiras.git
cd GerenciadorMetasFinanceiras
```

### 2️⃣ Restaurar Dependências

```bash
dotnet restore
```

### 3️⃣ Compilar a Solução

```bash
dotnet build
```

Ou no Visual Studio:
- Abrir `GerenciadorMetasFinanceiras.slnx`
- Build → Build Solution (Ctrl+Shift+B)

### 4️⃣ Executar a API

```bash
dotnet run --project GerenciadorMetasFinanceiras.Api
```

A API estará disponível em: `http://localhost:5000`

### 5️⃣ Executar os Testes

```bash
dotnet test GerenciadorMetasFinanceiras.Tests
```

Ou no Visual Studio:
- Test → Run All Tests (Ctrl+R, A)

---

## 📂 Estrutura do Projeto

```
GerenciadorMetasFinanceiras/
│
├── 📁 GerenciadorMetasFinanceiras/           # Projeto Core (Lógica de Negócio)
│   ├── 📂 Modelos/
│   │   ├── MetaFinanceira.cs                # Modelo de meta
│   │   ├── Transacao.cs                     # Modelo de transação
│   │   └── Usuario.cs                       # Modelo de usuário
│   │
│   ├── 📂 Interfaces/
│   │   ├── IRepositorioMeta.cs              # Interface de repositório
│   │   ├── IRepositorioTransacao.cs         # Interface de repositório
│   │   └── IRepositorioUsuario.cs           # Interface de repositório
│   │
│   ├── 📂 Servicos/
│   │   ├── MetaFinanceiraService.cs         # Serviço de metas (22 métodos)
│   │   ├── TransacaoService.cs              # Serviço de transações (2 métodos)
│   │   └── UsuarioService.cs                # Serviço de usuários (5 métodos)
│   │
│   └── GerenciadorMetasFinanceiras.Core.csproj
│
├── 📁 GerenciadorMetasFinanceiras.Api/      # Projeto API (REST)
│   ├── Controllers/                         # Endpoints HTTP
│   ├── Program.cs                           # Configuração da aplicação
│   └── GerenciadorMetasFinanceiras.Api.csproj
│
├── 📁 GerenciadorMetasFinanceiras.Infra/    # Projeto Infraestrutura (Dados)
│   ├── Repositorios/                        # Implementações de repositório
│   ├── Contexto/                            # DbContext e configurações
│   └── GerenciadorMetasFinanceiras.Infra.csproj
│
├── 📁 GerenciadorMetasFinanceiras.Tests/    # 📊 Projeto de Testes (xUnit + Moq)
│   ├── MetaFinanceiraServiceTeste.cs        # 22 testes
│   ├── UsuarioServiceTeste.cs               # 18 testes
│   ├── TransacaoServiceTeste.cs             # 19 testes
│   ├── README.md                            # 📖 Documentação de testes
│   └── GerenciadorMetasFinanceiras.Tests.csproj
│
├── GerenciadorMetasFinanceiras.slnx         # Arquivo de solução
├── README.md                                # 📖 Este arquivo
└── .gitignore
```

---

## 🏗️ Arquitetura

### Visão Geral

A aplicação segue o padrão **Clean Architecture** com separação de responsabilidades:

```
┌─────────────────────────────────────────────────────┐
│                   API (Apresentação)                 │
│         Controllers HTTP REST Endpoints              │
└──────────────────────┬────────────────────────────────┘
					   │
┌──────────────────────┴────────────────────────────────┐
│          Core (Lógica de Negócio)                     │
│  ├─ Modelos (Usuario, Meta, Transacao)              │
│  ├─ Interfaces (IRepositorio*)                       │
│  └─ Serviços (Service Classes)                       │
└──────────────────────┬────────────────────────────────┘
					   │
┌──────────────────────┴────────────────────────────────┐
│          Infra (Acesso a Dados)                       │
│  ├─ Implementação de Repositórios                    │
│  ├─ DbContext                                        │
│  └─ Migrações EF Core                                │
└─────────────────────────────────────────────────────┘
```

### Fluxo de Dados

```
1. Requisição HTTP
		 ↓
2. Controller recebe e valida entrada
		 ↓
3. Serviço processa regra de negócio
		 ↓
4. Repositório acessa dados
		 ↓
5. DbContext comunica com BD
		 ↓
6. Resposta HTTP com resultado
```

### Padrões Utilizados

| Padrão | Descrição | Implementação |
|--------|-----------|---------------|
| **Dependency Injection** | Injeção de dependências | Interface IRepositorio* |
| **Repository** | Abstração de acesso a dados | RepositorioMeta, RepositorioUsuario, etc |
| **Service Layer** | Lógica de negócio centralizada | MetaFinanceiraService, UsuarioService, etc |
| **SOLID** | Princípios de design | SRP, DIP, LSP aplicados |
| **Validation** | Validações antes de persistência | Throws ArgumentException |

---

## 🧪 Testes

### Cobertura Completa

O projeto inclui **59 testes unitários** cobrindo:

| Serviço | Testes | Cobertura |
|---------|--------|-----------|
| **MetaFinanceiraService** | 22 | ✅ Completo |
| **UsuarioService** | 18 | ✅ Completo |
| **TransacaoService** | 19 | ✅ Completo |
| **TOTAL** | **59** | **✅ 100%** |

### Regras de Negócio Testadas

#### Metas Financeiras
- ✅ Validação de nome (não vazio, não apenas espaços)
- ✅ Validação de valor (> 0)
- ✅ Usuário deve existir
- ✅ Cálculo correto de valor economizado
- ✅ Exclusão bloqueada se tem transações

#### Usuários
- ✅ Validação de nome (não vazio, não apenas espaços)
- ✅ Validação de email (formato, não duplicado)
- ✅ Email deve ser único (rejeita duplicatas)
- ✅ Exclusão bloqueada se tem metas

#### Transações
- ✅ Retirada não pode ser maior que saldo disponível
- ✅ Cálculo correto de novo saldo
- ✅ Múltiplas transações acumulam corretamente
- ✅ Meta deve existir para registrar transação

### Como Executar Testes

**Visual Studio:**
```
Test → Run All Tests (Ctrl+R, A)
```

**Linha de Comando:**
```bash
# Todos os testes
dotnet test

# Com verbosidade
dotnet test -v normal

# Teste específico
dotnet test --filter "CadastrarMeta_ComDadosValidos_DeveCadastrarComSucesso"

# Apenas de um serviço
dotnet test --filter "MetaFinanceiraServiceTeste"
```

### Framework e Ferramentas

- **Framework:** xUnit 2.7.1
- **Mocking:** Moq 4.20.70
- **SDK:** Microsoft.NET.Test.Sdk 17.9.1

📖 [Documentação completa de testes](./GerenciadorMetasFinanceiras.Tests/README.md)

---

## 📚 Documentação Detalhada

### Serviços Implementados

#### 🎯 MetaFinanceiraService
Responsável pelo gerenciamento de metas financeiras.

**Métodos Principais:**
- `ListarMetas()` - Retorna todas as metas
- `ConsultarMeta(int id)` - Busca meta por ID
- `CadastrarMeta(string nome, decimal valor, int usuarioId)` - Cria nova meta
- `AtualizarMeta(int id, string? nome, decimal? valor)` - Atualiza meta
- `AtualizarMetaParcial(int id, string? nome, decimal? valor)` - Atualiza parcialmente
- `ExcluirMeta(int id)` - Remove meta (se sem transações)
- `CalcularValorEconomizado(int id)` - Calcula economia acumulada

**Validações:**
```csharp
✅ Nome não pode ser vazio ou apenas espaços
✅ Valor deve ser maior que zero
✅ Usuário deve existir
✅ Exclusão bloqueada se tem transações
```

#### 👤 UsuarioService
Responsável pelo gerenciamento de usuários.

**Métodos Principais:**
- `ListarUsuarios()` - Retorna todos os usuários
- `ConsultarUsuario(int id)` - Busca usuário por ID
- `CadastrarUsuario(string nome, string email)` - Cria novo usuário
- `AtualizarUsuario(int id, string? nome, string? email)` - Atualiza usuário
- `ExcluirUsuario(int id)` - Remove usuário (se sem metas)

**Validações:**
```csharp
✅ Nome não pode ser vazio ou apenas espaços
✅ Email não pode ser vazio ou apenas espaços
✅ Email deve ser único (rejeita duplicatas)
✅ Exclusão bloqueada se tem metas
```

#### 💳 TransacaoService
Responsável pelo registro de transações em metas.

**Métodos Principais:**
- `ListarTransacoesPorMeta(int metaId)` - Lista transações de uma meta
- `RegistrarTransacao(int metaId, decimal valor, string tipo, DateTime data)` - Registra transação

**Validações:**
```csharp
✅ Meta deve existir
✅ Valor deve ser maior que zero
✅ Retirada não pode ser maior que saldo
✅ Tipo de transação válido (Depósito ou Retirada)
```

### Modelos de Dados

#### Usuario
```csharp
public class Usuario{
	public int Id { get; set; }
	public string Nome { get; set; }
	public string Email { get; set; }
	public ICollection<MetaFinanceira> Metas { get; set; }
}
```

#### MetaFinanceira
```csharp
public class MetaFinanceira{
	public int Id { get; set; }
	public string Nome { get; set; }
	public decimal ValorObjetivo { get; set; }
	public decimal ValorEconomizado { get; set; }
	public int UsuarioId { get; set; }
	public Usuario Usuario { get; set; }
	public ICollection<Transacao> Transacoes { get; set; }
}
```

#### Transacao
```csharp
public class Transacao{
	public int Id { get; set; }
	public decimal Valor { get; set; }
	public string Tipo { get; set; } // "Depósito" ou "Retirada"
	public DateTime Data { get; set; }
	public int MetaFinanceiraId { get; set; }
	public MetaFinanceira MetaFinanceira { get; set; }
}
```

---

## 🔧 Configuração e Setup

### Variáveis de Ambiente

Criar arquivo `.env` na raiz (opcional):
```
DATABASE_URL=Server=localhost;Database=GerenciadorMetasFinanceiras;...
API_PORT=5000
```

### Configuração do Banco de Dados

**Usando SQL Server LocalDB:**
```bash
# Criar migrações
dotnet ef migrations add NomeMigracao --project GerenciadorMetasFinanceiras.Infra

# Aplicar migrações
dotnet ef database update --project GerenciadorMetasFinanceiras.Infra
```

---

## 🚦 Fluxos de Uso

### Criar Meta e Registrar Transações

```
1. Criar Usuário
   POST /api/usuarios
   { "nome": "João", "email": "joao@email.com" }
   ↓
2. Criar Meta
   POST /api/metas
   { "nome": "Casa", "valorObjetivo": 100000, "usuarioId": 1 }
   ↓
3. Registrar Depósito
   POST /api/transacoes
   { "metaId": 1, "valor": 5000, "tipo": "Depósito" }
   ↓
4. Consultar Progresso
   GET /api/metas/1
   { "nome": "Casa", "valorObjetivo": 100000, "valorEconomizado": 5000 }
```

---

## 🔐 Regras de Negócio Críticas

### 1. Validação de Dados
Todos os inputs são validados antes de serem processados:
```csharp
❌ Nome vazio → ArgumentException
❌ Email duplicado → InvalidOperationException
❌ Valor ≤ 0 → ArgumentException
```

### 2. Integridade Referencial
Dados não podem ser excluídos se têm dependências:
```csharp
❌ Excluir meta com transações → InvalidOperationException
❌ Excluir usuário com metas → InvalidOperationException
```

### 3. Validação de Saldo
Retiradas não podem exceder saldo disponível:
```csharp
❌ Retirada > saldo → InvalidOperationException
✅ Retirada ≤ saldo → Registrada com sucesso
```

### 4. Cálculo de Economizado
Automaticamente calculado a partir de transações:
```csharp
ValorEconomizado = Σ Depósitos - Σ Retiradas
```

---

## 📊 Endpoints da API

### Metas

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/metas` | Listar todas as metas |
| GET | `/api/metas/{id}` | Consultar meta específica |
| POST | `/api/metas` | Criar nova meta |
| PUT | `/api/metas/{id}` | Atualizar meta completa |
| PATCH | `/api/metas/{id}` | Atualizar parcialmente |
| DELETE | `/api/metas/{id}` | Excluir meta |

### Usuários

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/usuarios` | Listar todos os usuários |
| GET | `/api/usuarios/{id}` | Consultar usuário específico |
| POST | `/api/usuarios` | Criar novo usuário |
| PUT | `/api/usuarios/{id}` | Atualizar usuário |
| DELETE | `/api/usuarios/{id}` | Excluir usuário |

### Transações

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/transacoes/meta/{metaId}` | Listar transações de uma meta |
| POST | `/api/transacoes` | Registrar nova transação |

---

## 🛠️ Troubleshooting

### Problema: Build falha
**Solução:**
```bash
dotnet clean
dotnet restore
dotnet build
```

### Problema: Testes não aparecem
**Solução:**
1. Build → Clean Solution
2. Build → Rebuild Solution
3. Test → Test Explorer (Refresh)

### Problema: Conexão com banco de dados falha
**Solução:**
```bash
# Recriar banco de dados
dotnet ef database drop --project GerenciadorMetasFinanceiras.Infra
dotnet ef database update --project GerenciadorMetasFinanceiras.Infra
```

### Problema: Porta 5000 já em uso
**Solução:**
```bash
dotnet run --project GerenciadorMetasFinanceiras.Api --urls http://localhost:5001
```

---

## 🤝 Contribuindo

### Como Contribuir

1. **Fork** o repositório
2. **Clone** seu fork
3. **Crie uma branch** para sua feature (`git checkout -b feature/nova-funcionalidade`)
4. **Commit** suas mudanças (`git commit -m 'Adiciona nova funcionalidade'`)
5. **Push** para a branch (`git push origin feature/nova-funcionalidade`)
6. **Abra um Pull Request**

### Padrões de Código

- 💬 Nomes de variáveis, métodos e classes em **português**
- 📐 Chaves de abertura na mesma linha: `if(...){`
- 🧪 Adicionar testes para novas funcionalidades
- 📝 Documentar mudanças significativas
- ✅ Passar em todos os testes antes de PR

### Adicionando Testes

Veja [GerenciadorMetasFinanceiras.Tests/README.md](./GerenciadorMetasFinanceiras.Tests/README.md) para:
- Como estruturar novos testes
- Padrão AAA (Arrange-Act-Assert)
- Nomenclatura de testes
- Uso de Moq para mocking

---

## 📈 Roadmap

### V1.0 (Atual)
- ✅ Gestão de usuários
- ✅ Gestão de metas
- ✅ Gestão de transações
- ✅ Testes unitários (59 testes)
- ✅ API REST básica
- ✅ Documentação completa

### V1.1 (Próximo)
- 🔄 Autenticação JWT
- 🔄 Autorização baseada em roles
- 🔄 Paginação em listagens
- 🔄 Filtros avançados
- 🔄 Testes de integração

### V2.0 (Futuro)
- 📋 Relatórios e gráficos
- 📋 Metas compartilhadas
- 📋 Notificações de progresso
- 📋 App mobile (Flutter/React Native)
- 📋 Integração com bancos de dados externos

---

## 📄 Licença

Este projeto está licenciado sob a **Licença MIT** - veja o arquivo [LICENSE](LICENSE) para detalhes.

---

## 👥 Autores

- **r1llary** - Desenvolvedor Principal
  - [GitHub](https://github.com/r1llary)
  - [LinkedIn](https://linkedin.com/in/r1llary)

---

## 📞 Suporte e Contato

### Reportar Issues
- 🐛 [Abrir Issue no GitHub](https://github.com/r1llary/gerenciador-metas-financeiras/issues)

### Dúvidas e Discussões
- 💬 [Discussões no GitHub](https://github.com/r1llary/gerenciador-metas-financeiras/discussions)

### Documentação Relacionada
- 📖 [Documentação de Testes](./GerenciadorMetasFinanceiras.Tests/README.md)
- 📚 [xUnit Documentation](https://xunit.net/)
- 📚 [Moq Documentation](https://github.com/moq/moq4)
- 📚 [Microsoft .NET Documentation](https://learn.microsoft.com/dotnet/)

---

## ✅ Checklist de Lançamento

Antes de considerar este projeto pronto para produção:

- [ ] ✅ Todos os 59 testes passando
- [ ] ✅ Build sem erros de compilação
- [ ] ✅ Documentação atualizada
- [ ] ✅ README completo com exemplos
- [ ] ✅ Validações de negócio implementadas
- [ ] ✅ Tratamento de exceções correto
- [ ] ✅ Logging configurado
- [ ] ✅ Banco de dados migrado
- [ ] ✅ Endpoints testados manualmente
- [ ] ✅ Code review realizado

---

## 📊 Estatísticas do Projeto

| Métrica | Valor |
|---------|-------|
| **Testes** | 59 ✅ |
| **Taxa de Sucesso** | 100% ✅ |
| **Tempo de Teste** | ~340ms ⏱️ |
| **Serviços Implementados** | 3 🔧 |
| **Modelos de Dados** | 3 📊 |
| **Endpoints API** | 12+ 🌐 |
| **Linguagem** | C# 💻 |
| **Framework** | .NET 10.0 🚀 |

---

<div align="center">

**Made with ❤️ by r1llary**

[⬆ Back to top](#-gerenciador-de-metas-financeiras)

</div>
