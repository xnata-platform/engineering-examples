# The method returned. Its reader was already disposed.

Keep resource ownership inside the iterator that consumes the resource, and dispose the enumerator.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/deferred-reader-lifetime/Demo.csproj
```

Expected output

```text
Broken wrapper returned an iterator over a disposed reader.
Iterator-owned reader: tea, coffee
```

Follow the numbered comments in [Program.cs](Program.cs). Deferred iterators predate .NET 10. The sample uses StringReader to reproduce the lifetime issue without file-system dependencies.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
