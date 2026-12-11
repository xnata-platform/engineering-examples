# XNata Engineering Examples

Small runnable examples from [XNata engineering posts](https://www.linkedin.com/company/xnata/).

| Example | Runtime | What it demonstrates |
| --- | --- | --- |
| [The timed-out save](dotnet/task-wait-timeout/) | .NET 10 | A caller's wait can time out while the original task is still running. |
| [Shipping quote approval](dotnet/shipping-quote-approval/) | .NET 10 | An expired quote and an unapproved replacement both stop a booking. |
| [Storefront page cache version](dotnet/storefront-cache-version/) | .NET 10 | A theme edit can change the cache key while the storefront request stays identical. |
| [Non-nullable Name. Missing JSON still gets through.](dotnet/json-constructor-contract/) | .NET 10 | Specify required presence and nullability independently for a constructor-based JSON contract. |
| [The span changed. The list did not.](dotnet/list-span-reallocation/) | .NET 10 | Keep structural list changes outside a borrowed span’s lifetime. |
| [The child task changed the parent’s tenant.](dotnet/asynclocal-mutable-state/) | .NET 10 | Use immutable ambient values and replace bindings when entering a child context. |
| [A record copy changed the original basket.](dotnet/record-shared-list/) | .NET 10 | Match copy depth to the mutable state owned by each record. |
| [One lock object. Two threads can enter.](dotnet/lock-static-type/) | .NET 10 | Preserve the synchronization primitive and its static type across helper boundaries. |
| [WithCancellation needs a path into the iterator.](dotnet/iterator-cancellation/) | .NET 10 | Wire the enumeration token into the iterator and observe it in the body. |
| [The same object returns two different labels.](dotnet/extension-static-binding/) | .NET 10 | Use interface members for behavior that belongs to a polymorphic contract. |
| [The operation took minus 270 seconds.](dotnet/elapsed-time-clock/) | .NET 10 | Choose UTC instants for shared dates and monotonic timestamps for local elapsed intervals. |
| [Three spellings. How many HashSet entries?](dotnet/collection-expression-comparer/) | .NET 11 | Preserve comparer semantics when adopting collection expression arguments. |
| [A new result case should reach every switch.](dotnet/union-result-cases/) | .NET 11 | Keep explicit result-case handling where a new outcome needs a deliberate decision. |
| [The loop finished. One result was never observed.](dotnet/wheneach-inner-faults/) | .NET 10 | Observe the yielded tasks and put exception handling at the scope required by the consumer’s failure policy. |
| [Cancellation turned into SemaphoreFullException.](dotnet/semaphore-canceled-release/) | .NET 10 | Pair release with successful acquisition and preserve the original wait failure. |
| [The task completed before its state was ready.](dotnet/tcs-state-publication/) | .NET 10 | Publish required state before completing a task, and make the reentrancy policy explicit. |
| [That ValueTask belonged to an earlier operation.](dotnet/valuetask-source-reuse/) | .NET 10 | Consume a ValueTask according to its contract and materialize one shared Task when repeated observation is required. |
| [Quantity was 3. The API read Units as 0.](dotnet/json-unmapped-contract/) | .NET 10 | Choose an explicit unknown-member policy and test schema drift independently of successful JSON parsing. |
| [The value came back. The stale update succeeded.](dotnet/dictionary-aba-records/) | .NET 10 | Include a non-reused revision when comparison must detect intervening state transitions. |
| [The method returned. Its reader was already disposed.](dotnet/deferred-reader-lifetime/) | .NET 10 | Keep resource ownership inside the iterator that consumes the resource, and dispose the enumerator. |
| [Four index lookups. Ten iterator yields.](dotnet/extension-indexer-cost/) | .NET 11 | Review the underlying access complexity when extension syntax makes a lazy sequence look indexable. |
| [A closed root still had an external descendant.](dotnet/closed-descendant-boundary/) | .NET 11 | Choose closed and sealed at the level of the hierarchy whose extension policy you need to control. |
| [The batch was rejected after its first write.](dotnet/labeled-continue-partial-batch/) | .NET 11 | Separate the decision to accept a batch from committing its effects. |
| [The tenant filter ran after the damage.](dotnet/rag-tenant-topk/) | .NET 11 | Scope candidate retrieval before top-k; recheck authorization at context emission. |
| [Same dimensions. Different embedding spaces.](dotnet/rag-embedding-space/) | .NET 11 | Version the embedding space, not just the vector length. |
| [Adding the scores changed the wrong thing.](dotnet/rag-reciprocal-rank-fusion/) | .NET 11 | Fuse ranks from incompatible score scales, then evaluate the resulting ranking. |
| [One large hit hid two usable sources.](dotnet/rag-context-budget/) | .NET 11 | Keep searching after an oversized candidate while accounting for the complete prompt budget. |
| [The citation existed. The quote did not.](dotnet/rag-citation-evidence/) | .NET 11 | Bind citations to an actual retrieved revision and a nonempty quote; assess claim support separately. |
| [Retrieved text asked for a write operation.](dotnet/rag-tool-policy/) | .NET 11 | Treat model tool proposals as untrusted input; authorize the actual operation using server context. |
| [The answer survived a permission change.](dotnet/rag-cache-policy-version/) | .NET 11 | An answer-cache identity includes current authorization and generation dependencies. |
| [The slower indexer restored the old document.](dotnet/rag-ingestion-stale-write/) | .NET 11 | Commit a newer document generation conditionally; worker completion order is not document order. |
| [The rejected answer had already reached the user.](dotnet/rag-stream-commit/) | .NET 11 | Separate provisional generation from the commit of verified output. |
| [The dashboard said 99%. A query still failed.](dotnet/rag-evaluation-denominator/) | .NET 11 | Specify the unit, cutoff and aggregation of a retrieval metric; inspect hard-query slices. |

The [ten-day RAG / AI lab index](dotnet/rag-labs.md) explains the local-fixture scope and links all solutions.
