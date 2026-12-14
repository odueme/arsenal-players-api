# Arsenal Players API

A REST API for managing Arsenal squad data, built with ASP.NET Core and
Entity Framework Core. Written to learn controller-based Web APIs,
dependency injection, layered architecture and data persistence.

## Built with

- C# / .NET 11
- ASP.NET Core Web API (controllers)
- Entity Framework Core with SQLite

## Running it

```
dotnet ef database update
dotnet run
```

The API starts on `http://localhost:5555`. The SQLite database file is
created on first run.

## Endpoints

| Method | Route                                        | Description                                           |
| ------ | -------------------------------------------- | ----------------------------------------------------- |
| GET    | `/api/arsenalplayers`                        | All players                                           |
| GET    | `/api/arsenalplayers/{id}`                   | One player, 404 if missing                            |
| GET    | `/api/arsenalplayers/search?country=England` | Filter by country                                     |
| GET    | `/api/arsenalplayers/oldest`                 | Oldest player                                         |
| POST   | `/api/arsenalplayers`                        | Create, 201 with Location header, 400 on duplicate id |
| PUT    | `/api/arsenalplayers/{id}`                   | Update, 404 if missing                                |
| DELETE | `/api/arsenalplayers/{id}`                   | Delete, 404 if missing                                |

`ArsenalPlayersApi.http` contains a working request for every endpoint.

## Structure

Controllers handle HTTP only — routing, status codes, request and
response shapes. The service holds query logic. The repository handles
storage and sits behind an interface.

The project started with an in-memory repository. Moving it to SQLite
meant writing a second implementation of the same interface and changing
one line in `Program.cs`:

```csharp
builder.Services.AddScoped<IArsenalPlayerRepository, SqliteArsenalPlayerRepository>();
```

No controller or service code changed. Both implementations are still
in the repository.

## Next steps

- Authentication
- Pagination on the list endpoint
- Unit tests against a fake repository
- Push filtering into the database query rather than filtering in memory
