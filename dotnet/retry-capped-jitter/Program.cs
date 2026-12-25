// [1] Equal attempts and equal deterministic delays create the same retry schedule.
var synchronized = Enumerable.Repeat(TimeSpan.FromSeconds(8), 5).Distinct().Count();
var samples = new[] { 0d, 0.25, 0.5, 0.75, 1d };
var spread = samples.Select(s => Delay(4, s)).ToArray();
Require(synchronized == 1 && spread.Distinct().Count() == 5, "Expected distinct fixture deadlines.");
Require(spread.All(d => d >= TimeSpan.FromSeconds(6) && d <= TimeSpan.FromSeconds(8)), "Attempt-4 bounds.");
Require(Delay(int.MaxValue, 0) == TimeSpan.FromSeconds(30), "Exponent must not overflow cap.");
Require(Delay(1, 1) == TimeSpan.FromMilliseconds(750), "First-attempt lower bound.");
Require(Delay(4, -1) == Delay(4, 0) && Delay(4, 2) == Delay(4, 1), "Clamp samples.");
Console.WriteLine("Attempt 4, seconds: " + string.Join(", ", spread.Select(d => d.TotalSeconds)));
Console.WriteLine("Huge attempt capped at 30 seconds; sample bounds checked.");

static TimeSpan Delay(int attempt, double sample)
{
    // [2] Cap the exponential BEFORE applying bounded downward jitter.
    var exponent = Math.Clamp(attempt - 1, 0, 62);
    var cap = Math.Min(TimeSpan.FromSeconds(1).Ticks * Math.Pow(2, exponent),
        TimeSpan.FromSeconds(30).Ticks);
    var ticks = Math.Max(1, (long)Math.Floor(cap * (1 - 0.25 * Math.Clamp(sample, 0, 1))));
    return TimeSpan.FromTicks(ticks);
}
static void Require(bool ok, string detail) { if (!ok) throw new InvalidOperationException(detail); }
// [3] Chosen samples are fixtures, not randomness quality or a load benchmark.
// A production policy still needs attempt/deadline limits and failure classification.
