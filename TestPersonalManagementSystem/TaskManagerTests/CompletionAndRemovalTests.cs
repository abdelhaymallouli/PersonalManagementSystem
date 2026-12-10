using PersonalManagementSystem.ConsoleApp;

namespace TestPersonalManagementSystem.TaskManagerTests;

public class CompletionAndRemovalTests
{
    [Fact]
    public void CompletingAnExistingTask()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var task = manager.AddTask("Task", null, TaskPriority.Medium, null, "General");

        var result = manager.MarkTaskAsCompleted(task.Id);

        Assert.True(result);
        Assert.True(task.IsCompleted);
    }

    [Fact]
    public void CompletingANonExistingTask()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        Assert.False(manager.MarkTaskAsCompleted(999));
    }

    [Fact]
    public void RemovingAnExistingTask()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var task = manager.AddTask("Task", null, TaskPriority.Medium, null, "General");

        var result = manager.RemoveTask(task.Id);

        Assert.True(result);
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void RemovingANonExistingTask()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        Assert.False(manager.RemoveTask(999));
    }

    [Fact]
    public void FindingAnExistingTaskById()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var created = manager.AddTask("Task", null, TaskPriority.Medium, null, "General");

        var found = manager.GetTaskById(created.Id);

        Assert.Same(created, found);
    }

    [Fact]
    public void FindingANonExistingTaskById()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        Assert.Null(manager.GetTaskById(999));
    }

    [Fact]
    public void CompletingAnAlreadyCompletedTask()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask(
            "Study C#", null, TaskPriority.High, null, "Study");

        manager.MarkTaskAsCompleted(task.Id);

        var result = manager.MarkTaskAsCompleted(task.Id);

        Assert.True(result);
        Assert.True(task.IsCompleted);
    }
}
