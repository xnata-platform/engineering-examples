using var gate = new SemaphoreSlim(1, 1);
using var cts = new CancellationTokenSource();
cts.Cancel();

// 1. The canceled wait acquires no permit. The finally block still releases.
try
{
    try
    {
        await gate.WaitAsync(cts.Token);
    }
    finally
    {
        gate.Release();
    }
}
catch (SemaphoreFullException)
{
    Console.WriteLine("Incorrect finally masked cancellation with SemaphoreFullException.");
}

// 2. Enter the protected try/finally only after successful acquisition.
try
{
    await CorrectAsync(gate, cts.Token);
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    Console.WriteLine("Correct wait preserved OperationCanceledException.");
}
Console.WriteLine($"Available permits: {gate.CurrentCount}");

static async Task CorrectAsync(SemaphoreSlim gate, CancellationToken ct)
{
    await gate.WaitAsync(ct);
    try
    {
        Console.WriteLine("Acquired permit.");
    }
    finally
    {
        gate.Release();
    }
}
