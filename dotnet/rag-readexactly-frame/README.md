# The stream read succeeded. Most of the source was missing.

.NET 11 teaching lab. Deliberately wrong expectation/path, corrected boundary, numbered code annotations and executable assertions. No production credentials or model API key.

## Run

Install .NET SDK 11.0.101 or a compatible 11.0 patch.

```sh
dotnet run --project dotnet/rag-readexactly-frame/Demo.csproj
```

## Problem and solution

A successful Stream.Read call is allowed to return fewer bytes than requested. Treating it as “read the whole source blob” can feed truncated or zero-padded content into an index.

Our repository-snapshot reader validates the Git blob header, allocates the declared bounded length, and uses ReadExactly before decoding. It also checks the framing delimiter and child-process completion.

The lab supplies a legal stream that returns at most two bytes per call. One Read fills only two of eleven bytes. ReadExactly collects the full frame, while a truncated input throws EndOfStreamException.

That makes corruption visible at ingestion instead of turning it into a mysterious retrieval-quality problem later.

ReadExactly is a framing tool, not an input-size policy. Validate the declared length before allocating; use cancellation/time limits for remote or untrusted producers. The lab is a small in-memory framing fixture, not a Git process integration test.

## Interview answers

### 1. Does one successful Read promise to fill the buffer?

No. A short positive read is valid. The caller must continue until the frame is complete or use ReadExactly for a known bounded length.

### 2. What should happen when the declared frame is truncated?

Reject the incomplete frame. ReadExactly throws EndOfStreamException if the stream ends before filling the destination.

### 3. Which checks belong before allocation and after the frame?

Validate length/type/header and enforce an allocation cap first. Then check protocol delimiters, decoding policy and producer completion; transport timeouts/cancellation are separate concerns.

## What this proves

Fragmented MemoryStream fixture. The single allocation on the card assumes an already validated length; the full platform reader also validates Git blob type, byte cap, delimiter and process exit.

A failed invariant exits nonzero. Wrong-path output is expected evidence, not a failed build. See [Program.cs](Program.cs) for the exact executable behavior.

## Source relationship

Adapted from a reviewed private platform mechanism, DKH.PlatformRagService@bca317ee4ba4, `DKH.PlatformRagService.Infrastructure/Snapshots/Snapshot.cs`, lines 76-100. The lab is standalone and does not depend on or reproduce the whole private implementation. Source presence is not production-deployment evidence. Public protocol/provider references are in [platform-async-labs.md](../platform-async-labs.md).

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata](https://www.linkedin.com/company/xnata/) for more runnable engineering cases.
