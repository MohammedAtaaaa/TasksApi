# TasksApi

A small task-management Web API built with ASP.NET Core and SQLite. It is a learning and portfolio project: small enough to read in one sitting, but complete enough to show the whole loop — endpoints, validation, persistence, and tests.

## Stack

- .NET 10 / ASP.NET Core Minimal APIs
- Entity Framework Core with SQLite
- xUnit for tests

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/` | Health check |
| GET | `/tasks` | List all tasks, ordered by id |
| GET | `/tasks/{id}` | Get one task, or 404 |
| POST | `/tasks` | Create a task from `{ "title": "..." }` |
| POST | `/tasks/{id}/complete` | Mark a task as done |
| DELETE | `/tasks/{id}` | Delete a task |

A title is required and limited to 200 characters. Invalid input returns a `400` validation problem response.

## Run it

```bash
dotnet run
```

Then open <http://localhost:5229/tasks>. The SQLite file `tasks.db` is created on first run, so tasks survive a restart.

Example request:

```bash
curl -X POST http://localhost:5229/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"First task"}'
```

## Tests

```bash
dotnet test
```

The tests run against a real SQLite database held in memory, so they exercise the same provider the app uses.

## Layout

```
Program.cs                      endpoints, request validation, DbContext
TasksApi.csproj                 app project
tests/TasksApi.Tests/           xUnit test project
```

## Not done yet

- No authentication or users
- No pagination
- Schema is created with `EnsureCreated`; migrations would be the next step for a real deployment
