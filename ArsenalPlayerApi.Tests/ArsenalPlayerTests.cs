using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Repositories;
using Xunit;


namespace ArsenalPlayerApi.Tests;


public class FakeArsenalPlayerRepository : IArsenalPlayerRepository
{
    private readonly List<ArsenalPlayer> _players = new();
    public FakeArsenalPlayerRepository(params ArsenalPlayer[] players)
    {
        _players.AddRange(players);
    }
    public List<ArsenalPlayer> GetAll() => _players.ToList();
    public ArsenalPlayer? GetById(string id) =>
    _players.FirstOrDefault(p => p.Id == id);

    public void Add(ArsenalPlayer player) => _players.Add(player);
    public bool Delete(string id)
    {
        var existing = GetById(id);
        if (existing is null) return false;
        _players.Remove(existing);
        return true;
    }
    public bool Edit(string id, ArsenalPlayer updated)
    {
        var existing = GetById(id);
        if (existing is null) return false;
        existing.Name = updated.Name;
        existing.Country = updated.Country;
        existing.Age = updated.Age;
        return true;
    }
}

public class ArsenalPlayerTests
{




    [Fact]
    public void NewPlayer_HasEmptyName_WhenNotSet()
    {
        //Arrange
        var player = new ArsenalPlayer();
        //Act
        var name = player.Name;
        // Assert
        Assert.Equal("", name);
    }


    [Fact]
    public void NewPlayer_HasAgeZero_WhenNotSet()
    {
        //Arrnge
        var player = new ArsenalPlayer();
        //Act
        var age = player.Age;

        //Assert 
        Assert.Equal(0, age);
    }

    [Fact]
    public void NewPlayer_CheckSaka_WhenSet()
    {

        //Arrange
        var player = new ArsenalPlayer { Name = "Saka", Age = 24 };

        //Act
        var name = player.Name;
        var age = player.Age;

        //Assert
        Assert.Equal("Saka", name);
        Assert.Equal(24, age);
    }


    [Fact]
    public void NewInteger_CheckInt_WhenString()
    {
        var ex = Assert.Throws<FormatException>(() => int.Parse("abc"));
        Assert.Contains("format", ex.Message);
    }



}