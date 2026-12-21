using System.Numerics;

namespace WpfGfxShape.Core;

internal sealed class GradientTexture
{
    private const int MaxTexels = 1024;
    private const float CoincidenceTolerance = 10 * 1.192092896e-7f;
    private readonly uint[] _texels;
    private readonly Matrix3x2 _sampleToTexture;
    private readonly Vector2 _focus;
    private readonly bool _radial;
    private readonly bool _focal;
    private readonly float _radius;

    private GradientTexture(uint[] texels, Matrix3x2 sampleToTexture, float radius, Vector2 focus,
        bool radial, bool focal, MilGradientSpreadMethod spread)
    {
        _texels = texels;
        _sampleToTexture = sampleToTexture;
        _radius = radius;
        _focus = focus;
        _radial = radial;
        _focal = focal;
        Spread = spread;
    }

    internal ReadOnlySpan<uint> Texels => _texels;
    internal MilGradientSpreadMethod Spread { get; }
    internal Matrix3x2 SampleToTexture => _sampleToTexture;
    internal float Radius => _radius;
    internal Vector2 Focus => _focus;
    internal bool IsRadial => _radial;
    internal bool IsFocal => _focal;

    internal static GradientTexture CreateConstant(uint premultipliedColor) =>
        new([premultipliedColor], default, 0, default, false, false, MilGradientSpreadMethod.Pad);

    // Empty and single-stop brushes stay on their separate realization paths.
    internal static GradientTexture? Create(ReadOnlySpan<RealizedGradientStop> source, GradientBrushValues values,
        bool radial, MilRectD bounds, GeneratedImageTransform worldToSample)
    {
        if (source.Length < 2) return null;
        bool pad = values.Spread == MilGradientSpreadMethod.Pad;
        bool reflect = values.Spread == MilGradientSpreadMethod.Reflect;
        bool focal = radial && (values.Origin.X != values.Start.X || values.Origin.Y != values.Start.Y);
        var brush = GetBrushTransform(values, bounds);
        var world = ToMatrix(worldToSample);
        var start = Map(values.Start.X, values.Start.Y);
        var end = radial ? Map(values.Start.X + values.RadiusX, values.Start.Y) : Map(values.End.X, values.End.Y);
        var direction = radial ? Map(values.Start.X, values.Start.Y - values.RadiusY)
            : start + new Vector2(-(end.Y - start.Y), end.X - start.X);
        var focus = focal ? ToSample(Map(values.Origin.X, values.Origin.Y)) : default;
        start = ToSample(start);
        end = ToSample(end);
        direction = ToSample(direction);
        var span = end - start;
        var contour = direction - start;
        if (!radial)
        {
            float length = contour.Length();
            if (length > 0 && float.IsFinite(length))
            {
                var normal = new Vector2(contour.Y, -contour.X) / length;
                span = normal * Vector2.Dot(span, normal);
                span = (start + span) - start;
            }
            else span = default;
        }

        float distance = radial ? MathF.Max(span.Length(), contour.Length()) : span.Length();
        bool degenerate = !radial && !(distance > 0);
        float spanLength = reflect ? distance * 2 : distance;
        spanLength = spanLength >= 0 ? MathF.Min(spanLength, MaxTexels) : 0;
        int count = 1;
        if (!degenerate)
        {
            int requested = pad
                ? (spanLength >= 1 ? (int)spanLength : spanLength >= 1f / 256 ? 1 : 0) + (radial ? 1 : 2)
                : Math.Max((int)spanLength, 1);
            count = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Min(requested, MaxTexels));
            if (!pad) spanLength = MathF.Max(spanLength, 1);
        }

        int first = pad && !radial && count > 1 ? 1 : 0;
        int generated = pad ? count - first - 1 : reflect && count > 1 ? count / 2 : count;
        float radius = generated;
        Matrix3x2 mapping = default;
        if (count > 1)
        {
            if (radial)
            {
                if (radius == 0 || !Matrix3x2.Invert(new(span.X / radius, span.Y / radius,
                    contour.X / radius, contour.Y / radius, start.X, start.Y), out mapping)
                    || !float.IsFinite(mapping.M11) || !float.IsFinite(mapping.M12)
                    || !float.IsFinite(mapping.M21) || !float.IsFinite(mapping.M22)
                    || !float.IsFinite(mapping.M31) || !float.IsFinite(mapping.M32))
                {
                    count = 1;
                    generated = pad ? 0 : 1;
                    radius = 0;
                    mapping = default;
                }
            }
            else
            {
                var basePoint = start;
                Vector2 scale;
                if (spanLength < 1)
                {
                    var normal = span / distance;
                    if (generated > 0) basePoint -= normal * (0.5f * (1 - spanLength));
                    scale = normal * Math.Max(1, generated);
                }
                else scale = span * (generated / Vector2.Dot(span, span));
                mapping = new(scale.X, 0, scale.Y, 0, first - Vector2.Dot(basePoint, scale), 0);
            }
        }

        var stops = PrepareStops(source, values.ColorMode, out var startColor, out var endColor);
        if (!radial && spanLength > 0 && spanLength < 1 && generated > 0)
        {
            float shift = 0.5f * (1 - spanLength);
            for (int i = 0; i < stops.Count; i++)
                stops[i] = stops[i] with { Position = stops[i].Position * spanLength + shift };
            stops.Insert(0, new(0, startColor));
            stops.Add(new(1, endColor));
            stops = NormalizeStops(stops.ToArray(), out startColor, out endColor);
        }

        var texels = new uint[count];
        if (first != 0) texels[0] = Pack(startColor, values.ColorMode);
        if (pad) texels[^1] = Pack(endColor, values.ColorMode);
        Fill(stops, texels.AsSpan(first, generated), values.ColorMode);
        if (reflect && count > 1)
            for (int i = 0; i < generated; i++) texels[count - i - 1] = texels[i];
        return new(texels, mapping, radius, Vector2.Transform(focus, mapping), radial, focal, values.Spread);

        Vector2 Map(double px, double py)
        {
            var point = new Vector2((float)px, (float)py);
            if (values.MappingMode == MilBrushMappingMode.RelativeToBoundingBox)
                point = new((float)bounds.X + point.X * (float)bounds.Width,
                    (float)bounds.Y + point.Y * (float)bounds.Height);
            return point;
        }

        Vector2 ToSample(Vector2 point) => Vector2.Transform(Vector2.Transform(point, brush), world);
    }

    internal float GetTexelPosition(float x, float y)
    {
        if (_texels.Length == 1) return 0;
        var point = Vector2.Transform(new(x, y), _sampleToTexture);
        if (!_radial) return point.X - 0.5f;
        if (!_focal) return Math.Clamp(point.Length() - 0.5f, 0, short.MaxValue);

        var ray = point - _focus;
        float a = Vector2.Dot(ray, ray);
        var firstRegion = ray + _focus * (0.5f / _radius);
        if (a < 0.0001f && firstRegion.LengthSquared() < 0.25f) return 0;
        float cross = ray.X * _focus.Y - ray.Y * _focus.X;
        float discriminant = 4 * (_radius * _radius * a - cross * cross);
        float position = (a * (2 * _radius)) / (MathF.Sqrt(discriminant) - 2 * Vector2.Dot(_focus, ray));
        return position >= 0 && position - 0.5f <= 32767 ? MathF.Max(0, position - 0.5f) : _texels.Length - 1;
    }

    internal uint Sample(int x, int y)
    {
        int last = _texels.Length - 1;
        if (last == 0) return _texels[0];
        bool pad = Spread == MilGradientSpreadMethod.Pad;
        long fixedPosition;
        if (_radial)
        {
            float position = GetTexelPosition(x + 0.5f, y + 0.5f);
            fixedPosition = (long)MathF.Floor(position * 65536 + 0.5f);
        }
        else
        {
            float m11 = _sampleToTexture.M11, m21 = _sampleToTexture.M21;
            float offset = _sampleToTexture.M31 + (m11 + m21) * 0.5f - 0.5f;
            fixedPosition = (long)x * ToFixed(m11) + (long)y * ToFixed(m21) + ToFixed(offset);
        }

        long index = fixedPosition >> 16;
        if (pad && index < 0) return _texels[0];
        if (pad && index >= last) return _texels[last];
        int a = (int)(index & last), b = (a + 1) & last;
        int weight = (int)((fixedPosition >> 8) & 255);
        uint result = 0;
        for (int shift = 0; shift < 32; shift += 8)
        {
            int left = (byte)(_texels[a] >> shift), right = (byte)(_texels[b] >> shift);
            result |= (uint)((left * (256 - weight) + right * weight + 128) >> 8) << shift;
        }
        return result;

        long ToFixed(float value)
        {
            double scaled = MathF.Round((pad ? value : value % _texels.Length) * 65536);
            return (long)Math.Clamp(scaled, int.MinValue, int.MaxValue);
        }
    }

    private static Matrix3x2 GetBrushTransform(GradientBrushValues values, MilRectD bounds)
    {
        var absolute = ToMatrix(values.Transform);
        if (values.RelativeTransform == GeneratedImageTransform.Identity || bounds.Width == 0 || bounds.Height == 0)
            return absolute;
        var r = ToMatrix(values.RelativeTransform);
        float x = (float)bounds.X, y = (float)bounds.Y, w = (float)bounds.Width, h = (float)bounds.Height;
        float wOverH = w / h, hOverW = h / w;
        var relative = new Matrix3x2(r.M11, r.M12 * hOverW, r.M21 * wOverH, r.M22,
            r.M31 * w - r.M11 * x - r.M21 * y * wOverH + x,
            r.M32 * h - r.M12 * x * hOverW - r.M22 * y + y);
        return relative * absolute;
    }

    private static Matrix3x2 ToMatrix(GeneratedImageTransform value)
        => new((float)value.ScaleX, (float)value.M12, (float)value.M21, (float)value.ScaleY, (float)value.X, (float)value.Y);

    private static List<RealizedGradientStop> PrepareStops(ReadOnlySpan<RealizedGradientStop> source,
        MilColorInterpolationMode mode, out MilColorF start, out MilColorF end)
    {
        // Stable ordering preserves the two sides of coincident stops.
        var sorted = source.ToArray().OrderBy(static stop => stop.Position).ToArray();
        if (mode == MilColorInterpolationMode.SRgbLinearInterpolation)
            for (int i = 0; i < sorted.Length; i++)
            {
                var color = sorted[i].Color;
                uint rgb = Direct3D9SoftwareRenderTargetSurface.ConvertToSrgb(color, premultiply: false);
                sorted[i] = sorted[i] with { Color = new(Clamp(color.Alpha), (byte)(rgb >> 16) / 255f,
                    (byte)(rgb >> 8) / 255f, (byte)rgb / 255f) };
            }

        return NormalizeStops(sorted, out start, out end);
    }

    private static List<RealizedGradientStop> NormalizeStops(RealizedGradientStop[] sorted,
        out MilColorF start, out MilColorF end)
    {
        int index = 0;
        while (index < sorted.Length && Before(sorted[index].Position, 0)) index++;
        MilColorF first;
        if (index < sorted.Length && Close(sorted[index].Position, 0))
        {
            start = sorted[index++].Color;
            while (index < sorted.Length && Close(sorted[index].Position, 0)) index++;
            first = sorted[index - 1].Color;
        }
        else start = first = Boundary(sorted, index, 0);

        List<RealizedGradientStop> result = [new(0, first)];
        while (index < sorted.Length && Before(sorted[index].Position, 1))
        {
            var left = sorted[index++];
            result.Add(left);
            int next = index;
            while (index < sorted.Length && Before(sorted[index].Position, 1)
                && Close(left.Position, sorted[index].Position)) index++;
            if (index > next) result.Add(sorted[index - 1] with { Position = left.Position });
        }

        MilColorF last;
        if (index < sorted.Length && Close(sorted[index].Position, 1))
        {
            last = sorted[index++].Color;
            while (index < sorted.Length && Close(sorted[index].Position, 1)) index++;
            end = sorted[index - 1].Color;
        }
        else end = last = Boundary(sorted, index, 1);
        result.Add(new(1, last));
        return result;
    }

    private static MilColorF Boundary(RealizedGradientStop[] sorted, int index, float position)
        => index == 0 ? sorted[0].Color : index == sorted.Length ? sorted[^1].Color
            : Interpolate(sorted[index - 1], sorted[index], position);

    private static bool Close(float a, float b) => MathF.Abs((a - b) / (b == 0 ? 1 : b)) < CoincidenceTolerance;
    private static bool Before(float a, float b) => a < b && !Close(a, b);

    private static void Fill(List<RealizedGradientStop> stops, Span<uint> target, MilColorInterpolationMode mode)
    {
        if (target.IsEmpty) return;
        float width = 1f / target.Length;
        int stopIndex = 0;
        for (int i = 0; i < target.Length; i++)
        {
            float left = i * width, right = (i + 1) * width;
            while (stopIndex + 1 < stops.Count - 1 && stops[stopIndex + 1].Position <= left) stopIndex++;
            MilColorF color;
            if (stops[stopIndex + 1].Position >= right)
                color = Interpolate(stops[stopIndex], stops[stopIndex + 1], left + width * 0.5f);
            else
            {
                Vector4 sum = default;
                for (int j = stopIndex; j < stops.Count - 1 && stops[j].Position < right; j++)
                {
                    float begin = MathF.Max(left, stops[j].Position);
                    float length = MathF.Min(right, stops[j + 1].Position) - begin;
                    if (!(length > CoincidenceTolerance)) continue;
                    var contribution = Interpolate(stops[j], stops[j + 1], begin + length * 0.5f);
                    sum += new Vector4(contribution.Red, contribution.Green, contribution.Blue, contribution.Alpha)
                        * (length * target.Length);
                }
                color = new(sum.W, sum.X, sum.Y, sum.Z);
            }
            target[i] = Pack(color, mode);
        }
    }

    private static MilColorF Interpolate(RealizedGradientStop left, RealizedGradientStop right, float position)
    {
        float b = (position - left.Position) / (right.Position - left.Position);
        float a = 1 - b;
        return new(left.Color.Alpha * a + right.Color.Alpha * b, left.Color.Red * a + right.Color.Red * b,
            left.Color.Green * a + right.Color.Green * b, left.Color.Blue * a + right.Color.Blue * b);
    }

    private static uint Pack(MilColorF color, MilColorInterpolationMode mode)
    {
        float a = MathF.Min(color.Alpha, 1), r = MathF.Min(color.Red, 1), g = MathF.Min(color.Green, 1), b = MathF.Min(color.Blue, 1);
        if (mode == MilColorInterpolationMode.SRgbLinearInterpolation)
            return (ToByte(a) << 24) | (ToByte(r * a) << 16) | (ToByte(g * a) << 8) | ToByte(b * a);
        if (!(a > 0)) return 0;
        uint straight = Direct3D9SoftwareRenderTargetSurface.ConvertToSrgb(
            new(a, (r * a) / a, (g * a) / a, (b * a) / a), premultiply: false);
        uint alpha = straight >> 24;
        return (alpha << 24) | (Multiply((byte)(straight >> 16), alpha) << 16)
            | (Multiply((byte)(straight >> 8), alpha) << 8) | Multiply((byte)straight, alpha);
    }

    private static float Clamp(float value) => value >= 0 ? MathF.Min(value, 1) : 0;
    private static uint ToByte(float value) => (uint)MathF.Floor(Clamp(value) * 255 + 0.5f);
    private static uint Multiply(uint value, uint alpha) => (value * alpha + 127) / 255;
}
