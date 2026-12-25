using RabbitMQ.Client;
using System.Text;

// [1] The harness supplies an isolated, loopback-only test broker.
using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
var ct = deadline.Token;
var factory = new ConnectionFactory
{
    HostName = "127.0.0.1",
    Port = int.Parse(Environment.GetEnvironmentVariable("XNATA_RABBIT_PORT")
        ?? throw new InvalidOperationException("Use run-platform-labs.py --broker.")),
    UserName = Environment.GetEnvironmentVariable("XNATA_RABBIT_USER")!,
    Password = Environment.GetEnvironmentVariable("XNATA_RABBIT_PASSWORD")!,
    AutomaticRecoveryEnabled = false
};
await using var connection = await factory.CreateConnectionAsync(ct);
await using var channel = await connection.CreateChannelAsync(
    new CreateChannelOptions(true, true), ct);
static void Require(bool condition, string detail)
{
    if (!condition) throw new InvalidOperationException(detail);
}

foreach (var multiple in new[] { true, false })
{
    var queue = "xnata-ack-" + Guid.NewGuid().ToString("N");
    await channel.QueueDeclareAsync(queue, false, false, false, cancellationToken: ct);
    try
    {
        for (var i = 0; i < 2; i++)
            await channel.BasicPublishAsync("", queue, true,
                new BasicProperties(), Encoding.UTF8.GetBytes($"job-{i}"), ct);
        await using (var worker = await connection.CreateChannelAsync(cancellationToken: ct))
        {
            var first = await worker.BasicGetAsync(queue, false, ct)
                ?? throw new InvalidOperationException("Missing first delivery.");
            var second = await worker.BasicGetAsync(queue, false, ct)
                ?? throw new InvalidOperationException("Missing second delivery.");
            Require(first.DeliveryTag < second.DeliveryTag, "Expected ordered delivery tags.");
            // [2] Only the second handler has finished. First remains unfinished.
            await worker.BasicAckAsync(second.DeliveryTag, multiple, ct);
            // Force a protocol round trip after the ack, before channel close.
            await worker.MessageCountAsync(queue, ct);
            await worker.CloseAsync(ct);
        }
        // [3] Unacknowledged first work must be requeued when its channel closes.
        uint ready;
        do
        {
            ready = await channel.MessageCountAsync(queue, ct);
            if (!multiple && ready == 0) await Task.Delay(20, ct);
        } while (!multiple && ready == 0);
        Require(ready == (multiple ? 0u : 1u), "Unexpected requeue result.");
        Console.WriteLine($"multiple={multiple}: unfinished first delivery requeued={ready}.");
    }
    finally { await channel.QueueDeleteAsync(queue, cancellationToken: ct); }
}
// [4] BasicGet controls the schedule; it is not a consumer throughput test.
