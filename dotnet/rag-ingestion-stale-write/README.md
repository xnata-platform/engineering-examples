# The slower indexer restored the old document.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-ingestion-stale-write/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
Last-completer revision: 7
Version-guarded revision: 8
Same-revision redelivery preserved the indexed value.
```

## What changes

Commit a newer document generation conditionally; worker completion order is not document order.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

ConcurrentDictionary is only the local atomicity boundary. A remote store needs a real conditional write/manifest. Deletions, atomic multi-chunk replacement and same-version conflicts need explicit handling.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Commit a newer document generation conditionally; worker completion order is not document order.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-ingestion-stale-write/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

ConcurrentDictionary is only the local atomicity boundary. A remote store needs a real conditional write/manifest. Deletions, atomic multi-chunk replacement and same-version conflicts need explicit handling.

The newer document finished indexing first. The older worker then put the old content back.

This .NET 11 lab forces that interleaving with a completion signal rather than sleeps. Revision eight is committed, then the revision-seven worker resumes. An unconditional assignment ends at seven.

The corrected local example compares and replaces atomically with ConcurrentDictionary.AddOrUpdate. The older generation is rejected. Its delegate stays free of side effects because the dictionary may invoke it more than once.

That atomicity ends at the dictionary boundary. A remote index client that reads the revision and then sends an unconditional upsert still has a race. Use a real conditional-write contract, or publish immutable chunk generations behind an atomic manifest pointer.

Deletion needs a version too, or an old retry can resurrect a removed document. Conflicting content with the same revision is an ingestion error that should be surfaced separately.
