using TodoApp;

var manager = new TaskManager();
manager.AddTask("Изучить Git и GitHub");
Console.WriteLine($"Добавлено задач: {manager.GetAll().Count}");
