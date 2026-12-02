int[][] batches = [[1, -1, 2], [3, 4]];
var written = new List<int>();

// 1. Skip the rest of a rejected batch after its first negative value.
batch: foreach (int[] values in batches)
{
    foreach (int value in values)
    {
        if (value < 0)
        {
            continue batch;
        }
        written.Add(value);
    }
}
Console.WriteLine($"After labeled continue: {string.Join(", ", written)}");

// 2. Validate the batch before writing any of its elements.
written.Clear();
foreach (int[] values in batches)
{
    if (values.Any(value => value < 0))
    {
        continue;
    }
    written.AddRange(values);
}
Console.WriteLine($"After prevalidation: {string.Join(", ", written)}");

// 3. External writes would also need their own atomic commit mechanism.
if (!written.SequenceEqual([3, 4]))
{
    throw new InvalidOperationException("Expected the rejected batch to contribute no values.");
}
