namespace PersonalManagementSystem.ConsoleApp;

public class TaskManager
{
    private readonly ITaskRepository _repository;

    public TaskManager(ITaskRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public IReadOnlyList<TaskItem> GetAllTasks()
    {
        return _repository.GetAll();
    }

    public IReadOnlyList<TaskItem> GetPendingTasks()
    {
        return _repository.GetAll()
            .Where(task => !task.IsCompleted)
            .OrderByDescending(task => task.Priority)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<TaskItem> SearchTasks(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return Array.Empty<TaskItem>();
        }

        keyword = keyword.Trim();


        return _repository.GetAll()
            .Where(task => task.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        task.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<string> GetAllCategories()
    {

        return _repository.GetAll()
            .Select(task => task.Category)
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

        category = category.Trim();

        return _repository.GetAll()
            .Where(task => task.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public TaskItem AddTask(string title, string? description, TaskPriority priority, DateTime? dueDate, string? category)
    {
        ValidateTitle(title);
        ValidatePriority(priority);

        var task = new TaskItem
        {
            Title = NormalizeTitle(title),
            Description = NormalizeDescription(description),
            Category = NormalizeCategory(category),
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

        ValidateTitle(newTitle);
        ValidatePriority(newPriority);

        task.Title = NormalizeTitle(newTitle);
        task.Description = NormalizeDescription(newDescription);
        task.Category = NormalizeCategory(newCategory);
        task.Priority = newPriority;
        task.DueDate = newDueDate;

        _repository.Update(task);
        return true;
    }

    public bool RemoveTask(int id)
    {
        return _repository.Delete(id);
    }

    public static bool IsTaskOverdue(TaskItem task)
    {
        return !task.IsCompleted
            && task.DueDate.HasValue
            && task.DueDate.Value.Date < DateTime.Today;
    }

    public IReadOnlyList<TaskItem> GetOverdueTasks()
    {
        return _repository.GetAll()
            .Where(IsTaskOverdue)
            .OrderBy(t => t.DueDate)
            .ToList()
            .AsReadOnly();
    }

    public TaskStatistics GetTaskStatistics()
    {
        var allTasks = _repository.GetAll();

        int total = allTasks.Count;
        int completed = allTasks.Count(task => task.IsCompleted);
        int pending = total - completed;
        int overdue = allTasks.Count(IsTaskOverdue);
        int highPriorityPending = allTasks.Count(task => !task.IsCompleted && task.Priority == TaskPriority.High);

        return new TaskStatistics(total, completed, pending, overdue, highPriorityPending);
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty or whitespace.", nameof(title));
        }
    }

    private static string NormalizeTitle(string title)

    {
        return title.Trim();
    }
    
    private static string NormalizeDescription(string? description)
    {
        return description?.Trim() ?? string.Empty;
    }

    private static string NormalizeCategory(string? category)
    {
        return string.IsNullOrWhiteSpace(category) ? "General" : category.Trim();
    }

    private static void ValidatePriority(TaskPriority priority)
    {
        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(
                nameof(priority),
                "Invalid task priority.");
        }
    }
}