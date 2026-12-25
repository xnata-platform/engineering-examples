# Thirteen platform async / concurrency labs

Standalone .NET 11 correctness exercises for the XNata engineering series. Ten local fixtures and three real RabbitMQ protocol cases. No cloud/model account or private platform package is needed.

| Case | Example and walkthrough | Dependency |
| --- | --- | --- |
| 1 | [RabbitMQ confirmed a message that had nowhere to go.](rabbit-mandatory-confirm/) | Local RabbitMQ |
| 2 | [The publish succeeded. The order is still waiting.](rabbit-confirm-business-boundary/) | Local RabbitMQ |
| 3 | [ReadOnlyMemory is not a lifetime guarantee.](rabbit-delivery-memory/) | Local fixture |
| 4 | [The fast handler acknowledged the unfinished handler.](rabbit-cumulative-ack/) | Local RabbitMQ |
| 5 | [Task.WhenAll does not assign channel ownership.](rabbit-channel-ownership/) | Local fixture |
| 6 | [Two SaveChanges calls do not make one transaction.](outbox-atomic-enlistment/) | Local fixture |
| 7 | [The broker accepted it. The relay crashed before marking it.](outbox-replay-inbox/) | Local fixture |
| 8 | [Every worker retried at exactly the same moment.](retry-capped-jitter/) | Local fixture |
| 9 | [Three documents. Two vectors. Zip quietly accepts it.](embedding-cardinality-guard/) | Local fixture |
| 10 | [The description stayed the same. The search payload changed.](embedding-projection-identity/) | Local fixture |
| 11 | [The stream read succeeded. Most of the source was missing.](rag-readexactly-frame/) | Local fixture |
| 12 | [Two successful commands can still make one broken operation.](rag-session-operation-gate/) | Local fixture |
| 13 | [Six rate tokens can still start six slow handlers.](consumer-rate-concurrency/) | Local fixture |

## Run

Install a .NET 11 SDK (tested with 11.0.101), Python 3 and, for broker cases, Docker. From the repository root:

```sh
python3 dotnet/run-platform-labs.py
python3 dotnet/run-platform-labs.py --broker --receipt /tmp/platform-labs-result.json
```

Without `--broker`, the runner executes ten local fixtures. With it, the runner creates an official RabbitMQ 4.2.4 test container with a random user/password and a random port bound to 127.0.0.1. It waits for readiness, runs all thirteen, and removes only its own container in finally. An image pull can require network access. NuGet restore also needs network access on first run. Output contains no broker credentials. The broker image is a test fixture, not deployment advice. The SDK 11.0.101 metadata is pinned in each lab's global.json; compatible patch roll-forward is allowed.

Each invariant failure exits nonzero. The wrong paths are deliberate counterexamples. Numbered comments identify setup, failure, repair and limits. Source snippets on social cards are shortened; Program.cs is the runnable source of truth.

## Boundaries

The broker cases test unroutable confirms, publisher/business completion separation, and cumulative acknowledgement recovery. They do not test failover, broker restart durability, production topology or end-to-end exactly-once effects. Instrumented channel ownership and callback-memory fixtures model contracts explicitly, not protocol internals. SQLite labs establish local transaction or shared-session scope; they do not validate private PostgreSQL/EF deployment. RAG fixtures use synthetic inputs, not a live model/vector store or quality benchmark.

Public dependencies are RabbitMQ.Client 7.3.1, Microsoft.Data.Sqlite 11.0.1 and the .NET shared framework for rate limiting. No copied production configuration or private package is included.

## References

- https://www.rabbitmq.com/client-libraries/dotnet-api-guide
- https://www.rabbitmq.com/docs/confirms
- https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/transactions
- https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/database-errors
- https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.readexactly?view=net-11.0
- https://learn.microsoft.com/en-us/dotnet/core/extensions/rate-limiting

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable C# / .NET cases.
