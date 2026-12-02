// 1. WhenEach yields completed tasks, including faulted tasks.
Task<int>[] tasks =
[
    Task.FromResult(10),
    Task.FromException<int>(new InvalidOperationException("source unavailable")),
    Task.FromResult(30)
];

int yielded = 0;
await foreach (Task<int> completed in Task.WhenEach(tasks))
{
    yielded++;
}
Console.WriteLine($"Yielded without awaiting results: {yielded}");

// 2. Observe each result and handle its failure inside the loop.
int succeeded = 0;
int failed = 0;
int sum = 0;
await foreach (Task<int> completed in Task.WhenEach(tasks))
{
    try
    {
        sum += await completed;
        succeeded++;
    }
    catch (InvalidOperationException)
    {
        failed++;
    }
}

// 3. Completion ordering does not define an error-handling policy.
Console.WriteLine($"Observed results: {succeeded}; failures: {failed}; sum: {sum}");
if (yielded != 3 || succeeded != 2 || failed != 1 || sum != 40)
{
    throw new InvalidOperationException("Expected every completed task to be observed.");
}
