using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Wolfgang.Extensions.IAsyncEnumerable;

/// <summary>
/// Terminal operator extension methods for IAsyncEnumerable{T}, for consumers on
/// net462 / netstandard2.0, where System.Linq.AsyncEnumerable is not part of the framework.
/// </summary>
// ReSharper disable once InconsistentNaming
public static class IAsyncEnumerableLegacyExtensions
{

    /// <summary>
    /// Asynchronously counts the elements in a sequence.
    /// </summary>
    /// <param name="source">The IAsyncEnumerable{T} to count.</param>
    /// <param name="token">A cancellation token to cancel the operation.</param>
    /// <typeparam name="T">The type of elements in the IAsyncEnumerable{T}.</typeparam>
    /// <returns>The number of elements in the source sequence.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is null.</exception>
    /// <exception cref="OperationCanceledException">
    /// Thrown when <paramref name="token"/> is canceled before or during enumeration.
    /// Delivered through the returned <see cref="ValueTask{TResult}"/>.
    /// </exception>
    /// <exception cref="OverflowException">
    /// Thrown when <paramref name="source"/> contains more than <see cref="int.MaxValue"/> elements,
    /// as <see cref="System.Linq.Enumerable"/>'s <c>Count</c> does.
    /// Delivered through the returned <see cref="ValueTask{TResult}"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// var count = await source.CountAsync();
    /// Console.WriteLine($"{count} items");
    /// </code>
    /// </example>
    public static ValueTask<int> CountAsync<T>
    (
        this IAsyncEnumerable<T> source,
        CancellationToken token = default
    )
    {
        // Validate eagerly, before the async state machine is created, so the
        // ArgumentNullException surfaces at call time rather than at await time
        // — matching BCL System.Linq.AsyncEnumerable semantics.
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return CountCoreAsync(source, token);
    }



    private static async ValueTask<int> CountCoreAsync<T>
    (
        IAsyncEnumerable<T> source,
        CancellationToken token
    )
    {
        token.ThrowIfCancellationRequested();

        var count = 0;

        var enumerator = source.GetAsyncEnumerator(token);
        await using (enumerator.ConfigureAwait(false))
        {
            while (await enumerator.MoveNextAsync().ConfigureAwait(false))
            {
                // Checked, like Enumerable.Count and System.Linq.AsyncEnumerable.CountAsync:
                // more than int.MaxValue elements throws OverflowException instead of
                // wrapping to a negative count. A 2^31-element source is too slow for the
                // unit suite, so the checked-removal mutant is excluded here.
                // Stryker disable once Checked : covered by the comment above, not testable cheaply
                checked
                {
                    count++;
                }

                token.ThrowIfCancellationRequested();
            }
        }

        return count;
    }



    /// <summary>
    /// Asynchronously determines whether a sequence contains any elements.
    /// </summary>
    /// <param name="source">The IAsyncEnumerable{T} to check.</param>
    /// <param name="token">A cancellation token to cancel the operation.</param>
    /// <typeparam name="T">The type of elements in the IAsyncEnumerable{T}.</typeparam>
    /// <returns><see langword="true"/> if the source sequence contains any elements; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is null.</exception>
    /// <exception cref="OperationCanceledException">
    /// Thrown when <paramref name="token"/> is canceled before or during enumeration.
    /// Delivered through the returned <see cref="ValueTask{TResult}"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// if (await source.AnyAsync())
    /// {
    ///     Console.WriteLine("The stream has at least one item.");
    /// }
    /// </code>
    /// </example>
    public static ValueTask<bool> AnyAsync<T>
    (
        this IAsyncEnumerable<T> source,
        CancellationToken token = default
    )
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return AnyCoreAsync(source, token);
    }



    /// <summary>
    /// Asynchronously determines whether any element of a sequence satisfies a condition.
    /// </summary>
    /// <param name="source">The IAsyncEnumerable{T} whose elements to apply the predicate to.</param>
    /// <param name="predicate">A function to test each element for a condition.</param>
    /// <param name="token">A cancellation token to cancel the operation.</param>
    /// <typeparam name="T">The type of elements in the IAsyncEnumerable{T}.</typeparam>
    /// <returns><see langword="true"/> if any elements in the source sequence pass the test in the specified predicate; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> or <paramref name="predicate"/> is null.</exception>
    /// <exception cref="OperationCanceledException">
    /// Thrown when <paramref name="token"/> is canceled before or during enumeration.
    /// Delivered through the returned <see cref="ValueTask{TResult}"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// if (await source.AnyAsync(x =&gt; x &lt; 0))
    /// {
    ///     Console.WriteLine("Found a negative value.");
    /// }
    /// </code>
    /// </example>
    public static ValueTask<bool> AnyAsync<T>
    (
        this IAsyncEnumerable<T> source,
        Func<T, bool> predicate,
        CancellationToken token = default
    )
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (predicate is null)
        {
            throw new ArgumentNullException(nameof(predicate));
        }

        return AnyCoreAsync(source, predicate, token);
    }



    private static async ValueTask<bool> AnyCoreAsync<T>
    (
        IAsyncEnumerable<T> source,
        CancellationToken token
    )
    {
        token.ThrowIfCancellationRequested();

        var enumerator = source.GetAsyncEnumerator(token);
        await using (enumerator.ConfigureAwait(false))
        {
            return await enumerator.MoveNextAsync().ConfigureAwait(false);
        }
    }



    private static async ValueTask<bool> AnyCoreAsync<T>
    (
        IAsyncEnumerable<T> source,
        Func<T, bool> predicate,
        CancellationToken token
    )
    {
        token.ThrowIfCancellationRequested();

        var enumerator = source.GetAsyncEnumerator(token);
        await using (enumerator.ConfigureAwait(false))
        {
            while (await enumerator.MoveNextAsync().ConfigureAwait(false))
            {
                if (predicate(enumerator.Current))
                {
                    return true;
                }

                token.ThrowIfCancellationRequested();
            }
        }

        return false;
    }



    /// <summary>
    /// Asynchronously returns the first element of a sequence.
    /// </summary>
    /// <param name="source">The IAsyncEnumerable{T} to return the first element of.</param>
    /// <param name="token">A cancellation token to cancel the operation.</param>
    /// <typeparam name="T">The type of elements in the IAsyncEnumerable{T}.</typeparam>
    /// <returns>The first element in the source sequence.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the source sequence contains no elements.</exception>
    /// <exception cref="OperationCanceledException">
    /// Thrown when <paramref name="token"/> is canceled before or during enumeration.
    /// Delivered through the returned <see cref="ValueTask{TResult}"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// // Throws InvalidOperationException when the stream is empty
    /// var first = await source.FirstAsync();
    /// Console.WriteLine($"First item: {first}");
    /// </code>
    /// </example>
    public static ValueTask<T> FirstAsync<T>
    (
        this IAsyncEnumerable<T> source,
        CancellationToken token = default
    )
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return FirstCoreAsync(source, token);
    }



    private static async ValueTask<T> FirstCoreAsync<T>
    (
        IAsyncEnumerable<T> source,
        CancellationToken token
    )
    {
        token.ThrowIfCancellationRequested();

        var enumerator = source.GetAsyncEnumerator(token);
        await using (enumerator.ConfigureAwait(false))
        {
            if (!await enumerator.MoveNextAsync().ConfigureAwait(false))
            {
                // Message matches the BCL's System.Linq exception text exactly
                // (no trailing period).
                throw new InvalidOperationException("Sequence contains no elements");
            }

            return enumerator.Current;
        }
    }



    /// <summary>
    /// Asynchronously returns the first element of a sequence, or a default value if the sequence
    /// contains no elements.
    /// </summary>
    /// <param name="source">The IAsyncEnumerable{T} to return the first element of.</param>
    /// <param name="token">A cancellation token to cancel the operation.</param>
    /// <typeparam name="T">The type of elements in the IAsyncEnumerable{T}.</typeparam>
    /// <returns>
    /// The first element in the source sequence, or the default value for <typeparamref name="T"/>
    /// if the sequence contains no elements.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is null.</exception>
    /// <exception cref="OperationCanceledException">
    /// Thrown when <paramref name="token"/> is canceled before or during enumeration.
    /// Delivered through the returned <see cref="ValueTask{TResult}"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// // 0 (default(int)) when the stream is empty
    /// var first = await source.FirstOrDefaultAsync();
    /// Console.WriteLine($"First item or default: {first}");
    /// </code>
    /// </example>
    public static ValueTask<T?> FirstOrDefaultAsync<T>
    (
        this IAsyncEnumerable<T> source,
        CancellationToken token = default
    )
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return FirstOrDefaultCoreAsync(source, token);
    }



    private static async ValueTask<T?> FirstOrDefaultCoreAsync<T>
    (
        IAsyncEnumerable<T> source,
        CancellationToken token
    )
    {
        token.ThrowIfCancellationRequested();

        var enumerator = source.GetAsyncEnumerator(token);
        await using (enumerator.ConfigureAwait(false))
        {
            return await enumerator.MoveNextAsync().ConfigureAwait(false)
                ? enumerator.Current
                : default;
        }
    }



    /// <summary>
    /// Asynchronously creates a List{T} from an IAsyncEnumerable{T}.
    /// </summary>
    /// <param name="source">The IAsyncEnumerable{T} to create a List{T} from.</param>
    /// <param name="token">A cancellation token to cancel the operation.</param>
    /// <typeparam name="T">The type of elements in the IAsyncEnumerable{T}.</typeparam>
    /// <returns>A List{T} containing every element of the source sequence, in enumeration order.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is null.</exception>
    /// <exception cref="OperationCanceledException">
    /// Thrown when <paramref name="token"/> is canceled before or during enumeration.
    /// Delivered through the returned <see cref="ValueTask{TResult}"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// var items = await source.ToListAsync();
    /// Console.WriteLine($"Materialized {items.Count} items");
    /// </code>
    /// </example>
    [System.Diagnostics.CodeAnalysis.SuppressMessage
    (
        "Design",
        "MA0016:Prefer using collection abstraction instead of implementation",
        Justification = "Mirrors the return type of System.Linq.AsyncEnumerable.ToListAsync, which this method polyfills."
    )]
    public static ValueTask<List<T>> ToListAsync<T>
    (
        this IAsyncEnumerable<T> source,
        CancellationToken token = default
    )
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return ToListCoreAsync(source, token);
    }



    private static async ValueTask<List<T>> ToListCoreAsync<T>
    (
        IAsyncEnumerable<T> source,
        CancellationToken token
    )
    {
        token.ThrowIfCancellationRequested();

        var list = new List<T>();

        var enumerator = source.GetAsyncEnumerator(token);
        await using (enumerator.ConfigureAwait(false))
        {
            while (await enumerator.MoveNextAsync().ConfigureAwait(false))
            {
                list.Add(enumerator.Current);
                token.ThrowIfCancellationRequested();
            }
        }

        return list;
    }
}
