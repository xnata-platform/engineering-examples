// [1] Retrieved evidence is a server-side snapshot, not an LLM-produced dictionary.
Evidence[] context = [new("guide", 7, "Approval is required before booking.")];
var fake = new Citation("guide", 7, "Approval is optional.");
var real = new Citation("guide", 7, "Approval is required");
var old = real with { Revision = 6 };
// [2] Incorrect: an existing document ID proves neither revision nor quotation.
bool IdOnly(Citation c) => context.Any(e => e.Id == c.Id);
// [3] Validate a nonempty, verbatim quote against the authorized retrieved revision.
bool HasEvidence(Citation c) => !string.IsNullOrWhiteSpace(c.Quote)
    && context.Any(e => e.Id == c.Id && e.Revision == c.Revision
        && e.Text.Contains(c.Quote, StringComparison.Ordinal));
Check(IdOnly(fake) && !HasEvidence(fake), "Fabricated quote passed.");
Check(HasEvidence(real) && !HasEvidence(old), "Revision evidence regression.");
Check(!HasEvidence(real with { Quote = "" }), "Empty quote passed.");
Console.WriteLine($"ID-only accepts fabricated quote: {IdOnly(fake)}");
Console.WriteLine($"Evidence check accepts it: {HasEvidence(fake)}");
Console.WriteLine($"Exact quote accepted: {HasEvidence(real)}; stale revision: {HasEvidence(old)}");
// [4] Quote membership does not prove the answer's claim follows from that quote.
// Add claim/evidence evaluation, access rechecks and final output policy separately.
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record Evidence(string Id, int Revision, string Text);
record Citation(string Id, int Revision, string Quote);
