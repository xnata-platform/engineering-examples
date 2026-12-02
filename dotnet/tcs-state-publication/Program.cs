// 1. Request an inline continuation to expose the publication order.
string state = "preparing";
var inline = new TaskCompletionSource<int>();
Task observedInline = inline.Task.ContinueWith(
    _ => Console.WriteLine($"Inline observer saw: {state}"),
    CancellationToken.None,
    TaskContinuationOptions.ExecuteSynchronously,
    TaskScheduler.Default);
inline.SetResult(1);
state = "ready";
await observedInline;

// 2. Publish the final state before signaling completion.
state = "preparing";
var safe = new TaskCompletionSource<int>(
    TaskCreationOptions.RunContinuationsAsynchronously);
Task observedSafe = safe.Task.ContinueWith(
    _ => Console.WriteLine($"Safe observer saw: {state}"),
    CancellationToken.None,
    TaskContinuationOptions.ExecuteSynchronously,
    TaskScheduler.Default);
state = "ready";
safe.SetResult(1);
await observedSafe;

// 3. Asynchronous continuations control reentrancy. Ordering the state is still required.
Console.WriteLine("State was finalized before the safe completion signal.");
