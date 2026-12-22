# NW.Shared.Validation

`NW.Shared.Validation` is a library that provides a collection of general-purpose validation methods.

## Getting Started

If `/home/nw.shared.validation` is the folder in which the `.nupkg` file is located, you can install it using this command:

```cmd
dotnet add package NW.Shared.Validation --source /home/nw.shared.validation
```

## This Library In Action

This example demonstrates how to use `Validator` to guard method inputs by throwing exceptions when constraints fail:

```csharp
using System.Collections.Generic;
using NW.Shared.Validation;

void ValidateOrder(string id, int min, int max, string[] items, List<int> prices)
{
    Validator.ValidateStringNullOrEmpty(id, nameof(id));
    Validator.ThrowIfFirstIsGreaterOrEqual(min, nameof(min), max, nameof(max));
    Validator.ValidateArray(items, nameof(items));
    Validator.ValidateList(prices, nameof(prices));
}
```

## License
MIT