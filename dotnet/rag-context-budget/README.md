# One large hit hid two usable sources.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-context-budget/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
TakeWhile selected: 0
Skip oversized selected: small-a, small-b
Context budget used: 6/6
```

## What changes

Keep searching after an oversized candidate while accounting for the complete prompt budget.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

Greedy packing is not optimal evidence selection. Integer token fixtures do not estimate a model tokenizer; exact final serialization/tokenization is required in a provider integration.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Keep searching after an oversized candidate while accounting for the complete prompt budget.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-context-budget/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

Greedy packing is not optimal evidence selection. Integer token fixtures do not estimate a model tokenizer; exact final serialization/tokenization is required in a provider integration.

One oversized search result can hide every useful result behind it.

Suppose six context units remain and the ranked candidates cost eight, three, and three. A TakeWhile-based packer stops at the first candidate. It returns no context.

The .NET 11 example keeps looking after an oversized candidate. It selects the two smaller sources and stays inside the fixture budget. The difference is the meaning of stop versus skip, rather than a larger context window.

Reserve the fixed prompt and planned output allowance before packing. Account for source wrappers as well as source text. For a real model, tokenize the final serialized prompt with the matching tokenizer; summing independent string estimates can miss boundary effects.

Our integer token IDs are exact fixture costs, not a tokenizer approximation. Greedy packing also isn't optimal evidence selection. If the large document contains the only decisive passage, skipping it can be worse than extracting a smaller grounded span.
