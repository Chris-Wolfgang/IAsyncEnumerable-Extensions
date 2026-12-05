# Wolfgang.Extensions.IAsyncEnumerable

A collection of extension methods for `IAsyncEnumerable<T>` in .NET — chunking, side-effect projection, eager iteration, and emptiness / quantifier predicates. Built async-first with strict analyzer enforcement and multi-TFM packaging.

[![NuGet](https://img.shields.io/nuget/v/Wolfgang.Extensions.IAsyncEnumerable.svg?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Wolfgang.Extensions.IAsyncEnumerable)
[![NuGet downloads](https://img.shields.io/nuget/dt/Wolfgang.Extensions.IAsyncEnumerable.svg?logo=nuget&label=downloads)](https://www.nuget.org/packages/Wolfgang.Extensions.IAsyncEnumerable)
[![PR build](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/IAsyncEnumerable-Extensions/pr.yaml?event=pull_request&label=PR%20build&logo=github)](https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/actions/workflows/pr.yaml)
[![Release](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/IAsyncEnumerable-Extensions/release.yaml?label=release&logo=github)](https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/actions/workflows/release.yaml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-Multi--Targeted-purple.svg)](https://dotnet.microsoft.com/)
[![GitHub](https://img.shields.io/badge/GitHub-Repository-181717?logo=github)](https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions)
[![OpenSSF Scorecard](https://api.securityscorecards.dev/projects/github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/badge)](https://securityscorecards.dev/viewer/?uri=github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions)

---

## 📦 Installation

```bash
dotnet add package Wolfgang.Extensions.IAsyncEnumerable
```

**NuGet Package:** [Wolfgang.Extensions.IAsyncEnumerable](https://www.nuget.org/packages/Wolfgang.Extensions.IAsyncEnumerable)

On net462 / netstandard2.0, where `System.Linq.AsyncEnumerable` isn't part of the framework, add the companion legacy package for terminal operators (`CountAsync`, `AnyAsync`, `FirstAsync`, `FirstOrDefaultAsync`, `ToListAsync`):

```bash
dotnet add package Wolfgang.Extensions.IAsyncEnumerable.Legacy
```

[![NuGet](https://img.shields.io/nuget/v/Wolfgang.Extensions.IAsyncEnumerable.Legacy.svg?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Wolfgang.Extensions.IAsyncEnumerable.Legacy)
[![NuGet downloads](https://img.shields.io/nuget/dt/Wolfgang.Extensions.IAsyncEnumerable.Legacy.svg?logo=nuget&label=downloads)](https://www.nuget.org/packages/Wolfgang.Extensions.IAsyncEnumerable.Legacy)

**NuGet Package:** [Wolfgang.Extensions.IAsyncEnumerable.Legacy](https://www.nuget.org/packages/Wolfgang.Extensions.IAsyncEnumerable.Legacy)

---

## 📄 License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

---

## 📚 Documentation

- **GitHub Repository:** [https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions](https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions)
- **API Documentation:** https://Chris-Wolfgang.github.io/IAsyncEnumerable-Extensions/
- **CHANGELOG:** [CHANGELOG.md](CHANGELOG.md)
- **Contributing Guide:** [CONTRIBUTING.md](CONTRIBUTING.md)
- **Formatting Guide:** [docs/README-FORMATTING.md](docs/README-FORMATTING.md)
- **DocFX Version Picker Troubleshooting:** [docs/DOCFX-VERSION-PICKER.md](docs/DOCFX-VERSION-PICKER.md)
- **Release Workflow Setup:** [docs/RELEASE-WORKFLOW-SETUP.md](docs/RELEASE-WORKFLOW-SETUP.md)
- **Workflow Security:** [docs/WORKFLOW_SECURITY.md](docs/WORKFLOW_SECURITY.md)
- **Verify the build:** [docs/REPRODUCIBLE-BUILD.md](docs/REPRODUCIBLE-BUILD.md)

---

## ✨ Extension methods

All seventeen public methods (ten names, with overloads) live on `IAsyncEnumerableExtensions` (`namespace Wolfgang.Extensions.IAsyncEnumerable`). See the [API documentation](https://Chris-Wolfgang.github.io/IAsyncEnumerable-Extensions/) for signatures, parameter details, and per-method examples.

| Method | Purpose |
|---|---|
| `ChunkAsync<T>(source, maxChunkSize)`, `ChunkAsync<T>(source, maxChunkSize, ct)` | Splits the stream into fixed-size `ICollection<T>` batches. |
| `ChunkAsync<T>(source, maxChunkSize, initialCapacity, ct?)` | Same chunks; the working array starts at `initialCapacity` elements instead of four and grows up to `maxChunkSize`. Only the memory pattern differs. |
| `DistinctUntilChangedAsync<T>(source, comparer?, ct)` | Drops an element that equals the one immediately before it. Only adjacent repeats are removed. |
| `DistinctUntilChangedByAsync<T, TKey>(source, keySelector, comparer?, ct)` | Same, comparing a key per element (like `DistinctBy`); yields the first element of each run. |
| `DoAsync<T>(source, Action<T>, ct)` | Side-effect projection — runs a sync action per element; yields the originals unchanged. |
| `DoAsync<T>(source, Func<T, Task>, ct)` | Side-effect projection — runs an async action per element; yields the originals unchanged. |
| `ForEachAsync<T>(source, Action<T>, ct)` | Eager iteration with a sync action — terminal. |
| `ForEachAsync<T>(source, Func<T, Task>, ct)` | Eager iteration with an async action — terminal. |
| `IsEmptyAsync<T>(source, ct)` | `true` if the stream yields zero elements. Short-circuits on the first element. |
| `IsNullOrEmptyAsync<T>(source?, ct)` | `true` if the stream is `null` or yields zero elements. Null-tolerant. |
| `NoneAsync<T>(source, ct)` | `true` if the stream yields zero elements (same shape as `IsEmptyAsync`, different naming). |
| `NoneAsync<T>(source, predicate, ct)` | `true` if no element satisfies the predicate. Short-circuits on the first match. |
| `ScanAsync<TSource, TAccumulate>(source, seed, accumulator, ct)` | Running accumulation — yields every intermediate value, like `Aggregate` emitting at each step. The seed is not yielded. |
| `SlidingWindowAsync<T>(source, windowSize)`, `SlidingWindowAsync<T>(source, windowSize, ct)` | Overlapping windows of `windowSize` consecutive elements as `IReadOnlyList<T>`, advancing one element at a time. |
| `SlidingWindowAsync<T>(source, windowSize, initialCapacity, ct?)` | Same windows; the working buffer starts at `initialCapacity` elements instead of four and grows up to `windowSize`. Only the memory pattern differs. |

### Terminal operators (`Wolfgang.Extensions.IAsyncEnumerable.Legacy`, net462 / netstandard2.0 only)

These live on `IAsyncEnumerableLegacyExtensions` (same `Wolfgang.Extensions.IAsyncEnumerable` namespace, separate assembly). They exist for TFMs where `System.Linq.AsyncEnumerable` isn't part of the framework. The BCL operators are also available on those TFMs through the [`System.Linq.AsyncEnumerable`](https://www.nuget.org/packages/System.Linq.AsyncEnumerable) NuGet package, and are built into net10.0+. Don't put both in scope: with this package and `System.Linq.AsyncEnumerable` both referenced (for example on net10.0+, where the netstandard2.0 asset of this package still installs), instance-form calls such as `items.CountAsync()` fail with CS0121 (ambiguous call). Drop one of the two, or call the method in static form (`IAsyncEnumerableLegacyExtensions.CountAsync(items)`).

| Method | Purpose |
|---|---|
| `CountAsync<T>(source, ct)` | Counts the elements in the stream. |
| `AnyAsync<T>(source, ct)` | `true` if the stream yields any elements. Short-circuits on the first element. |
| `AnyAsync<T>(source, predicate, ct)` | `true` if any element satisfies the predicate. Short-circuits on the first match. |
| `FirstAsync<T>(source, ct)` | The first element; throws `InvalidOperationException` if the stream is empty. |
| `FirstOrDefaultAsync<T>(source, ct)` | The first element, or `default(T)` if the stream is empty. |
| `ToListAsync<T>(source, ct)` | Materializes the stream into a `List<T>`. |

---

## 🚀 Quick Start

```csharp
using Wolfgang.Extensions.IAsyncEnumerable;

// Chunk an async stream into batches of up to 100, with logging side-effect
await foreach (var batch in source
    .DoAsync(x => logger.LogInformation("Processing {Item}", x))
    .ChunkAsync(maxChunkSize: 100, token: cancellationToken))
{
    await ProcessBatchAsync(batch);
}
```

---

## 🎯 Supported Frameworks

**Wolfgang.Extensions.IAsyncEnumerable** targets:

- **.NET Framework:** 4.6.2
- **.NET Standard:** 2.0
- **.NET:** 8.0, 10.0, 11.0

**Wolfgang.Extensions.IAsyncEnumerable.Legacy** targets:

- **.NET Framework:** 4.6.2
- **.NET Standard:** 2.0

See each package's NuGet page ([main](https://www.nuget.org/packages/Wolfgang.Extensions.IAsyncEnumerable/), [Legacy](https://www.nuget.org/packages/Wolfgang.Extensions.IAsyncEnumerable.Legacy/)) for the authoritative per-TFM compatibility matrix.

**Test matrix.** Every pull request runs the test suite on five legs and all five must pass: Linux x64, Linux ARM64, Windows x64, Windows ARM64 and macOS ARM64. Windows x64 runs every target framework (the only leg with .NET Framework); Linux x64 runs .NET Core 3.1 and .NET 5.0 and later; the three ARM64 legs run .NET 6.0 and later.

## 🔍 Code Quality

This project enforces strict analyzer rules and async-first patterns via:

- **Microsoft.CodeAnalysis.NetAnalyzers** (built into the SDK) — correctness + performance
- **Roslynator.Analyzers** — refactoring + style
- **AsyncFixer** — async/await anti-patterns
- **Microsoft.VisualStudio.Threading.Analyzers** — thread-safety + async patterns
- **Microsoft.CodeAnalysis.BannedApiAnalyzers** — banned synchronous APIs (see [`BannedSymbols.txt`](BannedSymbols.txt))
- **Meziantou.Analyzer** — broad code-quality rules
- **SonarAnalyzer.CSharp** — industry-standard analysis
- **Microsoft.CodeAnalysis.PublicApiAnalyzers** — public-API surface change detection (see `src/.../PublicAPI.Shipped.txt`)

`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` is active for Release builds, so any analyzer warning blocks the release pipeline.

`BannedSymbols.txt` prohibits the usual sync-over-async traps: `Task.Wait()` / `Task.Result`, `Thread.Sleep`, sync file/stream I/O, `Parallel.For`/`ForEach`, `WebClient`, `BinaryFormatter`.

---

## 🛠️ Building from Source

```bash
git clone https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions.git
cd IAsyncEnumerable-Extensions
dotnet restore
dotnet build --configuration Release
dotnet test  --configuration Release
```

SDK requirement: the version installed by `.github/workflows/pr.yaml` (currently .NET 11, pinned by `global.json`, + side-by-side SDKs for the older TFMs). See [`docs/README-FORMATTING.md`](docs/README-FORMATTING.md) for the source-formatting workflow.

---

## 🙏 Acknowledgments

- [Microsoft.Bcl.AsyncInterfaces](https://www.nuget.org/packages/Microsoft.Bcl.AsyncInterfaces/) — `IAsyncEnumerable<T>` backport for `net462` / `netstandard2.0`
- The analyzer-package authors above
- The .NET team for `IAsyncEnumerable<T>` and the async-stream language support this library is built on
