# 🚀 Quick Reference - Guia Rápido

## 📌 Localizar Informações Rapidamente

### 📖 Documentação Principal
- **README.md** (Raiz do projeto)
  - Visão geral completa
  - Arquitetura e estrutura
  - Como começar
  - Endpoints da API

### 📖 Documentação de Testes
- **GerenciadorMetasFinanceiras.Tests/README.md**
  - Como executar testes
  - Padrões de testes
  - Troubleshooting de testes

---

## ⚡ Comandos Mais Usados

### Build e Compilação
```bash
# Compilar tudo
dotnet build

# Compilar apenas testes
dotnet build GerenciadorMetasFinanceiras.Tests.csproj

# Limpar e reconstruir
dotnet clean && dotnet restore && dotnet build
```

### Executar Testes
```bash
# Todos os testes
dotnet test

# Testes de um serviço específico
dotnet test --filter "MetaFinanceiraServiceTeste"
dotnet test --filter "UsuarioServiceTeste"
dotnet test --filter "TransacaoServiceTeste"

# Teste individual
dotnet test --filter "CadastrarMeta_ComDadosValidos_DeveCadastrarComSucesso"

# Com verbosidade
dotnet test -v normal
```

### Visual Studio
```
Test → Run All Tests            (Ctrl+R, A)
Test → Run Failed Tests         (Ctrl+R, F)
Test Explorer                   (Ctrl+E, T)
Build Solution                  (Ctrl+Shift+B)
Debug Test                       (Ctrl+R, D)
```

---

## 📂 Estrutura de Arquivos Rápida

```
GerenciadorMetasFinanceiras/
├── 📄 README.md                          ← DOCUMENTAÇÃO PRINCIPAL
├── 📄 DOCUMENTACAO_RESUMO.txt           ← RESUMO EXECUTIVO
│
├── 📁 GerenciadorMetasFinanceiras/
│   ├── Modelos/     (Usuario, Meta, Transacao)
│   ├── Interfaces/  (IRepositorio*)
│   └── Servicos/    (Service Classes)
│
├── 📁 GerenciadorMetasFinanceiras.Api/
│   └── Controllers/ (Endpoints REST)
│
├── 📁 GerenciadorMetasFinanceiras.Infra/
│   └── Repositorios/ (Acesso a Dados)
│
└── 📁 GerenciadorMetasFinanceiras.Tests/  ← TESTES
	├── 📄 README.md                       ← DOCUMENTAÇÃO DE TESTES
	├── MetaFinanceiraServiceTeste.cs
	├── UsuarioServiceTeste.cs
	└── TransacaoServiceTeste.cs
```

---

## 🔍 Encontrar Conceitos

### Como Funciona Moq?
→ Ver: `GerenciadorMetasFinanceiras.Tests/README.md` → Arquitetura de Testes → Uso de Mocks com Moq

### Como Executar Testes no Visual Studio?
→ Ver: `GerenciadorMetasFinanceiras.Tests/README.md` → Como Executar os Testes → Via Visual Studio (IDE)

### Qual é a estrutura de um teste?
→ Ver: `GerenciadorMetasFinanceiras.Tests/README.md` → Arquitetura de Testes → Padrão AAA

### Quais regras de negócio estão testadas?
→ Ver: `GerenciadorMetasFinanceiras.Tests/README.md` → Cobertura Detalhada de Testes

### Como contribuir com testes?
→ Ver: `GerenciadorMetasFinanceiras.Tests/README.md` → Contribuindo com Testes

### Qual é a arquitetura do projeto?
→ Ver: `README.md` → Arquitetura

### Como começar rápido?
→ Ver: `README.md` → Começar Rápido

---

## ✅ Checklist de Uso

Antes de começar a trabalhar:

- [ ] Clonar repositório: `git clone ...`
- [ ] Restaurar dependências: `dotnet restore`
- [ ] Compilar: `dotnet build`
- [ ] Executar testes: `dotnet test`
- [ ] Abrir no Visual Studio ou VSCode

Quando encontrar problemas:

- [ ] Consultar README.md → Troubleshooting
- [ ] Consultar Tests/README.md → Troubleshooting e FAQ
- [ ] Limpar e reconstruir: `dotnet clean && dotnet build`
- [ ] Verificar dependências: `dotnet list package`

---

## 🧪 Testes Implementados (Resumo)

| Serviço | Testes | Status |
|---------|--------|--------|
| MetaFinanceiraService | 22 | ✅ Passando |
| UsuarioService | 18 | ✅ Passando |
| TransacaoService | 19 | ✅ Passando |
| **TOTAL** | **59** | **✅ Passando** |

---

## 🎯 Regras de Negócio (Quick Reference)

**Metas:**
- ✅ Nome não vazio
- ✅ Valor > 0
- ✅ Usuário deve existir
- ✅ Exclusão bloqueada se tem transações

**Usuários:**
- ✅ Nome não vazio
- ✅ Email não vazio
- ✅ Email único (não duplicar)
- ✅ Exclusão bloqueada se tem metas

**Transações:**
- ✅ Retirada ≤ saldo
- ✅ Valor > 0
- ✅ Meta deve existir
- ✅ Cálculo de saldo automático

---

## 🔗 Links Úteis

### Documentação
- 📄 [README.md](./README.md) - Principal
- 📄 [Tests/README.md](./GerenciadorMetasFinanceiras.Tests/README.md) - Testes

### Referências Externas
- 📚 [xUnit Documentation](https://xunit.net/)
- 📚 [Moq GitHub](https://github.com/moq/moq4)
- 📚 [Microsoft .NET](https://learn.microsoft.com/dotnet/)

### GitHub
- 🐙 [Repositório Principal](https://github.com/r1llary/gerenciador-metas-financeiras)
- 🐙 [Issues](https://github.com/r1llary/gerenciador-metas-financeiras/issues)
- 🐙 [Discussions](https://github.com/r1llary/gerenciador-metas-financeiras/discussions)

---

## 📞 Precisa de Ajuda?

1. **Leia o README.md** (Raiz)
   - Contém a maioria das respostas

2. **Leia o Tests/README.md**
   - Específico para testes

3. **Consulte Troubleshooting**
   - Seções de problemas comuns

4. **Abra uma Issue no GitHub**
   - Para problemas não resolvidos

---

**Last Updated:** 2025  
**Version:** 1.0  
**Status:** ✅ Pronto para Produção
