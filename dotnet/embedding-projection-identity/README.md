# The description stayed the same. The search payload changed.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/embedding-projection-identity/Demo.csproj
```

## Problem and solution

Skipping unchanged embedding text can accidentally skip a changed search projection.

The vector may still describe the product correctly while its payload carries an old availability, category, or price. Filtering and displayed metadata then use stale data even though the text hash matches.

Our bulk processor compares a projection hash as part of its existing-point identity, alongside the text identity. A metadata-only change can therefore require updating the indexed point.

The lab holds the description constant and changes availability. The text-only check skips it; the projection-aware check notices the change. A stable, explicit serialization makes unchanged projection inputs produce the same digest.

Choose the fields that actually affect the indexed projection and version that schema. This example proves change detection. It does not solve concurrent index writes, prove freshness at query time, or authorize access to a product.

## Interview answers

### 1. Which changes can a text hash miss?

Any payload change outside the embedded text, such as filter fields or displayed price/availability.

### 2. What must a projection hash include?

The canonical representation of the relevant indexed fields and a projection schema version. Field order, units and normalization are part of that representation.

### 3. Does a digest prevent an older worker from overwriting a newer point?

No. Hashing detects different identities; ordering or conditional-write mechanisms must handle concurrent stale writers. This is separate from model-space compatibility and freshness.

## What this proves

Separate synthetic projection schema with deterministic JSON fields and integer minor units. No cryptanalysis, signing or access-control claim; digest used only as a change detector.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.EmbeddingWorker@82281e88b685, `DKH.EmbeddingWorker/Application/Services/BulkEmbeddingProcessor.cs`, lines 67-88,111-126. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
