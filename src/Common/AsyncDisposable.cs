using System;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Common;

public static class AsyncDisposable
{
    /// <summary>
    /// A no-op <see cref="IAsyncDisposable"/>.
    /// </summary>
    public static readonly IAsyncDisposable Null = new NullDisposable();

    sealed class NullDisposable() : IAsyncDisposable
    {
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
