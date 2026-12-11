// [1] One user loses access while tenant, query and corpus remain unchanged.
var before = new Context("alpha", "user-1", PolicyRevision: 4, CorpusRevision: 9);
var after = before with { PolicyRevision = 5 };
const string query = "booking approval";
// [2] Incorrect: tenant + query still hits an answer built with the old permissions.
var weak = new Dictionary<(string Tenant, string Query), string>();
weak[(before.Tenant, query)] = "Restricted source excerpt";
bool staleHit = weak.ContainsKey((after.Tenant, query));
// [3] Key equality includes the trusted access snapshot and the answer's dependencies.
var cache = new Dictionary<AnswerKey, string>();
AnswerKey Key(Context c) => new(c.Tenant, c.Principal, c.PolicyRevision,
    c.CorpusRevision, "prompt-v3", "model-v2", query);
cache[Key(before)] = "Restricted source excerpt";
bool currentHit = cache.TryGetValue(Key(after), out _);
Check(staleHit && !currentHit, "Revocation cache regression.");
Check(!cache.ContainsKey(Key(before with { Principal = "user-2" })), "Cross-user hit.");
Check(!cache.ContainsKey(Key(before with { CorpusRevision = 10 })), "Stale corpus hit.");
Console.WriteLine($"Tenant/query cache hit after revocation: {staleHit}");
Console.WriteLine($"Access-version cache hit after revocation: {currentHit}");
Console.WriteLine("Different principal and corpus revision also miss.");
// [4] Revisions must be current server values; a stale identity snapshot defeats this.
// Recheck access before serving; never store revoked entries forever merely by keying.
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record Context(string Tenant, string Principal, int PolicyRevision, int CorpusRevision);
record AnswerKey(string Tenant, string Principal, int PolicyRevision, int CorpusRevision,
    string PromptRevision, string ModelRevision, string Query);
