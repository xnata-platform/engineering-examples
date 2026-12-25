# RabbitMQ confirmed a message that had nowhere to go.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

Run all thirteen, including this broker case, using `python3 dotnet/run-platform-labs.py --broker` from the repository root. Requires Docker; the harness creates a disposable loopback-only broker and removes its own container.

## Problem and solution

A publish can receive a broker confirmation even when no queue matches its routing key. With mandatory=false, that unroutable message can be discarded.

The failure is in the success condition: “the broker confirmed it” is being treated as “it reached a queue.”

Our platform's confirmed-publish path combines confirmation tracking with mandatory=true. The public lab sends to an unbound exchange twice. The first call completes; the second surfaces a returned publish.

The fix belongs at the publisher boundary. Observe the returned/nacked outcome before marking durable outbox work as delivered. Preserve the same message ID if an ambiguous failure requires replay.

This checks routing at publish time. Broker restart durability and successful business processing need their own guarantees.

## Interview answers

### 1. Why can mandatory=false still receive a confirm?

Confirmations report broker acceptance. An unroutable nonmandatory message can still be acknowledged by the broker.

### 2. Which two publisher settings make a missing route fail?

Enable publisher confirmations AND client confirmation tracking, then publish with mandatory=true and await the publish result. The lab catches only a PublishException marked IsReturn.

### 3. Does a successful confirm mean the order was processed?

No. Consumer execution is a later boundary. A positive routing result also does not establish quorum/disk behavior for every possible queue configuration.

## What this proves

Real RabbitMQ lab; an unbound direct exchange. No network-partition, broker-restart or queue-durability claim.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.RabbitMq/DKH/Platform/RabbitMq/BaseRabbitPublisher.cs`, lines 105-158. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
