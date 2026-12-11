# Retrieved text asked for a write operation.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-tool-policy/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
Registered-tool dispatcher accepts delete: True
Policy accepts delete: False; cross-tenant read: False
Same-tenant read accepted: True
```

## What changes

Treat model tool proposals as untrusted input; authorize the actual operation using server context.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

Deterministic policy fixture, not an attack-success benchmark. Per-resource authorization, confirmation, schemas, egress policy and transaction boundaries remain outside this coarse example.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Treat model tool proposals as untrusted input; authorize the actual operation using server context.

## Read the code

1. Start at `[1]` in [the annotated source](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-tool-policy/Program.cs), and identify the trusted inputs and fixed fixture data.
2. Compare the deliberately incorrect branch with the corrected branch. Follow each assertion: a failing assertion terminates the console app with a nonzero exit.
3. Change the adversarial input before extending the implementation. The post's interview question names a useful next design decision.

## Boundary of the repair

Deterministic policy fixture, not an attack-success benchmark. Per-resource authorization, confirmation, schemas, egress policy and transaction boundaries remain outside this coarse example.

A retrieved document asks the assistant to delete another document.

The tool exists. That tells the application almost nothing about whether this caller may execute it.

This deterministic .NET 11 lab feeds a fixed adversarial proposal into two dispatch rules. The name-only rule accepts DeleteDocument because it's registered. The policy rule rejects it using trusted server identity and the caller's read-only capability. A cross-tenant read is rejected too.

A prompt can ask a model to ignore instructions found in retrieved content. Enforcement still belongs at the tool boundary. Treat a proposed name, tenant, resource ID, and arguments as untrusted input; authorize the real operation immediately before use.

The example's coarse tenant/read-write switch is only one layer. Actual tools need resource checks, argument validation, and any required approval. The lab makes no model call and measures no attack-success rate.
