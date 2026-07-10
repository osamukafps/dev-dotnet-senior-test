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

## Para validar o estado atual

Build da solution:

```bash
dotnet build DevDotnetSrTest.sln
```

Testes unitários:

```bash
dotnet test DevDotnetSrTest.UnitTests/DevDotnetSrTest.UnitTests.csproj
```

Resultado esperado:

- Build sem erros.
- Testes unitários do domínio e dos handlers passando.
