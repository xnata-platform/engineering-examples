# The tenant filter ran after the damage.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-tenant-topk/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
Filter after top-2: 1 authorized hit
Filter before top-2: 2 authorized hits
Scoped context: a-policy, a-guide
```

## What changes

Scope candidate retrieval before top-k; recheck authorization at context emission.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

Exact local ranking fixture, not a guarantee of recall for ANN indexes; provider filter semantics and revocation still require testing.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Scope candidate retrieval before top-k; recheck authorization at context emission.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-tenant-topk/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

Exact local ranking fixture, not a guarantee of recall for ANN indexes; provider filter semantics and revocation still require testing.

A tenant filter can be present and still run too late.

In this .NET 11 lab, the global top-two results contain a beta document and one alpha document. Filtering afterward leaves alpha with one result, even though another relevant alpha document exists.

There are two boundaries here: which candidates the search is allowed to consider, and which evidence the application may pass to a model. Removing a forbidden hit at the end doesn't repair the missing authorized candidate.

The fix in the exact-search sample moves the trusted tenant predicate before ranking and Take. In a vector database, use its supported filtered-search path and test the provider's actual semantics. Recheck access before emitting context, especially when permissions can change during a request.

This fixture returns two authorized hits after the change. It doesn't establish recall guarantees for an approximate index.
