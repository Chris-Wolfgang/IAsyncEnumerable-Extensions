// Pins that every operator hands the caller's CancellationToken to
// source.GetAsyncEnumerator (#833). For the single-MoveNextAsync operators and
// inside a ChunkAsync chunk this is the only way a cancellation during
// enumeration is observed. The iterator operators are also checked through
// .WithCancellation(...), which reaches them via [EnumeratorCancellation].

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit;

public sealed class TokenForwardingTests
{
    // ----------------------------------------------------------------------
    // Token passed as the method's own parameter
    // ----------------------------------------------------------------------

    [Fact]
    public async Task ChunkAsync_with_token_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.ChunkAsync(2, token), CancellationToken.None));
    }



    [Fact]
    public async Task ChunkAsync_with_initialCapacity_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.ChunkAsync(2, 1, token), CancellationToken.None));
    }



    [Fact]
    public async Task DistinctUntilChangedAsync_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.DistinctUntilChangedAsync(token: token), CancellationToken.None));
    }



    [Fact]
    public async Task DistinctUntilChangedByAsync_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.DistinctUntilChangedByAsync(static item => item, token: token), CancellationToken.None));
    }



    [Fact]
    public async Task DoAsync_action_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.DoAsync(static _ => { }, token), CancellationToken.None));
    }



    [Fact]
    public async Task DoAsync_func_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.DoAsync(static _ => Task.CompletedTask, token), CancellationToken.None));
    }



    [Fact]
    public async Task ForEachAsync_action_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => source.ForEachAsync(static _ => { }, token));
    }



    [Fact]
    public async Task ForEachAsync_func_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => source.ForEachAsync(static _ => Task.CompletedTask, token));
    }



    [Fact]
    public async Task IsEmptyAsync_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static async (source, token) => Assert.False(await source.IsEmptyAsync(token)));
    }



    [Fact]
    public async Task IsNullOrEmptyAsync_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static async (source, token) => Assert.False(await source.IsNullOrEmptyAsync(token)));
    }



    [Fact]
    public async Task NoneAsync_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static async (source, token) => Assert.False(await source.NoneAsync(token)));
    }



    [Fact]
    public async Task NoneAsync_predicate_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static async (source, token) => Assert.True(await source.NoneAsync(static _ => false, token)));
    }



    [Fact]
    public async Task ScanAsync_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.ScanAsync(0, static (acc, item) => acc + item, token), CancellationToken.None));
    }



    [Fact]
    public async Task SlidingWindowAsync_with_token_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.SlidingWindowAsync(2, token), CancellationToken.None));
    }



    [Fact]
    public async Task SlidingWindowAsync_with_initialCapacity_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.SlidingWindowAsync(2, 1, token), CancellationToken.None));
    }



    // ----------------------------------------------------------------------
    // Token supplied through WithCancellation ([EnumeratorCancellation])
    // ----------------------------------------------------------------------

    [Fact]
    public async Task ChunkAsync_WithCancellation_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.ChunkAsync(2, CancellationToken.None), token));
    }



    [Fact]
    public async Task DistinctUntilChangedAsync_WithCancellation_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.DistinctUntilChangedAsync(token: CancellationToken.None), token));
    }



    [Fact]
    public async Task DoAsync_WithCancellation_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.DoAsync(static _ => { }, CancellationToken.None), token));
    }



    [Fact]
    public async Task ScanAsync_WithCancellation_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.ScanAsync(0, static (acc, item) => acc + item, CancellationToken.None), token));
    }



    [Fact]
    public async Task SlidingWindowAsync_WithCancellation_passes_token_to_GetAsyncEnumerator()
    {
        await AssertForwardsTokenAsync(static (source, token) => DrainAsync(source.SlidingWindowAsync(2, CancellationToken.None), token));
    }



    private static async Task AssertForwardsTokenAsync(Func<IAsyncEnumerable<int>, CancellationToken, Task> run)
    {
        using var cts = new CancellationTokenSource();
        var source = new TokenCapturingAsyncEnumerable(1, 2, 3);

        await run(source, cts.Token);

        Assert.Equal(1, source.EnumeratorCount);
        Assert.Equal(cts.Token, source.CapturedToken);
    }



    private static async Task DrainAsync<T>(IAsyncEnumerable<T> sequence, CancellationToken token)
    {
        await foreach (var item in sequence.WithCancellation(token).ConfigureAwait(false))
        {
            _ = item;
        }
    }



    /// <summary>
    /// IAsyncEnumerable fake that records the CancellationToken passed to
    /// <see cref="GetAsyncEnumerator"/> and how many enumerators were requested.
    /// </summary>
    private sealed class TokenCapturingAsyncEnumerable(params int[] values) : IAsyncEnumerable<int>
    {
        public CancellationToken CapturedToken { get; private set; }

        public int EnumeratorCount { get; private set; }



        public IAsyncEnumerator<int> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            CapturedToken = cancellationToken;
            EnumeratorCount++;
            return TestSources.Create(values).GetAsyncEnumerator(cancellationToken);
        }
    }
}
