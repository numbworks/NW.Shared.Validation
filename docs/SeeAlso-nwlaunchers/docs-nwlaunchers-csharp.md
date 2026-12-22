# docs-nwlaunchers-csharp
Contact: numbworks@gmail.com

## Revision History

| Date | Author | Description |
|---|---|---|
| 2026-08-04 | numbworks | Created. |
| 2026-08-04 | numbworks | Last update. |

## Introduction

`nwlaunchers` is a collection of reusable files and configurations that facilitate complex launching activities in VSCode.

## Project Structure And File Roles

An example of the project structure:

```
...
.vscode/
    ├── ...
    └── launch.json
...
scripts/
├── nwlaunchers/
    └── Program.csx
└── ...
src/
├── NW.LibrarySurfaceArea
    ├── ...
    └── NW.LibrarySurfaceArea.csproj
...
```

|File|Role|
|---|---|
|`launch.json`|Contains debugging configurations available via VSCode's `Run and Debug`.|
|`Program.csx`|Dotnet script that provides a simple, direct way to test a .NET library from the user's perspective when no dedicated console application is included in the solution.|

## The Launch File

An example of `launch.json`:

```json
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": "Run Program.csx",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "solution: build",
            "program": "dotnet-script",
            "args": [
                "--no-cache",
                "${workspaceFolder}/scripts/nwlaunchers/Program.csx",
                "--",
                "NW.LibrarySurfaceArea"
            ],
            "cwd": "${workspaceFolder}",
            "console": "integratedTerminal",
            "stopAtEntry": false
        }
    ]
}
```

To implement and run it:

1. Open the solution's folder in Visual Studio Code.
2. Update the example above according to your application and save it as `.vscode/launch.json`.
3. Open the `Run and Debug` panel > `Run Program.csx` > Click on the "play" button.
4. Done!

## The Program Script

An example of `Program.csx`:

```csharp
using System;
using System.IO;
using System.Reflection;

#region Shared Logic

string libraryName = ReadLibraryName();

LoadLibrary(libraryName);
Console.WriteLine($"Library '{libraryName}' loaded successfully.");

#endregion

#region Custom Logic

string entrlyPointName = "LSAEvaluator";
object[] entrlyPointParams = [null, null, null, null];

dynamic entryPoint = CreateLibraryEntryPoint(entrlyPointName, entrlyPointParams, libraryName);
Console.WriteLine("Library's entry point instantiated successfully.");

string basePath = Path.Combine("/home", "nw.librarysurfacearea");
List<(string LibraryName, string LibraryFilePath)> libraries =
[
    ("NW.NGramTextClassification", Path.Combine(basePath, "NW.NGramTextClassification.dll")),
    ("NW.UnivariateForecasting.dll", Path.Combine(basePath, "NW.UnivariateForecasting.dll"))
];

var summaries = entryPoint.EvaluateAll(libraries);
foreach (var summary in summaries)
    Console.WriteLine(entryPoint.Format(summary, true));

#endregion

#region Helpers

private string ReadLibraryName()
{

    if (Args.Count == 0 || string.IsNullOrWhiteSpace(Args[0]))
        throw new ArgumentException("Library name must be provided as the first argument from launch.json.");

    return Args[0];

}
private void LoadLibrary(string libraryName)
{

    string binPath = Environment.GetEnvironmentVariable("DOTNET_BIN_PATH")
        ?? throw new InvalidOperationException("DOTNET_BIN_PATH environment variable is not set.");

    string libraryDir = Path.Combine(binPath, libraryName, "bin", "net8.0");
    string mainDllPath = Path.Combine(libraryDir, $"{libraryName}.dll");

    if (!File.Exists(mainDllPath))
        throw new FileNotFoundException($"Assembly not found at: {mainDllPath}");

    AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
    {
        string rawName = new AssemblyName(args.Name).Name;
        string assemblyFileName = rawName + ".dll";

        string localPath = Path.Combine(libraryDir, assemblyFileName);
        if (File.Exists(localPath))
            return Assembly.LoadFrom(localPath);

        string[] matches = Directory.GetFiles(binPath, assemblyFileName, SearchOption.AllDirectories);
        if (matches.Length > 0)
            return Assembly.LoadFrom(matches[0]);

        return null;
    };

    Assembly.LoadFrom(mainDllPath);

}
private dynamic CreateLibraryEntryPoint(string entrlyPointName, object[] entrlyPointParams, string libraryName)
{

    string typeName = $"{libraryName}.{entrlyPointName}, {libraryName}";

    Type counterType = Type.GetType(typeName)
        ?? throw new TypeLoadException($"Could not resolve '{typeName}' type.");

    return Activator.CreateInstance(counterType, entrlyPointParams);

}

#endregion
```

## Notes: `Program.csx`

This script requires `dotnet-script` to be installed in the devcontainer before it can run:

```
dotnet tool install -g dotnet-script
```

The script dynamically resolves assemblies and instantiates target classes via reflection, removing the need to scaffold boilerplate console projects purely for ad-hoc validation.

## Notes: An Alternative Approach

Alternatively, a PowerShell script can be used instead of dotnet-script, but it requires some adjustments to how consumer logic is implemented due to the change in language from C# to PowerShell:

```json
...
{
	"name": "Run Program.ps1",
	"type": "coreclr",
	"request": "launch",
	"preLaunchTask": "solution: build",
	"program": "/usr/bin/pwsh",
	"args": [
		"-ExecutionPolicy", "Bypass",
		"-Command", "& '${workspaceFolder}/scripts/nwlaunchers/Program.ps1' -DllPath '${env:DOTNET_BIN_PATH}/NW.LibrarySurfaceArea/bin/net8.0/NW.LibrarySurfaceArea.dll'"
	],
	"cwd": "${workspaceFolder}",
	"console": "integratedTerminal",
	"stopAtEntry": false
}
...
```

```powershell
param (
    [string]$DllPath
)

if ([string]::IsNullOrWhiteSpace($DllPath) -or -not (Test-Path $DllPath)) {
    throw "DLL file not found at path: '$DllPath'. Verify that 'dotnet build' ran successfully."
}

Add-Type -Path $DllPath

Write-Host "Testing library methods..." -ForegroundColor Green

$entryPoint = [NW.LibrarySurfaceArea.LSAEvaluator]::new()

# Call your library methods here
# $entryPoint.DoSomething()
```

## Source

The following project is used for the examples in this document:

- [NW.LibrarySurfaceArea](https://github.com/numbworks/NW.LibrarySurfaceArea)

## Markdown Toolset

Suggested toolset to view and edit this Markdown file:

- [Visual Studio Code](https://code.visualstudio.com/)
- [Markdown Preview Enhanced](https://marketplace.visualstudio.com/items?itemName=shd101wyy.markdown-preview-enhanced)
- [Markdown PDF](https://marketplace.visualstudio.com/items?itemName=yzane.markdown-pdf)