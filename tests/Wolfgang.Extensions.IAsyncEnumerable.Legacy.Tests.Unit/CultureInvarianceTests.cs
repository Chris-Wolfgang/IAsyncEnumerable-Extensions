using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit;

/// <summary>
/// Backs the Legacy half of the culture-invariance claim in docs/CULTURE-INVARIANCE.md: each of
/// the six Legacy operators is run under a set of hostile non-en-US cultures and must produce the
/// culture-invariant result, including <c>FirstAsync</c>'s exception message (the one string in
/// the package).
/// </summary>
/// <remarks>
/// The operators are called in static form, as in <see cref="LinqParityTests"/>: on net10.0+ the
/// instance form is ambiguous with <c>System.Linq.AsyncEnumerable</c>.
/// </remarks>
public sealed class CultureInvarianceTests
{
    public static TheoryData<string> HostileCultures() =>
    [
        "tr-TR",  // dotted/dotless I casing trap
        "de-DE",  // decimal comma
        "ar-SA",  // RTL + Hindi-Arabic digit shapes
        "ja-JP",  // full-width digits
        "zh-CN"   // collation
    ];



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task CountAsync_under_hostile_culture_matches_invariant_result(string culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.Equal(3, await IAsyncEnumerableLegacyExtensions.CountAsync(TestSources.Create(1, 2, 3)));
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task AnyAsync_under_hostile_culture_matches_invariant_result(string culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.False(await IAsyncEnumerableLegacyExtensions.AnyAsync(TestSources.Create<int>()));
            Assert.True(await IAsyncEnumerableLegacyExtensions.AnyAsync(TestSources.Create(1)));
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task AnyAsync_predicate_with_ordinal_ignore_case_under_hostile_culture_matches_invariant_result(string culture)
    {
        // tr-TR is the trap: a culture-sensitive case-insensitive comparison treats "i" and "I"
        // as different letters there. The caller's predicate is used verbatim.
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.True
            (
                await IAsyncEnumerableLegacyExtensions.AnyAsync
                (
                    TestSources.Create("x", "I"),
                    static s => string.Equals(s, "i", StringComparison.OrdinalIgnoreCase)
                )
            );
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task FirstAsync_under_hostile_culture_matches_invariant_result(string culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.Equal(7, await IAsyncEnumerableLegacyExtensions.FirstAsync(TestSources.Create(7, 8)));
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task FirstAsync_on_empty_under_hostile_culture_throws_the_invariant_message(string culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            var ex = await Assert.ThrowsAsync<InvalidOperationException>
            (
                async () => await IAsyncEnumerableLegacyExtensions.FirstAsync(TestSources.Create<int>())
            );

            Assert.Equal("Sequence contains no elements", ex.Message);
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task FirstOrDefaultAsync_under_hostile_culture_matches_invariant_result(string culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.Equal(7, await IAsyncEnumerableLegacyExtensions.FirstOrDefaultAsync(TestSources.Create(7, 8)));
            Assert.Equal(0, await IAsyncEnumerableLegacyExtensions.FirstOrDefaultAsync(TestSources.Create<int>()));
        });
    }



    [Theory]
    [MemberData(nameof(HostileCultures))]
    public async Task ToListAsync_under_hostile_culture_matches_invariant_result(string culture)
    {
        await RunUnderCultureAsync(culture, async () =>
        {
            Assert.Equal([1, 2, 3], await IAsyncEnumerableLegacyExtensions.ToListAsync(TestSources.Create(1, 2, 3)));
        });
    }



    private static async Task RunUnderCultureAsync(string cultureName, Func<Task> test)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);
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
}
