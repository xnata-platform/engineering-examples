# The fast handler acknowledged the unfinished handler.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

Run all thirteen, including this broker case, using `python3 dotnet/run-platform-labs.py --broker` from the repository root. Requires Docker; the harness creates a disposable loopback-only broker and removes its own container.

## Problem and solution

With parallel handlers, finishing the highest delivery tag does not mean every earlier delivery has finished.

BasicAckAsync(tag, multiple:true) acknowledges outstanding deliveries up to that tag on the channel. If delivery 12 finishes before delivery 11, the cumulative ack can remove 11's chance of redelivery too.

Our consumer acknowledges individual deliveries with multiple:false. The lab makes the ordering controllable using two BasicGet calls: acknowledge only the second, then close the worker channel while the first is unfinished.

With multiple=true, the first message is gone from the outstanding set. With multiple=false, it returns to the queue.

Individual acknowledgements are a useful default for independent handlers. Batching needs a coordinator that advances only across a contiguous set of completed delivery tags. Sending ack on a different channel is invalid too.

## Interview answers

### 1. Which outstanding deliveries does multiple=true acknowledge?

On that channel, all outstanding delivery tags up to and including the supplied tag. Completion order does not change that scope.

### 2. What happens if the earlier handler crashes afterward?

Its work may be incomplete but already acknowledged. Closing the channel cannot requeue a delivery already removed from the outstanding set.

### 3. What would make cumulative acknowledgements safe?

Track completion and acknowledge only a contiguous completed prefix on the original channel. The lab's simpler fix acknowledges each completed delivery separately.

## What this proves

Real broker with BasicGet controlling the order. This is an acknowledgement recovery test, not an actual parallel-consumer throughput measurement.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.Platform@6556bd9d16b6, `src/Messaging/DKH.Platform.RabbitMq/DKH/Platform/RabbitMq/RabbitConsumer.cs`, lines 309-318. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
