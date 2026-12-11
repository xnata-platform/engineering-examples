using System.Collections.Concurrent;
// [1] Force a reproducible race without sleeps: revision 8 finishes before revision 7.
var releaseOld = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var naive = new ConcurrentDictionary<string, Indexed>();
var guarded = new ConcurrentDictionary<string, Indexed>();
async Task OldWorker()
{
    await releaseOld.Task;
    var old = new Indexed(7, "old content");
    naive["guide"] = old;
    PutIfNewer("guide", old);
}
Task pendingOld = OldWorker();
var latest = new Indexed(8, "new content");
naive["guide"] = latest; PutIfNewer("guide", latest);
releaseOld.SetResult(); await pendingOld;
Check(naive["guide"].Revision == 7 && guarded["guide"].Revision == 8, "Race regression.");
PutIfNewer("guide", new(8, "duplicate delivery"));
Check(guarded["guide"].Text == "new content", "Same revision was replaced.");
Console.WriteLine($"Last-completer revision: {naive["guide"].Revision}");
Console.WriteLine($"Version-guarded revision: {guarded["guide"].Revision}");
Console.WriteLine("Same-revision redelivery preserved the indexed value.");
// [2] AddOrUpdate makes the comparison and replacement atomic in this dictionary.
// Its delegate can be rerun: keep it free of side effects.
void PutIfNewer(string id, Indexed incoming) => guarded.AddOrUpdate(id, incoming,
    (_, current) => incoming.Revision > current.Revision ? incoming : current);
// [3] For a remote index, read-then-upsert is NOT atomic. Use provider CAS or a
// versioned immutable generation + atomic manifest pointer. Tombstones need versions.
// Same-version conflicting data is an ingestion error, not valid idempotency.
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record Indexed(int Revision, string Text);
