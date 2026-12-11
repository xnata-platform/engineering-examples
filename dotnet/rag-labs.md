# .NET 11 RAG / AI failure labs

Ten deterministic C# exercises for the XNata engineering series. These isolate retrieval and application failure boundaries without calling an LLM, embedding API or vector database. All ten target net11.0; most mechanisms predate .NET 11. Install a .NET 11 SDK, clone this repository, then use a sample README's dotnet run command. No credentials or paid service is needed.

| Day | Lab | Transferable lesson |
| --- | --- | --- |
| 1 | [The tenant filter ran after the damage.](rag-tenant-topk/) | Scope candidate retrieval before top-k; recheck authorization at context emission. |
| 2 | [Same dimensions. Different embedding spaces.](rag-embedding-space/) | Version the embedding space, not just the vector length. |
| 3 | [Adding the scores changed the wrong thing.](rag-reciprocal-rank-fusion/) | Fuse ranks from incompatible score scales, then evaluate the resulting ranking. |
| 4 | [One large hit hid two usable sources.](rag-context-budget/) | Keep searching after an oversized candidate while accounting for the complete prompt budget. |
| 5 | [The citation existed. The quote did not.](rag-citation-evidence/) | Bind citations to an actual retrieved revision and a nonempty quote; assess claim support separately. |
| 6 | [Retrieved text asked for a write operation.](rag-tool-policy/) | Treat model tool proposals as untrusted input; authorize the actual operation using server context. |
| 7 | [The answer survived a permission change.](rag-cache-policy-version/) | An answer-cache identity includes current authorization and generation dependencies. |
| 8 | [The slower indexer restored the old document.](rag-ingestion-stale-write/) | Commit a newer document generation conditionally; worker completion order is not document order. |
| 9 | [The rejected answer had already reached the user.](rag-stream-commit/) | Separate provisional generation from the commit of verified output. |
| 10 | [The dashboard said 99%. A query still failed.](rag-evaluation-denominator/) | Specify the unit, cutoff and aggregation of a retrieval metric; inspect hard-query slices. |

Each program has numbered code comments, expected output and executable assertions. Read the limits next to each solution before applying the local repair to a distributed service. The examples do not claim deployed XNata AI features or measured model quality.

Follow [Denis Kharchenko](https://www.linkedin.com/in/denis-kharchenko-dotnet-golang-ai/) and [XNata Platform](https://www.linkedin.com/company/xnata/) for the series and discussions.
