using DevDotnetSrTest.Infra.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.API.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this WebApplication app)
    {
        var runMigrationsOnStartup = GetRunMigrationsOnStartup(app.Configuration);
        if (!runMigrationsOnStartup)
        {
            return;
        }

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
    }

    private static bool GetRunMigrationsOnStartup(IConfiguration configuration)
    {
        return bool.TryParse(configuration["RunMigrationsOnStartup"], out var value) ? value : true;
    }
}
