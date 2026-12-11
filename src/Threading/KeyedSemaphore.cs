using Kwerty.DviZe.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Threading;

public sealed class KeyedSemaphore<TKey>
{
    readonly Lock lockObj = new();
    readonly Dictionary<TKey, Entry> entries = [];

    /// <summary>
    /// Waits for the key, then holds it until the returned <see cref="IDisposable"/> is disposed.
    /// </summary>
    public async Task<IDisposable> WaitAsync(TKey key, CancellationToken cancellationToken = default)
    {
        Entry entry;

        lock (lockObj)
        {
            if (!entries.TryGetValue(key, out entry))
            {
                entry = new Entry();
                entries.Add(key, entry);
            }

            entry.userCount++;
        }

        try
        {
            await entry.semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            Leave(key, entry);
            throw;
        }

        return Disposable.FromCallback(() =>
        {
            entry.semaphore.Release();
            Leave(key, entry);
        });
    }

    void Leave(TKey key, Entry entry)
    {
        lock (lockObj)
        {
            if (--entry.userCount == 0)
            {
                entries.Remove(key);
            }
        }
    }

    sealed class Entry
    {
        public readonly SemaphoreSlim semaphore = new(1);
        public int userCount;
    }
}
