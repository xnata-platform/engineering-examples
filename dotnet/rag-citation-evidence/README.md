# The citation existed. The quote did not.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-citation-evidence/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
ID-only accepts fabricated quote: True
Evidence check accepts it: False
Exact quote accepted: True; stale revision: False
```

## What changes

Bind citations to an actual retrieved revision and a nonempty quote; assess claim support separately.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

Verbatim substring membership is a deliberately limited provenance gate, not semantic entailment, medical/legal advice validation, or a complete hallucination detector.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Bind citations to an actual retrieved revision and a nonempty quote; assess claim support separately.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-citation-evidence/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

Verbatim substring membership is a deliberately limited provenance gate, not semantic entailment, medical/legal advice validation, or a complete hallucination detector.

The citation points to a real document. The quoted sentence is invented.

An ID-only validator accepts that answer in this .NET 11 lab. The retrieved guide says approval is required; the fabricated quote says it's optional. The document ID is correct in both cases.

The first repair is provenance: require a nonempty quote from the actual authorized revision supplied as evidence. The sample rejects the fabricated quote, a stale revision, and an empty string, while accepting the exact retrieved wording.

That still leaves a harder problem. An answer can attach a genuine quote to a conclusion the quote doesn't support. Substring membership proves that text occurs in the source. It doesn't prove entailment, completeness, or that a policy exception was considered.

Keep provenance validation and claim-support evaluation separate. A green citation check shouldn't silently become a green answer-quality score.
