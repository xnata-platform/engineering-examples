# That ValueTask belonged to an earlier operation.

Consume a ValueTask according to its contract and materialize one shared Task when repeated observation is required.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/valuetask-source-reuse/Demo.csproj
```

Expected output

```text
First operation: 7
Reused source rejected the stale ValueTask token.
Shared Task still returns: 42
```

Follow the numbered comments in [Program.cs](Program.cs). ValueTask and IValueTaskSource predate .NET 10. The sample source is a sequential teaching model with version checks, not a production pool. Repeated consumption violates the contract even when a particular backing implementation appears to allow it.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1?view=net-10.0)
