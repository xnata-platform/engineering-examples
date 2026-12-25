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

var exchange = "xnata-unrouted-" + Guid.NewGuid().ToString("N");
await channel.ExchangeDeclareAsync(exchange, "direct", durable: false,
    autoDelete: false, cancellationToken: ct);
try
{
    // [2] WRONG expectation: confirmation alone does not establish a route.
    await channel.BasicPublishAsync(exchange, "no-binding", false,
        new BasicProperties { Persistent = true }, Encoding.UTF8.GetBytes("event"), ct);
    Console.WriteLine("Confirmed, mandatory=false: unroutable publish completed.");

    // [3] FIX: tracking + mandatory makes this missing route observable.
    var returned = false;
    try
    {
        await channel.BasicPublishAsync(exchange, "no-binding", true,
            new BasicProperties { Persistent = true }, Encoding.UTF8.GetBytes("event"), ct);
    }
    catch (RabbitMQ.Client.Exceptions.PublishException error) when (error.IsReturn)
    {
        returned = true;
    }
    Require(returned, "Expected a returned, unroutable publish.");
    Console.WriteLine("Confirmed, mandatory=true: unroutable publish rejected.");
}
finally { await channel.ExchangeDeleteAsync(exchange, cancellationToken: ct); }
// [4] This does not test broker restart durability or consumer processing.
