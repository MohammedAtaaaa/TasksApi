using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Tasks") ?? "Data Source=tasks.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => Results.Ok(new { service = "TasksApi", status = "ok" }));

app.MapGet("/tasks", async (TaskDbContext db) =>
    Results.Ok(await db.Tasks.AsNoTracking().OrderBy(t => t.Id).ToListAsync()));

app.MapGet("/tasks/{id:int}", async (int id, TaskDbContext db) =>
    await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id) is { } task
        ? Results.Ok(task)
        : Results.NotFound());

app.MapPost("/tasks", async (CreateTaskRequest request, TaskDbContext db) =>
{
    var errors = Validate(request);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var task = new TaskItem
    {
        Title = request.Title!.Trim(),
        CreatedAt = DateTimeOffset.UtcNow
    };

    db.Tasks.Add(task);
    await db.SaveChangesAsync();

    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPost("/tasks/{id:int}/complete", async (int id, TaskDbContext db) =>
{
    var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    if (task is null)
        return Results.NotFound();

    task.IsDone = true;
    await db.SaveChangesAsync();

    return Results.Ok(task);
});

app.MapDelete("/tasks/{id:int}", async (int id, TaskDbContext db) =>
{
    var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    if (task is null)
        return Results.NotFound();

    db.Tasks.Remove(task);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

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

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public record CreateTaskRequest(string? Title);

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
    {
    }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
