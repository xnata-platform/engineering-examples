# The value came back. The stale update succeeded.

Include a non-reused revision when comparison must detect intervening state transitions.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/dictionary-aba-records/Demo.csproj
```

Expected output

```text
Unversioned stale update accepted: True
Versioned stale update accepted: False
```

Follow the numbered comments in [Program.cs](Program.cs). ConcurrentDictionary and record equality predate .NET 10. The sample simulates an ABA interleaving in memory and does not implement distributed inventory coordination.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.tryupdate?view=net-10.0)
