using System.Threading.RateLimiting;

internal static class Program
{
    private static async Task Main()
    {
        var rateOnly = await Measure(false);
        var both = await Measure(true);
        if (rateOnly != 6 || both != 2) throw new InvalidOperationException("Budget invariant failed.");
        Console.WriteLine($"Six available rate tokens: rate-only peak={rateOnly}, with concurrency cap peak={both}.");
    }

    private static async Task<int> Measure(bool limitConcurrency)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        using var limiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = 6, TokensPerPeriod = 6, QueueLimit = 0,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1), AutoReplenishment = false,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
        });
        using var slots = new SemaphoreSlim(2, 2);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var targetReached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var active = 0; var peak = 0;
        var tasks = Enumerable.Range(0, 6).Select(async _ =>
        {
            // [1] A token limits admission over time; it is not a running-work slot.
            using var lease = await limiter.AcquireAsync(1, deadline.Token);
            if (!lease.IsAcquired) throw new InvalidOperationException("Expected initial token.");
            if (limitConcurrency) await slots.WaitAsync(deadline.Token);
            try
            {
                var current = Interlocked.Increment(ref active);
                int observed;
                do { observed = Volatile.Read(ref peak); }
                while (current > observed && Interlocked.CompareExchange(ref peak, current, observed) != observed);
                if (current == (limitConcurrency ? 2 : 6)) targetReached.TrySetResult();
                await release.Task.WaitAsync(deadline.Token);
                Interlocked.Decrement(ref active);
            }
            finally { if (limitConcurrency) slots.Release(); }
        }).ToArray();
        try { await targetReached.Task.WaitAsync(deadline.Token); }
        finally { release.TrySetResult(); await Task.WhenAll(tasks); }
        return peak;
    }
}
// [2] No timer sleeps determine the result; a barrier holds the admitted work.
// Waiting concurrency callers have already consumed tokens in this chosen policy.
