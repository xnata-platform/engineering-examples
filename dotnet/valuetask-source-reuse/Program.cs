using System.Threading.Tasks.Sources;

// 1. A source-backed ValueTask holds a source and its current version token.
var source = new ReusableSource();
ValueTask<int> first = source.Start();
source.Complete(7);
Console.WriteLine($"First operation: {await first}");

// 2. Reuse the source for another operation, then deliberately use the stale token.
ValueTask<int> next = source.Start();
source.Complete(9);
_ = await next;
try
{
    _ = await first;
    throw new Exception("Expected this source to reject the stale version.");
}
catch (InvalidOperationException)
{
    Console.WriteLine("Reused source rejected the stale ValueTask token.");
}

// 3. Materialize one Task before consuming a ValueTask that must be shared.
ValueTask<int> singleUse = source.Start();
Task<int> shared = singleUse.AsTask();
source.Complete(42);
_ = await shared;
ValueTask<int> following = source.Start();
source.Complete(99);
_ = await following;
Console.WriteLine($"Shared Task still returns: {await shared}");

// This deliberately small source models sequential reuse rather than a production pool.
sealed class ReusableSource : IValueTaskSource<int>
{
    private ManualResetValueTaskSourceCore<int> core =
        new() { RunContinuationsAsynchronously = true };

    public ValueTask<int> Start()
    {
        core.Reset();
        return new ValueTask<int>(this, core.Version);
    }

    public void Complete(int value) => core.SetResult(value);
    public int GetResult(short token) => core.GetResult(token);
    public ValueTaskSourceStatus GetStatus(short token) => core.GetStatus(token);
    public void OnCompleted(
        Action<object?> continuation, object? state, short token,
        ValueTaskSourceOnCompletedFlags flags) =>
        core.OnCompleted(continuation, state, token, flags);
}
