using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TestCaseGenerator.Infrastructure.Auth.Entities;
using TestCaseGenerator.Infrastructure.Persistence;
using Xunit;

namespace TestCaseGenerator.Infrastructure.Tests;

public class DatabaseFixture : IAsyncLifetime
{
    // Keep connection open so SQLite in-memory DB survives across the fixture lifetime
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public AppDbContext Context { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(options);
        await Context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
