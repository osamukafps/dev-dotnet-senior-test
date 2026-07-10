namespace DevDotnetSrTest.Infra.Authentication;

public sealed record TokenResponse(string Token, DateTime ExpiresAtUtc);
