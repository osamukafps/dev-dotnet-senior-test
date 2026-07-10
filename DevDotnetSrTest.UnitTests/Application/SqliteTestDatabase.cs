using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.UnitTests.Application;

public sealed class SqliteTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public SqliteTestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TestAppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new TestAppDbContext(options);
        Context.Database.EnsureCreated();
    }

    public TestAppDbContext Context { get; }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
