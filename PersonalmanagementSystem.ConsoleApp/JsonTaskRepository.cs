using System.Text.Json;

namespace PersonalManagementSystem.ConsoleApp;

public class JsonTaskRepository : ITaskRepository
{
	private readonly List<TaskItem> _tasks = new();
	private readonly string _filePath;
	private int _nextId = 1;

	public JsonTaskRepository(string filePath = "tasks.json")
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(filePath, nameof(filePath));

        _filePath = filePath;
		Load();
	}

	public IReadOnlyList<TaskItem> GetAll()
	{
		return _tasks.AsReadOnly();
	}

	public TaskItem? GetById(int id)
	{
		return _tasks.FirstOrDefault(t => t.Id == id);
	}

	public void Add(TaskItem task)
	{
		task.Id = _nextId++;
		_tasks.Add(task);
		Save();
	}

	public void Update(TaskItem task)
	{
		var index = _tasks.FindIndex(t => t.Id == task.Id);


		if (index == -1)
		{
            throw new InvalidOperationException($"Task with ID {task.Id} does not exist.");
        }
			_tasks[index] = task;
			Save();
	}

	public bool Delete(int id)
	{
		var task = GetById(id);
		if (task == null)
		{
			return false;
		}

		_tasks.Remove(task);
		Save();
		return true;
	}

	private void Save()
	{
		var options = new JsonSerializerOptions { WriteIndented = true };
		string json = JsonSerializer.Serialize(_tasks, options);
		File.WriteAllText(_filePath, json);
	}

    private void Load()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        string json = File.ReadAllText(_filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return;
        }

        var loadedTasks = JsonSerializer.Deserialize<List<TaskItem>>(json);

        if (loadedTasks == null || loadedTasks.Count == 0)
        {
            return;
        }

        // Every task must have a positive ID.
        if (loadedTasks.Any(t => t.Id <= 0))
        {
            throw new InvalidOperationException(
                "Task IDs must be positive.");
        }

        // Every task must have a unique ID.
        var hasDuplicateIds = loadedTasks
            .GroupBy(t => t.Id)
            .Any(group => group.Count() > 1);

        if (hasDuplicateIds)
        {
            throw new InvalidOperationException(
                "Duplicate task IDs were found in the JSON file.");
        }

        _tasks.AddRange(loadedTasks);
        _nextId = _tasks.Max(t => t.Id) + 1;
    }
}