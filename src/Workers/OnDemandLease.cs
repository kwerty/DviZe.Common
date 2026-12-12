using System;

namespace Kwerty.DviZe.Workers;

public sealed class OnDemandLease<TWorker>(TWorker worker, IDisposable releaser, bool mayHaveStartedWorker)
    : WorkerLease<TWorker>(worker, releaser) where TWorker : Worker
{
    public bool MayHaveStartedWorker => mayHaveStartedWorker;
}
