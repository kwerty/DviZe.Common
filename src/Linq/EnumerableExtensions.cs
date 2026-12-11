using System;
using System.Collections.Generic;

namespace Kwerty.DviZe.Linq;

public static class EnumerableExtensions
{
    /// <summary>
    /// Gets the first element. Returns false where the sequence is empty.
    /// </summary>
    public static bool TryFirst<TSource>(this IEnumerable<TSource> source, out TSource value)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        using var enumerator = source.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            value = default;
            return false;
        }

        value = enumerator.Current;
        return true;
    }

    /// <summary>
    /// Gets the only element. Returns false where the sequence is empty or has more than one.
    /// </summary>
    public static bool TrySingle<TSource>(this IEnumerable<TSource> source, out TSource value)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        using var enumerator = source.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            value = default;
            return false;
        }

        value = enumerator.Current;
        if (enumerator.MoveNext())
        {
            value = default;
            return false;
        }

        return true;
    }
}
