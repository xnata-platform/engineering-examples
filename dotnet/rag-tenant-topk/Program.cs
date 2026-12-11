// .NET 11 lab: exact ranked fixtures, not a vector-database implementation.
// [1] Scores and tenants are synthetic. The authenticated server context owns tenant.
const string tenant = "alpha";
Chunk[] ranked = [new("b-private", "beta", .99),
    new("a-policy", "alpha", .95), new("a-guide", "alpha", .90)];
// [2] Incorrect: global top-k both crosses the retrieval boundary and starves alpha.
var global = ranked.OrderByDescending(x => x.Score).Take(2).ToArray();
var late = global.Where(x => x.Tenant == tenant).ToArray();
// [3] Correct ordering for this exact search: constrain the authorized candidates.
var scoped = ranked.Where(x => x.Tenant == tenant)
    .OrderByDescending(x => x.Score).Take(2).ToArray();
Check(global.Any(x => x.Tenant != tenant), "Fixture must cross tenant boundary.");
Check(late.Length == 1 && scoped.Length == 2, "Top-k ordering regression.");
Check(scoped.All(x => x.Tenant == tenant), "Unauthorized context.");
Console.WriteLine($"Filter after top-2: {late.Length} authorized hit");
Console.WriteLine($"Filter before top-2: {scoped.Length} authorized hits");
Console.WriteLine("Scoped context: " + string.Join(", ", scoped.Select(x => x.Id)));
// [4] In a real provider, push the predicate into its supported filtered search.
// Recheck access before context emission; request parameters are not identity.
static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
record Chunk(string Id, string Tenant, double Score);
