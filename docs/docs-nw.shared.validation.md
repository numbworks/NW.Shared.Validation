# NW.Shared.Validation
Contact: numbworks@gmail.com

## Revision History

| Date | Author | Description |
|---|---|---|
| 2024-02-11 | numbworks | Created. |
| 2026-12-22 | numbworks | Last update (v1.0.1). |

## Introduction

`NW.Shared.Validation` is a library that provides a collection of general-purpose validation methods.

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

## See Also: `contributionguide`

If you would like to contribute to this project, please take a look at the following document first:

- [docs-contributionguide-csharp.md](SeeAlso-contributionguide/docs-contributionguide-csharp.md)

## See Also: `developerguide`

To get started with this project as a developer, please give a look to the following document:

- [docs-developerguide-csharp.md](SeeAlso-developerguide/docs-developerguide-csharp.md)

## See Also: `frameworkfreeze`

To learn more about the "framework freeze" strategy adopted by this project, please have a look at the following document:

- [docs-frameworkfreeze-csharp.md](SeeAlso-frameworkfreeze/docs-frameworkfreeze-csharp.md)

## See Also: `knownissues`

To learn more about some known issues that might have required a workaround to make this project work, please have a look at the following document:

- [docs-knownissues-csharp.md](SeeAlso-knownissues/docs-knownissues-csharp.md)

## See Also: `nwbuilders`

This project includes portions of the `nwbuilders` project, which is documented here:

- [docs-nwbuilders-csharp.md](SeeAlso-nwbuilders/docs-nwbuilders-csharp.md)

## See Also: `nwlaunchers`

This project includes portions of the `nwlaunchers` project, which is documented here:

- [docs-nwlaunchers-csharp.md](SeeAlso-nwlaunchers/docs-nwlaunchers-csharp.md)

## See Also: `nwmakefiles`

This project includes portions of the `nwmakefiles` project, which is documented here:

- [docs-nwmakefiles-csharp.md](SeeAlso-nwmakefiles/docs-nwmakefiles-csharp.md)

## See Also: `responsibleai`

To understand the AI-related guidelines adopted by this project, please give a look to the following document:

- [docs-responsibleai](SeeAlso-responsibleai/docs-responsibleai.md)

## See Also: `userguide`

To get started with this project as a user, please give a look to the following document:

- [docs-userguide-csharp.md](SeeAlso-userguide/docs-userguide-csharp.md)

## Markdown Toolset

Suggested toolset to view and edit this Markdown file:

- [Visual Studio Code](https://code.visualstudio.com/)
- [Markdown Preview Enhanced](https://marketplace.visualstudio.com/items?itemName=shd101wyy.markdown-preview-enhanced)
- [Markdown PDF](https://marketplace.visualstudio.com/items?itemName=yzane.markdown-pdf)