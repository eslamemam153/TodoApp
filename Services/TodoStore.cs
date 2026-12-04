using System.Text.Json;
using TodoApp.Models;

namespace TodoApp.Services;

/// <summary>
/// Saves and loads to-do items as JSON in a file.
/// All file code lives here, wrapped in try / catch, so a missing
/// or broken file shows a friendly message instead of crashing.
/// JSON support is built into .NET — no NuGet package is needed.
/// </summary>
public class TodoStore
{
    private readonly string _filePath;

    public TodoStore(string filePath)
    {
        _filePath = filePath;
    }

    public void Save(List<TodoItem> items)
    {
        try
        {
            string json = JsonSerializer.Serialize(items, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_filePath, json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not save your todos to '{_filePath}': {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Could not save your todos — no permission to write '{_filePath}': {ex.Message}");
        }
    }

    public List<TodoItem> Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new List<TodoItem>();
            }

            string text = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(text))
            {
                return new List<TodoItem>();
            }

            return JsonSerializer.Deserialize<List<TodoItem>>(text) ?? new List<TodoItem>();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not read '{_filePath}': {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"'{_filePath}' is not valid JSON, starting with an empty list: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Could not read '{_filePath}' — no permission: {ex.Message}");
        }

        return new List<TodoItem>();
    }
}
