# The answer survived a permission change.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-cache-policy-version/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
Tenant/query cache hit after revocation: True
Access-version cache hit after revocation: False
Different principal and corpus revision also miss.
```

## What changes

An answer-cache identity includes current authorization and generation dependencies.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

Correctness depends on trustworthy, non-reused server revisions and read-time authorization. This lab models key equality only; it does not implement distributed revocation or eviction.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

An answer-cache identity includes current authorization and generation dependencies.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-cache-policy-version/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

Correctness depends on trustworthy, non-reused server revisions and read-time authorization. This lab models key equality only; it does not implement distributed revocation or eviction.

A permission change can leave a perfectly healthy answer cache serving the wrong evidence.

In this lab, one user loses access while the tenant, question, and corpus stay unchanged. A tenant/query key still finds the answer built under the old policy.

The corrected .NET 11 key includes the principal and current authorization revision, alongside corpus, prompt, and model revisions. After policy revision four becomes five, the old answer no longer matches. A different user or corpus revision also misses.

The difficult part is making those revisions trustworthy. A value copied from a stale session won't invalidate anything. Read the current server-owned access state, and recheck source access before serving an answer when the policy requires it.

Key design also doesn't remove old entries or solve distributed revocation. Retention and invalidation need their own implementation. The sample isolates key equality so those dependencies stay visible.
