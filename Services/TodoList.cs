using TodoApp.Models;

namespace TodoApp.Services;

/// <summary>
/// A list of to-do items. The list itself is private (encapsulation),
/// so only this class can change it — Program.cs talks to TodoList
/// through Add, Complete, Remove and Show.
/// </summary>
public class TodoList
{
    private readonly List<TodoItem> _items = new();
    private readonly TodoStore _store;

    public TodoList(TodoStore store)
    {
        _store = store;
    }

    public int Count => _items.Count;

    public void Load()
    {
        _items.Clear();
        _items.AddRange(_store.Load());
    }

    public void Save()
    {
        _store.Save(_items);
    }

    public void Add(string title, Priority priority = Priority.Medium)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty.");
            return;
        }

        _items.Add(new TodoItem(title.Trim(), priority));
        Save();
    }

    public void Complete(int number)
    {
        TodoItem? item = GetByNumber(number);
        if (item is null)
        {
            return;
        }

        item.MarkDone();
        Save();
        Console.WriteLine($"Done: {item.Title}");
    }

    public void Remove(int number)
    {
        TodoItem? item = GetByNumber(number);
        if (item is null)
        {
            return;
        }

        _items.Remove(item);
        Save();
        Console.WriteLine($"Removed: {item.Title}");
    }

    public void Show()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("No todos yet. Add one!");
            return;
        }

        for (int i = 0; i < _items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_items[i]}");
        }
    }

    private TodoItem? GetByNumber(int number)
    {
        if (number < 1 || number > _items.Count)
        {
            Console.WriteLine("That number is not in the list.");
            return null;
        }

        return _items[number - 1];
    }
}
