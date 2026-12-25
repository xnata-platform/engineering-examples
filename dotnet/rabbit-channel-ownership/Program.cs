internal static class Program
{
    private static async Task Main()
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var shared = new InstrumentedChannel();
        // [1] First operation is suspended while it owns the channel.
        var first = shared.PublishAsync(entered, release.Task);
        await entered.Task.WaitAsync(deadline.Token);
        var rejected = false;
        try { await shared.PublishAsync(new(), Task.CompletedTask); }
        catch (InvalidOperationException) { rejected = true; }
        finally { release.TrySetResult(); await first; }
        Require(rejected, "Expected overlapping use of instrumented owner.");

        // [2] FIX: each operation owns a different channel instance.
        await Task.WhenAll(Enumerable.Range(0, 2).Select(async _ =>
        {
            var channel = new InstrumentedChannel();
            await channel.PublishAsync(new(), Task.CompletedTask);
        }));
        Console.WriteLine("Shared owner: overlap detected. Per-operation owners: both completed.");
    }

    private static void Require(bool ok, string detail)
    { if (!ok) throw new InvalidOperationException(detail); }

    // [3] This guard models exclusivity; it is NOT a RabbitMQ channel emulator.
    private sealed class InstrumentedChannel
    {
        private int _active;
        public async Task PublishAsync(TaskCompletionSource entered, Task release)
        {
            if (Interlocked.CompareExchange(ref _active, 1, 0) != 0)
                throw new InvalidOperationException("Overlapping publisher use.");
            try { entered.TrySetResult(); await release; }
            finally { Volatile.Write(ref _active, 0); }
        }
    }
}
