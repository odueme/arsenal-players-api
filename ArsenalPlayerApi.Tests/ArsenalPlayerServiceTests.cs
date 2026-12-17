using ArsenalPlayerApi.Controllers;
using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;
using ArsenalPlayerApi.Services;
using Xunit;

namespace ArsenalPlayerApi.Tests;

public class ArsenalPlayerServiceTests
{
    private readonly ArsenalPlayerService _service;
    public ArsenalPlayerServiceTests()
    {
        var repository = new FakeArsenalPlayerRepository(
        new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 },
        new ArsenalPlayer { Id = "a2", Name = "Rice", Country = "England", Age = 26 },
        new ArsenalPlayer { Id = "a3", Name = "Calafiori", Country = "Italy", Age = 24 },
        new ArsenalPlayer { Id = "a4", Name = "Merino", Country = "Spain", Age = 26 }


    );

        _service = new ArsenalPlayerService(repository);


    }

    [Fact]
    public void OfCountry_ReturnsTwoPlayers_WhenTwoAreEnglish()
    {
        var result = _service.OfCountry("England");
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void OfCountry_ReturnsTheItalianPlayer_WhenCountryIsItaly()
    {
        var result = _service.OfCountry("Italy");
        var player = Assert.Single(result);
        Assert.Equal("Calafiori", player.Name);
    }

    [Fact]
    public void OfCountry_ReturnsEmpty_WhenNoPlayersMatch()
    {
        var result = _service.OfCountry("Nigeria");
        Assert.Empty(result);

    }

    [Fact]
    public void OfCountry_IsCaseSensitive_SoLowercaseFindsNothing()
    {
        var result = _service.OfCountry("england");
        Assert.Empty(result);
    }

    [Fact]
    public void Oldest_ReturnsRice_AsTheOldestPlayer()
    {
        var result = _service.Oldest();
        Assert.NotNull(result);
        Assert.Equal("Rice", result.Name);
        Assert.Equal(26, result.Age);
    }

    [Fact]
    public void Oldest_ReturnsNull_WhenThereAreNoPlayers()
    {
        var emptyService = new ArsenalPlayerService(new FakeArsenalPlayerRepository());
        var result = emptyService.Oldest();
        Assert.Null(result);
    }

    [Fact]
    public void OfCountry_ReturnsEmpty_WhenCountryIsNull()
    {
        var result = _service.OfCountry(null!);
        Assert.Empty(result);
    }


    [Fact]
    public void OfCountry_Deferred_AgainstTheFake()
    {

        var repository = new FakeArsenalPlayerRepository(new ArsenalPlayer { Id = "a3", Name = "Calafiori", Country = "Italy", Age = 26 });
        var service = new ArsenalPlayerService(repository);
        var result = service.OfCountry("Italy");
        repository.Add(new ArsenalPlayer { Id = "a5", Name = "Rio", Country = "Italy", Age = 20 });
        Assert.Equal(2, result.Count());
    }


    [Fact]
    public void OfCountry_Deferred_AgainstInMemory()
    {
        var repository = new InMemoryArsenalPlayerRepository();
        var service = new ArsenalPlayerService(repository);
        var result = service.OfCountry("Italy");
        repository.Add(new ArsenalPlayer { Id = "a5", Name = "Rio", Country = "Italy", Age = 20 });
        Assert.Equal(2, result.Count());
    }




}