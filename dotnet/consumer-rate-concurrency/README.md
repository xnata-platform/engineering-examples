# Six rate tokens can still start six slow handlers.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/consumer-rate-concurrency/Demo.csproj
```

## Problem and solution

“Six requests per second” does not imply “at most two requests running.”

A rate limiter controls admission over time. Slow handlers can overlap after admission, so a downstream dependency can still face too much concurrent work.

The platform consumer limiter uses a token bucket and a separate optional concurrency semaphore. Those settings protect different budgets.

The lab starts six operations and holds them at a barrier. Rate tokens alone allow a peak of six active operations. Adding two execution slots bounds the peak at two. The result comes from the controlled schedule, not timing guesses or a throughput benchmark.

The chosen order consumes a rate token before waiting for an execution slot. That means queued slot waiters have already used admission capacity. Decide that policy deliberately, propagate cancellation, and bound any waiting queue.

Broker prefetch is another budget: it limits outstanding deliveries, not the same thing as starts per second or active downstream calls.

## Interview answers

### 1. Which budget does a token bucket control?

Admission volume over time, subject to the bucket's capacity and replenishment policy. Disposing a successful token lease does not turn it into an execution semaphore.

### 2. Why is a separate concurrency slot useful?

It bounds active slow work independently of arrival rate. The lab holds admitted operations and observes peaks of six without slots and two with slots.

### 3. What changes when the rate token is taken before the execution slot?

Callers waiting for execution have already consumed tokens. Cancellation and queueing can therefore spend admission capacity without starting useful work; the ordering is a policy choice.

## What this proves

Real TokenBucketRateLimiter, automatic replenishment disabled for deterministic initial-token fixture. No live Rabbit consumer or downstream-service load test.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.RabbitMq/DKH/Platform/RabbitMq/RateLimit/PlatformConsumerRateLimiter.cs`, lines 8-53. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
