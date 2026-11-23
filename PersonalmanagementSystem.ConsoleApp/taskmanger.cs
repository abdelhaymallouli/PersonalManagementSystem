using System.Text.Json;

namespace PersonalManagementSystem.ConsoleApp;

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;
    private const string FilePath = "tasks.json"; 
    public TaskManager()
    {
        Load();
    }

    public IReadOnlyList<TaskItem> GetAll()
    {
        return _tasks.AsReadOnly();
    }

    public IReadOnlyList<TaskItem> GetPendingTasks()
    {
        return _tasks
            .Where(t => !t.IsCompleted)
            .OrderByDescending(t => t.Priority)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<string> GetCategories()
    {
        return _tasks
            .Select(t => t.Category)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<TaskItem> GetTasksByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return Array.Empty<TaskItem>();
        }
        return _tasks
            .Where(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<TaskItem> SearchTasks(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return Array.Empty<TaskItem>();
        }

        return _tasks
            .Where(t => t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public TaskItem AddTask(string title, string? description, TaskPriority priority, DateTime? dueDate, string? category)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty or whitespace.", nameof(title));
        }

        var task = new TaskItem
        {
            Id = _nextId++,
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Category = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim(),
            Priority = priority,
            DueDate = dueDate,
            IsCompleted = false
        };

        _tasks.Add(task);
        Save();
        return task;
    }

    public TaskItem? GetTaskById(int id)
    {
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public bool MarkTaskAsCompleted(int id)
    {
        var task = GetTaskById(id);
        if (task != null)
        {
            task.IsCompleted = true;
            Save(); 
            return true;
        }
        return false;
    }

    public bool RemoveTask(int id)
    {
        var task = GetTaskById(id);
        if (task != null)
        {
            _tasks.Remove(task);
            Save(); 
            return true;
        }
        return false;
    }


    private void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(_tasks, options);

        File.WriteAllText(FilePath, json);
    }

    private void Load()
    {
        if (!File.Exists(FilePath))
        {
            return;
        }

        string json = File.ReadAllText(FilePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return;
        }

        var loadedTasks = JsonSerializer.Deserialize<List<TaskItem>>(json);
        if (loadedTasks != null && loadedTasks.Count > 0)
        {
            _tasks.AddRange(loadedTasks);

            _nextId = _tasks.Max(t => t.Id) + 1;
        }
    }

    public bool UpdateTask(int id, string? newTitle, string? newDescription, TaskPriority? newPriority, DateTime? newDueDate, string? newCategory)
    {
        var task = GetTaskById(id);
        if (task == null)
        {
            return false;
        }
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            throw new ArgumentException("Title cannot be empty or whitespace.", nameof(newTitle));
        }

        task.Title = newTitle.Trim();
        task.Description = newDescription?.Trim() ?? string.Empty;
        task.Category = string.IsNullOrWhiteSpace(newCategory) ? "General" : newCategory.Trim();
        task.Priority = newPriority ?? task.Priority;
        task.DueDate = newDueDate ?? task.DueDate;
        Save();
        return true;

    }

}