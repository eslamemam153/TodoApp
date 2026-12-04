namespace TodoApp.Models;

/// <summary>
/// How urgent a to-do item is. Bonus from Lab 2 in Session 4.
/// Kept in this file with TodoItem so the project cannot break
/// by copying one file without the other.
/// </summary>
public enum Priority
{
    Low,
    Medium,
    High
}

/// <summary>
/// One to-do item: a title, whether it is done, and its priority.
/// This is the "blueprint" from Session 4 — an object made from it
/// keeps its own data together.
/// </summary>
public class TodoItem
{
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;

    // Needed by System.Text.Json when it reads todos back from todo.json.
    public TodoItem()
    {
    }

    public TodoItem(string title, Priority priority = Priority.Medium)
    {
        Title = title;
        Priority = priority;
    }

    public void MarkDone()
    {
        IsDone = true;
    }

    public override string ToString()
    {
        string checkbox = IsDone ? "[x]" : "[ ]";
        return $"{checkbox} {Title} ({Priority})";
    }
}
