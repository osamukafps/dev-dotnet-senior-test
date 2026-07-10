using DevDotnetSrTest.API.Contracts.Auth;
using DevDotnetSrTest.API.Extensions;
using DevDotnetSrTest.Infra.Authentication;

namespace DevDotnetSrTest.API.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group.MapPost("/login", (LoginRequest request, ITokenService tokenService) =>
            {
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return ProblemResults.Validation("Email e senha são obrigatórios.");
                }

                if (!tokenService.IsValidUser(request.Email, request.Password))
                {
                    return ProblemResults.Unauthorized("Credenciais inválidas.");
                }

                return Results.Ok(tokenService.GenerateToken(request.Email));
            })
            .AllowAnonymous()
            .WithName("Login");

        return app;
    }
}
