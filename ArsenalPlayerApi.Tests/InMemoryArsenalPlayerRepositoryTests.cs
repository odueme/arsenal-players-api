using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;
using Xunit;

namespace ArsenalPlayerApi.Tests;

public class InMemoryArsenalPlayerRepositoryTests
{
    [Fact]
    public void Edit_DoesNotChangeId_WhenUpdatedPlayerHasADifferentId()
    {
        var repository = new InMemoryArsenalPlayerRepository();
        var updated = new ArsenalPlayer
        {
            Id = "zzz",
            Name = "Madueke",
            Country = "England",
            Age = 24
        };

        repository.Edit("a1", updated);
        Assert.NotNull(repository.GetById("a1"));
        Assert.Null(repository.GetById("zzz"));
    }

    [Fact]
    public void InMemoryRepository_Changed_WhenCalled()
    {
        var repository = new InMemoryArsenalPlayerRepository();

        repository.GetAll().Add(new ArsenalPlayer { Id = "zzz", Name = "Noni", Age = 24, Country = "Nigeria" });
        Assert.Equal(4, repository.GetAll().Count);

    }
}