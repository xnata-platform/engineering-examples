# The batch was rejected after its first write.

Separate the decision to accept a batch from committing its effects.

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/11.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/labeled-continue-partial-batch/Demo.csproj
```

Expected output

```text
After labeled continue: 1, 3, 4
After prevalidation: 3, 4
```

Follow the numbered comments in [Program.cs](Program.cs). Labeled continue is a C# 15/.NET 11 feature. The example uses an in-memory list and demonstrates that control flow does not roll back earlier effects.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements)
