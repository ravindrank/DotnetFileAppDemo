# DotnetFileAppDemo

Build a multi-file C# demo without a `.csproj` by creating an entry script that pulls in helper files, NuGet packages, and shared libraries with `#:` directives.

This walkthrough creates a small CLI utility using `#:include`, `#:package`, `#:ref`, and `dotnet format` with the .NET 11 SDK.

## 1. Set up the folder structure

Create an empty folder named `FileAppDemo` with the following files. Note that there are no `.csproj` or `.sln` files:

```text
FileAppDemo/
├── app.cs                 # Entry point (top-level statements)
├── Models/
│   └── TaskItem.cs        # Included data model
├── Services/
│   └── Formatter.cs       # Included helper logic
└── SharedUtils.cs         # Standalone library referenced via #:ref
```

## 2. Create the supporting files

- `Models/TaskItem.cs` — Define your data types. Included files cannot contain top-level statements.
- `Services/Formatter.cs` — Add helper logic and declare any NuGet packages needed by this file.
- `SharedUtils.cs` — Create a reusable standalone script that compiles into its own assembly when referenced via `#:ref`.

## 3. Create the entry point

In `app.cs`, wire everything together using `#:include` for local source files and `#:ref` for the shared library.

## 4. Run and test the tooling commands

Open a terminal inside `FileAppDemo/` and run the app:

```sh
dotnet run app.cs
```

Subsequent runs without file changes use the SDK build cache and execute in approximately 100 ms.

Format all included files:

```sh
dotnet format app.cs
```

Inspect resolved NuGet packages:

```sh
dotnet package list --file app.cs
```

## 5. Publish the app

On Windows, `dotnet publish app.cs` uses Native AOT and requires the Visual Studio C++ build tools. Install the **Desktop development with C++** workload and the x64 C++ tools to publish with Native AOT.

If you don't need Native AOT, disable it when publishing:

```powershell
dotnet publish app.cs -p:PublishAot=false
```

## 6. (Optional) Convert to a traditional project

If your demo grows into a full application, generate a `.csproj` with:

```sh
dotnet project convert app.cs
```
