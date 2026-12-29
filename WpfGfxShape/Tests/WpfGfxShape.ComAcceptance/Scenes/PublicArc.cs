using System.Windows;
using System.Windows.Media;

namespace WpfGfxShape.ComAcceptance;

internal static partial class StrictRenderBusiness
{
    private static object Component(double value) => new
    {
        bits = BitConverter.DoubleToUInt64Bits(value).ToString("X16"),
        category = double.IsNaN(value) ? "NaN" : double.IsPositiveInfinity(value) ? "+Infinity" : double.IsNegativeInfinity(value) ? "-Infinity" : value == 0 ? double.IsNegative(value) ? "-0" : "+0" : double.IsSubnormal(value) ? "subnormal" : "normal"
    };

    private static object Coordinates(Point point) => new { x = Component(point.X), y = Component(point.Y) };

    private static object DescribeArcSegment(PathSegment segment)
    {
        Point[] points = segment switch
        {
            BezierSegment b => [b.Point1, b.Point2, b.Point3],
            LineSegment l => [l.Point],
            ArcSegment a => [a.Point],
            QuadraticBezierSegment q => [q.Point1, q.Point2],
            PolyBezierSegment b => b.Points.ToArray(),
            PolyLineSegment l => l.Points.ToArray(),
            PolyQuadraticBezierSegment q => q.Points.ToArray(),
            _ => throw new InvalidDataException(segment.GetType().FullName)
        };
        return new { type = segment.GetType().Name, segment.IsStroked, segment.IsSmoothJoin, points = points.Select(Coordinates).ToArray() };
    }

    private static object ObserveArc(double width, double height, bool large, Point end)
    {
        var target = new PathGeometry();
        object? exception = null, actualSize = null;
        string operation = "ArcSegment";
        try
        {
            var arc = new ArcSegment(end, new Size(width, height), 30, large, SweepDirection.Clockwise, true);
            actualSize = new { width = Component(arc.Size.Width), height = Component(arc.Size.Height) };
            operation = "PathGeometry";
            var source = new PathGeometry { Transform = new TranslateTransform(3, 4) };
            source.Figures.Add(new PathFigure(new Point(0, 0), [arc], false));
            operation = "AddGeometry";
            target.AddGeometry(source);
        }
        catch (Exception error) when (error is ArgumentException or InvalidOperationException or ArithmeticException or System.Runtime.InteropServices.COMException)
        {
            exception = new { operation, type = error.GetType().FullName, error.HResult, error.Message };
        }
        return new
        {
            input = new { width = Component(width), height = Component(height), large, end = Coordinates(end) }, actualSize, exception,
            figureCount = target.Figures.Count,
            figures = target.Figures.Select(f => new { start = Coordinates(f.StartPoint), segmentCount = f.Segments.Count, segments = f.Segments.Select(DescribeArcSegment).ToArray() }).ToArray()
        };
    }

    private static void ObservePublicArcs()
    {
        Evidence["caseId"] = sceneCase;
        Evidence["sceneInput"] = "PathGeometry.AddGeometry; start=0,0; translate=3,4; rotation=30; Clockwise; stroked=true; smooth=false";
        Evidence["consumer"] = typeof(PathGeometry).Assembly.FullName;
        Evidence["apartment"] = Thread.CurrentThread.GetApartmentState().ToString();
        Evidence["arcs"] = new object[]
        {
            ObserveArc(double.NaN, 5, false, new Point(10, 7)),
            ObserveArc(8, double.NaN, true, new Point(10, 7)),
            ObserveArc(double.NaN, 5, true, default),
            ObserveArc(8, 5, false, default),
            ObserveArc(0, 5, false, new Point(10, 7))
        };
    }
}
