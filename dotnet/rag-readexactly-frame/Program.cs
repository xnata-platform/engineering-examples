using System.Text;

internal static class Program
{
    private static void Main()
    {
        var bytes = Encoding.UTF8.GetBytes("source-body");
        var shortBuffer = new byte[bytes.Length];
        using (var input = new FragmentedStream(bytes))
        {
            // [1] WRONG: one successful Read need not fill the requested buffer.
            var read = input.Read(shortBuffer);
            Require(read == 2 && read < shortBuffer.Length, "Expected a short read.");
        }
        var full = new byte[bytes.Length];
        using (var input = new FragmentedStream(bytes)) input.ReadExactly(full);
        Require(Encoding.UTF8.GetString(full) == "source-body", "Complete frame must decode.");
        var truncated = false;
        try
        {
            using var input = new FragmentedStream(bytes[..^1]);
            input.ReadExactly(new byte[bytes.Length]);
        }
        catch (EndOfStreamException) { truncated = true; }
        Require(truncated, "Truncated frame must fail, not become source text.");
        Console.WriteLine("Single Read: 2/11 bytes. ReadExactly: 11/11. Truncated frame rejected.");
    }

    private static void Require(bool ok, string detail)
    { if (!ok) throw new InvalidOperationException(detail); }

    // [2] A stream that legitimately returns at most two bytes per call.
    private sealed class FragmentedStream(byte[] data) : MemoryStream(data)
    {
        public override int Read(Span<byte> buffer) => base.Read(buffer[..Math.Min(2, buffer.Length)]);
        public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(2, count));
    }
}
// [3] The real Git framing also validates header, byte cap, delimiter and process exit.
