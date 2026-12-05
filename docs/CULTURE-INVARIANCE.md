# Culture invariance

## This library has no culture-sensitive public surface

`IAsyncEnumerableExtensions` has zero call sites that depend on
`CultureInfo.CurrentCulture` — no `ToString()`, no string formatting, no
string comparison, no numeric parsing. Every one of the 17 public methods
(`ChunkAsync` × 3, `DistinctUntilChangedAsync`, `DistinctUntilChangedByAsync`,
`DoAsync` × 2, `ForEachAsync` × 2, `IsEmptyAsync`, `IsNullOrEmptyAsync`,
`NoneAsync` × 2, `ScanAsync`, `SlidingWindowAsync` × 3) operates on a generic `T`
purely structurally: enumerate the source, invoke a caller-supplied delegate
or comparer, batch into arrays, count. None of that touches culture. The
`DistinctUntilChanged*` methods compare with the caller's
`IEqualityComparer` or `EqualityComparer<T>.Default`; a culture-sensitive
comparison only happens if the caller passes a culture-sensitive comparer.

The same holds for the Legacy package's 6 methods on
`IAsyncEnumerableLegacyExtensions` (`CountAsync`, `AnyAsync` × 2,
`FirstAsync`, `FirstOrDefaultAsync`, `ToListAsync`): they perform no string
formatting or parsing at all. The only string in the package is
`FirstAsync`'s "Sequence contains no elements" exception message, a
culture-invariant literal.

## Allowlist of intentionally culture-sensitive methods

**None.** Every public method is culture-invariant by construction, not by
convention — there's no formatting/comparison logic to opt in or out of.

## How this is verified

Rather than leave that as an unverified claim,
`tests/Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit/CultureInvarianceTests.cs`
exercises all 17 public methods of the main package (every overload), and
`tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit/CultureInvarianceTests.cs`
the Legacy package's 6 (including `FirstAsync`'s exception message), under `tr-TR` (dotted/dotless I casing trap),
`de-DE` (decimal comma), `ar-SA` (RTL + Hindi-Arabic digit shapes), `ja-JP`
(full-width digits), and `zh-CN` (collation), asserting each produces the
identical result to the culture-invariant baseline. These tests exist to
catch a *future* regression — a contributor adding a culture-sensitive
operation without realizing it — not because today's implementation is at
risk (#240).

If a future method genuinely needs culture-aware behavior (e.g. a
formatting helper), add it to this allowlist with a one-line justification
and give it its own explicit culture-parameter tests rather than relying
on `CurrentCulture`.
