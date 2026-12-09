#:package Spectre.Console@0.50.0

using FileAppDemo.Models;
using Spectre.Console;

namespace FileAppDemo.Services;

public static class TaskPrinter
{
    public static void PrintTable(IEnumerable<TaskItem> tasks)
    {
        var table = new Table().AddColumns("Task", "Status");
        foreach (var task in tasks)
        {
            var status = task.IsComplete ? "[green]Done[/]" : "[yellow]Pending[/]";
            table.AddRow(task.Title, status);
        }
        AnsiConsole.Write(table);
    }
}
