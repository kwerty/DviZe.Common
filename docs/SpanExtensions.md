# SpanExtensions

Extension methods for `ReadOnlySpan<T>`.

```csharp
public SpanSequenceEnumerator<T> EnumerateSequences();
```

Divides the span into slices of consecutive integers without allocating.

Values are read in the supplied order, so you would typically sort first.

## Example

```csharp
Span<int> ids = [11, 67, 2, 10, 1, 12];

ids.Sort(); // Sorted in place, this is now [1, 2, 10, 11, 12, 67].

foreach (var sequence in ids.EnumerateSequences())
{
    // [1, 2]
    // then [10, 11, 12]
    // then [67]
}
```
