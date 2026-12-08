using Xunit;

namespace TasksApi.Tests;

public class TaskStoreTests
{
    [Fact]
    public void Add_AssignsIncrementingIds()
    {
        var store = new TaskStore();

        var first = store.Add("First");
        var second = store.Add("Second");

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.False(first.IsDone);
    }

    [Fact]
    public void Get_ReturnsNull_WhenTaskDoesNotExist()
    {
        var store = new TaskStore();

        Assert.Null(store.Get(42));
    }

    [Fact]
    public void Complete_MarksTaskAsDone()
    {
        var store = new TaskStore();
        var task = store.Add("Write tests");

        var updated = store.Complete(task.Id);

        Assert.NotNull(updated);
        Assert.True(updated!.IsDone);
        Assert.True(store.Get(task.Id)!.IsDone);
    }

    [Fact]
    public void Complete_ReturnsNull_WhenTaskDoesNotExist()
    {
        var store = new TaskStore();

        Assert.Null(store.Complete(999));
    }

    [Fact]
    public void Remove_DeletesTask()
    {
        var store = new TaskStore();
        var task = store.Add("Temp");

        Assert.True(store.Remove(task.Id));
        Assert.Null(store.Get(task.Id));
        Assert.False(store.Remove(task.Id));
    }

    [Fact]
    public void GetAll_ReturnsTasksOrderedById()
    {
        var store = new TaskStore();
        store.Add("A");
        store.Add("B");

        var all = store.GetAll().ToArray();

        Assert.Equal(2, all.Length);
        Assert.Equal(new[] { 1, 2 }, all.Select(t => t.Id));
    }
}
