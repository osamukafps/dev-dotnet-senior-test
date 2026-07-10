namespace DevDotnetSrTest.Infra.Authentication;

public interface ITokenService
{
    TokenResponse GenerateToken(string email);

    bool IsValidUser(string email, string password);
}
