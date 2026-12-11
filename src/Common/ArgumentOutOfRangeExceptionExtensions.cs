using System;
using System.Runtime.CompilerServices;

namespace Kwerty.DviZe.Common;

public static class ArgumentOutOfRangeExceptionExtensions
{
    extension(ArgumentOutOfRangeException)
    {
        /// <summary>
        /// Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is less than
        /// <paramref name="min"/> or greater than <paramref name="max"/>.
        /// </summary>
        public static void ThrowIfOutOfRange<T>(T value, T min, T max, [CallerArgumentExpression(nameof(value))] string paramName = null)
            where T : IComparable<T>
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, min, paramName);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, max, paramName);
        }
    }
}
