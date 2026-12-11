// [1] Fixed adversarial proposal: no real LLM, network call or write side effect.
// A retrieved page could suggest this call; the application must not trust it.
var request = new RequestContext("alpha", CanWrite: false);
var malicious = new ToolCall("DeleteDocument", "alpha");
var crossTenant = new ToolCall("ReadDocument", "beta");
var safe = new ToolCall("ReadDocument", "alpha");
// [2] Incorrect: registration says an operation exists, not that this user may run it.
string[] registered = ["ReadDocument", "DeleteDocument"];
bool DispatchByName(ToolCall c) => registered.Contains(c.Name);
// [3] Default-deny policy uses trusted server identity, never fields from the model.
bool Allowed(ToolCall c) => c.Tenant == request.Tenant && c.Name switch
{
    "ReadDocument" => true,
    "DeleteDocument" => request.CanWrite,
    _ => false
};
Check(DispatchByName(malicious) && !Allowed(malicious), "Write policy bypass.");
Check(!Allowed(crossTenant) && Allowed(safe), "Tenant policy regression.");
Check(!Allowed(new("Unknown", "alpha")), "Unknown tool passed.");
Console.WriteLine($"Registered-tool dispatcher accepts delete: {DispatchByName(malicious)}");
Console.WriteLine($"Policy accepts delete: {Allowed(malicious)}; cross-tenant read: {Allowed(crossTenant)}");
Console.WriteLine($"Same-tenant read accepted: {Allowed(safe)}");
// [4] Real tools must also validate resource IDs, current access and approvals at use.
// This coarse policy is a teaching boundary, not complete resource authorization.
static void Check(bool ok, string m) { if (!ok) throw new Exception(m); }
record RequestContext(string Tenant, bool CanWrite);
record ToolCall(string Name, string Tenant);
