
using PersonalManagementSystem.ConsoleApp;
using System.Text.Json;

namespace TestPersonalManagementSystem.TaskManagerTests;

public class JsonTaskRepositoryConstructorTests
{
    [Fact]
    public void CreatingRepositoryWithoutAFilePath()
    {
        Assert.Throws<ArgumentNullException>(
            () => new JsonTaskRepository(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreatingRepositoryWithAnEmptyFilePath(string filePath)
    {
        Assert.Throws<ArgumentException>(
            () => new JsonTaskRepository(filePath));
    }

    [Fact]
    public void LoadingAnInvalidJsonFile()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, "{ invalid json ");

            Assert.Throws<JsonException>(
                () => new JsonTaskRepository(filePath));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void LoadingAnEmptyJsonFile()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, "");

            var repository = new JsonTaskRepository(filePath);

            Assert.Empty(repository.GetAll());
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void LoadingTasksWithDuplicateIds()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            var json = """
            [
                { "Id": 1, "Title": "Task A" },
                { "Id": 1, "Title": "Task B" }
            ]
            """;

            File.WriteAllText(filePath, json);

            Assert.Throws<InvalidOperationException>(
                () => new JsonTaskRepository(filePath));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void LoadingTasksWithInvalidIds(int id)
    {
        var filePath = Path.GetTempFileName();

        try
        {
            var json = $$"""
            [
                { "Id": {{id}}, "Title": "Invalid task" }
            ]
            """;

            File.WriteAllText(filePath, json);

            Assert.Throws<InvalidOperationException>(
                () => new JsonTaskRepository(filePath));
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}
