// 1. The non-iterator wrapper disposes the reader before enumeration starts.
try
{
    _ = Broken("tea\ncoffee").ToArray();
    throw new InvalidOperationException("Expected the reader to be disposed.");
}
catch (ObjectDisposedException)
{
    Console.WriteLine("Broken wrapper returned an iterator over a disposed reader.");
}

// 2. Move resource ownership into the iterator that uses the reader.
string[] lines = Correct("tea\ncoffee").ToArray();
Console.WriteLine($"Iterator-owned reader: {string.Join(", ", lines)}");

static IEnumerable<string> Broken(string text)
{
    using var reader = new StringReader(text);
    return Drain(reader);
}

static IEnumerable<string> Drain(TextReader reader)
{
    while (reader.ReadLine() is { } line)
    {
        yield return line;
    }
}

static IEnumerable<string> Correct(string text)
{
    using var reader = new StringReader(text);
    while (reader.ReadLine() is { } line)
    {
        // 3. The using scope survives suspension and ends with enumerator disposal.
        yield return line;
    }
}
