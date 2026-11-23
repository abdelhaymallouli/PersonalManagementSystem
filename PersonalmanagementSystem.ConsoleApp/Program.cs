using PersonalManagementSystem.ConsoleApp;

TaskManager taskManager = new TaskManager();
bool isRunning = true;

while (isRunning)
{
    Console.Clear();
    Console.WriteLine("========================================");
    Console.WriteLine("       PERSONAL MANAGEMENT SYSTEM       ");
    Console.WriteLine("========================================");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. View All Tasks");
    Console.WriteLine("3. View Pending Tasks (To-Do)");
    Console.WriteLine("4. Search Tasks");
    Console.WriteLine("5. View Tasks by Category");
    Console.WriteLine("6. Edit Task");
    Console.WriteLine("7. Mark Task as Completed");
    Console.WriteLine("8. Delete Task");
    Console.WriteLine("9. Exit");
    Console.Write("\nSelect an option: ");

    string? input = Console.ReadLine();

    switch (input)
    {
        case "1":
            AddTaskUI();
            break;
        case "2":
            ViewTasksUI(taskManager.GetAll(), "ALL TASKS");
            break;
        case "3":
            ViewTasksUI(taskManager.GetPendingTasks(), "PENDING TASKS (Sorted by Priority)");
            break;
        case "4":
            SearchTasksUI();
            break;
        case "5":
            ViewByCategoryUI();
            break;
        case "6":
            EditTaskUI();
            break;
        case "7":
            MarkTaskAsCompletedUI();
            break;
        case "8":
            DeleteTaskUI();
            break;
        case "9":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Invalid option. Press any key to continue...");
            Console.ReadKey();
            break;
    }
}

void ViewTasksUI(IReadOnlyList<TaskItem> tasksToShow, string headerTitle)
{
    Console.Clear();
    Console.WriteLine($"--- {headerTitle} ---");

    if (tasksToShow.Count == 0)
    {
        Console.WriteLine("No tasks found.");
    }
    else
    {
        foreach (var task in tasksToShow)
        {
            string dueText = task.DueDate.HasValue
                ? task.DueDate.Value.ToString("yyyy-MM-dd")
                : "No deadline";

            string status = task.IsCompleted ? "[DONE]" : "[TODO]";

            Console.WriteLine($"{task.Id}. {status} [{task.Category}] {task.Title} | Priority: {task.Priority} | Due: {dueText}");
            if (!string.IsNullOrWhiteSpace(task.Description))
            {
                Console.WriteLine($"   Description: {task.Description}");
            }
        }
    }

    Console.WriteLine("\nPress any key to return to the main menu...");
    Console.ReadKey();
}

void ViewByCategoryUI()
{
    Console.Clear();
    Console.WriteLine("--- VIEW BY CATEGORY ---");

    var categories = taskManager.GetCategories();
    if (categories.Count == 0)
    {
        Console.WriteLine("No tasks or categories found yet.");
        Console.WriteLine("Press any key to return...");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available categories: " + string.Join(", ", categories));
    Console.Write("\nEnter category name: ");
    string category = Console.ReadLine() ?? string.Empty;

    var results = taskManager.GetTasksByCategory(category);
    ViewTasksUI(results, $"CATEGORY: {category.ToUpper()}");
}

void SearchTasksUI()
{
    Console.Clear();
    Console.WriteLine("--- SEARCH TASKS ---");
    Console.Write("Enter keyword to search: ");
    string keyword = Console.ReadLine() ?? string.Empty;

    var results = taskManager.SearchTasks(keyword);
    ViewTasksUI(results, $"SEARCH RESULTS FOR '{keyword}'");
}

void AddTaskUI()
{
    Console.Clear();
    Console.WriteLine("--- ADD NEW TASK ---");

    Console.Write("Enter Title: ");
    string title = Console.ReadLine() ?? string.Empty;

    Console.Write("Enter Description: ");
    string description = Console.ReadLine() ?? string.Empty;

    // Ask for Category
    Console.Write("Enter Category (e.g., Work, Study, Personal) [Press Enter for General]: ");
    string? category = Console.ReadLine();

    Console.Write("Enter Due Date (yyyy-MM-dd) [Press Enter for Today]: ");
    string? dateInput = Console.ReadLine();
    DateTime? dueDate = null;

    if (string.IsNullOrWhiteSpace(dateInput))
    {
        dueDate = DateTime.Today;
    }
    else if (DateTime.TryParse(dateInput, out DateTime parsedDate))
    {
        dueDate = parsedDate;
    }
    else
    {
        Console.WriteLine("Invalid date format. Task not added.");
        Console.WriteLine("Press any key to return...");
        Console.ReadKey();
        return;
    }

    Console.Write("Enter Priority (Low, Medium, High): ");
    if (!Enum.TryParse(Console.ReadLine(), true, out TaskPriority priority))
    {
        Console.WriteLine("Invalid priority. Task not added.");
        Console.WriteLine("Press any key to return...");
        Console.ReadKey();
        return;
    }

    try
    {
        taskManager.AddTask(title, description, priority, dueDate, category);
        Console.WriteLine("\nTask added successfully!");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"\nError: {ex.Message}");
    }

    Console.WriteLine("Press any key to return to the main menu...");
    Console.ReadKey();
}

void EditTaskUI()
{
    Console.Clear();
    Console.WriteLine("--- EDIT TASK ---");
    Console.Write("Enter Task ID to edit: ");

    if (!int.TryParse(Console.ReadLine(), out int taskId))
    {
        Console.WriteLine("Invalid ID format. Press any key to return...");
        Console.ReadKey();
        return;
    }

    var existingTask = taskManager.GetTaskById(taskId);
    if (existingTask == null)
    {
        Console.WriteLine("Task not found. Press any key to return...");
        Console.ReadKey();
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

    string currentDue = existingTask.DueDate.HasValue
        ? existingTask.DueDate.Value.ToString("yyyy-MM-dd")
        : "None";
    Console.Write($"Due Date [{currentDue}] (yyyy-MM-dd): ");
    string? dateInput = Console.ReadLine();
    DateTime? newDueDate = existingTask.DueDate;

    if (!string.IsNullOrWhiteSpace(dateInput))
    {
        if (DateTime.TryParse(dateInput, out DateTime parsedDate))
        {
            newDueDate = parsedDate;
        }
        else
        {
            Console.WriteLine("Invalid date format. Edit cancelled.");
            Console.ReadKey();
            return;
        }
    }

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
        taskManager.UpdateTask(taskId, newTitle, newDesc, newPriority, newDueDate, newCategory);
        Console.WriteLine("\nTask updated successfully!");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"\nError: {ex.Message}");
    }

    Console.WriteLine("Press any key to return to the main menu...");
    Console.ReadKey();
}

void MarkTaskAsCompletedUI()
{
    Console.Clear();
    Console.WriteLine("--- MARK TASK AS COMPLETED ---");
    Console.Write("Enter Task ID: ");

    if (int.TryParse(Console.ReadLine(), out int taskId))
    {
        bool success = taskManager.MarkTaskAsCompleted(taskId);
        Console.WriteLine(success ? "Task marked as completed!" : "Task not found.");
    }
    else
    {
        Console.WriteLine("Invalid ID format.");
    }

    Console.WriteLine("\nPress any key to return to the main menu...");
    Console.ReadKey();
}

void DeleteTaskUI()
{
    Console.Clear();
    Console.WriteLine("--- DELETE TASK ---");
    Console.Write("Enter Task ID: ");

    if (int.TryParse(Console.ReadLine(), out int taskId))
    {
        bool success = taskManager.RemoveTask(taskId);
        Console.WriteLine(success ? "Task deleted successfully!" : "Task not found.");
    }
    else
    {
        Console.WriteLine("Invalid ID format.");
    }

    Console.WriteLine("\nPress any key to return to the main menu...");
    Console.ReadKey();
}