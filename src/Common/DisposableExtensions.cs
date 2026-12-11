using System;

namespace Kwerty.DviZe.Common;

public static class DisposableExtensions
{
    extension(IDisposable)
    {
        [Obsolete("Use Disposable.FromCallback.")]
        public static IDisposable FromCallback(Action callback) => Disposable.FromCallback(callback);

        [Obsolete("Use Disposable.Null.")]
        public static IDisposable NullDisposable => Disposable.Null;
    }
}
