using TodoApp.Models;
using TodoApp.Services;

var store = new TodoStore("todo.json");
var list = new TodoList(store);
list.Load();

Console.WriteLine("=== Todo App ===");
Console.WriteLine("Your todos are saved to todo.json, so they are still");
Console.WriteLine("there after you close the app.");
Console.WriteLine();

while (true)
{
    list.Show();
    Console.WriteLine();
    Console.WriteLine("1. Add a todo");
    Console.WriteLine("2. Complete a todo");
    Console.WriteLine("3. Remove a todo");
    Console.WriteLine("4. Exit");
    Console.Write("Choose 1-4: ");

    string? choice = Console.ReadLine();

    // int.TryParse is the safe way to read a number: "abc" just
    // returns false instead of throwing, like try / catch in Session 4.
    if (choice == "4")
    {
        Console.WriteLine("Goodbye! Your todos are saved.");
        break;
    }
    else if (choice == "1")
    {
        Console.Write("Title: ");
        string? title = Console.ReadLine();

        Console.Write("Priority — 1 Low, 2 Medium, 3 High (Enter = Medium): ");
        string? priorityInput = Console.ReadLine();
        Priority priority = priorityInput switch
        {
            "1" => Priority.Low,
            "3" => Priority.High,
            _ => Priority.Medium
        };

        list.Add(title ?? string.Empty, priority);
    }
    else if (choice == "2" || choice == "3")
    {
        Console.Write("Todo number: ");
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Not a number. Try again.");
            continue;
        }

        if (choice == "2")
        {
            list.Complete(number);
        }
        else
        {
            list.Remove(number);
        }
    }
    else
    {
        Console.WriteLine("Choose 1, 2, 3 or 4.");
    }

    Console.WriteLine();
}
