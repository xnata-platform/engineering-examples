# Every worker retried at exactly the same moment.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/retry-capped-jitter/Demo.csproj
```

## Problem and solution

Exponential backoff spaces attempts out. If every worker uses the same schedule, it can still send the next wave together.

The platform's outbox delay calculator caps the exponential delay and then applies bounded downward jitter. The order matters: capping before jitter keeps the final value within the configured maximum while leaving a spread near the cap.

The lab feeds five explicit samples into attempt four. With a one-second initial delay and a 25% jitter factor, the deadlines range from six to eight seconds instead of all landing at eight. A huge attempt stays capped; sample bounds are checked too.

The numbers describe this fixture, not a production improvement. Real jitter needs independent sampling, and retries still need a total budget, cancellation, and a policy for permanent failures.

If all workers share the same fixed sample or seed sequence, adding a “jitter” variable can preserve the synchronization you meant to remove.

## Interview answers

### 1. Why does exponential backoff alone preserve a retry wave?

Workers with the same initial failure time and attempt number compute the same deadline. Exponential growth alone does not introduce a spread.

### 2. Why apply bounded jitter after the cap?

The base delay remains bounded and the chosen downward multiplier spreads final deadlines below that cap. The lab uses 0.25 as a configured fixture factor and clamps samples to [0,1].

### 3. Which retry limits remain necessary?

A total attempt/deadline budget, cancellation, transient/permanent classification and independent sampling. The deterministic sample list is not a statistical randomness test.

## What this proves

Deterministic delay calculation; no timers, broker traffic, randomness quality or performance benchmark. Configuration is assumed validated, as in the owning platform options.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.Outbox/DKH/Platform/Outbox/Internal/PlatformOutboxRetryDelayCalculator.cs`, lines 5-22. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
