using PersonalManagementSystem.ConsoleApp;

// Create an instance of our business logic manager
TaskManager taskManager = new TaskManager();
bool isRunning = true;

while (isRunning)
{
    Console.Clear();
    Console.WriteLine("Task Management System");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. View Tasks");
    Console.WriteLine("3. Mark Task as Completed");
    Console.WriteLine("4. Delete Task");
    Console.WriteLine("5. Exit");
    Console.Write("Select an option: ");
    string? input = Console.ReadLine();

    switch (input)
    {
        case "1":
            AddTaskUI();
            break;
        case "2":
            ViewTasksUI();
            break;
        case "3":
            MarkTaskAsCompletedUI();
            break;
        case "4":
            DeleteTaskUI();
            break;
        case "5":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
    }
}

void ViewTasksUI()
{
    Console.Clear();
    Console.WriteLine("Task List:");

    // Request data from the manager
    var tasks = taskManager.GetAll();

    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks found.");
    }
    else
    {
        foreach (var task in tasks)
        {
            string dueText = task.DueDate.HasValue
                ? task.DueDate.Value.ToString("yyyy-MM-dd")
                : "No deadline";

            string status = task.IsCompleted ? "[DONE]" : "[TODO]";

            Console.WriteLine($"{task.Id}. {status} {task.Title} | Priority: {task.Priority} | Due: {dueText}");
            if (!string.IsNullOrWhiteSpace(task.Description))
            {
                Console.WriteLine($"   Description: {task.Description}");
            }
        }
    }

    Console.WriteLine("\nPress any key to return to the main menu...");
    Console.ReadKey();
}

void AddTaskUI()
{
    Console.Clear();
    Console.WriteLine("Add New Task");

    Console.Write("Enter Title: ");
    string title = Console.ReadLine() ?? string.Empty;

    Console.Write("Enter Description: ");
    string description = Console.ReadLine() ?? string.Empty;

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

    // Try to add the task and handle any business validation errors
    try
    {
        taskManager.AddTask(title, description, priority, dueDate);
        Console.WriteLine("\nTask added successfully!");
    }
    catch (ArgumentException ex)
    {
        // Caught business validation error (e.g. empty title)
        Console.WriteLine($"\nError: {ex.Message}");
    }

    Console.WriteLine("Press any key to return to the main menu...");
    Console.ReadKey();
}

void MarkTaskAsCompletedUI()
{
    Console.Clear();
    Console.WriteLine("Mark Task as Completed");
    Console.Write("Enter Task ID: ");

    if (int.TryParse(Console.ReadLine(), out int taskId))
    {
        bool success = taskManager.MarkTaskAsCompleted(taskId);
        if (success)
        {
            Console.WriteLine("Task marked as completed!");
        }
        else
        {
            Console.WriteLine("Task not found.");
        }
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
    Console.WriteLine("Delete Task");
    Console.Write("Enter Task ID: ");

    if (int.TryParse(Console.ReadLine(), out int taskId))
    {
        bool success = taskManager.RemoveTask(taskId);
        if (success)
        {
            Console.WriteLine("Task deleted successfully!");
        }
        else
        {
            Console.WriteLine("Task not found.");
        }
    }
    else
    {
        Console.WriteLine("Invalid ID format.");
    }

    Console.WriteLine("\nPress any key to return to the main menu...");
    Console.ReadKey();
}