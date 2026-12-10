using PersonalManagementSystem.ConsoleApp;

using PersonalManagementSystem.ConsoleApp.UI;

ITaskRepository repository = new JsonTaskRepository();
TaskManager taskManager = new TaskManager(repository);


var mainMenu = new MainMenu(taskManager);
mainMenu.Run();

