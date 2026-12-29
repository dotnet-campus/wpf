namespace WpfGfxShape.Core;

internal static partial class SoftwareBooleanContours
{
    private readonly record struct Edge(MilPoint2D A, MilPoint2D B);

    internal static bool TryCombine(List<SoftwareStrokeContours.Figure> first, MilFillMode firstRule,
        List<SoftwareStrokeContours.Figure> second, MilFillMode secondRule, MilCombineMode mode,
        out List<SoftwareStrokeContours.Figure> figures)
    {
        figures = [];
        var edges = new List<Edge>();
        AddEdges(first, edges);
        int split = edges.Count;
        AddEdges(second, edges);
        if (edges.Count == 0) return true;
        double left = double.PositiveInfinity, top = double.PositiveInfinity;
        double right = double.NegativeInfinity, bottom = double.NegativeInfinity;
        foreach (var e in edges)
        {
            if (!double.IsFinite(e.A.X) || !double.IsFinite(e.A.Y)
                || !double.IsFinite(e.B.X) || !double.IsFinite(e.B.Y)) return false;
            left = Math.Min(left, Math.Min(e.A.X, e.B.X));
            right = Math.Max(right, Math.Max(e.A.X, e.B.X));
            top = Math.Min(top, Math.Min(e.A.Y, e.B.Y));
            bottom = Math.Max(bottom, Math.Max(e.A.Y, e.B.Y));
        }
        double extent = Math.Max(right - left, bottom - top);
        if (!double.IsFinite(extent)) return false;
        if (extent < 1.1754943508222875e-38) return true;
        double centerX = left + (right - left) * 0.5;
        double centerY = top + (bottom - top) * 0.5;
        // Match CScanner's LARGESTINTEGER26 before snapping, including the upper endpoint.
        double scale = 0x4000000 / extent;
        MilPoint2D ToWorkspace(MilPoint2D point) => Snap(new(
            (point.X - centerX) * scale, (point.Y - centerY) * scale));
        // CScanner rounds a bounds-relative copy; output remains in shape space.
        for (int i = 0; i < edges.Count; i++)
        {
            var edge = edges[i];
            edges[i] = new(ToWorkspace(edge.A), ToWorkspace(edge.B));
        }
        return Scan(edges, split, firstRule, secondRule, mode, figures, null,
            point => new(point.X / scale + centerX, point.Y / scale + centerY));
    }

    private static bool Scan(List<Edge> edges, int split, MilFillMode firstRule, MilFillMode secondRule,
        MilCombineMode mode, List<SoftwareStrokeContours.Figure> figures, List<Fragment>? sources,
        Func<MilPoint2D, MilPoint2D> fromWorkspace)
    {
        Dictionary<Edge, Fragment>? retained = sources is null ? null : [];
        bool Inside(MilPoint2D p)
        {
            bool x = Contains(edges, 0, split, p, firstRule);
            bool y = Contains(edges, split, edges.Count, p, secondRule);
            return mode switch
            {
                MilCombineMode.Union => x || y,
                MilCombineMode.Intersect => x && y,
                MilCombineMode.Exclude => x && !y,
                MilCombineMode.Xor => x != y,
                _ => false
            };
        }
        var boundary = new HashSet<Edge>();
        for (int index = 0; index < edges.Count; index++)
        {
            var edge = edges[index];
            double dx = edge.B.X - edge.A.X, dy = edge.B.Y - edge.A.Y;
            double length = Math.Sqrt(dx * dx + dy * dy);
            if (length == 0) continue;
            var cuts = new SortedSet<double> { 0, 1 };
            Dictionary<double, MilPoint2D>? intersections = sources is null ? null : [];
            for (int j = 0; j < edges.Count; j++)
            {
                var other = edges[j];
                double ox = other.B.X - other.A.X, oy = other.B.Y - other.A.Y;
                double px = other.A.X - edge.A.X, py = other.A.Y - edge.A.Y;
                double determinant = dx * oy - dy * ox;
                if (determinant != 0)
                {
                    double t = (px * oy - py * ox) / determinant;
                    double u = (px * dy - py * dx) / determinant;
                    if (t > 0 && t < 1 && u >= 0 && u <= 1)
                    {
                        cuts.Add(t);
                        // Both incident edges must use the same unrounded intersection.
                        if (intersections != null)
                            intersections[t] = u == 0 ? other.A : u == 1 ? other.B : index < j
                                ? new(edge.A.X + t * dx, edge.A.Y + t * dy)
                                : new(other.A.X + u * ox, other.A.Y + u * oy);
                    }
                }
                else if (px * dy - py * dx == 0)
                {
                    double denominator = dx * dx + dy * dy;
                    double t = (px * dx + py * dy) / denominator;
                    double u = ((other.B.X - edge.A.X) * dx + (other.B.Y - edge.A.Y) * dy) / denominator;
                    if (t > 0 && t < 1) cuts.Add(t);
                    if (u > 0 && u < 1) cuts.Add(u);
                }
            }
            double previous = 0;
            foreach (double cut in cuts)
            {
                if (cut == 0) continue;
                var start = intersections != null && intersections.TryGetValue(previous, out var a) ? a : Snap(new(edge.A.X + previous * dx, edge.A.Y + previous * dy));
                var end = intersections != null && intersections.TryGetValue(cut, out var b) ? b : Snap(new(edge.A.X + cut * dx, edge.A.Y + cut * dy));
                double interval = cut - previous;
                previous = cut;
                if (start == end) continue;
                // Classify against the original edge, before workspace rounding moves the endpoints.
                double midpoint = cut - interval * 0.5;
                var middle = new MilPoint2D(edge.A.X + midpoint * dx, edge.A.Y + midpoint * dy);
                double distance = Math.Min(length * interval * 1e-5, 1e-4);
                bool insideLeft = Inside(new(middle.X - dy / length * distance, middle.Y + dx / length * distance));
                bool insideRight = Inside(new(middle.X + dy / length * distance, middle.Y - dx / length * distance));
                if (insideLeft == insideRight) continue;
                var directed = insideLeft ? new Edge(start, end) : new Edge(end, start);
                if (boundary.Add(directed) && retained != null && sources != null)
                {
                    var source = sources[index];
                    // CChain clears the curve on a subdivided chord, not on adjacent intact chords.
                    if (cuts.Count > 2) source = new(null, 0, 0, start == edge.A && source.StartSmooth, end == edge.B && source.EndSmooth);
                    retained.Add(directed, insideLeft ? source : source.Reverse());
                }
            }
        }
        while (boundary.Count != 0)
        {
            var edge = boundary.First();
            boundary.Remove(edge);
            var points = new List<MilPoint2D> { edge.A, edge.B };
            while (points[^1] != points[0])
            {
                // At a touching junction continue the boundary with interior on its left.
                var end = points[^1];
                double dx = end.X - points[^2].X, dy = end.Y - points[^2].Y;
                Edge next = default;
                double bestTurn = double.PositiveInfinity;
                foreach (var candidate in boundary)
                {
                    if (candidate.A != end) continue;
                    double turn = Turn(dx, dy, candidate.B.X - end.X, candidate.B.Y - end.Y);
                    if (turn >= bestTurn) continue;
                    bestTurn = turn;
                    next = candidate;
                }
                if (double.IsPositiveInfinity(bestTurn)) return false;
                boundary.Remove(next);
                points.Add(next.B);
            }
            if (points.Count <= 3) continue;
            if (retained != null)
            {
                if (!Restore(points, retained, fromWorkspace, figures)) return false;
                continue;
            }
            var contour = new MilPoint2D[points.Count];
            for (int i = 0; i < contour.Length; i++) contour[i] = fromWorkspace(points[i]);
            figures.Add(new(contour, true));
        }
        return true;
    }

    private static double Turn(double x, double y, double dx, double dy)
    {
        double angle = Math.Atan2(x * dy - y * dx, x * dx + y * dy);
        return angle < 0 ? angle + Math.PI * 2 : angle;
    }

    private static MilPoint2D Snap(MilPoint2D point) => new(Math.Round(point.X), Math.Round(point.Y));

    private static void AddEdges(List<SoftwareStrokeContours.Figure> figures, List<Edge> result)
    {
        foreach (var figure in figures)
        {
            if (!figure.Fillable || figure.Points.Length < 3) continue;
            for (int i = 0; i < figure.Points.Length; i++)
            {
                var a = figure.Points[i]; var b = figure.Points[(i + 1) % figure.Points.Length];
                if (a != b) result.Add(new(a, b));
            }
        }
    }

    private static bool Contains(List<Edge> edges, int start, int end, MilPoint2D point, MilFillMode rule)
    {
        int winding = 0;
        for (int i = start; i < end; i++)
        {
            var edge = edges[i];
            bool up = edge.A.Y <= point.Y && edge.B.Y > point.Y;
            bool down = edge.B.Y <= point.Y && edge.A.Y > point.Y;
            if (!up && !down) continue;
            double x = edge.A.X + (point.Y - edge.A.Y) * (edge.B.X - edge.A.X) / (edge.B.Y - edge.A.Y);
            if (x > point.X) winding += up ? 1 : -1;
        }
        return rule == MilFillMode.Winding ? winding != 0 : (winding & 1) != 0;
    }
}
