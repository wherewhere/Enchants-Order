using System;
using System.Collections.Generic;
using System.Linq;

namespace EnchantsOrder.Common
{
    /// <inheritdoc cref="Enumerable"/>
    internal static class Indexerable
    {
        /// <summary>
        /// Returns the index of minimum value in a sequence of <see cref="int"/> values.
        /// </summary>
        /// <param name="source">A sequence of <see cref="int"/> values to determine the minimum value of.</param>
        /// <returns>The index of the minimum value in the sequence.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="source"/> contains no elements.</exception>
        public static int MinIndex(this IList<uint> source)
        {
            ArgumentNullException.ThrowIfNull(source);

            uint value;
            int i, minIndex = 0;

#if COMP_NETSTANDARD2_1
            if (source.TryGetSpan(out ReadOnlySpan<uint> span))
            {
                if (span.IsEmpty) { goto @throw; }
                value = span[minIndex];
                for (i = minIndex + 1; i < span.Length; i++)
                {
                    if (span[i] < value)
                    {
                        value = span[i];
                        minIndex = i;
                    }
                }
            }
            else
#endif
            {
                int count = source.Count;
                if (count == 0) { goto @throw; }
                value = source[minIndex];
                for (i = minIndex + 1; i < count; i++)
                {
                    uint current = source[i];
                    if (current < value)
                    {
                        value = current;
                        minIndex = i;
                    }
                }
            }

            return minIndex;

        @throw:
            throw new InvalidOperationException("Sequence contains no elements.");
        }

#if COMP_NETSTANDARD2_1
        /// <summary>
        /// Validates that source is not null and then tries to extract a span from the source.
        /// </summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)] // fast type checks that don't add a lot of overhead
        internal static bool TryGetSpan<TSource>(this IEnumerable<TSource> source, out ReadOnlySpan<TSource> span)
        {
            switch (source)
            {
                case TSource[] array:
                    span = array;
                    return true;
#if NET
                case List<TSource> list:
                    span = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(list);
                    return true;
#endif
                default:
                    span = default;
                    return false;
            }
        }
#endif
    }
}
