# The dashboard said 99%. A query still failed.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-evaluation-denominator/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
Micro recall@100: 99.01 %
Macro recall@100: 50.00 %
Hard-query recall@100: 0.00 %
```

## What changes

Specify the unit, cutoff and aggregation of a retrieval metric; inspect hard-query slices.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

Hand-labeled fixtures illustrate metric aggregation only, not model quality. Unlabeled/no-answer queries, relevance incompleteness and answer groundedness require separate evaluation policies.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Specify the unit, cutoff and aggregation of a retrieval metric; inspect hard-query slices.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-evaluation-denominator/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

Hand-labeled fixtures illustrate metric aggregation only, not model quality. Unlabeled/no-answer queries, relevance incompleteness and answer groundedness require separate evaluation policies.

The retrieval dashboard shows 99.01%. One of two queries retrieves none of its relevant evidence.

Both numbers are correct in this .NET 11 fixture. At a cutoff of 100, the broad query finds all 100 relevant documents. The hard query misses its single relevant document.

Micro recall pools the counts: 100 / 101. Macro recall averages the query-level recalls: (1 + 0) / 2. The first weights the broad query heavily; the second gives each labeled query equal weight.

Name the cutoff, counting unit, and aggregation before treating a metric as a release gate. The sample counts duplicate document IDs once and reports the hard-query slice explicitly. Neither aggregate replaces that slice.

No-answer queries need a declared abstention metric rather than division by zero. Generated answer correctness and groundedness also require their own evaluation; retrieval recall cannot establish them.
