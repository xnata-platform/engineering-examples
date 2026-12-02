# The task completed before its state was ready.

Publish required state before completing a task, and make the reentrancy policy explicit.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/tcs-state-publication/Demo.csproj
```

Expected output

```text
Inline observer saw: preparing
Safe observer saw: ready
State was finalized before the safe completion signal.
```

Follow the numbered comments in [Program.cs](Program.cs). TaskCompletionSource and these continuation options predate .NET 10. ExecuteSynchronously is a scheduling request. The sample exposes an allowed inline execution path, and does not promise every continuation always runs inline.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskcreationoptions?view=net-10.0)
