using System.Collections;
using System.Collections.Generic;

namespace Kwerty.DviZe.Logging;

public class KeyValuePairLogState(IReadOnlyList<KeyValuePair<string, object>> pairs = null)
    : IReadOnlyList<KeyValuePair<string, object>>
{
    List<KeyValuePair<string, object>> computedPairs;

    List<KeyValuePair<string, object>> GetKeyValuePairs()
    {
        if (computedPairs == null)
        {
            List<KeyValuePair<string, object>> newPairs = [];

            if (pairs != null)
            {
                newPairs.AddRange(pairs);
            }

            OnComputingKeyValuePairs(newPairs);
            computedPairs = newPairs;
        }

        return computedPairs;
    }

    IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
        => GetKeyValuePairs().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<KeyValuePair<string, object>>)this).GetEnumerator();

    KeyValuePair<string, object> IReadOnlyList<KeyValuePair<string, object>>.this[int index]
        => GetKeyValuePairs()[index];

    int IReadOnlyCollection<KeyValuePair<string, object>>.Count
        => GetKeyValuePairs().Count;

    /// <summary>
    /// Computes the log state's key/value pairs.
    /// </summary>
    /// <remarks>The result is cached, but may be computed more than once.</remarks>
    protected virtual void OnComputingKeyValuePairs(IList<KeyValuePair<string, object>> pairs) { }
}
