# Two successful commands can still make one broken operation.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/rag-session-operation-gate/Demo.csproj
```

## Problem and solution

Putting a lock around each small resource call can leave the operation that depends on those calls exposed.

Our read-only RAG EvidenceIndex serializes access to its shared SQLite session around the complete lookup. It also coordinates disposal with that same gate. The protected scope follows the resource's operation, not the shortest line of code.

The public lab uses a mutating counter to make interleaving visible: two read-then-write operations both succeed, but a forced stale read leaves the value at one. A gate around each complete synchronous operation produces two.

That counter is an analogy for operation scope, not a claim that our read-only evidence index updates counters or has this lost-update defect.

Use one owner for a shared session, or independently owned connections with the appropriate transaction design. A process-local lock cannot protect writes from another process, and a synchronous lock must not be stretched across await.

## Interview answers

### 1. Why can successful individual commands still lose an operation?

The invariant spans multiple commands. Another operation can run between the read and the write, making a previously read value stale even when every command succeeds.

### 2. What scope should own a shared session?

The full synchronous operation whose commands/readers depend on the session, including coordinated disposal. For asynchronous work use an async-compatible owner and do not hold a synchronous lock across await.

### 3. Does a process-local lock coordinate other connections or processes?

No. Database transactions, atomic statements or another appropriate cross-process mechanism must enforce multi-writer invariants. The source RAG index is read-only; the counter is a teaching analogy.

## What this proves

Actual SQLite counter fixture illustrates operation scope. EvidenceIndex is read-only; no counter, write bug or production incident is attributed to it.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.PlatformRagService@bca317ee4ba4, `DKH.PlatformRagService.Infrastructure/Storage/EvidenceIndex.cs`, lines 10-18,39-42,87-94. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
