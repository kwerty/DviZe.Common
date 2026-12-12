# Runner&lt;TWorker&gt;

A runner which executes and manages multiple workers of type `TWorker`.

## Constructors

```csharp
public Runner(ILoggerFactory loggerFactory);
public Runner(RunnerOptions options, ILoggerFactory loggerFactory);
```

`loggerFactory` will be used to log any unhandled exceptions that occur when a worker is starting or stopping.

### RunnerOptions

| Property                  | Type      | Description
| :--                       | :--       | :--
| `MaxConcurrentWorkers`    | `int?`    | The maximum number of concurrent workers, or null for no limit.
| `WaitWhenAtCapacity`      | `bool`    | Whether a start at capacity waits for a running worker to stop, rather than throwing.

## Members

### StartWorkerAsync

```csharp
public Task StartWorkerAsync(TWorker worker, CancellationToken cancellationToken = default);
```

Takes ownership of a worker, then asynchronously starts it.

If the worker's `OnStartingAsync` runs synchronously, so does this method, unless it has to wait for capacity.

If the worker's `OnStartingAsync` throws an exception, it will be thrown here.

Waits for capacity if `WaitWhenAtCapacity` is set, or if a worker is stopping. Otherwise throws `InvalidOperationException` if the runner is at capacity.

Throws `InvalidOperationException` if the worker is owned elsewhere.

Throws `ObjectDisposedException` if this runner has been disposed.

### DisposeAsync

```csharp
public ValueTask DisposeAsync();
```

Disposes the runner, and begins the process of stopping all workers. Completes once all workers have stopped.

This method will wait for any workers that are still starting, it won't cancel or interrupt them. Once they have finished starting, they will be stopped.

## Examples

First define the runner.

```csharp
var runner = new Runner<MyWorker>(loggerFactory);
```

You can then create and start multiple workers.

```csharp
var worker1 = new MyWorker();
var worker2 = new MyWorker();

await runner.StartWorkerAsync(worker1);
await runner.StartWorkerAsync(worker2);
```

Cleaning up.

```csharp
await runner.DisposeAsync();
```
