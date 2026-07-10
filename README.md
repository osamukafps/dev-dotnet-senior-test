# DevDotnetSrTest

Backend de um sistema de gestao de pedidos para um e-commerce simples, construido em .NET 10 com foco em arquitetura limpa, regras de negocio bem isoladas, testabilidade e entrega incremental.

O objetivo do projeto e demonstrar uma implementacao backend senior: separacao clara de responsabilidades, dominio rico, casos de uso testaveis, persistencia desacoplada, autenticacao JWT, validacao centralizada, observabilidade basica e empacotamento com Docker.

## Stack Planejada

| Item | Definicao |
|------|-----------|
| Runtime | .NET 10 |
| API | Minimal API |
| Arquitetura | Clean Architecture |
| Casos de uso | CQRS com MediatR |
| Persistencia | EF Core + SQLite |
| Autenticacao | JWT |
| Validacao | FluentValidation via pipeline behavior |
| Testes | xUnit |
| Observabilidade | Serilog e OpenTelemetry basico |
| Container | Docker e docker-compose |

## Estrutura da Solução

| Projeto | Responsabilidade |
|---------|------------------|
| `DevDotnetSrTest.Domain` | Entidades, invariantes, value/result objects e regras de negocio |
| `DevDotnetSrTest.Application` | Commands, queries, handlers, validators, DTOs e portas |
| `DevDotnetSrTest.Infra` | EF Core, SQLite, migrations, JWT e implementacoes de infraestrutura |
| `DevDotnetSrTest.API` | Minimal API, endpoints, autenticacao, middleware e composicao de DI |
| `DevDotnetSrTest.UnitTests` | Testes unitarios de dominio e handlers |
| `DevDotnetSrTest.IntegrationTests` | Testes de integracao com a API |

## Arquitetura

O projeto segue Clean Architecture. Sendo divido nas 4 camadas base: `domain`, `application`, `infrastructure` e `api`.


Regras arquiteturais:

- A camada de dominio nao conhece EF Core, MediatR, ASP.NET ou qualquer detalhe externo.
- A camada de aplicacao orquestra casos de uso, mas nao deve conter regra de negocio que pertence ao dominio.
- A infraestrutura implementa detalhes tecnicos, como banco, migrations e JWT.
- A API deve ser fina: recebe HTTP, monta commands/queries, chama MediatR e traduz resultados para status HTTP.
- Nao sera usado repositorio generico. O `DbContext` sera tratado como Unit of Work/repository por meio de uma porta especifica da aplicacao.

## Entrega Incremental

## Etapa 1 - Dominio - OK (Implementado)

A etapa 1 implementa o núcleo de negócio de pedidos.

Arquivos principais:

- `DevDotnetSrTest.Domain/Common/ErrorType.cs`
- `DevDotnetSrTest.Domain/Common/Error.cs`
- `DevDotnetSrTest.Domain/Common/Result.cs`
- `DevDotnetSrTest.Domain/Orders/OrderStatus.cs`
- `DevDotnetSrTest.Domain/Orders/NewOrderItem.cs`
- `DevDotnetSrTest.Domain/Orders/OrderItem.cs`
- `DevDotnetSrTest.Domain/Orders/Order.cs`
- `DevDotnetSrTest.UnitTests/Orders/OrderTests.cs`

Regras implementadas:

| Regra | Onde fica |
|-------|-----------|
| Pedido deve ter cliente | `Order.Create` |
| Pedido deve ter pelo menos um item | `Order.Create` |
| Produto deve ter nome | `OrderItem.Create` |
| Quantidade deve ser maior que zero | `OrderItem.Create` |
| Preco unitario deve ser maior que zero | `OrderItem.Create` |
| Apenas pedido `Pending` pode ser cancelado | `Order.Cancel` |
| Total do pedido e a soma dos totais dos itens | `Order.TotalAmount` |

Decisoes dessa etapa:

- Falhas esperadas usam `Result` e `Error`, não exceptions.
- `Order` é a raiz do agregado.
- `OrderItem` só pode ser criado por meio de `Order`.
- A coleção de itens e encapsulada com backing field privado.
- `TotalAmount` é calculado no domínio e não deve ser persistido.
- Construtores privados foram mantidos para compatibilidade futura com EF Core.

## Etapa 2 - Application - OK (Implementado)

A etapa 2 implementa a camada de aplicação, responsável por orquestrar os casos de uso do sistema sem conter regra de negócio que pertence ao domínio.

Arquivos principais:

- `DevDotnetSrTest.Application/Abstractions/IAppDbContext.cs`
- `DevDotnetSrTest.Application/Common/PagedResult.cs`
- `DevDotnetSrTest.Application/Common/Behaviors/LoggingBehavior.cs`
- `DevDotnetSrTest.Application/Common/Behaviors/ValidationBehavior.cs`
- `DevDotnetSrTest.Application/DependencyInjection.cs`
- `DevDotnetSrTest.Application/Orders/CreateOrder/*`
- `DevDotnetSrTest.Application/Orders/CancelOrder/*`
- `DevDotnetSrTest.Application/Orders/GetOrders/*`
- `DevDotnetSrTest.Application/Orders/GetOrderById/*`
- `DevDotnetSrTest.UnitTests/Application/*`

Casos de uso implementados:

| Caso de uso | Tipo | Resultado |
|-------------|------|-----------|
| Criar pedido | Command | `Result<OrderResponse>` |
| Cancelar pedido | Command | `Result` |
| Listar pedidos paginados | Query | `Result<PagedResult<OrderSummaryResponse>>` |
| Buscar pedido por ID | Query | `Result<OrderResponse>` |

Decisoes dessa etapa:

- A aplicação referencia `Domain` e define a porta `IAppDbContext`.
- Os handlers dependem de `IAppDbContext`, não de `DbContext` concreto.
- Não foi criado repositório genérico.
- Commands e queries foram separados seguindo CQRS.
- `TotalAmount` nas responses vem de `Order.TotalAmount`, mantendo a regra no domínio.
- Validação de input usa FluentValidation via `ValidationBehavior`.
- Falhas de negócio continuam representadas por `Result`.
- `LoggingBehavior` foi registrado antes do `ValidationBehavior`, mantendo a ordem Logging -> Validation -> Handler.
- Testes dos handlers usam SQLite in-memory com um `TestAppDbContext`, sem antecipar a infraestrutura real da próxima etapa.

Testes de handlers implementados:

- Criação de pedido válido persiste dados e retorna `Status == "Pending"` com total correto.
- Cancelamento com ID inexistente retorna `Order.NotFound`.
- Cancelamento de pedido `Pending` persiste status `Cancelled`.
- Cancelamento de pedido não-pendente retorna `Order.NotCancellable`.
- Listagem paginada retorna `TotalCount`, `Page`, `PageSize`, `TotalPages` e itens da página.
- Busca por ID inexistente retorna `Order.NotFound`.
- Busca por ID existente retorna response completa.

## Etapa 3 - Infrastructure - OK (Implementado)

A etapa 3 implementa a infraestrutura técnica necessária para persistência e emissão de tokens JWT, sem expor endpoints HTTP ainda.

Arquivos principais:

- `DevDotnetSrTest.Infra/Persistence/AppDbContext.cs`
- `DevDotnetSrTest.Infra/Persistence/Configurations/OrderConfiguration.cs`
- `DevDotnetSrTest.Infra/Persistence/Configurations/OrderItemConfiguration.cs`
- `DevDotnetSrTest.Infra/Persistence/DesignTimeAppDbContextFactory.cs`
- `DevDotnetSrTest.Infra/Persistence/Migrations/*InitialCreate*`
- `DevDotnetSrTest.Infra/Authentication/JwtOptions.cs`
- `DevDotnetSrTest.Infra/Authentication/LoginCredentials.cs`
- `DevDotnetSrTest.Infra/Authentication/TokenResponse.cs`
- `DevDotnetSrTest.Infra/Authentication/ITokenService.cs`
- `DevDotnetSrTest.Infra/Authentication/TokenService.cs`
- `DevDotnetSrTest.Infra/DependencyInjection.cs`
- `.env.example`

Decisoes dessa etapa:

- `AppDbContext` implementa `IAppDbContext`, mantendo a porta na aplicação e a implementação na infraestrutura.
- EF Core usa SQLite como provider concreto apenas na Infra.
- `Order.Items` é mapeado com backing field e cascade delete.
- `OrderStatus` é persistido como inteiro.
- `TotalAmount` e `LineTotal` não são persistidos, pois são valores calculados no domínio.
- A migration inicial cria as tabelas de pedidos e itens sem colunas calculadas.
- O serviço JWT usa usuário fixo em memória, conforme escopo do teste.
- Segredos não são versionados: `Jwt__Key` deve vir por variável de ambiente.
- `.env.example` documenta o contrato local, mas o `.env` real fica ignorado.

## Configuração Local

O projeto usa variáveis de ambiente para segredos. A chave JWT não é versionada.

Crie o arquivo local a partir do exemplo:

```bash
cp .env.example .env
```

Edite `.env` e informe uma chave com pelo menos 32 caracteres:

```env
Jwt__Key=sua-chave-local-com-pelo-menos-32-caracteres
```

O .NET não carrega `.env` automaticamente. Antes de executar a API localmente, exporte as variáveis no terminal:

```bash
export $(grep -v '^#' .env | xargs)
```

Configurações não sensíveis, como issuer, audience, expiração do token e connection string padrão, ficam em `appsettings.json`.

Em Docker, a mesma variável `Jwt__Key` será injetada via ambiente em etapa futura.

## Etapa 4 - API - OK (Implementado)

A etapa 4 implementa a camada de entrada HTTP com Minimal API, autenticação JWT, Swagger, tratamento de erros e migrations automáticas no startup.

Arquivos principais:

- `DevDotnetSrTest.API/Program.cs`
- `DevDotnetSrTest.API/Endpoints/AuthEndpoints.cs`
- `DevDotnetSrTest.API/Endpoints/OrderEndpoints.cs`
- `DevDotnetSrTest.API/Contracts/Auth/LoginRequest.cs`
- `DevDotnetSrTest.API/Contracts/Orders/CreateOrderRequest.cs`
- `DevDotnetSrTest.API/Extensions/AuthenticationExtensions.cs`
- `DevDotnetSrTest.API/Extensions/SwaggerExtensions.cs`
- `DevDotnetSrTest.API/Extensions/MigrationExtensions.cs`
- `DevDotnetSrTest.API/Extensions/ResultExtensions.cs`
- `DevDotnetSrTest.API/Middleware/GlobalExceptionHandler.cs`

Endpoints implementados:

| Método | Rota | Autenticação | Sucesso |
|--------|------|--------------|---------|
| `POST` | `/auth/login` | Não | `200 OK` com token |
| `POST` | `/api/orders` | Sim | `201 Created` |
| `GET` | `/api/orders` | Sim | `200 OK` |
| `GET` | `/api/orders/{id}` | Sim | `200 OK` |
| `PATCH` | `/api/orders/{id}/cancel` | Sim | `204 No Content` |

Decisoes dessa etapa:

- A API usa Minimal API organizada por módulos de endpoint.
- Endpoints são finos: montam commands/queries, enviam via MediatR e traduzem o resultado HTTP.
- `ResultExtensions` centraliza o mapeamento de `Result` para `IResult`.
- `GlobalExceptionHandler` converte `ValidationException` em `ValidationProblemDetails` e erros inesperados em `ProblemDetails`.
- Endpoints de pedidos são protegidos por JWT.
- `Jwt__Key` continua vindo apenas por variável de ambiente.
- Swagger fica habilitado para facilitar avaliação manual e possui configuração Bearer.
- Migrations são aplicadas automaticamente no startup, controladas por `RunMigrationsOnStartup`.
- O endpoint template `/weatherforecast` foi removido.

## Execução Local Da API

Prepare a variável de ambiente JWT:

```bash
cp .env.example .env
export $(grep -v '^#' .env | xargs)
```

Execute a API:

```bash
dotnet run --project DevDotnetSrTest.API
```

Swagger:

```text
http://localhost:5062/swagger
```

Login:

```bash
curl -X POST http://localhost:5062/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"dev@martech.com","password":"Senha@123"}'
```

Use o token retornado como Bearer nos endpoints `/api/orders`.

Criar pedido:

```bash
curl -X POST http://localhost:5062/api/orders \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{"customerId":"3fa85f64-5717-4562-b3fc-2c963f66afa6","items":[{"productName":"Teclado Mecanico","quantity":2,"unitPrice":250.00}]}'
```

## Etapa 5 - Observabilidade & Entrega - OK (Implementado)

A etapa 5 adiciona observabilidade, testes de integração e empacotamento com Docker.

### Serilog

Configurado como provider do host via `UseSerilog()` no `Program.cs`, lendo de `appsettings.json`.
O `LoggingBehavior` emite no console logs estruturados para cada command/query com tempo de execução.

Formato de saída:

```text
[HH:mm:ss INF] Handling application request CreateOrderCommand
[HH:mm:ss INF] Handled application request CreateOrderCommand in 42ms
```

### OpenTelemetry

Rastreamento de requests ASP.NET Core com exporter de console, registrado em `AddInfrastructure`.
Source `DevDotnetSrTest.Application` preparado para instruments adicionais futuros.

### Testes de Integração

Cobertura de ponta a ponta com `WebApplicationFactory<Program>`:

| Teste | Verifica |
|-------|----------|
| Fluxo completo | Login → criar pedido (201, Location) → GET por ID (200, TotalAmount correto) |
| Sem token | GET /api/orders retorna 401 |
| Items vazios | POST /api/orders retorna 400 |

A factory usa SQLite temporário isolado por run e injeta `Jwt__Key` por variável de ambiente antes do host inicializar.

Executar:

```bash
dotnet test DevDotnetSrTest.IntegrationTests/DevDotnetSrTest.IntegrationTests.csproj
```

## Docker

### Pré-requisito

Crie o `.env` a partir do exemplo e informe a chave JWT (mínimo 32 caracteres):

```bash
cp .env.example .env
# edite .env e defina Jwt__Key
```

O `docker-compose.yml` carrega o `.env` via `env_file`, passando `Jwt__Key` direto para o container.

### Somente API

```bash
docker compose up --build
```

API disponível em `http://localhost:8080`.
O banco SQLite é criado dentro do volume `./data` e as migrations são aplicadas automaticamente no startup.

### API + SonarQube

```bash
docker compose --profile sonar up
```

SonarQube disponível em `http://localhost:9000` (admin / admin no primeiro acesso).

O SonarQube fica atrás do profile `sonar` para não exigir `vm.max_map_count` elevado nos ambientes de avaliação.

### Análise com SonarScanner

```bash
dotnet sonarscanner begin /k:"ecommerce" \
  /d:sonar.host.url="http://localhost:9000" \
  /d:sonar.token="<token-do-sonar>"

dotnet build DevDotnetSrTest.sln

dotnet sonarscanner end /d:sonar.token="<token-do-sonar>"
```

## Verificação Completa

Build:

```bash
dotnet build DevDotnetSrTest.sln
```

Testes unitários:

```bash
dotnet test DevDotnetSrTest.UnitTests/DevDotnetSrTest.UnitTests.csproj
```

Testes de integração:

```bash
dotnet test DevDotnetSrTest.IntegrationTests/DevDotnetSrTest.IntegrationTests.csproj
```

Execução local com Serilog e OTel no console:

```bash
export $(grep -v '^#' .env | xargs)
dotnet run --project DevDotnetSrTest.API
```

Docker:

```bash
docker compose up --build
curl -X POST http://localhost:8080/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"dev@martech.com","password":"Senha@123"}'
```
