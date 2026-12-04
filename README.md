# B2B Supply Hub — Cenário 14

Aplicação web ASP.NET Core MVC integrada a uma Web API própria com Entity Framework Core, SQL Server e consumo da BrasilAPI para qualificação de fornecedores, gestão de catálogo, emissão/aprovação única de pedidos e geração automática de compromissos financeiros.

---

## Pré-requisitos e Versão do SDK

- **.NET SDK**: `10.0` (testado com `10.0.401`)
- **Banco de dados**: SQL Server local (instância padrão `localhost` / `MSSQLSERVER` com Autenticação do Windows)
- **Ferramenta CLI do EF Core** (opcional, para aplicar migrations manualmente):
  ```powershell
  dotnet tool install --global dotnet-ef --version 10.0.0
  ```

---

## Configuração Local do SQL Server

A string de conexão padrão está configurada em [`B2B Supply API/appsettings.json`](B2B%20Supply%20API/appsettings.json):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=B2BSupplyHubDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

> Caso utilize outra instância local (como `localhost\SQLEXPRESS` ou LocalDB), ajuste o campo `Server` em `B2B Supply API/appsettings.json`.

---

## Comandos para Restaurar, Migrar e Executar

Execute os comandos a partir da raiz do repositório (`B2B Supply`):

### 1. Restaurar dependências
```powershell
dotnet restore "B2B Supply.slnx"
```

### 2. Aplicar as migrations no SQL Server
*(A API também executa `Database.MigrateAsync()` e o seed idempotente automaticamente ao iniciar.)*
```powershell
dotnet ef database update --project "B2B Supply API/B2B Supply API.csproj"
```

### 3. Iniciar a API (`B2B Supply API`)
```powershell
dotnet run --project "B2B Supply API/B2B Supply API.csproj" --urls http://localhost:5159
```

### 4. Iniciar o Front-end MVC (`B2B Supply Web`)
Em outro terminal:
```powershell
dotnet run --project "B2B Supply Web/B2B Supply Web.csproj" --urls http://localhost:5015
```

---

## URLs da Aplicação

- **Interface Web (MVC)**: http://localhost:5015
- **Documentação Swagger / OpenAPI (API)**: http://localhost:5159/swagger

---

## Perfis de Demonstração e Dados de Teste

Todos os usuários de demonstração são criados automaticamente pelo `DbSeeder` (de forma idempotente) com a senha padrão **`Supply@2026`**:

| Perfil | Nome | E-mail | Senha | Alçada / Escopo |
| :--- | :--- | :--- | :--- | :--- |
| **Comprador** | Carlos Comprador | `comprador@b2bsupply.local` | `Supply@2026` | Fornecedores, Produtos, Qualificação, Emitir/Submeter Pedidos, Logs BrasilAPI |
| **Fornecedor** | Fernanda Fornecedora | `fornecedor@b2bsupply.local` | `Supply@2026` | Próprios produtos (`Alpha Suprimentos`), pedidos recebidos e compromissos |
| **Aprovador** | Mariana Aprovadora | `aprovador@b2bsupply.local` | `Supply@2026` | Aprovar/Rejeitar Pedidos (Alçada até **R$ 50.000,00**) e Financeiro |
| **Aprovador (Alçada Baixa)** | Lucas Alçada Baixa | `aprovador.junior@b2bsupply.local` | `Supply@2026` | Aprovar/Rejeitar Pedidos (Alçada até **R$ 1.000,00**) e Financeiro |
| **Administrador** | Ana Administradora | `admin@b2bsupply.local` | `Supply@2026` | Visão administrativa completa (Fornecedores, Produtos, Pedidos, Financeiro, Logs) |

### Dados Iniciais (Seed)
- **Fornecedores**:
  - `Distribuidora Industrial Alpha Ltda` (`CNPJ 11222333000181`) — **Qualificado** (3 itens no catálogo).
  - `Suprimentos Beta S.A.` (`CNPJ 22333444000192`) — **Pendente** (pronto para testar qualificação ou bloqueio de pedido antes da qualificação).
- **Condições de Pagamento**: `À Vista (7 dias)`, `30/60 dias (2x)` e `30/60/90 dias (3x)`.

---

## Roteiro do Teste de Aceite (Ponta a Ponta)

1. **Consulta Pública**: Acesse `http://localhost:5015` sem autenticação e verifique os itens e fornecedores homologados no catálogo público.
2. **Cadastro / Consulta Externa (BrasilAPI)**:
   - Clique em **Acessar Sistema** e entre como **Comprador** (`comprador@b2bsupply.local` / `Supply@2026`).
   - Em **Fornecedores > + Novo Fornecedor (BrasilAPI)**, informe um CNPJ válido (ex.: `00000000000191`) ou CEP (`01310100`) e clique em buscar para preencher e normalizar o município.
   - Em **Logs BrasilAPI**, confirme o registro de sucesso (`200`) e teste uma entrada inválida (ex.: CEP `123`) para observar o tratamento de erro (`400`) registrado em `LogsIntegracaoExterna`.
3. **Cadastro de Produto e Qualificação**:
   - Em **Produtos > + Cadastrar Produto**, cadastre um produto para `Suprimentos Beta S.A.`.
   - Em **Fornecedores**, qualifique `Suprimentos Beta S.A.` informando pontuação (`>= 60`) e documento válido; o município será normalizado via BrasilAPI e o status mudará para `Qualificado`.
4. **Emissão e Submissão de Pedido**:
   - Em **Pedidos > + Emitir Novo Pedido**, selecione um fornecedor **Qualificado**, a condição de pagamento, o item e a quantidade.
   - Nos detalhes do pedido criado (`Rascunho`), clique em **Submeter para Aprovação** (`AguardandoAprovacao`).
5. **Aprovação Única e Compromisso Financeiro**:
   - Saia e entre como **Aprovador** (`aprovador@b2bsupply.local` / `Supply@2026`).
   - *(Opcional — regra de alçada)*: tentando aprovar com `aprovador.junior@b2bsupply.local` um pedido acima de `R$ 1.000,00`, a API bloqueia com `403 Forbidden`.
   - Em **Pedidos > Detalhes**, clique em **Aprovar Pedido (Liberação Única)**. O status passa para `Aprovado` e o **Compromisso Financeiro** com suas **Parcelas** é gerado e exibido nos detalhes e na aba **Financeiro**.
   - Tentativas subsequentes de aprovar o mesmo pedido são bloqueadas pela API com `409 Conflict`.

---

## Exemplos de Requisições à API

### 1. Requisição Pública (sem token)
```bash
curl -X GET "http://localhost:5159/api/publico/catalogo"
```

### 2. Requisição Autenticada (Login + Consulta Protegida)
Primeiro, obtenha o token JWT:
```bash
curl -X POST "http://localhost:5159/api/auth/login" \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"comprador@b2bsupply.local\",\"senha\":\"Supply@2026\"}"
```

Em seguida, utilize o `token` retornado no cabeçalho `Authorization`:
```bash
curl -X GET "http://localhost:5159/api/fornecedores" \
  -H "Authorization: Bearer SEU_TOKEN_JWT_AQUI"
```

---

## Integração Externa

- **Serviço utilizado**: BrasilAPI (CNPJ v1 e CEP v2)
- **Documentação oficial**: https://brasilapi.com.br/docs

---

## Autoria e Histórico de Commits

*(Preencher com os dados reais da dupla antes da entrega do Marco 3)*

| Integrante | Perfil Git | Funcionalidades Implementadas | Commits / Pull Requests |
| :--- | :--- | :--- | :--- |
| `<Gustavo Silva de Assis>` | `@<IMGust>` | `<Ex.: Interface, API e ORM>` | `<hash-ou-link-pr>` |
| `<Leonardo Cerqueira Brasil>` | `@<leonardobrasil-unitins>` | `<Ex.: correção de fluxo de perfis e correção de deveres>` |

- **Hash do commit final para avaliação**: `<inserir-hash-do-commit-final>`
