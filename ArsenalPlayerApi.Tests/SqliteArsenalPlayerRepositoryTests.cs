using ArsenalPlayersApi.Data;
using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ArsenalPlayerApi.Tests;

public class SqliteArsenalPlayerRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<ArsenalDbContext> _options;

    public SqliteArsenalPlayerRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<ArsenalDbContext>().UseSqlite(_connection).Options;
        using var context = new ArsenalDbContext(_options);
        context.Database.EnsureCreated();
    }

    private ArsenalDbContext CreateContext() => new ArsenalDbContext(_options);

    private void Seed(params ArsenalPlayer[] players)
    {
        using var context = CreateContext();
        var repository = new SqliteArsenalPlayerRepository(context);
        foreach (var player in players) repository.Add(player);
    }

    [Fact]
    public void Add_ThenGetById_ReturnsThePlayer()
    {
        Seed(new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 });

        using var context = CreateContext();
        var result = new SqliteArsenalPlayerRepository(context).GetById("a1");

        Assert.NotNull(result);
        Assert.Equal("Madueke", result.Name);
        Assert.Equal(23, result.Age);
    }

    [Fact]
    public void GetById_ReturnsNull_WhenIdDoesNotExist()
    {
        Seed(new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 });

        using var context = CreateContext();

        Assert.Null(new SqliteArsenalPlayerRepository(context).GetById("zz"));
    }

    [Fact]
    public void GetAll_ReturnsEveryRow()
    {
        Seed(
            new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 },
            new ArsenalPlayer { Id = "a2", Name = "Rice", Country = "England", Age = 26 },
            new ArsenalPlayer { Id = "a3", Name = "Calafiori", Country = "Italy", Age = 24 }
        );

        using var context = CreateContext();

        Assert.Equal(3, new SqliteArsenalPlayerRepository(context).GetAll().Count);
    }

    [Fact]
    public void GetAll_ReturnsEmptyList_WhenThereAreNoRows()
    {
        using var context = CreateContext();

        Assert.Empty(new SqliteArsenalPlayerRepository(context).GetAll());
    }

    [Fact]
    public void Edit_PersistsTheChange()
    {
        Seed(new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 });

        using (var context = CreateContext())
        {
            var changed = new SqliteArsenalPlayerRepository(context).Edit("a1",
                new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 24 });

            Assert.True(changed);
        }

        using (var context = CreateContext())
        {
            Assert.Equal(24, new SqliteArsenalPlayerRepository(context).GetById("a1")!.Age);
        }
    }

    [Fact]
    public void Edit_ReturnsFalse_WhenIdDoesNotExist()
    {
        using var context = CreateContext();

        var changed = new SqliteArsenalPlayerRepository(context).Edit("zz",
            new ArsenalPlayer { Id = "zz", Name = "Nobody", Country = "Nowhere", Age = 20 });

        Assert.False(changed);
    }

    [Fact]
    public void Edit_DoesNotChangeId_WhenUpdatedPlayerHasADifferentId()
    {
        Seed(new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 });

        using (var context = CreateContext())
        {
            new SqliteArsenalPlayerRepository(context).Edit("a1",
                new ArsenalPlayer { Id = "zzz", Name = "Madueke", Country = "England", Age = 24 });
        }

        using (var context = CreateContext())
        {
            var repository = new SqliteArsenalPlayerRepository(context);

            Assert.NotNull(repository.GetById("a1"));
            Assert.Null(repository.GetById("zzz"));
        }
    }

    [Fact]
    public void Delete_RemovesTheRow()
    {
        Seed(new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 });

        using (var context = CreateContext())
        {
            Assert.True(new SqliteArsenalPlayerRepository(context).Delete("a1"));
        }

        using (var context = CreateContext())
        {
            Assert.Null(new SqliteArsenalPlayerRepository(context).GetById("a1"));
        }
    }

    [Fact]
    public void Delete_ReturnsFalse_WhenIdDoesNotExist()
    {
        using var context = CreateContext();

        Assert.False(new SqliteArsenalPlayerRepository(context).Delete("zz"));
    }


    public void Dispose() => _connection.Dispose();
}





