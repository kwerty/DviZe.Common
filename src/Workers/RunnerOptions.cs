using System;

namespace Kwerty.DviZe.Workers;

public sealed class RunnerOptions
{
    /// <summary>
    /// The maximum number of concurrent workers, or null for no limit.
    /// </summary>
    public int? MaxConcurrentWorkers
    {
        get;
        init
        {
            if (value != null)
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value.Value, nameof(value));
            }

            field = value;
        }
    }

    /// <summary>
    /// Whether a start at capacity waits for a running worker to stop, rather than throwing.
    /// </summary>
    public bool WaitWhenAtCapacity { get; init; }

    public static readonly RunnerOptions Default = new();
}
