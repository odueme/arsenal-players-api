using ArsenalPlayerApi.Controllers;
using ArsenalPlayerApi.Model;
using ArsenalPlayerApi.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using Moq;
using ArsenalPlayerApi.Repositories;
namespace ArsenalPlayerApi.Tests;

public class ArsenalPlayerControllerTests
{
    private readonly FakeArsenalPlayerRepository _repository;
    private readonly ArsenalPlayerController _controller;

    public ArsenalPlayerControllerTests()
    {
        _repository = new FakeArsenalPlayerRepository(
            new ArsenalPlayer { Id = "a1", Name = "Madueke", Country = "England", Age = 23 },
            new ArsenalPlayer { Id = "a2", Name = "Rice", Country = "England", Age = 26 },
            new ArsenalPlayer { Id = "a3", Name = "Calafiori", Country = "Italy", Age = 24 }
        );

        _controller = new ArsenalPlayerController(
            _repository,
            new ArsenalPlayerService(_repository)
        );
    }
    [Fact]
    public void GetAll_Returns200WithAllPlayers()
    {
        var result = _controller.GetAll();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var players = Assert.IsType<List<ArsenalPlayer>>(ok.Value);
        Assert.Equal(3, players.Count);
    }

    [Fact]
    public void GetById_ReturnsAndPlayer_WhenPlayerExists()
    {
        var result = _controller.GetById("a1");
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var player = Assert.IsType<ArsenalPlayer>(ok.Value);
        Assert.Equal("Madueke", player.Name);
    }

    [Fact]
    public void GetById_Returns404_WhenPlayerDoesNotExist()
    {
        var result = _controller.GetById("zz");
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void CreateArsenalPlayer_Returns201_WhenIdIsNew()
    {
        var newPlayer = new ArsenalPlayer
        {
            Id = "a4",
            Name = "Saka",
            Country = "England",
            Age = 24
        }
        ;
        var result = _controller.CreateArsenalPlayer(newPlayer);
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ArsenalPlayerController.GetById), created.ActionName);
        Assert.Equal("a4", created.RouteValues!["id"]);
        Assert.Equal(4, _repository.GetAll().Count);
    }

    [Fact]
    public void CreateArsenalPlayer_Returns400_WhenIdAlreadyExists()
    {
        var duplicate = new ArsenalPlayer
        {
            Id = "a1",
            Name = "Imposter",
            Country = "Nowhere",
            Age = 30
        }
        ;
        var result = _controller.CreateArsenalPlayer(duplicate);
        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("already exists", badRequest.Value!.ToString()!);
        Assert.Equal(3, _repository.GetAll().Count);
        Assert.Equal("Madueke", _repository.GetById("a1")!.Name);
    }

    [Fact]
    public void OfCountry_Returns200WithBothEnglishPlayers()
    {
        var result = _controller.OfCountry("England");
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var players = Assert.IsType<List<ArsenalPlayer>>(ok.Value);
        Assert.Equal(2, players.Count);
    }

    [Fact]
    public void OfCountry_Returns200WithEmptyList_WhenNoneMatch()
    {
        var result = _controller.OfCountry("Nigeria");
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var players = Assert.IsType<List<ArsenalPlayer>>(ok.Value);
        Assert.Empty(players);
    }

    [Fact]
    public void Oldest_Returns200AndRice()
    {
        var result = _controller.Oldest();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var player = Assert.IsType<ArsenalPlayer>(ok.Value);
        Assert.Equal("Rice", player.Name);
    }

    [Fact]
    public void Oldest_Returns404_WhenThereAreNoPlayers()
    {
        var emptyRepository = new FakeArsenalPlayerRepository();
        var controller = new ArsenalPlayerController(
        emptyRepository,
        new ArsenalPlayerService(emptyRepository));
        var result = controller.Oldest();
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Delete_Returns204_WhenPlayerExists()
    {
        var result = _controller.Delete("a1");
        Assert.IsType<NoContentResult>(result);
        Assert.Equal(2, _repository.GetAll().Count);
        Assert.Null(_repository.GetById("a1"));
    }

    [Fact]
    public void Delete_Returns404_WhenPlayerDoesNotExist()
    {
        var result = _controller.Delete("zz");
        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(3, _repository.GetAll().Count);
    }

    [Fact]
    public void Edit_Returns204AndUpdatesPlayer_WhenPlayerExists()
    {
        var updated = new ArsenalPlayer
        {
            Id = "a1",
            Name = "Madueke",
            Country = "England",
            Age = 24
        };
        var result = _controller.Edit("a1", updated);
        Assert.IsType<NoContentResult>(result);
        Assert.Equal(24, _repository.GetById("a1")!.Age);
    }


    [Fact]
    public void Edit_Returns404_WhenPlayerDoesNotExist()
    {
        var updated = new ArsenalPlayer
        {
            Id = "zz",
            Name = "Nobody",
            Country = "Nowhere",
            Age = 20
        };
        var result = _controller.Edit("zz", updated);
        Assert.IsType<NotFoundResult>(result);
    }
    [Fact]
    public void Edit_Returns404_AndChangesNothing_WhenIdDoesNotExist()
    {

        var updated = new ArsenalPlayer
        {
            Id = "zz",
            Name = "Madueke",
            Country = "England",
            Age = 29
        };
        var result = _controller.Edit("zz", updated);
        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(3, _repository.GetAll().Count);
        Assert.Equal("Madueke", _repository.GetById("a1")!.Name);
        Assert.Equal(23, _repository.GetById("a1")!.Age);


    }

    [Fact]
    public void OfCountry_AsksTheRepositoryForEveryPlayer()
    {
        var mockRepo = new Mock<IArsenalPlayerRepository>();
        mockRepo.Setup(r => r.GetAll()).Returns(new List<ArsenalPlayer>
{
            new ArsenalPlayer{ Id = "a1", Name = "Madueke", Country = "England", Age = 23 }
        });
        var service = new ArsenalPlayerService(mockRepo.Object);
        var result = service.OfCountry("England");
        Assert.Single(result);
        mockRepo.Verify(r => r.GetAll(), Times.Once);
    }

    [Fact]
    public void CreateArsenalPlayer_DoesNotAdd_WhenIdAlreadyExists()
    {
        var existing = new ArsenalPlayer { Id = "a1", Name = "Madueke" };
        var mockRepo = new Mock<IArsenalPlayerRepository>();
        mockRepo.Setup(r => r.GetById("a1")).Returns(existing);
        var controller = new ArsenalPlayerController(
        mockRepo.Object,
        new ArsenalPlayerService(mockRepo.Object));
        controller.CreateArsenalPlayer(new ArsenalPlayer { Id = "a1", Name = "Imposter" });

        mockRepo.Verify(r => r.Add(It.IsAny<ArsenalPlayer>()), Times.Never);
    }
}