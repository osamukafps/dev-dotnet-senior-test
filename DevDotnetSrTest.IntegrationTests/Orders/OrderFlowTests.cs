using System.Net;
using System.Net.Http.Json;
using DevDotnetSrTest.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace DevDotnetSrTest.IntegrationTests.Orders;

public sealed class OrderFlowTests(EcommerceWebApplicationFactory factory)
    : IClassFixture<EcommerceWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task FluxoCompleto_LoginCriarConsultar_RetornaStatusCorretos()
    {
        var token = await ObterTokenAsync();

        var createPayload = new
        {
            customerId = Guid.NewGuid(),
            items = new[]
            {
                new { productName = "Teclado Mecânico", quantity = 2, unitPrice = 250.00m },
                new { productName = "Mousepad",          quantity = 1, unitPrice = 45.50m  }
            }
        };

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var createResponse = await _client.PostAsJsonAsync("/api/orders", createPayload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        createResponse.Headers.Location.Should().NotBeNull();

        var created = await createResponse.Content.ReadFromJsonAsync<OrderResponseDto>();
        created.Should().NotBeNull();
        created!.TotalAmount.Should().Be(545.50m);
        created.Status.Should().Be("Pending");

        var getResponse = await _client.GetAsync($"/api/orders/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var fetched = await getResponse.Content.ReadFromJsonAsync<OrderResponseDto>();
        fetched.Should().NotBeNull();
        fetched!.Id.Should().Be(created.Id);
        fetched.TotalAmount.Should().Be(545.50m);
    }

    [Fact]
    public async Task GetOrders_SemToken_Retorna401()
    {
        var response = await _client.GetAsync("/api/orders");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateOrder_ItensVazios_Retorna400()
    {
        var token = await ObterTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var payload = new { customerId = Guid.NewGuid(), items = Array.Empty<object>() };
        var response = await _client.PostAsJsonAsync("/api/orders", payload);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<string> ObterTokenAsync()
    {
        var loginPayload = new { email = "dev@martech.com", password = "Senha@123" };
        var loginResponse = await _client.PostAsJsonAsync("/auth/login", loginPayload);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var loginResult = await loginResponse.Content.ReadFromJsonAsync<TokenResponseDto>();
        loginResult.Should().NotBeNull();
        loginResult!.Token.Should().NotBeNullOrEmpty();
        return loginResult.Token;
    }

    private sealed record OrderResponseDto(Guid Id, Guid CustomerId, string Status,
        DateTime CreatedAt, decimal TotalAmount, int ItemCount);

    private sealed record TokenResponseDto(string Token, DateTime ExpiresAtUtc);
}
