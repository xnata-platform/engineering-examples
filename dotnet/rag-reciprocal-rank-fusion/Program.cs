// [1] Two already ranked synthetic lists; BM25 and cosine use different scales.
Hit[] lexical = [new("A", 100), new("B", 80)];
Hit[] vector = [new("C", .99), new("B", .98)];
string RawWinner(double scale) => lexical.Select(h => h with { Score = h.Score * scale })
    .Concat(vector).GroupBy(h => h.Id)
    .OrderByDescending(g => g.Sum(h => h.Score)).ThenBy(g => g.Key, StringComparer.Ordinal)
    .First().Key;
// [2] Incorrect raw addition changes winner after a harmless score rescaling.
var before = RawWinner(1); var after = RawWinner(.0001);
// [3] RRF uses one-based ranks in each list. k=60 is a chosen fixture setting.
var fused = Fuse([lexical.Select(x => x.Id).ToArray(), vector.Select(x => x.Id).ToArray()], 60);
Check(before == "A" && after == "C" && fused[0] == "B", "Fusion regression.");
Check(Fuse([["A", "A", "B"], ["B"]], 60)[0] == "B", "Duplicate vote regression.");
Console.WriteLine($"Raw scores: {before}; after rescaling: {after}");
Console.WriteLine("RRF winner: " + fused[0]);
Console.WriteLine("Repeated IDs within one list cannot cast extra votes.");
static string[] Fuse(string[][] lists, int k)
{
    if (k <= 0) throw new ArgumentOutOfRangeException(nameof(k));
    return lists.SelectMany(list => list.Distinct(StringComparer.Ordinal)
            .Select((id, index) => (Id: id, Vote: 1d / (k + index + 1))))
        .GroupBy(x => x.Id, StringComparer.Ordinal)
        .OrderByDescending(g => g.Sum(x => x.Vote))
        .ThenBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Key).ToArray();
}
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record Hit(string Id, double Score);
