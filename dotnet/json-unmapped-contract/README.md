# Quantity was 3. The API read Units as 0.

Choose an explicit unknown-member policy and test schema drift independently of successful JSON parsing.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run from the repository root.

```sh
git clone https://github.com/xnata-platform/engineering-examples.git
cd engineering-examples
dotnet run --project dotnet/json-unmapped-contract/Demo.csproj
```

Expected output

```text
Permissive Units: 0
Strict contract rejected Quantity.
Strict Units: 3
```

Follow the numbered comments in [Program.cs](Program.cs). UnmappedMemberHandling was introduced before .NET 10. This lesson covers extra-member handling, distinct from the earlier series exercises about missing/null constructor arguments and duplicate names.

## Sources

- [Microsoft documentation 1](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/missing-members)
