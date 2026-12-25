using System.Text;

// [1] A deterministic buffer owner stands in for callback-owned memory.
var owner = Encoding.UTF8.GetBytes("order-42");
ReadOnlyMemory<byte> borrowed = owner;
var retained = borrowed;                 // WRONG: read-only is not ownership.
var owned = borrowed.ToArray();          // FIX: copy before callback returns.
Array.Fill(owner, (byte)'?');             // Simulate owner's reuse after return.
var bad = Encoding.UTF8.GetString(retained.Span);
var good = Encoding.UTF8.GetString(owned);
if (bad != "????????" || good != "order-42")
    throw new InvalidOperationException("Ownership invariant failed.");
Console.WriteLine($"Borrowed after reuse: {bad}; owned copy: {good}.");
// [2] RabbitMQ.Client requires decoding/copying ReceivedAsync Body before return.
// This owner model does not force or predict the client's actual pool reuse.
