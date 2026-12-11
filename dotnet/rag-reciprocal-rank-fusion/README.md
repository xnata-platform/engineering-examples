# Adding the scores changed the wrong thing.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-reciprocal-rank-fusion/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
Raw scores: A; after rescaling: C
RRF winner: B
Repeated IDs within one list cannot cast extra votes.
```

## What changes

Fuse ranks from incompatible score scales, then evaluate the resulting ranking.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

No measured quality gain. RRF weights, k, candidate depth and relevance labels still need evaluation; this lab ignores query latency and provider ranking details.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Fuse ranks from incompatible score scales, then evaluate the resulting ranking.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-reciprocal-rank-fusion/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

No measured quality gain. RRF weights, k, candidate depth and relevance labels still need evaluation; this lab ignores query latency and provider ranking details.

Change the scale. Change the winner. Keep both original rankings identical.

That's the failure in this hybrid-retrieval lab. Lexical scores are around 100; vector scores are below one. Adding the raw numbers makes the lexical scale dominate. Rescale the lexical scores by 0.0001 and another document wins.

Reciprocal rank fusion combines positions instead. Each ranked list contributes 1 / (k + rank), using one-based ranks. In our fixture, document B appears near the top of both lists and wins the fused ranking regardless of that score rescaling.

The C# implementation removes duplicate IDs within each list so a repeated hit can't cast extra votes. It also uses an explicit tie-breaker for reproducible results.

Here k = 60 is a chosen setting. RRF isn't a promise of better answers: candidate depth, weights, and relevance labels still matter. Compare it with a baseline on queries your system actually needs to answer.
