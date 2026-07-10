# Order Management API

Backend para gestão de pedidos de um e-commerce simples, construído em .NET 10 com foco em arquitetura limpa, domínio rico e testabilidade.

## Executar com Docker

**1. Configure o `.env`**

```bash
cp .env.example .env
# defina Jwt__Key no .env
```

**2. Somente API**

```bash
docker compose up --build
```

API em `http://localhost:8080`. O banco SQLite é criado no volume `./data` e migrado no startup.

**3. API + SonarQube**

```bash
docker compose --profile sonar up
```

SonarQube em `http://localhost:9000` (primeiro acesso: `admin` / `admin`).
O serviço fica atrás do profile `sonar` para não exigir `vm.max_map_count` elevado em todos os ambientes.

**Análise com SonarScanner** (após gerar token no portal):

```bash
dotnet sonarscanner begin /k:"ecommerce" \
  /d:sonar.host.url="http://localhost:9000" \
  /d:sonar.token="<token>"

dotnet build DevDotnetSrTest.sln -m:1

dotnet sonarscanner end /d:sonar.token="<token>"
```

## Stack

| Item | Decisão |
|------|---------|
| Runtime | .NET 10 |
| API | Minimal API |
| Arquitetura | Clean Architecture |
| Casos de uso | CQRS com MediatR |
| Persistência | EF Core + SQLite |
| Autenticação | JWT (usuário fixo em memória) |
| Validação | FluentValidation via pipeline behavior |
| Testes | xUnit — unitários (domínio + handlers) e integração (WebApplicationFactory) |
| Observabilidade | Serilog (console sink) + OpenTelemetry (console exporter) |
| Container | Docker + docker-compose |

## Estrutura da Solução

```
DevDotnetSrTest.sln
├── DevDotnetSrTest.Domain/          # Entidades, enums, Result/Error, invariantes
├── DevDotnetSrTest.Application/     # Commands, queries, handlers, validators, behaviors, DTOs, IAppDbContext
├── DevDotnetSrTest.Infra/           # AppDbContext, migrations, JWT, Serilog/OTel
├── DevDotnetSrTest.API/             # Minimal API, endpoints, middleware, Program.cs
├── DevDotnetSrTest.UnitTests/       # Testes de domínio e handlers
└── DevDotnetSrTest.IntegrationTests/# WebApplicationFactory
```

**Regra de dependência:**
`Domain` ← `Application` ← `Infrastructure` ← `API`
O `Domain` não referencia nada externo. A `Application` declara a porta `IAppDbContext`; a `Infrastructure` implementa.

## Decisões Arquiteturais

### Minimal API em vez de Controllers

Os endpoints são finos: recebem o request HTTP, montam o command/query e despacham via MediatR. Não há lógica — Controllers adicionariam cerimônia sem benefício nesse escopo.

### Sem repositório genérico

`IRepository<T>` seria uma abstração sobre uma abstração: o `DbContext` do EF Core já é Unit of Work e repositório. Criamos a porta específica `IAppDbContext` na camada de Application, com apenas `DbSet<Order>` e `SaveChangesAsync`. Os handlers dependem dela diretamente — testável com SQLite in-memory, sem mock.

### Domínio rico com Result pattern

Falhas de negócio esperadas retornam `Result`/`Error` — nunca exception. O mapeamento para status HTTP (`Validation → 400`, `NotFound → 404`, `Conflict → 409`) fica centralizado em `ResultExtensions` na API.

### TotalAmount calculado no domínio

`Order.TotalAmount` é uma propriedade calculada (`Σ UnitPrice × Quantity`), mapeada como `Ignore` no EF. Isso garante que a regra não pode ser contornada por nenhuma camada externa.

### Validação em duas camadas

FluentValidation valida input (→ 400 antecipado); o domínio guarda invariantes de negócio (→ `Result` de falha). São defesas independentes.

## Endpoints

| Método | Rota | Auth | Sucesso | Falhas |
|--------|------|:----:|---------|--------|
| POST | `/auth/login` | — | 200 + token | 400, 401 |
| POST | `/api/orders` | ✅ | 201 + `OrderResponse` + `Location` | 400, 401 |
| GET | `/api/orders?page=1&pageSize=10` | ✅ | 200 + `PagedResult` | 400, 401 |
| GET | `/api/orders/{id}` | ✅ | 200 + `OrderResponse` | 401, 404 |
| PATCH | `/api/orders/{id}/cancel` | ✅ | 204 | 401, 404, 409 |

Erros seguem **ProblemDetails (RFC 7807)**. Validação de input retorna `ValidationProblemDetails` com `errors` por campo.

## Regras de Negócio

| Regra | Onde é garantida |
|-------|-----------------|
| Pedido deve ter ≥ 1 item | `Order.Create` + `CreateOrderCommandValidator` |
| `Quantity` e `UnitPrice` > 0 | `OrderItem.Create` + `CreateOrderItemDtoValidator` |
| Apenas pedidos `Pending` podem ser cancelados | `Order.Cancel` (retorna `Conflict`) |
| `TotalAmount` = Σ(`UnitPrice × Quantity`) calculado no domínio | `Order.TotalAmount` (propriedade; não persistida) |

## Executar Localmente

**1. Configure a chave JWT**

```bash
cp .env.example .env
# edite .env e defina Jwt__Key com pelo menos 32 caracteres
export $(grep -v '^#' .env | xargs)
```

**2. Execute a API**

```bash
dotnet run --project DevDotnetSrTest.API
```

Swagger disponível em `http://localhost:5062/swagger` — já configurado com autenticação Bearer.

**3. Login**

```bash
curl -s -X POST http://localhost:5062/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"dev@martech.com","password":"Senha@123"}' | jq .
```

**4. Criar pedido**

```bash
curl -s -X POST http://localhost:5062/api/orders \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "items": [
      { "productName": "Teclado Mecânico", "quantity": 2, "unitPrice": 250.00 },
      { "productName": "Mousepad", "quantity": 1, "unitPrice": 45.50 }
    ]
  }' | jq .
```

As migrations são aplicadas automaticamente no startup (`Database.Migrate()`).

## Testes

```bash
# Unitários (domínio + handlers)
dotnet test DevDotnetSrTest.UnitTests/DevDotnetSrTest.UnitTests.csproj

# Integração (fluxo HTTP completo com WebApplicationFactory)
dotnet test DevDotnetSrTest.IntegrationTests/DevDotnetSrTest.IntegrationTests.csproj
```

Os testes de integração sobem a API em memória com SQLite temporário isolado por run.

## Cobertura dos Requisitos

| Requisito | Status |
|-----------|-----|
| .NET 10, Minimal API | ✅ |
| Clean Architecture (4 camadas) | ✅ |
| CQRS com MediatR | ✅ |
| EF Core + SQLite + migrations automáticas | ✅ |
| JWT com usuário fixo + `POST /auth/login` | ✅ |
| FluentValidation via pipeline behavior | ✅ |
| Testes unitários dos handlers | ✅ |
| Dockerfile + docker-compose | ✅ |
| Logging com Serilog (request/response + tempo) | ✅ |
| Teste de integração com WebApplicationFactory | ✅ |
| OpenTelemetry com exporter console | ✅ |
