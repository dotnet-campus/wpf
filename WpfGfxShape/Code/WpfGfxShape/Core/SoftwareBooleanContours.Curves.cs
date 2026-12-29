using Figure = WpfGfxShape.Core.SoftwareStrokeContours.Figure;
using Segment = WpfGfxShape.Core.SoftwareStrokeContours.Segment;
using Point = WpfGfxShape.Core.SoftwareBezierFlattener.Point;

namespace WpfGfxShape.Core;

internal static partial class SoftwareBooleanContours
{
    // Parent identity is per input segment, even for coincident control polygons.
    private sealed class Cubic(MilPoint2D start, MilPoint2D first, MilPoint2D second, MilPoint2D end)
    {
        internal (MilPoint2D First, MilPoint2D Second) Controls(double from, double to)
        {
            static MilPoint2D Mix(MilPoint2D a, MilPoint2D b, double t) =>
                new(a.X * (1 - t) + b.X * t, a.Y * (1 - t) + b.Y * t);

            double low = Math.Min(from, to), high = Math.Max(from, to);
            var b = first;
            var c = second;
            var d = end;
            // CBezier::TrimBetween trims the end first, then uses the rescaled start.
            if (high < 1)
            {
                d = Mix(c, d, high);
                c = Mix(b, c, high);
                b = Mix(start, b, high);
                d = Mix(c, d, high);
                c = Mix(b, c, high);
                d = Mix(c, d, high);
            }
            if (low > 0)
            {
                double t = low / high;
                b = Mix(b, c, t);
                c = Mix(c, d, t);
                b = Mix(b, c, t);
            }
            return from < to ? (b, c) : (c, b);
        }
    }

    private readonly record struct Fragment(Cubic? Parent, double From, double To, bool StartSmooth, bool EndSmooth)
    {
        internal Fragment Reverse() => new(Parent, To, From, EndSmooth, StartSmooth);
        internal bool Continues(Fragment next) => Parent != null && Parent == next.Parent && To == next.From
            && (From < To) == (next.From < next.To);
    }

    internal static bool TryCombineWithCurves(List<Figure> first, MilFillMode firstRule, GeneratedImageTransform firstMatrix,
        List<Figure> second, MilFillMode secondRule, GeneratedImageTransform secondMatrix, GeneratedImageTransform resultMatrix,
        MilCombineMode mode, double tolerance, bool relative, out List<Figure> result)
    {
        result = [];
        var bounds = new GeneratedGeometryBounds();
        var inputs = new List<Figure>();
        if (!Transform(first, firstMatrix)) return false;
        int secondStart = inputs.Count;
        if (!Transform(second, secondMatrix)) return false;
        if (bounds.Bounds is not { } box) return true;
        double left = (float)box.X, top = (float)box.Y, right = (float)(box.X + box.Width), bottom = (float)(box.Y + box.Height);
        double extent = Math.Max(right - left, bottom - top);
        if (!double.IsFinite(extent)) return false;
        if (extent < 1.1754943508222875e-38) return true;
        double scale = 0x4000000 / extent, inverse = 1 / scale;
        double cx = (left + right) / 2, cy = (top + bottom) / 2;
        double absolute = relative ? double.MaxNumber(tolerance, 1e-12) * extent : double.MaxNumber(tolerance, extent * 1e-12);
        Point Project(MilPoint2D p) => new(Math.Round((p.X - cx) * scale), Math.Round((p.Y - cy) * scale));
        static bool Valid(Point p) => p.Norm <= 0x40000000;
        var edges = new List<Edge>();
        var sources = new List<Fragment>();
        if (!Populate(0, secondStart)) return false;
        int split = edges.Count;
        if (!Populate(secondStart, inputs.Count)) return false;
        return Scan(edges, split, firstRule, secondRule, mode, result, sources,
            p => new((float)(p.X * inverse + cx), (float)(p.Y * inverse + cy)));

        bool Transform(List<Figure> figures, GeneratedImageTransform matrix)
        {
            MilPoint2D Map(MilPoint2D p)
            {
                var local = matrix.Apply((float)p.X, (float)p.Y);
                var world = resultMatrix.Apply((float)local.X, (float)local.Y);
                return new(world.X, world.Y);
            }
            foreach (var figure in figures)
            {
                if (!figure.Fillable || figure.Points.Length == 0 || figure.Segments is not { Length: > 0 } segments) continue;
                var start = Map(figure.Points[0]);
                var current = start;
                if (!bounds.Point((start.X, start.Y))) return false;
                var mapped = new Segment[segments.Length];
                for (int i = 0; i < segments.Length; i++)
                {
                    var points = segments[i].Points.Select(Map).ToArray();
                    var end = points[^1];
                    if (points.Length == 3)
                    {
                        if (!bounds.Curve((current.X, current.Y), (points[0].X, points[0].Y), (points[1].X, points[1].Y), (end.X, end.Y))) return false;
                    }
                    else if (!bounds.Point((end.X, end.Y))) return false;
                    mapped[i] = segments[i] with { Points = points };
                    current = end;
                }
                inputs.Add(new([start], figure.Closed, Segments: mapped));
            }
            return true;
        }

        bool Populate(int begin, int limit)
        {
            for (int i = begin; i < limit; i++)
            {
                var figure = inputs[i];
                var current = figure.Points[0];
                var start = Project(current);
                if (!Valid(start)) return false;
                var vertex = new MilPoint2D(start.X, start.Y);
                bool smooth = false;
                void Add(Point point, Cubic? parent, double from, double to, bool nextSmooth)
                {
                    var next = Snap(new(point.X, point.Y));
                    if (next != vertex)
                    {
                        edges.Add(new(vertex, next));
                        sources.Add(new(parent, from, to, smooth, nextSmooth));
                        vertex = next;
                    }
                    smooth = nextSmooth;
                }
                foreach (var segment in figure.Segments ?? [])
                {
                    var points = segment.Points;
                    var end = Project(points[^1]);
                    if (!Valid(end)) return false;
                    if (points.Length == 1) Add(end, null, 0, 0, segment.Smooth);
                    else
                    {
                        var a = Project(points[0]);
                        var b = Project(points[1]);
                        if (!Valid(a) || !Valid(b)) return false;
                        var parent = new Cubic(current, points[0], points[1], points[2]);
                        double previous = 0;
                        foreach (var (point, t) in SoftwareBezierFlattener.FlattenWithParameters(new(vertex.X, vertex.Y), a, b, end, absolute * scale))
                        {
                            Add(point, parent, previous, t, t == 1 && segment.Smooth);
                            previous = t;
                        }
                    }
                    current = points[^1];
                }
                Add(start, null, 0, 0, false);
            }
            return true;
        }
    }

    private static bool Restore(List<MilPoint2D> ring, Dictionary<Edge, Fragment> retained,
        Func<MilPoint2D, MilPoint2D> fromWorkspace, List<Figure> result)
    {
        int count = ring.Count - 1;
        Fragment At(int i) => retained[new(ring[i % count], ring[i % count + 1])];
        int start = 0;
        while (start < count && At(start + count - 1).Continues(At(start))) start++;
        if (start == count) return false;
        var points = new List<MilPoint2D> { fromWorkspace(ring[start]) };
        var segments = new List<Segment>();
        for (int i = start; i < start + count; i++)
        {
            var fragment = At(i);
            while (i + 1 < start + count && fragment.Continues(At(i + 1)))
            {
                var next = At(++i);
                fragment = fragment with { To = next.To, EndSmooth = next.EndSmooth };
            }
            var end = fromWorkspace(ring[i % count + 1]);
            if (fragment.Parent is { } curve)
            {
                if (Math.Abs(fragment.To - fragment.From) < 1e-6) continue;
                var (a, b) = curve.Controls(fragment.From, fragment.To);
                segments.Add(new([a, b, end], fragment.EndSmooth, false));
            }
            else segments.Add(new([end], fragment.EndSmooth, false));
            points.Add(end);
        }
        if (points[^1] != points[0])
        {
            segments.Add(new([points[0]], false, false));
            points.Add(points[0]);
        }
        if (segments.Any(s => s.Points.Any(p => !float.IsFinite((float)p.X) || !float.IsFinite((float)p.Y)))) return false;
        if (segments.Count != 0) result.Add(new(points.ToArray(), true, Segments: segments.ToArray()));
        return true;
    }
}
