using Kwerty.DviZe.Common;
using System;
using System.Globalization;

namespace Kwerty.DviZe.Color;

public readonly struct DviZeColor(byte r, byte g, byte b, byte a = byte.MaxValue) : IEquatable<DviZeColor>
{
    public byte R => r;

    public byte G => g;

    public byte B => b;

    public byte A => a;

    /// <summary>
    /// Creates a random opaque color.
    /// </summary>
    public static DviZeColor CreateRandom()
    {
        var r = (byte)Random.Shared.Next(byte.MinValue, byte.MaxValue + 1);
        var g = (byte)Random.Shared.Next(byte.MinValue, byte.MaxValue + 1);
        var b = (byte)Random.Shared.Next(byte.MinValue, byte.MaxValue + 1);
        return new DviZeColor(r, g, b, byte.MaxValue);
    }

    /// <summary>
    /// Parses a color written as RRGGBB or RRGGBBAA, with or without a leading #.
    /// </summary>
    /// <exception cref="FormatException" />
    public static DviZeColor FromHex(string str)
    {
        ArgumentNullException.ThrowIfNull(str, nameof(str));

        // AllowHexSpecifier just means the digits are read as hex.

        str = str.TrimStart('#');

        if (str.Length == 6)
        {
            var r = byte.Parse(str.AsSpan(0, 2), NumberStyles.AllowHexSpecifier);
            var g = byte.Parse(str.AsSpan(2, 2), NumberStyles.AllowHexSpecifier);
            var b = byte.Parse(str.AsSpan(4, 2), NumberStyles.AllowHexSpecifier);
            return new DviZeColor(r, g, b, byte.MaxValue);
        }
        else if (str.Length == 8)
        {
            var r = byte.Parse(str.AsSpan(0, 2), NumberStyles.AllowHexSpecifier);
            var g = byte.Parse(str.AsSpan(2, 2), NumberStyles.AllowHexSpecifier);
            var b = byte.Parse(str.AsSpan(4, 2), NumberStyles.AllowHexSpecifier);
            var a = byte.Parse(str.AsSpan(6, 2), NumberStyles.AllowHexSpecifier);
            return new DviZeColor(r, g, b, a);
        }

        throw new FormatException($"'{str}' is not a recognized hex color format. Expected RRGGBB or RRGGBBAA.");
    }

    /// <summary>
    /// Returns the color with the given alpha, from 0 (transparent) to 1 (opaque).
    /// </summary>
    public DviZeColor WithAlpha(double alpha)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(alpha, 0, 1.0, nameof(alpha));
        return new DviZeColor(R, G, B, ToByte(alpha));
    }

    /// <summary>
    /// Composites the colors in order, the first being the bottom layer.
    /// </summary>
    public static DviZeColor Composite(params ReadOnlySpan<DviZeColor> colors)
    {
        if (colors.IsEmpty)
        {
            return default;
        }

        // A fully opaque layer hides everything below.
        var start = 0;
        for (var i = colors.Length - 1; i > 0; i--)
        {
            if (colors[i].A == byte.MaxValue)
            {
                start = i;
                break;
            }
        }

        var r = ToDouble(colors[start].R);
        var g = ToDouble(colors[start].G);
        var b = ToDouble(colors[start].B);
        var a = ToDouble(colors[start].A);

        foreach (var color in colors.Slice(start + 1))
        {
            if (color.A == 0)
            {
                continue;
            }

            var colorA = ToDouble(color.A);
            var mergedA = double.Lerp(a, 1.0, colorA);
            var t = colorA / mergedA;
            r = double.Lerp(r, ToDouble(color.R), t);
            g = double.Lerp(g, ToDouble(color.G), t);
            b = double.Lerp(b, ToDouble(color.B), t);
            a = mergedA;
        }

        return new DviZeColor(ToByte(r), ToByte(g), ToByte(b), ToByte(a));
    }

    /// <summary>
    /// Creates a gradient of the given size, its colors spaced evenly from position 0 to 1 and blended between the
    /// stops, which must be in position order. Two stops at one position make a hard edge.
    /// </summary>
    public static DviZeColor[] Gradient(ReadOnlySpan<(DviZeColor Color, double Position)> stops, int size)
    {
        if (stops.IsEmpty)
        {
            throw new ArgumentException("Expected at least one stop.", nameof(stops));
        }

        for (var i = 1; i < stops.Length; i++)
        {
            if (stops[i].Position < stops[i - 1].Position)
            {
                throw new ArgumentException("Expected stops ordered by position, in ascending order.", nameof(stops));
            }
        }

        ArgumentOutOfRangeException.ThrowIfNegative(size, nameof(size));

        var gradient = new DviZeColor[size];
        var stopIndex = 0;

        // The gradient runs from 0 to 1, each stop's color placed at its position (eg.. 0.1, 0.7, 0.9).
        // Between two stops, the color blends from one to the other.
        // Before the first stop, it's the first stop's color.
        // After the last stop, it's the last stop's color.
        // The gradient is sampled 'size' times, at evenly spaced positions (pos).
        for (var i = 0; i < gradient.Length; i++)
        {
            var pos = gradient.Length == 1 ? 0 : i / (double)(gradient.Length - 1);

            // Find the next stop whose position is after pos.
            while (stopIndex < stops.Length
                && stops[stopIndex].Position <= pos)
            {
                stopIndex++;
            }

            if (stopIndex == 0)
            {
                gradient[i] = stops[0].Color;
            }
            else if (stopIndex == stops.Length)
            {
                gradient[i] = stops[^1].Color;
            }
            else
            {
                var lowerStop = stops[stopIndex - 1];
                var upperStop = stops[stopIndex];
                var t = (pos - lowerStop.Position) / (upperStop.Position - lowerStop.Position);

                var r = ToByte(double.Lerp(ToDouble(lowerStop.Color.R), ToDouble(upperStop.Color.R), t));
                var g = ToByte(double.Lerp(ToDouble(lowerStop.Color.G), ToDouble(upperStop.Color.G), t));
                var b = ToByte(double.Lerp(ToDouble(lowerStop.Color.B), ToDouble(upperStop.Color.B), t));
                var a = ToByte(double.Lerp(ToDouble(lowerStop.Color.A), ToDouble(upperStop.Color.A), t));

                gradient[i] = new DviZeColor(r, g, b, a);
            }
        }

        return gradient;
    }

    public override string ToString()
    {
        return A == byte.MaxValue
            ? $"#{R:X2}{G:X2}{B:X2}"
            : $"#{R:X2}{G:X2}{B:X2}{A:X2}";
    }

    public bool Equals(DviZeColor other)
    {
        return R == other.R
            && G == other.G
            && B == other.B
            && A == other.A;
    }

    public override bool Equals(object obj)
    {
        return obj is DviZeColor other && Equals(other);
    }

    public override int GetHashCode()
        => HashCode.Combine(R, G, B, A);

    public static bool operator ==(DviZeColor left, DviZeColor right)
        => left.Equals(right);

    public static bool operator !=(DviZeColor left, DviZeColor right)
        => !left.Equals(right);

    static double ToDouble(byte value)
    {
        return value / 255.0;
    }

    static byte ToByte(double value)
    {
        return (byte)Math.RoundAway(255 * value);
    }

    public static readonly DviZeColor Black = new(0x00, 0x00, 0x00);

    public static readonly DviZeColor Silver = new(0xC0, 0xC0, 0xC0);

    public static readonly DviZeColor Gray = new(0x80, 0x80, 0x80);

    public static readonly DviZeColor White = new(0xFF, 0xFF, 0xFF);

    public static readonly DviZeColor Maroon = new(0x80, 0x00, 0x00);

    public static readonly DviZeColor Red = new(0xFF, 0x00, 0x00);

    public static readonly DviZeColor Purple = new(0x80, 0x00, 0x80);

    public static readonly DviZeColor Fuchsia = new(0xFF, 0x00, 0xFF);

    public static readonly DviZeColor Green = new(0x00, 0x80, 0x00);

    public static readonly DviZeColor Lime = new(0x00, 0xFF, 0x00);

    public static readonly DviZeColor Olive = new(0x80, 0x80, 0x00);

    public static readonly DviZeColor Yellow = new(0xFF, 0xFF, 0x00);

    public static readonly DviZeColor Navy = new(0x00, 0x00, 0x80);

    public static readonly DviZeColor Blue = new(0x00, 0x00, 0xFF);

    public static readonly DviZeColor Teal = new(0x00, 0x80, 0x80);

    public static readonly DviZeColor Aqua = new(0x00, 0xFF, 0xFF);
}
