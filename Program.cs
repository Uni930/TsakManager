using TaskManager.Services;

ITaskService taskService = new TaskService();

while (true)
{
    Console.WriteLine("\n1. 新增任務");
    Console.WriteLine("2. 列出任務");
    Console.WriteLine("3. 完成任務");
    Console.WriteLine("0. 離開");

    Console.Write("請選擇：");
    string? input = Console.ReadLine();

    if (input == "0") break;

    switch (input)
    {
        case "1":
            Console.Write("任務名稱：");
            string? title = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(title))
                taskService.AddTask(title);
            break;

        case "2":
            var tasks = taskService.GetAllTasks();
            foreach (var task in tasks)
            {
                string status = task.IsDone ? "✔" : "✗";
                Console.WriteLine($"{task.Id}. [{status}] {task.Title}");
            }
            break;

        case "3":
            Console.Write("輸入任務 ID：");
            if (int.TryParse(Console.ReadLine(), out int id))
                taskService.CompleteTask(id);
            break;
    }
}