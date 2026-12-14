# Arsenal Players API

A REST API for managing Arsenal squad data, built with ASP.NET Core.
Written to learn controller-based Web APIs, dependency injection and
layered architecture.

## Built with

- C# / .NET 10
- ASP.NET Core Web API (controllers)
- In-memory repository

## Running it

```
dotnet run
```

The API starts on `http://localhost:5555`.

## Endpoints

| Method | Route                                        | Description                |
| ------ | -------------------------------------------- | -------------------------- |
| GET    | `/api/arsenalplayers`                        | All players                |
| GET    | `/api/arsenalplayers/{id}`                   | One player, 404 if missing |
| GET    | `/api/arsenalplayers/search?country=England` | Filter by country          |
| GET    | `/api/arsenalplayers/oldest`                 | Oldest player              |
| POST   | `/api/arsenalplayers`                        | Create, returns 201        |
| PUT    | `/api/arsenalplayers/{id}`                   | Update, 404 if missing     |
| DELETE | `/api/arsenalplayers/{id}`                   | Delete, 404 if missing     |

## Structure

Controllers handle HTTP, the service holds query logic, the repository
holds data. The repository sits behind an interface, so swapping the
in-memory store for a database would touch one line in `Program.cs`.
