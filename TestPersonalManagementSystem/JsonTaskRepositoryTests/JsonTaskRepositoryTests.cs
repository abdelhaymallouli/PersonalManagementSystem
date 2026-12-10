
using PersonalManagementSystem.ConsoleApp;

namespace TestPersonalManagementSystem.TaskManagerTests;

public class JsonTaskRepositoryTests
{
    [Fact]
    public void AddingATaskAndLoadingTheRepositoryAgain()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            var repository = new JsonTaskRepository(filePath);

            repository.Add(new TaskItem
            {
                Title = "Learn unit testing",
                Description = "Practice with xUnit",
                Priority = TaskPriority.High
            });

            var newRepository = new JsonTaskRepository(filePath);
            var savedTask = Assert.Single(newRepository.GetAll());

            Assert.Equal("Learn unit testing", savedTask.Title);
            Assert.Equal("Practice with xUnit", savedTask.Description);
            Assert.Equal(TaskPriority.High, savedTask.Priority);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void UpdatingATaskAndLoadingTheRepositoryAgain()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            var repository = new JsonTaskRepository(filePath);

            var task = new TaskItem
            {
                Title = "Old title",
                Priority = TaskPriority.Low
            };

            repository.Add(task);

            task.Title = "New title";
            task.Priority = TaskPriority.High;

            repository.Update(task);

            var newRepository = new JsonTaskRepository(filePath);
            var savedTask = Assert.Single(newRepository.GetAll());

            Assert.Equal("New title", savedTask.Title);
            Assert.Equal(TaskPriority.High, savedTask.Priority);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void DeletingATaskAndLoadingTheRepositoryAgain()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            var repository = new JsonTaskRepository(filePath);
            var task = new TaskItem { Title = "Task to delete" };

            repository.Add(task);

            var deleted = repository.Delete(task.Id);

            var newRepository = new JsonTaskRepository(filePath);

            Assert.True(deleted);
            Assert.Empty(newRepository.GetAll());
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void UpdatingATaskThatDoesNotExist()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            var repository = new JsonTaskRepository(filePath);

            var task = new TaskItem
            {
                Id = 999,
                Title = "Task that does not exist"
            };

            Assert.Throws<InvalidOperationException>(
                () => repository.Update(task));
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}
