using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Workers;

/// <summary>
/// Executes and manages multiple instances of workers of type <typeparamref name="TWorker"/>.
/// </summary>
public sealed class Runner<TWorker> : IAsyncDisposable where TWorker : Worker
{
    readonly Lock lockObj = new();
    readonly RunnerOptions options;
    readonly ILoggerFactory loggerFactory;
    readonly List<WorkerContext<TWorker>> workerContexts = [];
    TaskCompletionSource wakeSrc;
    bool closed;

    public Runner(RunnerOptions options, ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(options, nameof(options));
        ArgumentNullException.ThrowIfNull(loggerFactory, nameof(loggerFactory));

        this.options = options;
        this.loggerFactory = loggerFactory;
    }

    public Runner(ILoggerFactory loggerFactory)
        : this(RunnerOptions.Default, loggerFactory)
    {
    }

    public async Task StartWorkerAsync(TWorker worker, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(worker, nameof(worker));

        var workerContext = new WorkerContext<TWorker>(worker, loggerFactory);

        while (true)
        {
            Task wake;

            lock (lockObj)
            {
                ObjectDisposedException.ThrowIf(closed, this);

                // Stopped workers are excluded since their removal lags behind the state change.
                if (!options.MaxConcurrentWorkers.HasValue
                    || workerContexts.Count(x => x.State != WorkerState.Stopped) < options.MaxConcurrentWorkers)
                {
                    workerContexts.Add(workerContext);
                    break;
                }
                else if (options.WaitWhenAtCapacity)
                {
                    wakeSrc ??= new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    wake = wakeSrc.Task;
                }
                else
                {
                    throw new InvalidOperationException(); // At capacity.
                }
            }

            await wake.WaitAsync(cancellationToken).ConfigureAwait(false);
        }

        try
        {
            await workerContext.StartAsync(cancellationToken).ConfigureAwait(false); // May throw ObjectDisposedException.
        }
        catch
        {
            RemoveWorkerContext();
            throw;
        }

        // Stopped continues asynchronously, so removal lags behind the state change.
        _ = workerContext.Stopped.ContinueWith(_ => RemoveWorkerContext(),
            CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);

        void RemoveWorkerContext()
        {
            lock (lockObj)
            {
                workerContexts.Remove(workerContext); // Disposal unnecessary.
                wakeSrc?.SetResult();
                wakeSrc = null;
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        List<WorkerContext<TWorker>> workerContexts = null;

        lock (lockObj)
        {
            if (closed)
            {
                return;
            }

            closed = true;

            workerContexts = this.workerContexts.ToList();
        }

        await Parallel.ForEachAsync(workerContexts, (ctx, _) => ctx.DisposeAsync()).ConfigureAwait(false);
    }
}
