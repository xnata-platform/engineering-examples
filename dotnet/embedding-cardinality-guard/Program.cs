string[] documents = ["sku-A", "sku-B", "sku-C"];
float[][] vectors = [[1f], [2f]]; // Inject a provider response missing one result.
// [1] WRONG: Zip silently accepts only the shorter sequence.
var partial = documents.Zip(vectors).ToArray();
Require(partial.Length == 2, "Expected silent truncation in teaching variant.");
var writes = 0;
var rejected = false;
try { Commit(documents, vectors); }
catch (InvalidOperationException) { rejected = true; }
Require(rejected && writes == 0, "Mismatch must fail before the first write.");
Commit(documents, [[1f], [2f], [3f]]);
Require(writes == 3, "Expected all three accepted points.");
var extraRejected = false;
try { Commit(documents, [[1f], [2f], [3f], [4f]]); }
catch (InvalidOperationException) { extraRejected = true; }
Require(extraRejected && writes == 3, "Extra results must be rejected too.");
Console.WriteLine("Zip wrote 2/3 pairs. Guard rejected short/extra results; valid batch wrote 3.");

void Commit(string[] inputs, float[][] results)
{
    // [2] Validate the complete batch before creating any externally visible effect.
    if (results.Length != inputs.Length) throw new InvalidOperationException("Embedding count mismatch.");
    foreach (var _ in inputs.Zip(results)) writes++;
}
void Require(bool ok, string detail) { if (!ok) throw new InvalidOperationException(detail); }
// [3] Equal counts do not establish ordering, dimensions, finite values, or model identity.
// A provider adapter must preserve positional correspondence or map explicit indices.
