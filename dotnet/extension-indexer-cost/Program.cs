int yielded = 0;
IEnumerable<int> sequence = Generate();

// 1. This indexer restarts a custom iterator for each requested position.
int sum = 0;
for (int i = 0; i < 4; i++)
{
    sum += sequence[i];
}
Console.WriteLine($"Indexer yields: {yielded}; sum: {sum}");

// 2. When repeated random access is required, materialize once.
yielded = 0;
int[] snapshot = sequence.ToArray();
sum = 0;
for (int i = 0; i < snapshot.Length; i++)
{
    sum += snapshot[i];
}
Console.WriteLine($"Array yields: {yielded}; sum: {sum}");

IEnumerable<int> Generate()
{
    for (int i = 0; i < 4; i++)
    {
        yielded++;
        yield return i;
    }
}

static class SequenceIndexers
{
    // 3. C# 15 syntax preserves ElementAt's underlying enumeration cost.
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);
    }
}
