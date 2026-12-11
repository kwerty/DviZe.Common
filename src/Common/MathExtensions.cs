using System;
using System.Numerics;

namespace Kwerty.DviZe.Common;

public static class MathExtensions
{
    extension(Math)
    {
        /// <summary>
        /// Rounds to the nearest integral value using <see cref="MidpointRounding.AwayFromZero"/>,
        /// also known as schoolbook or commercial rounding.
        /// </summary>
        public static T RoundAway<T>(T value) where T : IFloatingPoint<T>
        {
            return T.Round(value, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Rounds to the given number of fractional digits using <see cref="MidpointRounding.AwayFromZero"/>,
        /// also known as schoolbook or commercial rounding.
        /// </summary>
        public static T RoundAway<T>(T value, int digits) where T : IFloatingPoint<T>
        {
            return T.Round(value, digits, MidpointRounding.AwayFromZero);
        }
    }
}
