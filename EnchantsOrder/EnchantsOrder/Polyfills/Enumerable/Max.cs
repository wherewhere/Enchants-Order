#if NETFRAMEWORK && !NET35_OR_GREATER
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;

namespace System.Linq
{
    internal static partial class Enumerable
    {
        /// <summary>
        /// Returns the maximum value in a sequence of <see cref="ulong"/> values.
        /// </summary>
        /// <param name="source">A sequence of <see cref="ulong"/> values to determine the maximum value of.</param>
        /// <returns>The maximum value in the sequence.</returns>
        public static ulong Max(this IEnumerable<ulong> source)
        {
            ArgumentNullException.ThrowIfNull(source);

            using IEnumerator<ulong> e = source.GetEnumerator();
            if (!e.MoveNext())
            {
                ThrowHelper.ThrowNoElementsException();
            }

            ulong value = e.Current;
            while (e.MoveNext())
            {
                ulong x = e.Current;
                if (x > value)
                {
                    value = x;
                }
            }

            return value;
        }

        private partial class ThrowHelper
        {
            [DoesNotReturn]
            internal static void ThrowNoElementsException() => throw new InvalidOperationException("Sequence contains no elements.");
        }
    }
}
#else
[assembly: System.Runtime.CompilerServices.TypeForwardedTo(typeof(System.Linq.Enumerable))]
#endif