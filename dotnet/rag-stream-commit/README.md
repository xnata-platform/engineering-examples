# The rejected answer had already reached the user.

.NET 11 console lab. No API key, external model, vector store or network service is required. The source has numbered comments, a deliberately incorrect path, a corrected boundary and executable checks. Scores, vectors, token units and proposed responses are synthetic; this is not a model benchmark or a platform release.

## Run

Install a .NET 11 SDK and run from the repository root:

```sh
dotnet run --project dotnet/rag-stream-commit/Demo.csproj
```

Observed with SDK 11.0.101, warnings as errors:

```text
Rejected answer already emitted: 2 chunks
Verified-output path emitted: 0 chunks
Approved answer emitted: 2 chunks; buffer cap enforced.
```

## What changes

Separate provisional generation from the commit of verified output.

Follow the numbered comments and assertions in [Program.cs](Program.cs). An invariant failure exits nonzero. The deliberately incorrect result is expected fixture behavior, not an intentionally failing build.

## Limits and follow-up

Fixed async frames model an output-commit boundary, not a real provider protocol. Buffering adds latency and needs a cap. A streaming UI can choose provisional output, but it cannot promise that already-emitted text was validated.

The broader ten-lab sequence and commands are in [rag-labs.md](../rag-labs.md).

## Walkthrough

Separate provisional generation from the commit of verified output.

The final evidence check rejects the answer. The user has already read it.

This .NET 11 lab emits two text chunks and then a terminal frame with failed validation. A consumer that forwards each chunk immediately has already crossed its output boundary. Clearing a buffer afterward can't recall what was sent.

For a verified-output contract, the repaired path keeps the text private until the stream has ended with a successful server-side validation result. The rejected fixture emits zero chunks; the approved fixture emits both. A buffer cap also rejects oversized output.

That decision costs time to first visible text and memory. A product can choose provisional streaming instead, but it should describe that contract honestly. Final-only validation doesn't make every earlier delta verified.

The frames are deterministic fixtures, not a provider response. A real adapter must handle truncation, cancellation, missing terminal events, and evidence checks outside model-authored text.

Interview question: what would you allow to stream early, and which content would you hold until validation finishes?

Fixed async frames model an output-commit boundary, not a real provider protocol. Buffering adds latency and needs a cap. A streaming UI can choose provisional output, but it cannot promise that already-emitted text was validated.

Run `dotnet run --project dotnet/rag-stream-commit/Demo.csproj` in the [public repository](https://github.com/xnata-platform/engineering-examples/tree/main/dotnet/rag-stream-commit). Follow numbered comments in Program.cs; it checks rejected, approved and oversized streams.
