using System;

namespace Kwerty.DviZe.Common;

public static class TimeSpanExtensions
{
    extension(TimeSpan)
    {
        /// <summary>
        /// The maximum delay accepted by .NET's timers.
        /// </summary>
        public static TimeSpan MaxTimerDelay
        {
#if NET6_0_OR_GREATER
            get => TimeSpan.FromMilliseconds(uint.MaxValue - 1);
#else
            get => TimeSpan.FromMilliseconds(int.MaxValue);
#endif
        }
    }
}
