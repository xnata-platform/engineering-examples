# ReadOnlyMemory is not a lifetime guarantee.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/rabbit-delivery-memory/Demo.csproj
```

## Problem and solution

A background queue can be thread-safe and still contain invalidly retained data.

RabbitMQ.Client owns the delivery Body memory. Keeping a ReadOnlyMemory<byte> after the receive callback returns does not extend that memory's lifetime. “Read-only” limits this view; the owner can still reclaim or reuse the storage.

Our consumer's raw-message path copies Body.ToArray() before handing the payload onward. The typed path deserializes inside the callback. Both decisions establish a usable ownership boundary.

The teaching lab retains one borrowed view and one owned copy, then deliberately reuses the backing array. The borrowed view changes; the copy keeps the original order ID.

Copy before returning, or fully decode and await processing inside the valid lifetime. The copy costs an allocation, so bound queued work as well. This deterministic owner model demonstrates the bug without pretending to control the client's actual memory pool.

## Interview answers

### 1. Does ReadOnlyMemory prevent the owner from reusing storage?

No. It exposes a read-only view; it does not transfer ownership, freeze the underlying array or pin a pool lease.

### 2. When must Body be copied or decoded?

Before the RabbitMQ receive callback returns. If processing remains awaited inside the callback, decoding there can avoid retaining borrowed bytes.

### 3. What extra risk remains after adding ToArray()?

Unbounded background queuing can accumulate owned allocations. Copying repairs lifetime, while admission/backpressure and acknowledgements still need independent policies.

## What this proves

Deterministic backing-array fixture, not actual RabbitMQ pool reuse. Both card variants enqueue before return; borrowed memory is consumed later.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.RabbitMq/DKH/Platform/RabbitMq/RabbitConsumer.cs`, lines 245-254,339-348. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
