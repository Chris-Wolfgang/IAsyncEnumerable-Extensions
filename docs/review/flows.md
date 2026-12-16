# Review flow map — IAsyncEnumerable-Extensions

The thorough code review (`claude-sessions/standards/code-review.md`) uses this map. A **file pass** reads every file. A **flow pass** traces each flow below end to end, through every file it crosses, and checks the invariants listed against it. When a reviewer finds a flow that is missing, they add it here in the ledger PR.

The repository ships two packages: `Wolfgang.Extensions.IAsyncEnumerable` (operators and terminal helpers, `net462;netstandard2.0;net8.0;net10.0;net11.0`) and `Wolfgang.Extensions.IAsyncEnumerable.Legacy` (LINQ-style terminal operators for `net462;netstandard2.0`, where `System.Linq.AsyncEnumerable` is not in the box). The public methods are grouped into flows by family, not one flow per method.

## Areas

A file belongs to the first area whose pattern it matches.

| # | Area | Paths | Files | Lines (approx.) |
|---|---|---|---|---|
| 1 | library | `src/`, `tests/`, `benchmarks/`, `examples/`, `samples/` | 93 | 11.2k |
| 2 | docs | `docs/`, `docfx_project/`, `changelog/`, `assets/`, root `*.md`, `LICENSE` | 51 | 4.1k |
| 3 | ci-build | `.github/`, `scripts/`, `.githooks/`, `.config/`, and the root build and config files (`Directory.Build.*`, `.editorconfig`, `.globalconfig`, `BannedSymbols.txt`, `global.json`, `*.slnx`, `*.slnx.DotSettings`, `coverlet.runsettings`, `compat-suppressions.txt`, `.gitleaks.toml`, `.gitattributes`, `.gitignore`, `.template-version`) | 74 | 15.3k |

## Invariants

| Id | Name | Meaning |
|---|---|---|
| I1 | eager-validation | A null `source` / delegate or an out-of-range size (`maxChunkSize`, `windowSize`, `initialCapacity`) throws at the call, not on the first `MoveNextAsync` or at `await` time. Null is tolerated only where documented (`IsNullOrEmptyAsync` returns `true` for a null source). |
| I2 | cancel | The token is checked before the first `MoveNextAsync` and between items. Iterators take it through `[EnumeratorCancellation]`, so a token passed to `WithCancellation` reaches them. Cancellation surfaces as `OperationCanceledException` through the returned task or enumerator. |
| I3 | dispose | The source enumerator is disposed (`await using`) on every path: completion, early exit (`IsEmptyAsync`, `NoneAsync`, `AnyAsync`, `FirstAsync`), cancellation, and an exception thrown by a caller delegate (`action`, `predicate`, `accumulator`, `keySelector`). |
| I4 | lazy-single-pass | Operators are deferred until enumerated, enumerate the source at most once, and terminal operators stop as soon as the answer is known. A delegate runs exactly once per item, in source order. |
| I5 | buffer-contract | `ChunkAsync` yields `ICollection<T>` chunks of at most `maxChunkSize`, the last one possibly shorter (ADR 0003). `SlidingWindowAsync` yields `IReadOnlyList<T>` windows of exactly `windowSize`, oldest first, advancing one item at a time (ADR 0006). A chunk or window already yielded is not changed by later iteration. `initialCapacity` changes allocation only, never the output. |
| I6 | async-hygiene | Every await uses `ConfigureAwait(false)`; no sync-over-async (`BannedSymbols.txt`, ADR 0004). The two `DoAsync` overloads (sync and async action) behave the same apart from awaiting (ADR 0002). |
| I7 | allocation | Allocation stays within `docs/ALLOCATION-POLICY.md`; fast paths such as the null-source branch of `IsNullOrEmptyAsync` (cached `Task<bool>`) do not allocate on any target. |
| I8 | tfm-parity | Behaviour is the same on every target framework, OS and culture (`docs/CULTURE-INVARIANCE.md`). The Legacy operators match LINQ semantics (empty source, `FirstAsync` on empty, predicate overloads). `IsAotCompatible` / `IsTrimmable` are truthful. |
| I9 | api-stability | Every public-surface change is tracked in the `PublicAPI.*.txt` files, passes package validation against the baseline (`PackageValidationBaselineVersion`, `compat-suppressions.txt`), and keeps the overload rules (RS0026 / RS0027). The main package keeps AssemblyVersion pinned at 1.0.0.0 (ADR 0001); the Legacy package follows ADR 0005 (TFM scope, `ValueTask` returns, derived AssemblyVersion). |
| I10 | fail-closed | A CI or release gate that cannot evaluate fails instead of passing. Coverage, mutation, benchmark, shadow and differential gates read real results. |

## Flows

| Id | Flow | Path | Invariants |
|---|---|---|---|
| F1 | Buffering operators | `ChunkAsync` (three overloads: default, token, `initialCapacity`) and `SlidingWindowAsync` (same three) in `IAsyncEnumerableExtensions` → argument checks → private iterator → `MoveNextAsync` loop → yielded `ICollection<T>` / `IReadOnlyList<T>` | I1 I2 I3 I4 I5 I7 |
| F2 | Stream-shaping operators | `DistinctUntilChangedAsync` / `DistinctUntilChangedByAsync` (optional `IEqualityComparer`, default comparer when null), `ScanAsync` (seed + `accumulator`), `DoAsync` (sync and `Func<T, Task>` action) → private iterators → caller enumeration | I1 I2 I3 I4 I6 |
| F3 | Terminal helpers | `ForEachAsync` (sync and async action), `IsEmptyAsync`, `IsNullOrEmptyAsync`, `NoneAsync` (with and without predicate) → core `async` methods → returned `Task` / `Task<bool>` | I1 I2 I3 I4 I6 I7 |
| F4 | Legacy terminal operators | `IAsyncEnumerableLegacyExtensions.CountAsync` / `AnyAsync` (with and without predicate) / `FirstAsync` / `FirstOrDefaultAsync` / `ToListAsync` → `*CoreAsync` → `ValueTask` result, on `net462` / `netstandard2.0` with `Microsoft.Bcl.AsyncInterfaces` | I1 I2 I3 I4 I8 I9 |
| F5 | Doc examples and docs site | XML `<example>` blocks and README → `Tests.DocExamples` (`DocExampleSource` / `DocExampleCompiler`) → `examples/*` → `docfx_project/` → `docfx.yaml` → `Validate-DocsDeploy.ps1` | I8 I10 |
| F6 | Packaging and release | `Directory.Build.props` / `.targets` → pack both packages → PublicAPI analyzers → package validation baseline (`Check-ApiCompatibility.ps1`) → SourceLink (`sourcelink.yaml`, `sourcelink-verify.yaml`) → `reproducible-build.yaml` → `sbom.yaml` / `third-party-notices.ps1` → `release.yaml` | I8 I9 I10 |
| F7 | CI gates | `pr.yaml` stages and `build-pr.ps1` (`coverlet.runsettings`, `tfm-parity.ps1`, `normalize-trx.py`) → `stryker.yaml`, `fuzz.yaml`, `concurrency.yaml`, `aot-smoke.yaml` / `aot-smoke-legacy.yaml` (`tests/AotSmoke`), `benchmarks.yaml` / `pr-benchmarks.yaml` (`compare-pr-benchmarks.py`), `cross-platform-differential.yaml`, `shadow.yaml` (`samples/ShadowWorkloads` vs `docs/shadow-baseline.json`), `protected-files.yaml`, security scans (`codeql`, `semgrep`, `scorecard`, `actions-audit`, `license-audit`, `security-alerts`) | I10 I8 I2 I5 |
| F8 | Repository tooling | `scripts/Setup-*.ps1`, `Fix-BranchRuleset.ps1`, `pin-actions.ps1`, `restack.ps1`, `upgrade.ps1`, `changelog.ps1`, `format.ps1`, `security-alerts.ps1`, `.githooks/` | I10 |
