// [1] Integer token IDs are exact fixture costs, NOT tokens from a model tokenizer.
const int window = 12, promptTokens = 3, outputReserve = 3;
const int envelopeTokens = 1;
int available = window - promptTokens - outputReserve;
Chunk[] ranked = [new("large", [1,2,3,4,5,6,7]),
    new("small-a", [8,9]), new("small-b", [10,11])];
// [2] Incorrect: TakeWhile stops searching after the first oversized candidate.
int left = available;
var stopped = ranked.TakeWhile(c => { int cost = c.Tokens.Length + envelopeTokens;
    if (cost > left) return false; left -= cost; return true; }).ToArray();
// [3] Candidate packing can skip one item and keep looking at later candidates.
var selected = new List<Chunk>(); int remaining = available;
foreach (var chunk in ranked)
{
    int cost = chunk.Tokens.Length + envelopeTokens;
    if (cost > remaining) continue;
    selected.Add(chunk); remaining -= cost;
}
Check(stopped.Length == 0 && selected.Count == 2, "Packing regression.");
int used = selected.Sum(c => c.Tokens.Length + envelopeTokens);
Check(promptTokens + used + outputReserve <= window, "Window exceeded.");
Console.WriteLine($"TakeWhile selected: {stopped.Length}");
Console.WriteLine("Skip oversized selected: " + string.Join(", ", selected.Select(c => c.Id)));
Console.WriteLine($"Context budget used: {used}/{available}");
// [4] Production: tokenize the fully serialized prompt with the target tokenizer.
// Token boundaries may cross strings. This additive fixture is only a packing lab.
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record Chunk(string Id, int[] Tokens);
