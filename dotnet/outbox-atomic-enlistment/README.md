# Two SaveChanges calls do not make one transaction.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/outbox-atomic-enlistment/Demo.csproj
```

## Problem and solution

An outbox table cannot repair an event that was never committed to it.

If the order and the outbox record use separate transactions, a failure between them leaves a durable order with no durable notification. Awaiting both SaveChangesAsync calls does not close that gap.

The platform's PostgreSQL transaction enlister joins the outbox DbContext to the supplied DbTransaction. The intended boundary is one local database transaction covering the domain change and its event.

Our SQLite lab makes the difference explicit: the split path leaves orders=1 and outbox=0. The shared-transaction path rolls both back after an injected failure, then commits both in the successful case.

This is local atomic persistence. Publishing to RabbitMQ happens later, and replay still needs a stable identity. The lab does not claim to validate the platform's EF/PostgreSQL connection-enlistment setup.

## Interview answers

### 1. What failure window remains between two committed SaveChanges calls?

The domain change can commit while the outbox write never commits. There is then no durable event for a relay to recover.

### 2. Which transaction must own the outbox write?

The same local database transaction as the domain change. Cross-context EF enlistment also requires compatible connection/provider ownership; the caller-owned transaction remains caller-owned.

### 3. Does this make the later RabbitMQ publish atomic with the order?

No. The relay crosses another resource boundary. Transactional outbox records intent atomically, then an at-least-once dispatch/recovery policy handles publication.

## What this proves

SQLite local atomicity fixture. Card is an EF teaching fragment assuming both contexts share the compatible connection; the private platform delegates enlistment to its owner.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.Outbox.PostgreSql/DKH/Platform/Outbox/PostgreSql/Internal/PostgreSqlOutboxTransactionEnlister.cs`, lines 6-24. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
