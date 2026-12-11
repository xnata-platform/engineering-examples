// [1] Synthetic vectors represent incompatible model revisions, not a real embedder.
var oldSpace = new Space("toy-v1", 2, "unit");
var newSpace = new Space("toy-v2", 2, "unit");
var query = new Vector(newSpace, [1, 0]);
Hit[] hits = [new("stale", new(oldSpace, [1, 0])),
    new("current", new(newSpace, [.8, .6]))];
// [2] Incorrect: identical length cannot establish a shared semantic space.
var wrong = hits.OrderByDescending(h => Cosine(query.Values, h.Vector.Values)).First();
// [3] Correct: reject incompatible space metadata before comparing values.
var right = hits.Where(h => h.Vector.Space == query.Space)
    .OrderByDescending(h => Cosine(query.Values, h.Vector.Values)).First();
Check(wrong.Id == "stale" && right.Id == "current", "Space guard regression.");
try { _ = Cosine([1, 0], [1]); throw new Exception("Accepted wrong dimensions."); }
catch (ArgumentException) { }
try { _ = Cosine([0, 0], [1, 0]); throw new Exception("Accepted zero vector."); }
catch (ArgumentException) { }
Console.WriteLine($"Length-only winner: {wrong.Id}");
Console.WriteLine($"Compatible-space winner: {right.Id}");
Console.WriteLine("Mismatched dimensions and zero vectors rejected.");
// [4] A real space ID should bind model revision, dimensions and preprocessing.
static double Cosine(double[] a, double[] b)
{
    if (a.Length != b.Length || a.Length == 0) throw new ArgumentException("Dimensions");
    double dot = 0, aa = 0, bb = 0;
    for (int i = 0; i < a.Length; i++)
    {
        if (!double.IsFinite(a[i]) || !double.IsFinite(b[i]))
            throw new ArgumentException("Non-finite vector");
        dot += a[i] * b[i]; aa += a[i] * a[i]; bb += b[i] * b[i];
    }
    if (aa == 0 || bb == 0) throw new ArgumentException("Zero vector");
    return dot / (Math.Sqrt(aa) * Math.Sqrt(bb));
}
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record Space(string ModelRevision, int Dimensions, string Preprocessing);
record Vector(Space Space, double[] Values);
record Hit(string Id, Vector Vector);
