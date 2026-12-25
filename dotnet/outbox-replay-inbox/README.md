# The broker accepted it. The relay crashed before marking it.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/outbox-replay-inbox/Demo.csproj
```

## Problem and solution

A relay cannot eliminate every duplicate by moving its “processed” flag.

Mark first, and a crash before publish can lose the event. Publish first, and a crash before the mark can replay it. The platform relay publishes before recording completion, so consumers must tolerate that recovery window.

The public lab delivers the same stable event ID twice. The naive handler applies two effects. The repaired handler inserts an inbox ID and its local business effect in one SQL transaction; a repeated ID produces no second effect.

It also injects a failure before commit. Both the inbox claim and the effect roll back, allowing a later delivery to retry. Committing the claim separately would suppress necessary work.

This protects the local transactional effect. An external payment or email needs its own idempotency/result contract, and an inbox needs a retention policy. “Exactly once” is too broad a promise for this example.

## Interview answers

### 1. Why can publish-before-mark replay a message?

The broker can accept the message before the relay's completion write commits. Recovery finds the original durable record still pending and publishes it again.

### 2. Why must inbox claim and business effect commit together?

A committed claim without a committed effect would cause retries to skip unfinished work. A rolled-back effect must roll back its claim as well.

### 3. Does a SQL inbox make an external HTTP side effect atomic?

No. The SQL transaction cannot roll back a completed remote charge. Use the remote operation's idempotency/correlation contract and a recovery design for ambiguous responses.

## What this proves

SQLite local transaction with a unique inbox key; teaching inbox is not presented as a verbatim implementation of the platform consumer.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.Outbox/DKH/Platform/Outbox/Internal/OutboxBackgroundService.cs`, lines 38-71. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
