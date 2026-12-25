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

var queue = "xnata-confirm-" + Guid.NewGuid().ToString("N");
await channel.QueueDeclareAsync(queue, false, false, false, cancellationToken: ct);
try
{
    var completedOrders = 0;
    // [2] Confirmed publish succeeds before any consumer is started.
    await channel.BasicPublishAsync("", queue, true,
        new BasicProperties { MessageId = "order-42", Persistent = true },
        Encoding.UTF8.GetBytes("approve order"), ct);
    Require(completedOrders == 0, "Publish must not execute business code.");
    Require(await channel.MessageCountAsync(queue, ct) == 1, "Expected queued work.");
    Console.WriteLine("After publisher confirm: queued=1, completed orders=0.");

    // [3] The handler owns its business commit; ack follows that boundary.
    var delivery = await channel.BasicGetAsync(queue, false, ct)
        ?? throw new InvalidOperationException("Expected delivery.");
    completedOrders++; // Local fixture effect, not a durable database commit.
    await channel.BasicAckAsync(delivery.DeliveryTag, false, ct);
    Require(completedOrders == 1, "Expected exactly one fixture effect.");
    Console.WriteLine("After handler and consumer ack: completed orders=1.");
}
finally { await channel.QueueDeleteAsync(queue, cancellationToken: ct); }
// [4] A production completion API needs a correlated business result/status.
