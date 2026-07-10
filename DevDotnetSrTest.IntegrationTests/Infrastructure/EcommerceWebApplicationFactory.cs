using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace DevDotnetSrTest.IntegrationTests.Infrastructure;

// AddJwtAuthentication lê a chave em builder.Services.*(...) — antes de builder.Build().
// ConfigureAppConfiguration só chega após Build(), tarde demais para resolver a guarda.
// Injetar via env var garante que builder.Configuration já inclua a chave quando
// AddJwtAuthentication é chamado na linha de registro de serviços do Program.cs.
public sealed class EcommerceWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string TestJwtKey = "integration-test-key-for-local-testing-only-256bits==";
    private readonly string _dbPath = Path.ChangeExtension(Path.GetTempFileName(), ".db");

    public EcommerceWebApplicationFactory()
    {
        Environment.SetEnvironmentVariable("Jwt__Key", TestJwtKey);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = $"Data Source={_dbPath}",
                ["RunMigrationsOnStartup"] = "true"
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing)
            return;

        Environment.SetEnvironmentVariable("Jwt__Key", null);
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }
}
