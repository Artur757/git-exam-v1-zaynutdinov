namespace TodoApp;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Done { get; set; }
}

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public TaskItem AddTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty");
        var task = new TaskItem { Id = _nextId++, Title = title, Done = false };
        _tasks.Add(task);
        return task;
    }

    public IReadOnlyList<TaskItem> GetAll() => _tasks;
}
