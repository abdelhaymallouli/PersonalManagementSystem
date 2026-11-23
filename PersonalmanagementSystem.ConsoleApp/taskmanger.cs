namespace PersonalManagementSystem.ConsoleApp;

public class TaskManager
{
    private readonly ITaskRepository _repository;

    public TaskManager(ITaskRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<TaskItem> GetAll()
    {
        return _repository.GetAll();
    }

    public IReadOnlyList<TaskItem> GetPendingTasks()
    {
        return _repository.GetAll()
            .Where(t => !t.IsCompleted)
            .OrderByDescending(t => t.Priority)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<TaskItem> SearchTasks(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return Array.Empty<TaskItem>();
        }

        return _repository.GetAll()
            .Where(t => t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<string> GetCategories()
    {
        return _repository.GetAll()
            .Select(t => t.Category)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<TaskItem> GetTasksByCategory(string category)
    {
        return _repository.GetAll()
            .Where(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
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
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Category = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim(),
            Priority = priority,
            DueDate = dueDate,
            IsCompleted = false
        };

        _repository.Add(task);
        return task;
    }

    public TaskItem? GetTaskById(int id)
    {
        return _repository.GetById(id);
    }

    public bool MarkTaskAsCompleted(int id)
    {
        var task = _repository.GetById(id);
        if (task == null)
        {
            return false;
        }

        task.IsCompleted = true;
        _repository.Update(task);
        return true;
    }

    public bool UpdateTask(int id, string newTitle, string? newDescription, TaskPriority newPriority, DateTime? newDueDate, string? newCategory)
    {
        var task = _repository.GetById(id);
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
        task.Priority = newPriority;
        task.DueDate = newDueDate;

        _repository.Update(task);
        return true;
    }

    public bool RemoveTask(int id)
    {
        return _repository.Delete(id);
    }

    public bool IsOverdue(TaskItem task)
    {
        return !task.IsCompleted
            && task.DueDate.HasValue
            && task.DueDate.Value.Date < DateTime.Today;
    }

    public IReadOnlyList<TaskItem> GetOverdueTasks()
    {
        return _repository.GetAll()
            .Where(IsOverdue)
            .OrderBy(t => t.DueDate)
            .ToList()
            .AsReadOnly();
    }

    public TaskStatistics GetStatistics()
    {
        var allTasks = _repository.GetAll();

        int total = allTasks.Count;
        int completed = allTasks.Count(t => t.IsCompleted);
        int pending = total - completed;
        int overdue = allTasks.Count(IsOverdue);
        int highPriorityPending = allTasks.Count(t => !t.IsCompleted && t.Priority == TaskPriority.High);

        return new TaskStatistics(total, completed, pending, overdue, highPriorityPending);
    }
}