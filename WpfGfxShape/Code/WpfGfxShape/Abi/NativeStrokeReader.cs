using System.Numerics;
using WpfGfxShape.Core;

namespace WpfGfxShape.Abi;

internal static unsafe class NativeStrokeReader
{
    internal static int Widen(nint shape, nint pen, Matrix4x4 matrix, out SoftwareImageCoverage? coverage)
        => Widen(shape, pen, matrix, out coverage, out _);

    internal static int Widen(nint shape, nint pen, Matrix4x4 matrix, out SoftwareImageCoverage? coverage,
        out MilRectD bounds, bool createCoverage = true, GeneratedImageTransform? toleranceTransform = null,
        Direct3D9SurfaceRect? clip = null, bool managedShape = false, EndTrim? endTrim = null)
    {
        coverage = null;
        bounds = default;
        if (shape == 0 || pen == 0) return Direct3D9Factory.InvalidArgumentHResult;
        float* geometry = (float*)pen;
        float width = geometry[0], height = geometry[1], angle = geometry[2];
        if (!float.IsFinite(width) || !float.IsFinite(height) || !float.IsFinite(angle))
            return Direct3D9Factory.InvalidArgumentHResult;
        bool elliptical = MathF.Abs(width) != MathF.Abs(height) || angle != 0;
        GeneratedImageTransform penToShape = GeneratedImageTransform.Identity;
        GeneratedImageTransform shapeToPen = GeneratedImageTransform.Identity;
        if (elliptical)
        {
            if (width == 0 || height == 0) return Direct3D9Factory.NotImplementedHResult;
            double cos = Math.Cos(angle), sin = Math.Sin(angle);
            penToShape = new(MathF.Abs(width) * cos, MathF.Abs(height) * cos, 0, 0,
                MathF.Abs(width) * sin, -MathF.Abs(height) * sin);
            if (!penToShape.TryInvert(out shapeToPen)) return Direct3D9Factory.InvalidArgumentHResult;
        }
        uint* caps = (uint*)(geometry + 3);
        if (caps[0] > 3 || caps[1] > 3 || caps[2] > 3 || caps[3] > 3)
            return Direct3D9Factory.InvalidArgumentHResult;
        NativePlainPen* native = (NativePlainPen*)pen;
        if (native->StartMarker != 0 || native->EndMarker != 0
            || native->StartShape != 0 || native->EndShape != 0)
            return Direct3D9Factory.NotImplementedHResult;
        uint dashMode = native->DashStyle;
        if (dashMode > 5) return Direct3D9Factory.InvalidArgumentHResult;
        if (elliptical && dashMode != 0) return Direct3D9Factory.NotImplementedHResult;
        GeneratedDashStyleResource? dashStyle = null;
        if (dashMode != 0)
        {
            uint countDashes = native->Dashes.Count;
            uint capacity = native->Dashes.Capacity;
            float* data = native->Dashes.Data;
            if (countDashes < 2 || (countDashes & 1) != 0 || countDashes > capacity
                || countDashes > int.MaxValue || data == null) return Direct3D9Factory.InvalidArgumentHResult;
            var dashes = new double[(int)countDashes];
            for (int i = 0; i < dashes.Length; i++)
            {
                if (!float.IsFinite(data[i])) return Direct3D9Factory.InvalidArgumentHResult;
                dashes[i] = data[i];
            }
            if (!float.IsFinite(native->Offset)) return Direct3D9Factory.InvalidArgumentHResult;
            dashStyle = new(native->Offset, dashes);
        }
        if (matrix.M13 != 0 || matrix.M14 != 0 || matrix.M23 != 0 || matrix.M24 != 0
            || matrix.M31 != 0 || matrix.M32 != 0 || matrix.M33 != 1 || matrix.M34 != 0
            || matrix.M43 != 0 || matrix.M44 != 1) return Direct3D9Factory.NotImplementedHResult;
        var transform = new GeneratedImageTransform(matrix.M11, matrix.M22, matrix.M41, matrix.M42, matrix.M12, matrix.M21);
        if (!float.IsFinite(geometry[7])) return Direct3D9Factory.InvalidArgumentHResult;
        var style = new GeneratedPenResource(elliptical ? 1 : width, Math.Max(1, geometry[7]),
            (MilPenCap)caps[0], (MilPenCap)caps[1], (MilPenCap)caps[2], (MilPenJoin)caps[3], dashStyle);
        var figures = new List<SoftwareStrokeContours.Figure>();
        int result = ReadFigures(shape, transform, figures, managedShape, endTrim, toleranceTransform);
        if (result < 0) return result;
        if (elliptical)
        {
            for (int i = 0; i < figures.Count; i++)
            {
                var figure = figures[i];
                var points = new MilPoint2D[figure.Points.Length];
                for (int j = 0; j < points.Length; j++)
                {
                    var point = shapeToPen.Apply(figure.Points[j].X, figure.Points[j].Y);
                    if (!double.IsFinite(point.X) || !double.IsFinite(point.Y)) return Direct3D9Factory.InvalidArgumentHResult;
                    points[j] = new(point.X, point.Y);
                }
                MilPoint2D? TransformDirection(MilPoint2D? direction)
                {
                    if (direction is not { } value) return null;
                    double x = value.X * shapeToPen.ScaleX + value.Y * shapeToPen.M21;
                    double y = value.X * shapeToPen.M12 + value.Y * shapeToPen.ScaleY;
                    double length = Math.Sqrt(x * x + y * y);
                    return length > 0 && double.IsFinite(length) ? new(x / length, y / length) : null;
                }
                figures[i] = figure with { Points = points,
                    StartTangent = TransformDirection(figure.StartTangent),
                    EndTangent = TransformDirection(figure.EndTangent) };
            }
            transform = transform.Prepend(penToShape);
        }
        return SoftwareStrokeWidening.TryCreate(figures, style, transform, out coverage, out bounds,
            createCoverage, toleranceTransform, clip)
            ? 0 : Direct3D9Factory.NotImplementedHResult;
    }

    internal readonly record struct EndTrim(uint FigureIndex, uint SegmentIndex, double Parameter);

    internal static int ReadFigures(nint shape, GeneratedImageTransform transform,
        List<SoftwareStrokeContours.Figure> figures, bool managedShape, EndTrim? endTrim = null,
        GeneratedImageTransform? toleranceTransform = null)
    {
        if (shape == 0) return Direct3D9Factory.InvalidArgumentHResult;
        const double defaultTolerance = 0.25;
        const double minimumTolerance = 1e-6;
        double tolerance = defaultTolerance;
        if (transform == GeneratedImageTransform.Identity && toleranceTransform is { } device)
        {
            // GetStrokeBounds widens in local space with tolerance divided by GetMaxFactor().
            double a = device.ScaleX * device.ScaleX + device.M12 * device.M12;
            double b = device.ScaleX * device.M21 + device.M12 * device.ScaleY;
            double c = device.M21 * device.M21 + device.ScaleY * device.ScaleY;
            double maxFactor = Math.Sqrt((a + c + Math.Sqrt((a - c) * (a - c) + 4 * b * b)) * .5);
            double adjusted = defaultTolerance / maxFactor;
            // CShapeBase::GetStrokeBounds uses the default for zero and clamps NaN to the minimum.
            if (adjusted != 0) tolerance = adjusted >= minimumTolerance ? adjusted : minimumTolerance;
        }
        void** table = *(void***)shape;
        uint count = managedShape ? ((delegate* unmanaged<nint, uint>)table[4])(shape)
            : ((delegate* unmanaged[Thiscall]<nint, uint>)table[4])(shape);
        for (uint i = 0; i < count; i++)
        {
            nint figure = managedShape ? ((delegate* unmanaged<nint, uint, nint>)table[5])(shape, i)
                : ((delegate* unmanaged[Thiscall]<nint, uint, nint>)table[5])(shape, i);
            if (figure == 0) return Direct3D9Factory.InvalidArgumentHResult;
            int result = ReadFigure(figure, transform, toleranceTransform ?? transform, tolerance, figures, managedShape,
                endTrim?.FigureIndex == i ? endTrim : null);
            if (result < 0) return result;
        }
        return 0;
    }

    private static int ReadFigure(nint figure, GeneratedImageTransform transform, GeneratedImageTransform toleranceTransform,
        double tolerance, List<SoftwareStrokeContours.Figure> figures, bool managedShape, EndTrim? endTrim)
    {
        void** methods = *(void***)figure;
        byte Flag(int slot) => managedShape ? ((delegate* unmanaged<nint, byte>)methods[slot])(figure)
            : ((delegate* unmanaged[Thiscall]<nint, byte>)methods[slot])(figure);
        void Invoke(int slot)
        {
            if (managedShape) ((delegate* unmanaged<nint, void>)methods[slot])(figure);
            else ((delegate* unmanaged[Thiscall]<nint, void>)methods[slot])(figure);
        }
        float* Point(int slot) => (float*)(managedShape ? ((delegate* unmanaged<nint, nint>)methods[slot])(figure)
            : ((delegate* unmanaged[Thiscall]<nint, nint>)methods[slot])(figure));
        bool closed = Flag(4) != 0;
        try
        {
            if (Flag(1) != 0) return 0;
            double endParameter = 1;
            if (!closed && endTrim is { } trim)
            {
                if (!double.IsFinite(trim.Parameter) || trim.Parameter > 1 || Flag(15) == 0)
                    return Direct3D9Factory.InvalidArgumentHResult;
                for (uint segment = 0; segment < trim.SegmentIndex; segment++)
                    if (Flag(17) == 0) return Direct3D9Factory.InvalidArgumentHResult;
                Invoke(19);
                endParameter = trim.Parameter;
            }
            float* start = Point(22);
            if (start == null) return Direct3D9Factory.InvalidArgumentHResult;
            var points = new List<MilPoint2D> { new(start[0], start[1]) };
            var joins = new List<bool> { false };
            MilPoint2D? firstTangent = null, lastTangent = null;
            const double squaredLengthFuzz = 1e-4;
            double cubicFuzz = closed ? 0 : tolerance * tolerance * squaredLengthFuzz;
            double WideningLengthSquared(double dx, double dy)
            {
                double x = dx * transform.ScaleX + dy * transform.M21;
                double y = dx * transform.M12 + dy * transform.ScaleY;
                return x * x + y * y;
            }
            MilPoint2D? Direction(MilPoint2D origin, double fuzz, params ReadOnlySpan<MilPoint2D> candidates)
            {
                foreach (var candidate in candidates)
                {
                    double dx = candidate.X - origin.X, dy = candidate.Y - origin.Y;
                    if (fuzz > 0 && WideningLengthSquared(dx, dy) <= fuzz) continue;
                    double length = Math.Sqrt(dx * dx + dy * dy);
                    if (double.IsFinite(length) && length > 0) return new(dx / length, dy / length);
                }
                return null;
            }
            if (!float.IsFinite(start[0]) || !float.IsFinite(start[1])) return Direct3D9Factory.InvalidArgumentHResult;
            bool startsAtGap = false, hasGaps = false;
            var runs = new List<SoftwareStrokeContours.Figure>();
            if (Flag(15) != 0)
            {
                // Stop selects the end parameter for every hit; only Next ends traversal.
                do
                {
                    bool gap = Flag(7) != 0;
                    if (gap)
                    {
                        hasGaps = true;
                        if (points.Count > 1)
                            runs.Add(new(points.ToArray(), false, startsAtGap, true, joins.ToArray(),
                                StartTangent: firstTangent, EndTangent: lastTangent));
                        firstTangent = lastTangent = null;
                        startsAtGap = true;
                        joins.Clear(); joins.Add(false);
                        if (!closed)
                        {
                            points.Clear();
                            continue;
                        }
                        var current = points[^1];
                        points.Clear(); points.Add(current);
                    }
                    if (points.Count == 0)
                    {
                        float* segmentStart = Point(18);
                        if (segmentStart == null || !float.IsFinite(segmentStart[0]) || !float.IsFinite(segmentStart[1]))
                            return Direct3D9Factory.InvalidArgumentHResult;
                        points.Add(new(segmentStart[0], segmentStart[1]));
                    }
                    byte type = 0; nint data = 0;
                    byte atStop = managedShape ? ((delegate* unmanaged<nint, byte*, nint*, byte>)methods[16])(figure, &type, &data)
                        : ((delegate* unmanaged[Thiscall]<nint, byte*, nint*, byte>)methods[16])(figure, &type, &data);
                    if (data == 0) return Direct3D9Factory.InvalidArgumentHResult;
                    double t = !closed && atStop != 0 ? endParameter : 1;
                    if (t <= 0) continue;
                    float* values = (float*)data;
                    var origin = points[^1];
                    MilPoint2D? outgoing, incoming;
                    if ((type & 3) == 1)
                    {
                        var endpoint = new MilPoint2D(values[0], values[1]);
                        double dx = endpoint.X - origin.X, dy = endpoint.Y - origin.Y;
                        // CLineSegment tests the original direction, not the shortened chord.
                        if (!closed && WideningLengthSquared(dx, dy) < tolerance * squaredLengthFuzz) continue;
                        outgoing = incoming = Direction(origin, 0, endpoint);
                        if (t < 1) endpoint = new(origin.X + dx * t, origin.Y + dy * t);
                        points.Add(endpoint);
                    }
                    else if ((type & 3) == 2)
                    {
                        var c1 = new MilPoint2D(values[0], values[1]);
                        var c2 = new MilPoint2D(values[2], values[3]);
                        var endpoint = new MilPoint2D(values[4], values[5]);
                        if (!double.IsFinite(c1.X) || !double.IsFinite(c1.Y) || !double.IsFinite(c2.X)
                            || !double.IsFinite(c2.Y) || !double.IsFinite(endpoint.X) || !double.IsFinite(endpoint.Y))
                            return Direct3D9Factory.InvalidArgumentHResult;
                        if (t < 1)
                        {
                            const double parameterFuzz = 1e-6;
                            if (t <= parameterFuzz) continue;
                            // Left part of the de Casteljau split, before tangents and flattening.
                            MilPoint2D Blend(MilPoint2D a, MilPoint2D b) =>
                                new(a.X * (1 - t) + b.X * t, a.Y * (1 - t) + b.Y * t);
                            endpoint = Blend(c2, endpoint);
                            c2 = Blend(c1, c2);
                            c1 = Blend(origin, c1);
                            endpoint = Blend(c2, endpoint);
                            c2 = Blend(c1, c2);
                            endpoint = Blend(c2, endpoint);
                        }
                        outgoing = Direction(origin, cubicFuzz, c1, c2, endpoint);
                        if (!closed && outgoing is null) continue;
                        var backward = Direction(endpoint, cubicFuzz / 8, c2, c1, origin);
                        incoming = backward is { } vector ? new(-vector.X, -vector.Y) : null;
                        foreach (var end in SoftwareBezierFlattener.Flatten(new(origin.X, origin.Y),
                            new(c1.X, c1.Y), new(c2.X, c2.Y), new(endpoint.X, endpoint.Y), toleranceTransform))
                            points.Add(new(end.X, end.Y));
                    }
                    else return Direct3D9Factory.NotImplementedHResult;
                    if (!gap && outgoing is not null)
                    {
                        firstTangent ??= outgoing;
                        lastTangent = incoming;
                    }
                    while (joins.Count < points.Count) joins.Add((type & 3) == 2);
                    joins[^1] = Flag(5) != 0;
                    if (points.Any(p => !double.IsFinite(p.X) || !double.IsFinite(p.Y)))
                        return Direct3D9Factory.InvalidArgumentHResult;
                    if (gap)
                    {
                        var end = points[^1];
                        points.Clear(); points.Add(end);
                        joins.Clear(); joins.Add(false);
                    }
                } while (Flag(17) != 0);
            }
            if (!hasGaps)
                figures.Add(new(points.ToArray(), closed, SmoothJoins: joins.ToArray(),
                    StartTangent: firstTangent, EndTangent: lastTangent));
            else
            {
                var firstPoint = new MilPoint2D(start[0], start[1]);
                if (closed && points[^1] != firstPoint)
                {
                    points.Add(firstPoint);
                    joins.Add(false);
                }
                if (points.Count > 1)
                    runs.Add(new(points.ToArray(), false, startsAtGap, closed, joins.ToArray(),
                        StartTangent: firstTangent, EndTangent: lastTangent));
                if (closed && runs.Count > 1 && !runs[0].StartsAtGap
                    && runs[^1].Points[^1] == runs[0].Points[0])
                {
                    var first = runs[0]; var last = runs[^1];
                    runs[0] = new(last.Points.Concat(first.Points.Skip(1)).ToArray(), false,
                        last.StartsAtGap, first.EndsAtGap,
                        last.SmoothJoins!.Concat(first.SmoothJoins!.Skip(1)).ToArray(),
                        StartTangent: last.StartTangent, EndTangent: first.EndTangent);
                    runs.RemoveAt(runs.Count - 1);
                }
                figures.AddRange(runs);
            }
            return 0;
        }
        finally
        {
            if (!closed) Invoke(20);
        }
    }
}
