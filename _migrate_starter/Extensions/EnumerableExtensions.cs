using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Guttew.Umbraco.Extensions;

public static class EnumerableExtensions
{
    /// <summary>
    /// Filters by page and page size.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="page">Page number.</param>
    /// <param name="pageSize">Page size.</param>
    /// <typeparam name="T">The type of the source.</typeparam>
    /// <returns>Filtered sequence.</returns>
    public static IEnumerable<T> FilterPaging<T>(this IEnumerable<T> source, int page, int pageSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pageSize);
        ArgumentOutOfRangeException.ThrowIfNegative(page);

        return source
            .Skip(pageSize * (page - 1))
            .Take(pageSize);
    }
}
