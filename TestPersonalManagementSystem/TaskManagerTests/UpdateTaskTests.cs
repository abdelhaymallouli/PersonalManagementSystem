using PersonalManagementSystem.ConsoleApp;

namespace TestPersonalManagementSystem.TaskManagerTests;

public class UpdateTaskTests
{
    [Fact]
    public void UpdatingTaskWithValidDetails()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var task = manager.AddTask("Old title", "Old description",
            TaskPriority.Low, null, "Old category");

        var result = manager.UpdateTask(task.Id, " New title ", " New description ",
            TaskPriority.High, null, " New category ");

        Assert.True(result);
        Assert.Equal("New title", task.Title);
        Assert.Equal("New description", task.Description);
        Assert.Equal(TaskPriority.High, task.Priority);
        Assert.Equal("New category", task.Category);
    }

    [Fact]
    public void UpdatingNonExistingTask()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var result = manager.UpdateTask(999, "Title", null, TaskPriority.Low, null, null);

        Assert.False(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void UpdatingTaskWithAnEmptyTitle(string title)
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var task = manager.AddTask("Original", null, TaskPriority.Low, null, "General");

        Assert.Throws<ArgumentException>(() =>
            manager.UpdateTask(task.Id, title, null, TaskPriority.Low, null, null));

        Assert.Equal("Original", task.Title);
    }

    [Fact]
    public void UpdatingTaskWithNullDescription()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var task = manager.AddTask("Title", "Old description", TaskPriority.Low, null, "General");

        manager.UpdateTask(task.Id, "Title", null, TaskPriority.Low, null, "General");

        Assert.Equal(string.Empty, task.Description);
    }

    [Fact]
    public void UpdatingTaskWithoutACategory()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var task = manager.AddTask("Title", null, TaskPriority.Low, null, "Work");

        manager.UpdateTask(task.Id, "Title", null, TaskPriority.Low, null, " ");

        Assert.Equal("General", task.Category);
    }
    [Fact]
    public void UpdatingTaskWithInvalidPriority()
    {
        // Arrange
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);

        var task = manager.AddTask(
            "Original title",
            "Original description",
            TaskPriority.Low,
            null,
            "Work");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            manager.UpdateTask(
                task.Id,
                "New title",
                "New description",
                (TaskPriority)3,
                null,
                "Home"));

        // The original task must remain unchanged.
        Assert.Equal("Original title", task.Title);
        Assert.Equal("Original description", task.Description);
        Assert.Equal(TaskPriority.Low, task.Priority);
        Assert.Equal("Work", task.Category);
    }
}
