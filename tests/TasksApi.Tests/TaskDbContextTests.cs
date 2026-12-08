using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace TasksApi.Tests;

public class TaskDbContextTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TaskDbContext _db;

    public TaskDbContextTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new TaskDbContext(options);
        _db.Database.EnsureCreated();
    }

    [Fact]
    public async Task Add_PersistsTask()
    {
        _db.Tasks.Add(new TaskItem { Title = "First", CreatedAt = DateTimeOffset.UtcNow });
        await _db.SaveChangesAsync();

        var saved = await _db.Tasks.SingleAsync();

        Assert.True(saved.Id > 0);
        Assert.Equal("First", saved.Title);
        Assert.False(saved.IsDone);
    }

    [Fact]
    public async Task Complete_MarksTaskAsDone()
    {
        var task = new TaskItem { Title = "Write tests", CreatedAt = DateTimeOffset.UtcNow };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        task.IsDone = true;
        await _db.SaveChangesAsync();

        var reloaded = await _db.Tasks.AsNoTracking().SingleAsync(t => t.Id == task.Id);
        Assert.True(reloaded.IsDone);
    }

    [Fact]
    public async Task Remove_DeletesTask()
    {
        var task = new TaskItem { Title = "Temp", CreatedAt = DateTimeOffset.UtcNow };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        Assert.False(await _db.Tasks.AnyAsync());
    }

    [Fact]
    public async Task GetAll_ReturnsTasksOrderedById()
    {
        _db.Tasks.Add(new TaskItem { Title = "A", CreatedAt = DateTimeOffset.UtcNow });
        _db.Tasks.Add(new TaskItem { Title = "B", CreatedAt = DateTimeOffset.UtcNow });
        await _db.SaveChangesAsync();

        var all = await _db.Tasks.AsNoTracking().OrderBy(t => t.Id).ToListAsync();

        Assert.Equal(new[] { "A", "B" }, all.Select(t => t.Title));
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
