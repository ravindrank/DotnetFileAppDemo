#!/usr/bin/env dotnet
#:include Models/TaskItem.cs
#:include Services/Formatter.cs
#:ref SharedUtils.cs

using FileAppDemo.Models;
using FileAppDemo.Services;

Console.WriteLine(BannerHelper.GetHeader("Multi-File CLI Demo"));

var tasks = new List<TaskItem>
{
    new("Split code with #:include", true),
    new("Reference library with #:ref", true),
    new("Format code with dotnet format", false)
};

TaskPrinter.PrintTable(tasks);
