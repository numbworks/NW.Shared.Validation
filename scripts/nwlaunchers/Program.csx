using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

#region Shared Logic

string libraryName = ReadLibraryName();

LoadLibrary(libraryName);
Console.WriteLine($"Library '{libraryName}' loaded successfully.");

#endregion

#region Custom Logic

string entryPointName = "Validator";
string validatorTypeName = $"NW.Shared.Validation.{entryPointName}, {libraryName}";

Type validatorType = Type.GetType(validatorTypeName)
    ?? throw new TypeLoadException($"Could not resolve '{validatorTypeName}' type.");

string id = "ORD-1";
int min = 2;
int max = 10;
string[] items = { "SKU-A" };
List<int> prices = new() { 25 };

validatorType.GetMethod(nameof(ValidatorStub.ValidateStringNullOrEmpty))!.Invoke(null, new object[] { id, nameof(id) });
validatorType.GetMethod(nameof(ValidatorStub.ThrowIfFirstIsGreaterOrEqual), new[] { typeof(int), typeof(string), typeof(int), typeof(string) })!
    .Invoke(null, new object[] { min, nameof(min), max, nameof(max) });
validatorType.GetMethod(nameof(ValidatorStub.ValidateArray))!.Invoke(null, new object[] { items, nameof(items) });
validatorType.GetMethod(nameof(ValidatorStub.ValidateList))!.Invoke(null, new object[] { prices, nameof(prices) });

Console.WriteLine("Validation passed.");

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