using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit;

/// <summary>
/// Empirically proves the culture-invariance claim in
/// docs/CULTURE-INVARIANCE.md (#240) rather than just asserting it in
/// prose: every public method is exercised under a set of hostile
/// non-en-US cultures (Turkish dotted-I, German decimal-comma, Arabic
/// RTL/Hindi-Arabic digits, Japanese full-width digits, Chinese
/// collation) and must produce results identical to the culture-invariant
/// baseline.
/// </summary>
/// <remarks>
/// This library has zero culture-sensitive public surface — no
/// <c>ToString()</c>, string formatting, string comparison, or
/// numeric-parsing call sites in <see cref="IAsyncEnumerableExtensions"/>.
/// Every method operates on generic <c>T</c> purely structurally
/// (enumerate, invoke a side-effect delegate, count). These tests exist to
/// catch a *future* regression — a contributor adding a culture-sensitive
/// operation without realizing it — not because today's implementation is
/// at risk.
/// </remarks>
public sealed class CultureInvarianceTests
{
    public static IEnumerable<object[]> HostileCultures() =>
    [
        [CultureInfo.GetCultureInfo("tr-TR")],  // dotted/dotless I casing trap
        [CultureInfo.GetCultureInfo("de-DE")],  // decimal comma
        [CultureInfo.GetCultureInfo("ar-SA")],  // RTL + Hindi-Arabic digit shapes
        [CultureInfo.GetCultureInfo("ja-JP")],  // full-width digits
        [CultureInfo.GetCultureInfo("zh-CN")]   // collation
    ];



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task ChunkAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var chunks = new List<int[]>();
            await foreach (var chunk in CreateRange(1, 37).ChunkAsync(10))
            {
                chunks.Add([.. chunk]);
            }

            Assert.Equal(4, chunks.Count);
            Assert.Equal(Enumerable.Range(1, 37), chunks.SelectMany(c => c));
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task DoAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var seen = new List<int>();
            var yielded = new List<int>();
            await foreach (var item in CreateRange(1, 5).DoAsync(x => seen.Add(x)))
            {
                yielded.Add(item);
            }

            Assert.Equal(Enumerable.Range(1, 5), seen);
            Assert.Equal(Enumerable.Range(1, 5), yielded);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task ForEachAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var sum = 0;
            await CreateRange(1, 5).ForEachAsync(x => sum += x);
            Assert.Equal(15, sum);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task IsEmptyAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.True(await TestSources.Create<int>().IsEmptyAsync());
            Assert.False(await TestSources.Create(1).IsEmptyAsync());
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task NoneAsync_predicate_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.True(await TestSources.Create(1, 2, 3).NoneAsync(x => x > 100));
            Assert.False(await TestSources.Create(1, 2, 3).NoneAsync(x => x == 2));
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task ScanAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var totals = new List<int>();
            await foreach (var total in CreateRange(1, 4).ScanAsync(0, static (sum, x) => sum + x))
            {
                totals.Add(total);
            }

            Assert.Equal([1, 3, 6, 10], totals);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task DistinctUntilChangedAsync_with_ordinal_ignore_case_comparer_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        // tr-TR is the trap: a culture-sensitive case-insensitive comparison treats "i" and
        // "I" as different letters there. The caller's comparer is used verbatim, so the
        // ordinal one gives the same answer in every culture.
        await RunUnderCultureAsync(culture, async () =>
        {
            var yielded = new List<string>();
            await foreach (var item in TestSources.Create("i", "I", "x").DistinctUntilChangedAsync(StringComparer.OrdinalIgnoreCase))
            {
                yielded.Add(item);
            }

            Assert.Equal(["i", "x"], yielded);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task DistinctUntilChangedByAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var yielded = new List<int>();
            await foreach (var item in CreateRange(1, 9).DistinctUntilChangedByAsync(static x => x / 3))
            {
                yielded.Add(item);
            }

            Assert.Equal([1, 3, 6, 9], yielded);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task SlidingWindowAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var windows = new List<int[]>();
            await foreach (var window in CreateRange(1, 5).SlidingWindowAsync(3))
            {
                windows.Add([.. window]);
            }

            Assert.Equal(3, windows.Count);
            Assert.Equal([3, 4, 5], windows[2]);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task ChunkAsync_with_token_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var chunks = new List<int[]>();
            await foreach (var chunk in CreateRange(1, 7).ChunkAsync(3, CancellationToken.None))
            {
                chunks.Add([.. chunk]);
            }

            Assert.Equal([[1, 2, 3], [4, 5, 6], [7]], chunks);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task ChunkAsync_with_initialCapacity_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var chunks = new List<int[]>();
            await foreach (var chunk in CreateRange(1, 7).ChunkAsync(3, 1, CancellationToken.None))
            {
                chunks.Add([.. chunk]);
            }

            Assert.Equal([[1, 2, 3], [4, 5, 6], [7]], chunks);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task DoAsync_async_action_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var seen = new List<int>();
            var yielded = new List<int>();
            await foreach (var item in CreateRange(1, 5).DoAsync(x => { seen.Add(x); return Task.CompletedTask; }))
            {
                yielded.Add(item);
            }

            Assert.Equal(Enumerable.Range(1, 5), seen);
            Assert.Equal(Enumerable.Range(1, 5), yielded);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task ForEachAsync_async_action_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var sum = 0;
            await CreateRange(1, 5).ForEachAsync(x => { sum += x; return Task.CompletedTask; });
            Assert.Equal(15, sum);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task IsNullOrEmptyAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.True(await ((IAsyncEnumerable<int>?)null).IsNullOrEmptyAsync());
            Assert.True(await TestSources.Create<int>().IsNullOrEmptyAsync());
            Assert.False(await TestSources.Create(1).IsNullOrEmptyAsync());
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task NoneAsync_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.True(await TestSources.Create<int>().NoneAsync());
            Assert.False(await TestSources.Create(1, 2, 3).NoneAsync());
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task SlidingWindowAsync_with_token_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var windows = new List<int[]>();
            await foreach (var window in CreateRange(1, 4).SlidingWindowAsync(2, CancellationToken.None))
            {
                windows.Add([.. window]);
            }

            Assert.Equal([[1, 2], [2, 3], [3, 4]], windows);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task SlidingWindowAsync_with_initialCapacity_under_hostile_culture_matches_invariant_result(CultureInfo culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var windows = new List<int[]>();
            await foreach (var window in CreateRange(1, 4).SlidingWindowAsync(2, 1, CancellationToken.None))
            {
                windows.Add([.. window]);
            }

            Assert.Equal([[1, 2], [2, 3], [3, 4]], windows);
        });
    }



    private static async Task RunUnderCultureAsync(CultureInfo culture, Func<Task> test)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        var originalUiCulture = CultureInfo.CurrentUICulture;

        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;

        try
        {
            await test();
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
        }
    }



    private static async IAsyncEnumerable<int> CreateRange(int start, int end)
    {
        for (var i = start; i <= end; i++)
        {
            await Task.Yield();
            yield return i;
        }
    }
}
