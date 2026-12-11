# KeyedSemaphore&lt;TKey&gt;

A semaphore which hands each key to one caller at a time.

## Members

### WaitAsync

```csharp
public Task<IDisposable> WaitAsync(TKey key, CancellationToken cancellationToken = default);
```

Waits for the key, then holds it until the returned `IDisposable` is disposed.

## Examples

A semaphore keyed by a string.

```csharp
var semaphore = new KeyedSemaphore<string>();
```

Acquiring a key.

```csharp
using (await semaphore.WaitAsync("protected-resource"))
{
    // The key is held exclusively here.
}
```
