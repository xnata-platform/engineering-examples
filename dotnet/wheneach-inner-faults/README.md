# The loop finished. One result was never observed.

Observe the yielded tasks and put exception handling at the scope required by the consumer’s failure policy.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/wheneach-inner-faults/Demo.csproj
```

Expected output

```text
Yielded without awaiting results: 3
Observed results: 2; failures: 1; sum: 40
```

Follow the numbered comments in [Program.cs](Program.cs). Task.WhenEach predates .NET 10. The sample uses completed synthetic tasks and asserts counts rather than promising an order among simultaneous completions.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.wheneach?view=net-10.0)
