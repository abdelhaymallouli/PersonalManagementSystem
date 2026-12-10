
using PersonalManagementSystem.ConsoleApp;

namespace TestPersonalManagementSystem.TaskManagerTests;

public class OverdueTaskTests
{
    [Fact]
    public void RecognizingAnOverdueTask()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask(
            "Overdue",
            null,
            TaskPriority.Low,
            DateTime.Today.AddDays(-1),
            null);

        Assert.True(manager.GetOverdueTasks().Contains(task));
    }

    [Fact]
    public void IgnoringCompletedOverdueTasks()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask(
            "Completed",
            null,
            TaskPriority.Low,
            DateTime.Today.AddDays(-1),
            null);

        manager.MarkTaskAsCompleted(task.Id);

        Assert.False(manager.GetOverdueTasks().Contains(task));
    }

    [Fact]
    public void IgnoringTasksWithoutDueDates()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask(
            "No due date",
            null,
            TaskPriority.Low,
            null,
            null);

        Assert.False(manager.GetOverdueTasks().Contains(task));
    }

    [Fact]
    public void NotTreatingTasksDueTodayAsOverdue()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var task = manager.AddTask(
            "Due today",
            null,
            TaskPriority.Low,
            DateTime.Today,
            null);

        Assert.False(manager.GetOverdueTasks().Contains(task));
    }

    [Fact]
    public void GettingOverdueTasksInDueDateOrder()
    {
        var manager = new TaskManager(new FakeTaskRepository());

        var older = manager.AddTask(
            "Older",
            null,
            TaskPriority.Low,
            DateTime.Today.AddDays(-5),
            "Work");

        var newer = manager.AddTask(
            "Newer",
            null,
            TaskPriority.Low,
            DateTime.Today.AddDays(-2),
            "Work");

        var completed = manager.AddTask(
            "Completed",
            null,
            TaskPriority.Low,
            DateTime.Today.AddDays(-10),
            "Work");

        manager.MarkTaskAsCompleted(completed.Id);

        var result = manager.GetOverdueTasks();

        Assert.Equal(new[] { older, newer }, result);
    }
}
