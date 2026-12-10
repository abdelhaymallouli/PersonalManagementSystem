using PersonalManagementSystem.ConsoleApp;

namespace TestPersonalManagementSystem.TaskManagerTests;

public class AddTaskTests
{
    [Fact]
    public void AddingTaskWithValidDetails()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);

        var task = manager.AddTask(
            " Learn C# ", " Practice daily ", TaskPriority.High, null, " Study ");

        Assert.Equal("Learn C#", task.Title);
        Assert.Equal("Practice daily", task.Description);
        Assert.Equal(TaskPriority.High, task.Priority);
        Assert.Equal("Study", task.Category);
        Assert.False(task.IsCompleted);
        Assert.Single(repository.GetAll());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void AddingTaskWithoutATitle(string title)
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);

        Assert.Throws<ArgumentException>(() =>
            manager.AddTask(title, "Description", TaskPriority.High, null, "Study"));

        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void AddingTaskWithNullDescription()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask("Learn C#", null, TaskPriority.Medium, null, "Study");

        Assert.Equal(string.Empty, task.Description);
    }

    [Fact]
    public void AddingTaskWithWhitespaceDescription()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask("Learn C#", "   ", TaskPriority.Medium, null, "Study");

        Assert.Equal(string.Empty, task.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddingTaskWithoutACategory(string? category)
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask("Learn C#", "Description", TaskPriority.Low, null, category);

        Assert.Equal("General", task.Category);
    }

    [Fact]
    public void AddingTaskWithDueDate()
    {
        var manager = new TaskManager(new FakeTaskRepository());
        var dueDate = new DateTime(2027, 1, 15);

        var task = manager.AddTask("Learn C#", null, TaskPriority.Low, dueDate, "Study");

        Assert.Equal(dueDate, task.DueDate);
    }
    [Fact]
    public void CreatingTaskManagerWithoutARepository()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new TaskManager(null!));
    }
    [Fact]
    public void AddingTaskWithInvalidPriority()
    {
        // Arrange
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            manager.AddTask(
                "Learn C#",
                "Practice daily",
                (TaskPriority)3,
                null,
                "Study"));

        Assert.Empty(repository.GetAll());
    }
}
