# Todo App

A small console to-do app built with C# and .NET, from Session 4 of the
GDG on Campus Canadian International College Backend Track:
OOP Basics, Errors & Files.

## What it does

- Add a to-do item, with a priority (Low / Medium / High)
- Show all your to-dos, with `[ ]` for open and `[x]` for done
- Mark a to-do as complete
- Remove a to-do
- Save your to-dos to `todo.json`, so they are still there after you
  close the app — and load them again when you start it

## How it works

## Project structure

```text
├── README.md
├── .gitignore
├── TodoApp.csproj
├── Program.cs          # the menu — only talks to TodoList
├── todo.json           # saved todos (created on first run)
├── Models/
│   └── TodoItem.cs     # one to-do: Title, IsDone, Priority, MarkDone()
└── Services/
    ├── TodoList.cs     # the list itself (private), Add / Complete / Remove / Show
    └── TodoStore.cs    # saves / loads JSON in todo.json, with try / catch
```

No extra packages are needed — JSON support (`System.Text.Json`)
is built into .NET.

## How to run it

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run
```

Then choose from the menu:

```text
=== Todo App ===

No todos yet. Add one!

1. Add a todo
2. Complete a todo
3. Remove a todo
4. Exit
Choose 1-4:
```

Example:

```text
1. [ ] Study (Medium)
2. [x] Gym (High)
```

## How to try it

1. Run the app and add `Study`, then add `Gym` with priority High.
2. Complete number 2.
3. Exit, then run `dotnet run` again — both items should still be there,
   saved in `todo.json`.

## Project status

Small and working beats big and broken. This is the Session 4 task,
ready for GitHub — see you in Session 5 (Git & GitHub).
