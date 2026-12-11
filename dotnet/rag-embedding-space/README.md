# Same dimensions. Different embedding spaces.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-embedding-space/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
Length-only winner: stale
Compatible-space winner: current
Mismatched dimensions and zero vectors rejected.
```

## What changes

Version the embedding space, not just the vector length.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

Synthetic vectors expose a missing compatibility check. They do not measure an embedding model or make metadata trustworthy; ingestion must bind metadata to its actual producer.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Version the embedding space, not just the vector length.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-embedding-space/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

Synthetic vectors expose a missing compatibility check. They do not measure an embedding model or make metadata trustworthy; ingestion must bind metadata to its actual producer.

The vector lengths match. The retrieval result can still be meaningless.

Our .NET 11 fixture has two embedding-space revisions with the same dimension count. Comparing everything together puts a stale vector first. The cosine calculation succeeds; it has no knowledge of which model produced its inputs.

A dimension check protects the shape of the operation. A space identifier protects its meaning. Bind that identifier to the actual model revision, dimensions, and relevant preprocessing choices at ingestion and query time.

The corrected example filters incompatible space metadata before computing similarity. It also rejects zero vectors and mismatched dimensions. The winner changes from stale to current in these synthetic inputs.

Don't read that as a model-quality benchmark. A real migration needs compatible queries and document vectors throughout the rollout, often with separate generations and a controlled switch.
