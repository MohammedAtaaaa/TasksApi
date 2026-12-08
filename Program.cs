using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskStore>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "TasksApi", status = "ok" }));

app.MapGet("/tasks", (TaskStore store) => Results.Ok(store.GetAll()));

app.MapGet("/tasks/{id:int}", (int id, TaskStore store) =>
    store.Get(id) is { } task ? Results.Ok(task) : Results.NotFound());

app.MapPost("/tasks", (CreateTaskRequest request, TaskStore store) =>
{
    var errors = Validate(request);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var task = store.Add(request.Title!.Trim());
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPost("/tasks/{id:int}/complete", (int id, TaskStore store) =>
    store.Complete(id) is { } task ? Results.Ok(task) : Results.NotFound());

app.MapDelete("/tasks/{id:int}", (int id, TaskStore store) =>
    store.Remove(id) ? Results.NoContent() : Results.NotFound());

app.Run();

static Dictionary<string, string[]> Validate(CreateTaskRequest request)
{
    var errors = new Dictionary<string, string[]>();

    if (string.IsNullOrWhiteSpace(request.Title))
        errors["title"] = ["Title is required."];
    else if (request.Title.Trim().Length > 200)
        errors["title"] = ["Title must be 200 characters or fewer."];

    return errors;
}

public record TaskItem(int Id, string Title, bool IsDone, DateTimeOffset CreatedAt);

public record CreateTaskRequest(string? Title);

public sealed class TaskStore
{
    private readonly Dictionary<int, TaskItem> _tasks = new();
    private readonly object _gate = new();
    private int _nextId = 1;

    public IReadOnlyCollection<TaskItem> GetAll()
    {
        lock (_gate)
        {
            return _tasks.Values.OrderBy(t => t.Id).ToArray();
        }
    }

    public TaskItem? Get(int id)
    {
        lock (_gate)
        {
            return _tasks.GetValueOrDefault(id);
        }
    }

    public TaskItem Add(string title)
    {
        lock (_gate)
        {
            var task = new TaskItem(_nextId++, title, false, DateTimeOffset.UtcNow);
            _tasks[task.Id] = task;
            return task;
        }
    }

    public TaskItem? Complete(int id)
    {
        lock (_gate)
        {
            if (!_tasks.TryGetValue(id, out var existing))
                return null;

            var updated = existing with { IsDone = true };
            _tasks[id] = updated;
            return updated;
        }
    }

    public bool Remove(int id)
    {
        lock (_gate)
        {
            return _tasks.Remove(id);
        }
    }
}
