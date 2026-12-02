# Cancellation turned into SemaphoreFullException.

Pair release with successful acquisition and preserve the original wait failure.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/semaphore-canceled-release/Demo.csproj
```

Expected output

```text
Incorrect finally masked cancellation with SemaphoreFullException.
Correct wait preserved OperationCanceledException.
Available permits: 1
```

Follow the numbered comments in [Program.cs](Program.cs). SemaphoreSlim predates .NET 10. The explicit maximum count makes the over-release observable. HandleAsync on the card represents protected work and is omitted from the canceled-path console exercise.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim.release?view=net-10.0)
