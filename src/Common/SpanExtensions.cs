using System;
using System.Numerics;

namespace Kwerty.DviZe.Common;

public static class SpanExtensions
{
    extension<T>(ReadOnlySpan<T> span) where T : IBinaryInteger<T>, IMinMaxValue<T>
    {
        /// <summary>
        /// Divides the span into sequences of consecutive integers.
        /// </summary>
        public SpanSequenceEnumerator<T> EnumerateSequences() => new(span);
    }

    public ref struct SpanSequenceEnumerator<T> where T : IBinaryInteger<T>, IMinMaxValue<T>
    {
        ReadOnlySpan<T> remaining;

        internal SpanSequenceEnumerator(ReadOnlySpan<T> span)
        {
            remaining = span;
        }

        public ReadOnlySpan<T> Current { get; private set; }

        public readonly SpanSequenceEnumerator<T> GetEnumerator() => this;

        public bool MoveNext()
        {
            if (remaining.IsEmpty)
            {
                return false;
            }

            var length = 1;

            while (length < remaining.Length)
            {
                var previous = remaining[length - 1];
                var value = remaining[length];

                if (previous == T.MaxValue
                    || value != previous + T.One)
                {
                    break;
                }

                length++;
            }

            Current = remaining[..length];
            remaining = remaining[length..];
            return true;
        }
    }
}
