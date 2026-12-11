// .NET 11: fixed generated frames, not a real model or network stream.
// [1] The final frame reports that evidence validation failed.
var visible = new List<string>(); bool rejected = false;
await foreach (var frame in Frames(valid: false))
{
    if (!frame.Complete) visible.Add(frame.Text); // already externally visible
    else rejected = !frame.EvidenceValid;
}
// [2] For a verified-output contract, buffer privately until complete validation.
async Task<string[]> ReadApproved(bool valid, int maxChars = 200)
{
    var pending = new List<string>(); int chars = 0; bool complete = false;
    bool approved = false;
    await foreach (var frame in Frames(valid))
    {
        if (complete) throw new InvalidDataException("Data after terminal frame");
        if (frame.Complete) { complete = true; approved = frame.EvidenceValid; continue; }
        if (frame.Text.Length > maxChars - chars)
            throw new InvalidDataException("Buffer limit");
        pending.Add(frame.Text); chars += frame.Text.Length;
    }
    if (!complete || !approved) return []; // nothing is committed to the UI
    return pending.ToArray();
}
var withheld = await ReadApproved(false);
var accepted = await ReadApproved(true);
Check(rejected && visible.Count == 2 && withheld.Length == 0, "Unverified output leak.");
Check(accepted.Length == 2, "Approved output was lost.");
try { _ = await ReadApproved(true, 3); throw new Exception("Buffer limit ignored."); }
catch (InvalidDataException) { }
Console.WriteLine($"Rejected answer already emitted: {visible.Count} chunks");
Console.WriteLine($"Verified-output path emitted: {withheld.Length} chunks");
Console.WriteLine($"Approved answer emitted: {accepted.Length} chunks; buffer cap enforced.");
// [3] A provider adapter owns terminal status and validation, not model-authored text.
// Real streaming UIs may deliberately show provisional text; label and handle it as such.
static async IAsyncEnumerable<Frame> Frames(bool valid)
{
    await Task.Yield();
    yield return new("The procedure ", false, false);
    yield return new("is approved.", false, false);
    yield return new("", true, valid);
}
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record Frame(string Text, bool Complete, bool EvidenceValid);
