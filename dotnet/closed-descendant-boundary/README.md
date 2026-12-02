# A closed root still had an external descendant.

Choose closed and sealed at the level of the hierarchy whose extension policy you need to control.

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/11.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/closed-descendant-boundary/Demo.csproj
```

Expected output

```text
Runtime case: WarehouseAccepted
Accepted units: 5
```

Follow the numbered comments in [Program.cs](Program.cs). Closed hierarchies are a C# 15/.NET 11 feature. The sample uses two actual assemblies. The card abbreviates the domain namespace and consumer entry point.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/closed)

## Compiler exercise

In Domain/Outcome.cs, change `public record Accepted` to `public sealed record Accepted`, then run `dotnet build dotnet/closed-descendant-boundary/Demo.csproj` from the repository root. The consumer’s WarehouseAccepted declaration is rejected with CS0509. Restore the declaration before rerunning the console example.
