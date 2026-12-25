# Three documents. Two vectors. Zip quietly accepts it.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/embedding-cardinality-guard/Demo.csproj
```

## Problem and solution

Zip stops at the shorter sequence. That is convenient for iteration and dangerous as an implicit validation policy for embedding writes.

With three pending documents and two returned vectors, the teaching variant produces two pairs without an exception. A caller can report a completed batch while leaving one document unindexed.

Our bulk embedding processor checks result count against pending count before assembling and upserting the points. Its source test asserts that a mismatch never reaches UpsertBatchAsync.

The runnable lab checks short and oversized responses, then a valid response. The guarded mismatch performs zero fixture writes; the valid batch accepts all three.

Count equality is only one invariant. The adapter must also preserve input/result correspondence or map explicit indices, and validate dimensions and finite values. A count guard cannot detect a shuffled response of the right length.

## Interview answers

### 1. Why does Zip fail to reveal the missing vector?

Zip enumerates pairs only while both sequences have elements. It does not require equal cardinality.

### 2. Where must the count guard run?

Before the first external write or visible partial commit. The processor's batch-level guard rejects mismatches before its upsert call.

### 3. Can equal counts prove positional correspondence?

No. Equal length permits a permutation. A provider adapter must guarantee ordered results or map explicit result indices to inputs, plus validate the remaining vector contract.

## What this proves

Synthetic vectors and in-memory write counter; source test independently forbids UpsertBatchAsync on count mismatch. This does not test a real embedding provider or vector database.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.EmbeddingWorker@82281e88b685, `DKH.EmbeddingWorker/Application/Services/BulkEmbeddingProcessor.cs`, lines 89-126. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
