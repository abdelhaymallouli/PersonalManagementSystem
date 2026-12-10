using PersonalManagementSystem.ConsoleApp;

namespace PersonalManagementSystem.ConsoleApp.UI;

public class MainMenu
{
    private readonly TaskManager _taskManager;

    public MainMenu(TaskManager taskManager)
    {
        _taskManager = taskManager;
    }

    public void Run()
    {

        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();
            var stats = _taskManager.GetTaskStatistics();

            Console.WriteLine("================================================");
            Console.WriteLine("           PERSONAL MANAGEMENT SYSTEM           ");
            Console.WriteLine("================================================");

            // Live Mini-Stats Bar on Main Menu
            Console.Write($" Total: {stats.Total} | Done: {stats.Completed} | Pending: {stats.Pending} | ");
            if (stats.Overdue > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"Overdue: {stats.Overdue}");
                Console.ResetColor();
            }
            else
            {
                Console.Write("Overdue: 0");
            }
            Console.WriteLine($" ({stats.CompletionRate}%)");
            Console.WriteLine("------------------------------------------------");

            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View All Tasks");
            Console.WriteLine("3. View Pending Tasks (To-Do)");
            Console.WriteLine("4. Search Tasks");
            Console.WriteLine("5. View Tasks by Category");
            Console.WriteLine("6. View Overdue Tasks");
            Console.WriteLine("7. View Productivity Dashboard");
            Console.WriteLine("8. Edit Task");
            Console.WriteLine("9. Mark Task as Completed");
            Console.WriteLine("10. Delete Task");
            Console.WriteLine("11. Exit");
            Console.Write("\nSelect an option: ");

            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    AddTaskUI();
                    break;
                case "2":
                    ViewTasksUI(_taskManager.GetAllTasks(), "ALL TASKS");
                    break;
                case "3":
                    ViewTasksUI(_taskManager.GetPendingTasks(), "PENDING TASKS (Sorted by Priority)");
                    break;
                case "4":
                    SearchTasksUI();
                    break;
                case "5":
                    ViewByCategoryUI();
                    break;
                case "6":
                    ViewTasksUI(_taskManager.GetOverdueTasks(), "OVERDUE TASKS");
                    break;
                case "7":
                    ViewStatisticsUI();
                    break;
                case "8":
                    EditTaskUI();
                    break;
                case "9":
                    MarkTaskAsCompletedUI();
                    break;
                case "10":
                    DeleteTaskUI();
                    break;
                case "11":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void ViewTasksUI(IReadOnlyList<TaskItem> tasksToShow, string headerTitle)
    {
        Console.Clear();
        Console.WriteLine($"--- {headerTitle} ---");

        if (tasksToShow.Count == 0)
        {
            Console.WriteLine("No tasks found.");
        }
        else
        {
            var overdueTaskIds = _taskManager.GetOverdueTasks()
                .Select(task => task.Id)
                .ToHashSet();

            foreach (var task in tasksToShow)
            {
                bool isOverdue = overdueTaskIds.Contains(task.Id);
                string dueText = task.DueDate.HasValue
                    ? task.DueDate.Value.ToString("yyyy-MM-dd")
                    : "No deadline";

                string status = task.IsCompleted ? "[DONE]" : "[TODO]";

                if (isOverdue)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    status = "[OVERDUE!]";
                }
                else if (task.IsCompleted)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                Console.WriteLine($"{task.Id}. {status} [{task.Category}] {task.Title} | Priority: {task.Priority} | Due: {dueText}");
                Console.ResetColor();

                if (!string.IsNullOrWhiteSpace(task.Description))
                {
                    Console.WriteLine($"   Description: {task.Description}");
                }
            }
        }

        PauseForMenu();
    }

    private void ViewStatisticsUI()
    {
        Console.Clear();
        var stats = _taskManager.GetTaskStatistics();

        Console.WriteLine("========================================");
        Console.WriteLine("         PRODUCTIVITY DASHBOARD         ");
        Console.WriteLine("========================================");
        Console.WriteLine($"Total Tasks:            {stats.Total}");
        Console.WriteLine($"Completed Tasks:        {stats.Completed}");
        Console.WriteLine($"Pending Tasks:          {stats.Pending}");
        Console.WriteLine($"High-Priority Pending:  {stats.HighPriorityPending}");

        if (stats.Overdue > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Overdue Tasks:          {stats.Overdue}  <-- Needs attention!");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine($"Overdue Tasks:          0");
        }

        int totalBlocks = 20;
        int filledBlocks = (int)Math.Round(stats.CompletionRate / 100 * totalBlocks);
        string bar = new string('#', filledBlocks) + new string('-', totalBlocks - filledBlocks);

        Console.WriteLine($"\nOverall Progress: [{bar}] {stats.CompletionRate}%");

        // Category Breakdown
        var categories = _taskManager.GetAllCategories();
        if (categories.Count > 0)
        {
            Console.WriteLine("\n--- Tasks by Category ---");
            foreach (var category in categories)
            {
                var catTasks = _taskManager.GetTasksByCategory(category);
                int catDone = catTasks.Count(t => t.IsCompleted);
                Console.WriteLine($"- {category}: {catDone}/{catTasks.Count} completed");
            }
        }

        PauseForMenu();
    }

    private void ViewByCategoryUI()
    {
        Console.Clear();
        Console.WriteLine("--- VIEW BY CATEGORY ---");

        var categories = _taskManager.GetAllCategories();
        if (categories.Count == 0)
        {
            Console.WriteLine("No tasks or categories found yet.");
            PauseForMenu();
            return;
        }

        Console.WriteLine("Available categories: " + string.Join(", ", categories));
        Console.Write("\nEnter category name: ");
        string category = Console.ReadLine() ?? string.Empty;

        var results = _taskManager.GetTasksByCategory(category);
        ViewTasksUI(results, $"CATEGORY: {category.ToUpper()}");
    }

    private void SearchTasksUI()
    {
        Console.Clear();
        Console.WriteLine("--- SEARCH TASKS ---");
        Console.Write("Enter keyword to search: ");
        string keyword = Console.ReadLine() ?? string.Empty;

        var results = _taskManager.SearchTasks(keyword);
        ViewTasksUI(results, $"SEARCH RESULTS FOR '{keyword}'");
    }

    private void AddTaskUI()
    {
        Console.Clear();
        Console.WriteLine("--- ADD NEW TASK ---");

        Console.Write("Enter Title: ");
        string title = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Description: ");
        string description = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Category (e.g., Work, Study, Personal) [Press Enter for General]: ");
        string? category = Console.ReadLine();

        if (!ReadDate("Enter Due Date (yyyy-MM-dd) [Press Enter for Today]: ", out DateTime? dueDate))
        {
            Console.Write("task not added");
            PauseForMenu();
            return;
        }

        dueDate ??= DateTime.Today;

        Console.Write("Enter Priority (Low, Medium, High): ");
        if (!Enum.TryParse(Console.ReadLine(), true, out TaskPriority priority))
        {
            Console.WriteLine("Invalid priority. Task not added.");
            PauseForMenu();
            return;
        }

        try
        {
            _taskManager.AddTask(title, description, priority, dueDate, category);
            Console.WriteLine("\nTask added successfully!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }

        PauseForMenu();
    }

    private void EditTaskUI()
    {
        Console.Clear();
        Console.WriteLine("--- EDIT TASK ---");
        Console.Write("Enter Task ID to edit: ");

        int? taskId = ReadTaskId();

        if (taskId is null)
        {
            PauseForMenu();
            return;
        }

        var existingTask = _taskManager.GetTaskById(taskId.Value);

        if (existingTask is null)
        {
            Console.WriteLine("Task not found.");
            PauseForMenu();
            return;
        }

        Console.WriteLine("\nPress [Enter] to keep the current value.\n");

        Console.Write($"Title [{existingTask.Title}]: ");
        string? titleInput = Console.ReadLine();
        string newTitle = string.IsNullOrWhiteSpace(titleInput) ? existingTask.Title : titleInput;

        Console.Write($"Description [{existingTask.Description}]: ");
        string? descInput = Console.ReadLine();
        string newDesc = string.IsNullOrWhiteSpace(descInput) ? existingTask.Description : descInput;

        Console.Write($"Category [{existingTask.Category}]: ");
        string? catInput = Console.ReadLine();
        string newCategory = string.IsNullOrWhiteSpace(catInput) ? existingTask.Category : catInput;

        string currentDue = existingTask.DueDate.HasValue ? existingTask.DueDate.Value.ToString("yyyy-MM-dd") : "None";

        if (!ReadDate($"Due Date [{currentDue}] (yyyy-MM-dd): ", out DateTime? enteredDate))
        {
            Console.WriteLine("Invalid date format. Edit cancelled.");
            PauseForMenu();
            return;
        }

        DateTime? newDueDate = enteredDate ?? existingTask.DueDate;


        Console.Write($"Priority [{existingTask.Priority}] (Low, Medium, High): ");
        string? priorityInput = Console.ReadLine();
        TaskPriority newPriority = existingTask.Priority;

        if (!string.IsNullOrWhiteSpace(priorityInput))
        {
            if (!Enum.TryParse(priorityInput, true, out newPriority))
            {
                Console.WriteLine("Invalid priority. Edit cancelled.");
                Console.ReadKey();
                return;
            }
        }

        try
        {
            _taskManager.UpdateTask(taskId.Value, newTitle, newDesc, newPriority, newDueDate, newCategory);
            Console.WriteLine("\nTask updated successfully!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }

        PauseForMenu();
    }

    private void MarkTaskAsCompletedUI()
    {
        Console.Clear();
        Console.WriteLine("--- MARK TASK AS COMPLETED ---");
        Console.Write("Enter Task ID: ");

        int? taskId = ReadTaskId();

        if (taskId == null)
        {
            PauseForMenu();
            return;
        }

        bool success = _taskManager.MarkTaskAsCompleted(taskId.Value);
        Console.WriteLine(success ? "Task marked as completed!" : "Task not found.");

        PauseForMenu();
    }

    private void DeleteTaskUI()
    {
        Console.Clear();
        Console.WriteLine("--- DELETE TASK ---");
        Console.Write("Enter Task ID: ");

        int? taskId = ReadTaskId();

        if (taskId == null)
        {
            PauseForMenu();
            return;
        }

        bool success = _taskManager.RemoveTask(taskId.Value);
        Console.WriteLine(success ? "Task deleted successfully!" : "Task not found.");

        PauseForMenu();
    }

    private static void PauseForMenu()
    {
        Console.WriteLine("\nPress any key to return to the main menu...");
        Console.ReadKey();
    }

    private int? ReadTaskId()
    {
        Console.Write("enter Task ID: ");
        if (!int.TryParse(Console.ReadLine(), out int taskId))
        {
            Console.WriteLine("Invalid ID format.");
            return null;
        }
        return taskId;
    }

    private bool ReadDate(string prompt, out DateTime? date)
    {
        Console.Write(prompt);

        string? input = Console.ReadLine();

        date = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return true;
        }

        if (!DateTime.TryParse(input, out DateTime parsedDate))
        {
            Console.WriteLine("Invalid date format.");
            return false;
        }

        date = parsedDate;
        return true;
    }

}