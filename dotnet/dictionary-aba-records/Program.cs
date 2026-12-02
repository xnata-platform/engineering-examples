using System.Collections.Concurrent;

// 1. Simulate an interleaving that restores the original quantity.
var plain = new ConcurrentDictionary<string, Stock>();
plain["tea"] = new Stock(10);
Stock observed = plain["tea"];
plain["tea"] = new Stock(5);
plain["tea"] = new Stock(10);
bool replaced = plain.TryUpdate("tea", new Stock(0), observed);
Console.WriteLine($"Unversioned stale update accepted: {replaced}");

// 2. Include a revision that changes on every transition.
var versioned = new ConcurrentDictionary<string, VersionedStock>();
versioned["tea"] = new VersionedStock(0, 10);
VersionedStock original = versioned["tea"];
versioned["tea"] = new VersionedStock(1, 5);
versioned["tea"] = new VersionedStock(2, 10);
bool staleAccepted = versioned.TryUpdate("tea", new VersionedStock(3, 0), original);
Console.WriteLine($"Versioned stale update accepted: {staleAccepted}");

// 3. This sequential simulation isolates value equality from thread scheduling.
if (!replaced || staleAccepted)
{
    throw new InvalidOperationException("Unexpected comparison-value behavior.");
}

record Stock(int Units);
record VersionedStock(long Revision, int Units);
