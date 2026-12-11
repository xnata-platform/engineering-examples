using System.Globalization;
// [1] Ground-truth labels, not an LLM judge: one broad query and one hard query.
var broad = Enumerable.Range(1, 100).Select(i => $"doc-{i}").ToHashSet(StringComparer.Ordinal);
Case[] cases = [new("broad", broad, broad.ToArray()),
    new("hard", new(["critical"], StringComparer.Ordinal), ["unrelated"])];
// [2] Both metrics below use a retrieval cutoff of 100. Each retrieved ID counts once.
const int k = 100;
int Matches(Case c) => c.Retrieved.Take(k).Distinct(StringComparer.Ordinal).Count(c.Relevant.Contains);
double Recall(Case c) => (double)Matches(c) / c.Relevant.Count;
// [3] Micro pooling weights a query by its number of relevant documents.
double micro = (double)cases.Sum(Matches) / cases.Sum(c => c.Relevant.Count);
// Macro gives every labeled query equal weight; neither aggregate replaces slices.
double macro = cases.Average(Recall);
Check(Math.Abs(micro - 100d/101) < 1e-10 && macro == .5, "Metric regression.");
Check(Matches(new("duplicate", new(["critical"], StringComparer.Ordinal),
    ["critical", "critical"])) == 1, "Duplicate hits inflated recall.");
Check(cases.All(c => c.Relevant.Count > 0), "Define a separate no-answer metric.");
Console.WriteLine("Micro recall@100: " + micro.ToString("P2", CultureInfo.InvariantCulture));
Console.WriteLine("Macro recall@100: " + macro.ToString("P2", CultureInfo.InvariantCulture));
Console.WriteLine("Hard-query recall@100: " + Recall(cases[1]).ToString("P2", CultureInfo.InvariantCulture));
// [4] No-answer queries need a declared abstention metric, not division by zero.
// This does not measure generated answer correctness, safety or human usefulness.
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record Case(string Query, HashSet<string> Relevant, string[] Retrieved);
