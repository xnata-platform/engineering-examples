# Task.WhenAll does not assign channel ownership.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/rabbit-channel-ownership/Demo.csproj
```

## Problem and solution

Wrapping shared-channel publishing in Task.WhenAll changes the overlap. It does not make the underlying publisher safe for concurrent use.

The RabbitMQ .NET guide requires applications to avoid concurrent publishing through a shared channel without mutual exclusion. The resource contract matters more than whether each call returns a ValueTask.

The platform's confirmed-publish operation creates and asynchronously disposes its own channel. That gives each operation a clear owner. The teaching lab uses an instrumented exclusive resource and a barrier to reject the overlapping shared-owner path, then runs both operations with separate owners.

There is a tradeoff: creating a channel for every message adds protocol work. A bounded set of long-lived publisher workers can instead serialize access within each owned channel. Keep admission bounded and measure the chosen design.

The lab proves ownership scheduling. It does not emulate RabbitMQ framing or claim a measured throughput improvement.

## Interview answers

### 1. Does awaiting both publishes serialize their use of a channel?

No. Task.WhenAll observes task completion; both operations can be active at the same time.

### 2. Which two ownership strategies avoid overlap?

Use an independently owned channel per operation, or serialize all relevant channel operations within a single owner. A worker pool is another way to bound independently owned channels.

### 3. What cost must be measured before choosing per-call channels?

Channel creation/closure round trips and resource use. The instrumented fixture establishes an exclusivity invariant, not a RabbitMQ performance comparison.

## What this proves

Instrumented exclusive-resource fixture; not a RabbitMQ protocol emulator. The card's SendAsync is a teaching wrapper, not a platform API.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.RabbitMq/DKH/Platform/RabbitMq/BaseRabbitPublisher.cs`, lines 143-158. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
