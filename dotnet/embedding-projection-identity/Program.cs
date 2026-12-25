using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

const string description = "Tea from Yunnan";
var textHash = Digest(description);
var before = ProjectionHash("in-stock", 1200);
var after = ProjectionHash("sold-out", 1200);
// [1] WRONG: text-only identity skips a changed filter payload.
var textOnlySkip = textHash == Digest(description);
var fullIdentitySkip = textOnlySkip && before == after;
Require(textOnlySkip && !fullIdentitySkip, "Metadata change must invalidate projection identity.");
Require(before == ProjectionHash("in-stock", 1200), "Canonical unchanged input must be stable.");
Require(before != ProjectionHash("in-stock", 1250), "Price change must be visible too.");
Console.WriteLine("Same text: text-only skip=True; projection-aware skip=False.");
Console.WriteLine("Unchanged projection stable; status and price changes detected.");

static string ProjectionHash(string availability, int priceMinor)
{
    // [2] Explicit fields/order and integer minor units define this fixture's contract.
    var canonical = JsonSerializer.Serialize(new { version = 1, availability, priceMinor });
    return Digest(canonical);
}
static string Digest(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
static void Require(bool ok, string detail) { if (!ok) throw new InvalidOperationException(detail); }
// [3] Hashing detects identity changes; it is not authorization or a concurrency guard.
// This is a separate teaching schema, not the platform's production projection format.
