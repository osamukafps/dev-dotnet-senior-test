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

## Para validar o estado atual

Build da solution:

```bash
dotnet build DevDotnetSrTest.sln
```

Testes unitarios da CP1:

```bash
dotnet test DevDotnetSrTest.UnitTests/DevDotnetSrTest.UnitTests.csproj
```

Resultado esperado:

- Build sem erros.
- Testes unitários do domínio passando.

