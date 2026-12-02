# Four index lookups. Ten iterator yields.

Review the underlying access complexity when extension syntax makes a lazy sequence look indexable.

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/11.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/extension-indexer-cost/Demo.csproj
```

Expected output

```text
Indexer yields: 10; sum: 6
Array yields: 4; sum: 6
```

Follow the numbered comments in [Program.cs](Program.cs). Extension indexers are a C# 15/.NET 11 feature. Counts describe the custom yield iterator in this example, not every IEnumerable or a measured runtime speedup.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/extension)
- [Microsoft documentation 2](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.elementat?view=net-11.0)
