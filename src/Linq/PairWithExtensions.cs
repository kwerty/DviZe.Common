using System;
using System.Collections.Generic;
using System.Linq;

namespace Kwerty.DviZe.Linq;

public static class PairWithExtensions
{
    public static IEnumerable<Pair<TLeft, TRight>> PairWith<TLeft, TRight, TKey>(this IEnumerable<TLeft> left, IEnumerable<TRight> right, Func<TLeft, TKey> leftKeySelector, Func<TRight, TKey> rightKeySelector)
        => PairWith(left, right, leftKeySelector, rightKeySelector, keyComparer: null);

    public static IEnumerable<Pair<TLeft, TRight>> PairWith<TLeft, TRight, TKey>(this IEnumerable<TLeft> left, IEnumerable<TRight> right, Func<TLeft, TKey> leftKeySelector, Func<TRight, TKey> rightKeySelector, IEqualityComparer<TKey> keyComparer)
    {
        var comparer = keyComparer ?? EqualityComparer<TKey>.Default;
        return PairWith(left, right, (l, r) => comparer.Equals(leftKeySelector(l), rightKeySelector(r)));
    }

    public static IEnumerable<Pair<TLeft, TRight>> PairWith<TLeft, TRight>(this IEnumerable<TLeft> left, IEnumerable<TRight> right, Func<TLeft, TRight, bool> comparer)
    {
        var remainingRight = right.ToList();

        foreach (var leftItem in left)
        {
            var didMatch = false;

            for (var i = 0; i < remainingRight.Count; i++)
            {
                var rightItem = remainingRight[i];
                if (comparer(leftItem, rightItem))
                {
                    didMatch = true;
                    remainingRight.RemoveAt(i);

                    yield return new Pair<TLeft, TRight>
                    {
                        IsFullPair = true,
                        Left = leftItem,
                        Right = rightItem,
                    };
                    break;
                }
            }

            if (!didMatch)
            {
                yield return new Pair<TLeft, TRight>
                {
                    Left = leftItem,
                    IsRightEmpty = true,
                };
            }
        }

        foreach (var item in remainingRight)
        {
            yield return new Pair<TLeft, TRight>
            {
                IsLeftEmpty = true,
                Right = item,
            };
        }
    }
}