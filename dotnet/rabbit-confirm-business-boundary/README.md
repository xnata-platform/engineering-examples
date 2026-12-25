# The publish succeeded. The order is still waiting.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

Run all thirteen, including this broker case, using `python3 dotnet/run-platform-labs.py --broker` from the repository root. Requires Docker; the harness creates a disposable loopback-only broker and removes its own container.

## Problem and solution

Returning “order completed” after awaiting a confirmed publish moves the API's promise ahead of the work.

The broker has accepted the message. The handler may not have started, and its database transaction may still fail later.

We made this boundary visible in a runnable lab: after the publisher confirm, the queue contains one message and completed orders remains zero. Only the explicit handler step changes the fixture's business state.

The platform publisher's contract calls out this distinction. A consumer ack is another separate step, normally after the handler's durable local commit.

For a queued workflow, return an accepted operation ID. If callers need completion, expose a correlated result or status transition whose owner can prove that completion. This lab's counter is deliberately in memory; it does not simulate a durable order service.

## Interview answers

### 1. What has completed when BasicPublishAsync returns?

With this lab's tracked confirmations, the publisher observes broker acceptance. The queued message exists while the local business counter is still zero.

### 2. Where should a manual consumer ack sit?

After the durable local business operation succeeds. A crash between that commit and ack still allows redelivery; consumer idempotency remains necessary.

### 3. How should an API expose asynchronous completion?

Use an accepted operation/correlation ID and a status/result owned by the business workflow. Do not derive completed status solely from the publisher task.

## What this proves

The card uses named teaching workflow methods and statuses; runnable lab uses real publish/get/ack and a clearly local counter. No durable completion implementation is claimed.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.RabbitMq/DKH/Platform/RabbitMq/BaseRabbitPublisher.cs`, lines 105-114. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
