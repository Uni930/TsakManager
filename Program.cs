using TaskManager.Repositories;
using TaskManager.Services;

ITaskService taskService =
    new TaskService(new JsonTaskRepository());

Console.WriteLine("Task Manager Started");

while (true)
{
    Console.WriteLine("\n1. Add Task");
    Console.WriteLine("2. Complete Task");
    Console.WriteLine("3. List Tasks");
    Console.WriteLine("4. Exit");
    Console.Write("Choose: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Task title: ");
            var title = Console.ReadLine();
            if (!string.IsNullOrEmpty(title))
            {
                taskService.AddTask(title);
                Console.WriteLine("Task added.");
            }
            break;
        case "2":
            Console.Write("Task ID to complete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                taskService.CompleteTask(id);
                Console.WriteLine("Task completed.");
            }
            break;
        case "3":
            var tasks = taskService.GetAllTasks();
            foreach (var t in tasks)
                Console.WriteLine($"{t.Id}. {t.Title} - {t.Status}");
            break;
        case "4":
            return;
        default:
            Console.WriteLine("Invalid choice");
            break;
    }
}

