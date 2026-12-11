using System;
using System.Threading;

namespace Kwerty.DviZe.Common;

public static class Disposable
{
    /// <summary>
    /// A no-op <see cref="IDisposable"/>.
    /// </summary>
    public static readonly IDisposable Null = new NullDisposable();

    /// <summary>
    /// Creates an <see cref="IDisposable"/> that calls <paramref name="callback"/> the first time it's disposed.
    /// </summary>
    public static IDisposable FromCallback(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));
        return new DisposableCallback(callback);
    }

    sealed class DisposableCallback(Action callback) : IDisposable
    {
        bool disposed;

        public void Dispose()
        {
            if (!Interlocked.Exchange(ref disposed, true))
            {
                callback();
            }
        }
    }

    sealed class NullDisposable() : IDisposable
    {
        public void Dispose()
        {
        }
    }
}
