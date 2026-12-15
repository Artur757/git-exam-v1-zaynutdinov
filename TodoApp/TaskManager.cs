namespace TodoApp;

public enum Priority { Low, Medium, High }

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Done { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
}

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public TaskItem AddTask(string title, Priority priority = Priority.Medium)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty");
        var task = new TaskItem { Id = _nextId++, Title = title, Done = false, Priority = priority };
        _tasks.Add(task);
        return task;
    }

    public void MarkDone(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) throw new ArgumentException($"Task with id {id} not found");
        task.Done = true;
    }

    public IReadOnlyList<TaskItem> GetAll() => _tasks;
}
