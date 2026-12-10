using PersonalManagementSystem.ConsoleApp;

namespace TestPersonalManagementSystem.TaskManagerTests;

public class QueryTaskTests
{
    [Fact]
    public void GettingAllTasks()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        manager.AddTask("First", null, TaskPriority.Low, null, "Work");
        manager.AddTask("Second", null, TaskPriority.High, null, "Home");

        Assert.Equal(2, manager.GetAllTasks().Count);
    }

    [Fact]
    public void GettingPendingTasksByPriority()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var low = manager.AddTask("Low", null, TaskPriority.Low, null, "Work");
        var high = manager.AddTask("High", null, TaskPriority.High, null, "Work");
        var medium = manager.AddTask("Medium", null, TaskPriority.Medium, null, "Work");
        manager.MarkTaskAsCompleted(high.Id);

        var result = manager.GetPendingTasks();

        Assert.Equal(new[] { medium, low }, result);
    }

    [Fact]
    public void FindingTasksByTitleRegardlessOfCase()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var task = manager.AddTask("Learn CSharp", null, TaskPriority.Low, null, "Study");

        var result = manager.SearchTasks("csharp");

        Assert.Contains(task, result);
    }

    [Fact]
    public void FindingTasksByDescription()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var task = manager.AddTask("Study", "Practice unit testing", TaskPriority.Low, null, "Study");

        var result = manager.SearchTasks("unit testing");

        Assert.Contains(task, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void SearchingWithoutAKeyword(string keyword)
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        manager.AddTask("Study", null, TaskPriority.Low, null, "Study");

        Assert.Empty(manager.SearchTasks(keyword));
    }

    [Fact]
    public void SearchingForTasksThatDoNotExist()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        Assert.Empty(manager.SearchTasks("missing"));
    }

    [Fact]
    public void FindingTasksWhenSearchKeywordHasSurroundingSpaces()
    {
        var manager = new TaskManager(new FakeTaskRepository());
        var task = manager.AddTask(
            "Learn C#", null, TaskPriority.Low, null, "Study");

        var result = manager.SearchTasks(" C# ");

        Assert.Contains(task, result);
    }

    [Fact]
    public void FindingTasksInDescriptionRegardlessOfCase()
    {
        var manager = new TaskManager(new FakeTaskRepository());
        var task = manager.AddTask(
            "Study", "Practice Unit Testing", TaskPriority.Low, null, "Study");

        var result = manager.SearchTasks("unit testing");

        Assert.Contains(task, result);
    }

    [Fact]
    public void GettingDistinctCategoriesInAlphabeticalOrder()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        manager.AddTask("One", null, TaskPriority.Low, null, "Work");
        manager.AddTask("Two", null, TaskPriority.Low, null, "work");
        manager.AddTask("Three", null, TaskPriority.Low, null, "Home");

        var result = manager.GetAllCategories();

        Assert.Equal(new[] { "Home", "Work" }, result);
    }

    [Fact]
    public void FindingTasksByCategoryRegardlessOfCase()
    {
        var repository = new FakeTaskRepository();
        var manager = new TaskManager(repository);
        var workTask = manager.AddTask("Work task", null, TaskPriority.Low, null, "Work");
        manager.AddTask("Home task", null, TaskPriority.Low, null, "Home");

        var result = manager.GetTasksByCategory("work");

        Assert.Single(result);
        Assert.Contains(workTask, result);
    }

    [Fact]
    public void FindingTasksWhenCategoryHasSurroundingSpaces()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask(
            "Work task", null, TaskPriority.Low, null, "Work");

        var result = manager.GetTasksByCategory(" Work ");

        Assert.Contains(task, result);
    }

    [Fact]
    public void ReturningNoTasksWhenCategoryIsEmpty()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        manager.AddTask("Work task", null, TaskPriority.Low, null, "Work");

        var result = manager.GetTasksByCategory("");

        Assert.Empty(result);
    }

    [Fact]
    public void ReturningNoTasksWhenCategoryContainsOnlyWhitespace()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        manager.AddTask("Work task", null, TaskPriority.Low, null, "Work");

        var result = manager.GetTasksByCategory("   ");

        Assert.Empty(result);
    }
}

