# Allocation policy

## No public method is documented as zero-allocation

Every public method on `IAsyncEnumerableExtensions` validates its arguments
and hands off to a private core method that is either an `async` method
(`ForEachAsync`'s `ForEachActionCoreAsync`/`ForEachFuncCoreAsync`,
`IsEmptyAsync`'s `IsEmptyCoreAsync`, `NoneAsync`'s `NoneCoreAsync`) or an
async iterator (`ChunkAsync`'s `ChunkCoreAsync`, `DoAsync`'s `DoCoreAsync`,
`ScanAsync`'s `ScanCoreAsync`,
`DistinctUntilChangedAsync`/`DistinctUntilChangedByAsync`'s
`DistinctUntilChangedCoreAsync`, `SlidingWindowAsync`'s
`SlidingWindowCoreAsync`). An async iterator allocates its enumerator object
on the heap on every runtime, and an `async` method's state machine is boxed
onto the heap on every runtime once it awaits something that has not
completed yet. The one exception is `IsNullOrEmptyAsync`, which is not
`async`: for a `null` source it returns a cached completed task (no
allocation), and otherwise it returns `IsEmptyAsync`'s task. `ChunkAsync`
additionally allocates a `T[]` per chunk that grows like `Enumerable.Chunk`'s (from
four elements, or from `initialCapacity` on the overload that takes one, doubling,
capped at `maxChunkSize`; each growth and the final trim is an `Array.Resize`), and
`SlidingWindowAsync` grows one buffer the same way up to a
`T[windowSize]` circular buffer per enumeration, plus a fresh
`T[windowSize]` per yielded window (each window escapes to the consumer, so it
cannot be a view over the shared buffer) — those allocations are the methods'
purpose, not hot-path regressions to eliminate.

Given that, an opt-in `[NoAlloc]`/zero-byte-assertion test suite (the shape
`#242` originally asked for) would either assert something already false
by design, or exclude every method from the check — a check with nothing
left to check isn't worth the maintenance weight. This is the documented
"skip" outcome `#242` itself allows for: *"Skip on libraries where no
method is intended to be zero-alloc (snapshot doc explaining why instead
of half-implemented enforcement)."* This file is that snapshot.

## The Legacy package (`Wolfgang.Extensions.IAsyncEnumerable.Legacy`)

The same policy applies to `IAsyncEnumerableLegacyExtensions`. All 6 terminal
operators (`CountAsync`, `AnyAsync` × 2, `FirstAsync`, `FirstOrDefaultAsync`,
`ToListAsync`) compile to `async` state machines, and the package targets
only net462/netstandard2.0 — TFMs with none of the cached-task /
`IValueTaskSource` optimizations newer runtimes use — so none of them is
zero-alloc, by design. `ToListAsync` additionally allocates the returned
`List<T>`; that allocation is the method's purpose. Beyond the state machine
and the enumerator the source itself provides, there are no other
per-element allocations, and the eager-validation wrapper methods allocate
nothing on the happy path (validation happens before any state machine is
created).

## What's already in place instead

`[MemoryDiagnoser]` is enabled on every `BenchmarkDotNet` benchmark class
under `benchmarks/` (one class per operator family — see
`ChunkAsyncBenchmarks.cs`, `DistinctUntilChangedAsyncBenchmarks.cs`,
`DoAsyncBenchmarks.cs`, `EmptyCheckAsyncBenchmarks.cs`,
`ForEachAsyncBenchmarks.cs`, `NoneAsyncBenchmarks.cs`,
`ScanAsyncBenchmarks.cs`, `SlidingWindowAsyncBenchmarks.cs`). `benchmarks.yaml`
runs the full suite on every push to `main` that touches the main package
(`src/Wolfgang.Extensions.IAsyncEnumerable/**`), `benchmarks/**` or the
workflow file itself (and on a manual run), and publishes results to the
`gh-pages` trend chart, so a *regression* in bytes-allocated-per-call is
visible over time for every method of the main package, even without a hard
zero-byte gate.
That's the right level of enforcement here: catch "this got worse," don't
assert "this is exactly zero" for methods that were never meant to be.

## If a future method needs a real zero-alloc guarantee

If a future addition to this library is specifically designed to avoid
allocating (e.g. a pooled-buffer variant), document that method's
allocation contract in its XML doc `<remarks>` and add a targeted
`GC.GetAllocatedBytesForCurrentThread()` assertion scoped to that one
method — don't generalize it back to the whole public surface.
