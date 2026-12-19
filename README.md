# Arsenal Players API

Live URL: https://arsenal-players-api-1.onrender.com

A REST API for managing Arsenal squad data, built to learn ASP.NET Core and
Entity Framework Core from data model through to HTTP endpoint, with a
layered architecture and unit tests.

## Tech stack

- .NET 11 / C#
- ASP.NET Core Web API
- Entity Framework Core with SQLite
- xUnit and Moq

## Structure

```
ArsenalPlayerApi.sln
ArsenalPlayersApi/          the API
ArsenalPlayerApi.Tests/     the tests
```

## Running it

```bash
cd ArsenalPlayersApi
dotnet restore
dotnet ef database update
dotnet run
```

`dotnet ef database update` applies the migrations and creates the SQLite
file. Requests can be sent from the `.http` file using the REST Client
extension in VS Code.

## Endpoints

| Method | Route | Returns |
|---|---|---|
| GET | `/api/arsenalplayer` | 200 with all players |
| GET | `/api/arsenalplayer/{id}` | 200 with the player, or 404 |
| GET | `/api/arsenalplayer/oldest` | 200 with the oldest player, or 404 if there are none |
| GET | `/api/arsenalplayer/search?country=England` | 200 with matching players, or an empty array |
| POST | `/api/arsenalplayer` | 201 with a `Location` header, or 400 if the id already exists |
| PUT | `/api/arsenalplayer/{id}` | 204, or 404 |
| DELETE | `/api/arsenalplayer/{id}` | 204, or 404 |

### Player

```json
{
  "id": "a1",
  "name": "Madueke",
  "country": "England",
  "age": 23
}
```

`id` and `name` are required, and `age` must be between 0 and 40. An invalid
body returns 400 naming the failing field.

## Tests

```bash
dotnet test
```

36 unit tests:

- **Service** — country filtering, oldest player, empty and null input
- **Controller** — status codes and response shapes across all seven
  endpoints, using a hand-written fake repository, plus Moq for asserting
  that the duplicate guard stops before reaching the data layer
- **Repositories** — the in-memory implementation, and the SQLite
  implementation against an in-memory SQLite database

One of these caught a real defect: `Edit` could change a player's primary key
if the request body carried a different id.

## Architecture

```
Controller  ->  Service    ->  Repository  ->  SQLite
                (queries)      (storage)
```

Data access sits behind `IArsenalPlayerRepository`. The project began with an
in-memory list and moved to SQLite, which meant writing a second
implementation of that interface and changing one line of dependency
injection registration in `Program.cs` — no controller or service code
changed. Both implementations are still in the repository.

The service holds the two queries that contain logic; the controller calls
the repository directly for plain CRUD rather than adding pass-through
methods.

## What I would change

- **Make it async.** Every call is synchronous. Production .NET APIs use
  `ToListAsync`, `SaveChangesAsync` and `Task<ActionResult<T>>` throughout,
  so request threads aren't held waiting on the database.
- **Push filtering into the query.** `GetAll()` loads every row and the
  service filters in memory. Correct for a squad, wrong for a large table —
  the filter belongs in SQL.
- **Separate the API model from the entity.** One class serves both. Fine
  with no auth and no secrets, but a DTO would prevent over-posting.
- **Integration tests.** Model validation and the HTTP pipeline aren't
  covered, because model binding doesn't run when a controller method is
  called directly. That needs `WebApplicationFactory`.
