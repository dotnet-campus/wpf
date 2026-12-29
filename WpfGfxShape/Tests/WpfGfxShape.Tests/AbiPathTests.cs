using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Abi;
using WpfGfxShape.Core;
using EndTrim = WpfGfxShape.Abi.NativeStrokeReader.EndTrim;
using Figure = WpfGfxShape.Core.SoftwareStrokeContours.Figure;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class AbiPathTests
{
    private static GeneratedNativeStroke Snapshot(SoftwareStrokeContours.Figure figure) =>
        new([figure], 1, 10, default, default, default, default, 0, [], GeneratedImageTransform.Identity, true, MilFillMode.Winding);

    private static nint FirstFigure(NativeGeneratedPath path) =>
        ((delegate* unmanaged<nint, uint, nint>)(*(void***)path.ShapePointer)[5])(path.ShapePointer, 0);

    [TestMethod]
    public void WhenPolylineIsExportedThenJoinsFollowEndpointsAndGapsFollowSegments()
    {
        using var path = new NativeGeneratedPath(Snapshot(new([new(1, 2), new(3, 4), new(5, 6)], false,
            SmoothJoins: [false, true, false], SegmentGaps: [true])));
        nint figure = FirstFigure(path);
        void** table = *(void***)figure;
        Assert.AreEqual((byte)1, ((delegate* unmanaged<nint, byte>)table[15])(figure));
        Assert.AreEqual((1, 3f, 4f, 1, 1, 0), ReadSegment(figure));
        Assert.AreEqual((byte)1, ((delegate* unmanaged<nint, byte>)table[17])(figure));
        Assert.AreEqual((1, 5f, 6f, 0, 0, 0), ReadSegment(figure));
        Assert.AreEqual((byte)0, ((delegate* unmanaged<nint, byte>)table[17])(figure));
    }

    private static (int, float, float, int, int, int) ReadSegment(nint figure)
    {
        void** table = *(void***)figure;
        byte type;
        nint data;
        byte atStop = ((delegate* unmanaged<nint, byte*, nint*, byte>)table[16])(figure, &type, &data);
        float* end = (float*)data + (type == 2 ? 4 : 0);
        return (type, end[0], end[1], ((delegate* unmanaged<nint, byte>)table[5])(figure),
            ((delegate* unmanaged<nint, byte>)table[7])(figure), atStop);
    }

    [TestMethod]
    public void WhenExplicitCubicIsExportedThenSegmentMetadataTakesPrecedence()
    {
        using var path = new NativeGeneratedPath(Snapshot(new([new(0, 0), new(7, 8)], false,
            Segments: [new([new(1, 2), new(3, 4), new(7, 8)], true, true)])));
        nint figure = FirstFigure(path);
        Assert.AreEqual((2, 7f, 8f, 1, 1, 0), ReadSegment(figure));
        Assert.AreEqual((byte)0, ((delegate* unmanaged<nint, byte>)(*(void***)figure)[17])(figure));
    }

    private static int Flag(nint figure, int slot) => ((delegate* unmanaged<nint, byte>)(*(void***)figure)[slot])(figure);

    private static void AssertMixedTraversal(nint figure, int stopSet)
    {
        Assert.AreEqual(1, Flag(figure, 15));
        Assert.AreEqual(stopSet, Flag(figure, 21));
        Assert.AreEqual((1, 2f, 0f, 0, 0, 0), ReadSegment(figure));
        Assert.AreEqual(1, Flag(figure, 17));
        Assert.AreEqual((2, 5f, 2f, 0, 0, stopSet), ReadSegment(figure));
        Assert.AreEqual(1, Flag(figure, 17));
        Assert.AreEqual((1, 9f, 2f, 0, 0, stopSet), ReadSegment(figure));
        Assert.AreEqual(0, Flag(figure, 17));
    }

    [TestMethod]
    public void WhenStopIsSetOnCubicThenRewindPreservesOnlyThatFiguresStopUntilReset()
    {
        SoftwareStrokeContours.Figure mixed = new([new(0, 0), new(2, 0), new(5, 2), new(9, 2)], false,
            Segments: [new([new(2, 0)], false, false), new([new(3, 0), new(4, 2), new(5, 2)], false, false),
                new([new(9, 2)], false, false)]);
        using var path = new NativeGeneratedPath(Snapshot(mixed) with { Figures = [mixed, mixed] });
        nint figure = FirstFigure(path);
        nint other = ((delegate* unmanaged<nint, uint, nint>)(*(void***)path.ShapePointer)[5])(path.ShapePointer, 1);
        void** table = *(void***)figure;
        Assert.AreEqual(0, Flag(figure, 21));
        Assert.AreEqual(1, Flag(figure, 15));
        Assert.AreEqual(1, Flag(figure, 17));
        ((delegate* unmanaged<nint, void>)table[19])(figure);
        AssertMixedTraversal(other, 0);
        AssertMixedTraversal(figure, 1);
        ((delegate* unmanaged<nint, void>)table[20])(figure);
        AssertMixedTraversal(figure, 0);
    }

    private static Figure LineCubicLine(bool gap = false) => new(
        [new(0, 0), new(2, 0), new(5, 2), new(9, 2)], false,
        Segments: [new([new(2, 0)], false, false), new([new(3, 0), new(4, 2), new(5, 2)], false, gap),
            new([new(9, 2)], false, false)]);

    private static Figure HalfCubic => new([new(0, 0), new(2, 0), new(3.5, 1), new(6.25, 1.5)], false,
        Segments: [new([new(2, 0)], false, false), new([new(2.5, 0), new(3, .5), new(3.5, 1)], false, false),
            new([new(6.25, 1.5)], false, false)]);

    private static void AssertReset(NativeGeneratedPath path)
    {
        uint count = ((delegate* unmanaged<nint, uint>)(*(void***)path.ShapePointer)[4])(path.ShapePointer);
        for (uint i = 0; i < count; i++)
        {
            nint figure = i == 0 ? FirstFigure(path) :
                ((delegate* unmanaged<nint, uint, nint>)(*(void***)path.ShapePointer)[5])(path.ShapePointer, i);
            Assert.AreEqual(0, Flag(figure, 21));
            Assert.AreEqual(1, Flag(figure, 15));
            do Assert.AreEqual(0, ReadSegment(figure).Item6);
            while (Flag(figure, 17) != 0);
        }
    }

    private static List<Figure> ReadStroke(NativeGeneratedPath path, EndTrim? trim = null, int expected = 0,
        GeneratedImageTransform? transform = null, GeneratedImageTransform? toleranceTransform = null)
    {
        var figures = new List<Figure>();
        int hr = NativeStrokeReader.ReadFigures(path.ShapePointer, transform ?? GeneratedImageTransform.Identity, figures,
            managedShape: true, endTrim: trim, toleranceTransform: toleranceTransform);
        AssertReset(path);
        Assert.AreEqual(expected, hr);
        return figures;
    }

    private static void AssertEndpoints(Figure actual, Figure expected)
    {
        Assert.AreEqual(expected.Closed, actual.Closed);
        Assert.AreEqual(expected.Points[0], actual.Points[0]);
        int index = 0;
        foreach (var point in expected.Points.AsSpan(1))
        {
            index = Array.IndexOf(actual.Points, point, index + 1);
            Assert.IsTrue(index >= 0, $"Missing endpoint {point}");
        }
        Assert.AreEqual(actual.Points.Length - 1, index);
    }

    private static (MilRectD Bounds, SoftwareImageCoverage? Coverage) WidenStroke(NativeGeneratedPath path,
        Matrix4x4 matrix, bool createCoverage, EndTrim? trim = null, int expected = 0,
        GeneratedImageTransform? toleranceTransform = null)
    {
        int hr = NativeStrokeReader.Widen(path.ShapePointer, path.PenPointer, matrix, out var coverage,
            out var bounds, createCoverage: createCoverage, toleranceTransform: toleranceTransform, managedShape: true, endTrim: trim);
        AssertReset(path);
        Assert.AreEqual(expected, hr);
        Assert.AreEqual(createCoverage && expected == 0, coverage is not null);
        return (bounds, coverage);
    }

    private static void AssertWiden(NativeGeneratedPath path, EndTrim? trim, GeneratedNativeStroke reference,
        Matrix4x4 matrix, Action replay, GeneratedImageTransform? toleranceTransform = null)
    {
        using var control = new NativeGeneratedPath(reference);
        foreach (bool createCoverage in new[] { false, true })
        {
            var (expected, samples) = WidenStroke(control, matrix, createCoverage, toleranceTransform: toleranceTransform);
            var (actual, coverage) = WidenStroke(path, matrix, createCoverage, trim, toleranceTransform: toleranceTransform);
            replay();
            Assert.IsTrue(expected.Width > 0 && expected.Height > 0);
            Assert.AreEqual(expected.X, actual.X);
            Assert.AreEqual(expected.Y, actual.Y);
            Assert.AreEqual(expected.X + expected.Width, actual.X + actual.Width);
            Assert.AreEqual(expected.Y + expected.Height, actual.Y + actual.Height);
            if (!createCoverage) continue;
            Assert.IsNotNull(samples);
            Assert.IsNotNull(coverage);
            int hits = 0;
            for (int y = -2; y <= 20; y++)
            for (int x = -2; x <= 44; x++)
            {
                int value = samples.GetCoverage(x, y);
                Assert.AreEqual(value, coverage.GetCoverage(x, y), $"Pixel ({x}, {y})");
                if (value > 0) hits++;
            }
            Assert.IsTrue(hits > 0);
        }
    }

    private static void AssertTrim(Figure source, Figure reference, double parameter, Matrix4x4 matrix)
    {
        using var path = new NativeGeneratedPath(Snapshot(source));
        using var control = new NativeGeneratedPath(Snapshot(reference));
        var trim = new EndTrim(0, 1, parameter);
        void Replay() => AssertEndpoints(ReadStroke(path).Single(), source);
        var actual = ReadStroke(path, trim).Single();
        Replay();
        AssertEndpoints(actual, reference);
        CollectionAssert.AreEqual(ReadStroke(control).Single().Points, actual.Points);
        AssertWiden(path, trim, Snapshot(reference), matrix, Replay);
    }

    [TestMethod]
    public void WhenStopIsOnCubicThenFollowingLineStartsAtTrimmedEndpoint()
    {
        AssertTrim(LineCubicLine(), HalfCubic, .5, Matrix4x4.Identity);
    }

    [TestMethod]
    public void WhenStopIsOnLineThenFollowingCubicStartsAtTrimmedEndpoint()
    {
        Figure source = new([new(0, 0), new(6, 0), new(14, 0), new(18, 0)], false,
            Segments: [new([new(2, 0), new(4, 0), new(6, 0)], false, false), new([new(14, 0)], false, false),
                new([new(10, 8), new(18, 8), new(18, 0)], false, false)]);
        Figure reference = new([new(0, 0), new(6, 0), new(10, 0), new(14, 6)], false,
            Segments: [new([new(2, 0), new(4, 0), new(6, 0)], false, false), new([new(10, 0)], false, false),
                new([new(10, 4), new(12, 6), new(14, 6)], false, false)]);
        AssertTrim(source, reference, .5, Matrix4x4.Identity);
    }

    [TestMethod]
    public void WhenTrimIsTransformedThenWidenMatchesTransformedLeftCurve()
    {
        AssertTrim(LineCubicLine(), HalfCubic, .5, Matrix4x4.CreateScale(2, 3, 1) * Matrix4x4.CreateTranslation(3, 4, 0));
    }

    [TestMethod]
    [DataRow(false, 1d)]
    [DataRow(true, .5)]
    public void WhenTrimIsFullOrClosedThenStrokeIsUnchanged(bool closed, double parameter)
    {
        var source = LineCubicLine() with { Closed = closed };
        AssertTrim(source, source, parameter, Matrix4x4.Identity);
    }

    [TestMethod]
    public void WhenTrimIsEmptyThenOnlyPrefixRemains()
    {
        AssertTrim(LineCubicLine(), new([new(0, 0), new(2, 0)], false), 0, Matrix4x4.Identity);
    }

    [TestMethod]
    public void WhenParameterIsBelowCubicFuzzThenFollowingLineStillUsesIt()
    {
        const double parameter = 1d / 2097152;
        var source = LineCubicLine();
        using var path = new NativeGeneratedPath(Snapshot(source));
        var actual = ReadStroke(path, new(0, 1, parameter)).Single();
        AssertEndpoints(actual, new([new(0, 0), new(2, 0), new(2 + 7 * parameter, 2 * parameter)], false));
        AssertEndpoints(ReadStroke(path).Single(), source);

        // An explicit reference line must itself clear the untrimmed direction threshold.
        Figure longLine = new([new(0, 0), new(2, 0), new(5, 2), new(16386, 2)], false,
            Segments: [new([new(2, 0)], false, false), new([new(3, 0), new(4, 2), new(5, 2)], false, false),
                new([new(16386, 2)], false, false)]);
        AssertTrim(longLine, new([new(0, 0), new(2, 0), new(2 + 16384 * parameter, 2 * parameter)], false),
            parameter, Matrix4x4.Identity);
    }

    [TestMethod]
    public void WhenTrimmedCubicIsTooShortThenLineContinuesFromPrefix()
    {
        const double d = 11d / 4096;
        Figure source = new([new(0, 0), new(2, 0), new(2 + d, 0), new(8, 2)], false,
            Segments: [new([new(2, 0)], false, false), new([new(2, d), new(2 + d, d), new(2 + d, 0)], false, false),
                new([new(8, 2)], false, false)]);
        AssertTrim(source, new([new(0, 0), new(2, 0), new(5, 1)], false), .5, Matrix4x4.Identity);
    }

    [TestMethod]
    [DataRow(false, 1, 0d)]
    [DataRow(false, 2, 1d / 256)]
    [DataRow(true, 1, 0d)]
    [DataRow(true, 2, 1d / 512)]
    public void WhenPrefixCrossesTangentThresholdThenTrimUsesLastAcceptedPoint(bool cubic, int scale, double accepted)
    {
        double d = cubic ? 1d / 512 : 1d / 256;
        Figure source = new([new(0, 0), new(d, 0), new(6, 0), new(10, 0)], false,
            Segments: [new(cubic ? [new(d / 4, 0), new(d / 2, 0), new(d, 0)] : [new(d, 0)], false, false),
                new([new(2, 0), new(4, 0), new(6, 0)], false, false), new([new(10, 0)], false, false)]);
        using var path = new NativeGeneratedPath(Snapshot(source));
        var trim = new EndTrim(0, 1, .5);
        var transform = new GeneratedImageTransform(scale, scale, 0, 0);
        var matrix = Matrix4x4.CreateScale(scale, scale, 1);
        Figure Expected(double middle, double end) => new(accepted == 0
            ? [new(0, 0), new(middle, 0), new(end, 0)]
            : [new(0, 0), new(accepted, 0), new(middle, 0), new(end, 0)], false);
        var clipped = Expected(3 + accepted / 8, 6.5 + accepted / 16);
        var full = Expected(6, 10);
        void Replay() => CollectionAssert.AreEqual(full.Points, ReadStroke(path, transform: transform).Single().Points);
        CollectionAssert.AreEqual(clipped.Points, ReadStroke(path, trim, transform: transform).Single().Points);
        Replay();
        AssertWiden(path, trim, Snapshot(clipped), matrix, Replay);
        AssertWiden(path, null, Snapshot(full), matrix, Replay);
    }

    [TestMethod]
    [DataRow(1048576, 1d / 131072, 0d)]
    [DataRow(1048576, 1d / 65536, 1d / 65536)]
    public void WhenLocalToleranceReachesMinimumThenTrimAndReplayUseClampedThreshold(int scale, double d, double accepted)
    {
        Figure source = new([new(0, 0), new(d, 0), new(6, 0), new(10, 0)], false,
            Segments: [new([new(d, 0)], false, false), new([new(2, 0), new(4, 0), new(6, 0)], false, false),
                new([new(10, 0)], false, false)]);
        using var path = new NativeGeneratedPath(Snapshot(source));
        var device = new GeneratedImageTransform(1, scale, 0, 0);
        var trim = new EndTrim(0, 1, .5);
        var actual = ReadStroke(path, trim, toleranceTransform: device).Single();
        Assert.AreEqual(3 + accepted / 8, actual.Points[^2].X);
        Assert.AreEqual(6.5 + accepted / 16, actual.Points[^1].X);
        Figure Expected(double middle, double end) => new(accepted == 0
            ? [new(0, 0), new(middle, 0), new(end, 0)]
            : [new(0, 0), new(accepted, 0), new(middle, 0), new(end, 0)], false);
        var full = Expected(6, 10);
        void Replay() => CollectionAssert.AreEqual(full.Points, ReadStroke(path, toleranceTransform: device).Single().Points);
        Replay();
        var clipped = Expected(3 + accepted / 8, 6.5 + accepted / 16);
        AssertWiden(path, trim, Snapshot(clipped), Matrix4x4.Identity, Replay, device);
        AssertWiden(path, null, Snapshot(full), Matrix4x4.Identity, Replay, device);
    }

    [TestMethod]
    [DataRow(2, 1d / 512, 6.5)]
    [DataRow(8, 1d / 512, 6.5 + 1d / 2048)]
    [DataRow(249999, 0.00001000001f, 6.5)]
    [DataRow(250000, 0.00001000001f, 6.5 + 0.00001000001f / 4d)]
    [DataRow(250001, 0.00000999999f, 6.5)]
    public void WhenComputingLocalBoundsThenMaximumScaleAdjustsLineTolerance(int scale, double prefix, double right)
    {
        Figure source = new([new(0, 0), new(prefix, 0), new(6, 0), new(10, 0)], false);
        using var path = new NativeGeneratedPath(Snapshot(source));
        int hr = NativeStrokeReader.Widen(path.ShapePointer, path.PenPointer, Matrix4x4.Identity, out _,
            out var bounds, createCoverage: false, toleranceTransform: new GeneratedImageTransform(1, scale, 0, 0),
            managedShape: true, endTrim: new(0, 1, .5));
        AssertReset(path);
        Assert.AreEqual(0, hr);
        Assert.AreEqual(right, bounds.X + bounds.Width);
    }

    [TestMethod]
    public void WhenSecondFigureIsTrimmedThenFirstFigureIsUnchanged()
    {
        var first = LineCubicLine();
        Figure second = new([new(0, 5), new(2, 5), new(6, 5), new(12, 5)], false);
        Figure shortened = new([new(0, 5), new(2, 5), new(4, 5), new(8, 5)], false);
        var snapshot = Snapshot(first) with { Figures = [first, second] };
        using var path = new NativeGeneratedPath(snapshot);
        var trim = new EndTrim(1, 1, .5);
        void Check(EndTrim? stop, Figure expected)
        {
            var figures = ReadStroke(path, stop);
            Assert.HasCount(2, figures);
            AssertEndpoints(figures[0], first);
            AssertEndpoints(figures[1], expected);
        }
        Check(trim, shortened);
        Check(null, second);
        AssertWiden(path, trim, snapshot with { Figures = [first, shortened] }, Matrix4x4.Identity, () => Check(null, second));
    }

    [TestMethod]
    public void WhenStopIsOnGapThenFollowingLineUsesRawGapEndAndTrimParameter()
    {
        using var path = new NativeGeneratedPath(Snapshot(LineCubicLine(gap: true)));
        var trim = new EndTrim(0, 1, .5);
        void Check(EndTrim? stop, double end)
        {
            var runs = ReadStroke(path, stop);
            Assert.HasCount(2, runs);
            Assert.IsTrue(runs[0].EndsAtGap && runs[1].StartsAtGap);
            AssertEndpoints(runs[0], new([new(0, 0), new(2, 0)], false));
            AssertEndpoints(runs[1], new([new(5, 2), new(end, 2)], false));
        }
        Check(trim, 7);
        Check(null, 9);
        AssertWiden(path, trim, Snapshot(new([new(0, 0), new(2, 0), new(5, 2), new(7, 2)], false,
            SegmentGaps: [false, true, false])), Matrix4x4.Identity, () => Check(null, 9));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenStartIsInvalidAfterStopIsSetThenFailureClearsStop(bool widen)
    {
        var source = LineCubicLine();
        using var path = new NativeGeneratedPath(Snapshot(source));
        nint figure = FirstFigure(path);
        float* start = (float*)((delegate* unmanaged<nint, nint>)(*(void***)figure)[22])(figure);
        var trim = new EndTrim(0, 1, .5);
        start[0] = float.NaN;
        if (widen)
            WidenStroke(path, Matrix4x4.Identity, true, trim, Direct3D9Factory.InvalidArgumentHResult);
        else
            Assert.IsEmpty(ReadStroke(path, trim, Direct3D9Factory.InvalidArgumentHResult));
        start[0] = 0;
        AssertEndpoints(ReadStroke(path).Single(), source);
    }

    [TestMethod]
    public void WhenStrokeHasNoStopThenBoundsIncludeLastSegment()
    {
        using var path = new NativeGeneratedPath(Snapshot(new([new(0, 0), new(2, 0), new(9, 0)], false)));
        Assert.AreEqual(0, NativeStrokeReader.Widen(path.ShapePointer, path.PenPointer, Matrix4x4.Identity,
            out _, out var bounds, managedShape: true));
        Assert.AreEqual(9d, bounds.X + bounds.Width);
    }

    [TestMethod]
    [DataRow(4)]
    [DataRow(1000000)]
    public void WhenRectangleHasNoStopThenFillIncludesLastEdge(int right)
    {
        using var path = new NativeGeneratedPath(Snapshot(new([new(0, 0), new(right, 0), new(right, 4), new(0, 4)], true)));
        Assert.AreEqual(0, NativeShapeReader.Capture(path.ShapePointer, GeneratedImageTransform.Identity, out var coverage));
        Assert.IsNotNull(coverage);
        Assert.AreEqual(64, coverage.GetCoverage(0, 3));
    }

    [TestMethod]
    public void WhenSafeRectangleHasExtraEdgeAfterStopThenCaptureRejectsIt()
    {
        using var path = new NativeGeneratedPath(Snapshot(new([new(0, 0), new(1000000, 0), new(1000000, 4),
            new(0, 4), new(1, 1)], true)));
        nint figure = FirstFigure(path);
        Assert.AreEqual(1, Flag(figure, 15));
        Assert.AreEqual(1, Flag(figure, 17));
        Assert.AreEqual(1, Flag(figure, 17));
        ((delegate* unmanaged<nint, void>)(*(void***)figure)[19])(figure);
        Assert.AreEqual(Direct3D9Factory.InvalidArgumentHResult,
            NativeShapeReader.Capture(path.ShapePointer, GeneratedImageTransform.Identity, out _));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    public void WhenFigureHasNoEdgesThenFirstSegmentIsAbsent(int count)
    {
        using var path = new NativeGeneratedPath(Snapshot(new(new MilPoint2D[count], false)));
        nint figure = FirstFigure(path);
        Assert.AreEqual((byte)0, ((delegate* unmanaged<nint, byte>)(*(void***)figure)[15])(figure));
    }

    [TestMethod]
    public void WhenPolylineGrowsThenManagedAllocationStaysConstant()
    {
        var shortLine = Snapshot(new(new MilPoint2D[2], false));
        var longLine = Snapshot(new(new MilPoint2D[1025], false));
        _ = MeasureAllocation(shortLine);
        _ = MeasureAllocation(longLine);
        Assert.AreEqual(MeasureAllocation(shortLine), MeasureAllocation(longLine));
    }

    private static long MeasureAllocation(GeneratedNativeStroke snapshot)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        using var path = new NativeGeneratedPath(snapshot);
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvThiscall)])]
    private static int FailFill(nint self, uint cache, uint display, nint brushContext, nint context, nint creator)
        => unchecked((int)0x80070005);

    [TestMethod]
    public void WhenFillFailsThenStrokeValidationDoesNotReplaceItsHResult()
    {
        nint factory = 0, bitmap = 0, target = 0, view = 0;
        try
        {
            var create = (delegate* unmanaged[Stdcall]<nint*, uint, int>)typeof(BitmapRenderTargetExports)
                .GetMethod("CreateFactory", BindingFlags.Static | BindingFlags.NonPublic)!.MethodHandle.GetFunctionPointer();
            Assert.AreEqual(0, create(&factory, 0x200184C0));
            Assert.AreEqual(0, SoftwareBitmap.Create(2, 2, 96, 96, new("6fddc324-4e03-4bfe-b185-3d77768dc910"), out bitmap));
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint, nint*, int>)(*(void***)factory)[6])(factory, bitmap, &target));
            Guid id = new("b73b1159-a295-4c76-bb56-c18e282ae007");
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(void***)target)[0])(target, &id, &view));

            // Release CContextState prefix, matching the private target contract.
            byte* context = stackalloc byte[512];
            byte* state = stackalloc byte[116];
            new Span<byte>(context, 512).Clear();
            new Span<byte>(state, 116).Clear();
            int stateOffset = IntPtr.Size == 4 ? 384 : 400;
            *(int*)(context + 352 + 3 * IntPtr.Size) = 1;
            *(nint*)(context + stateOffset) = (nint)state;
            *(Matrix4x4*)(context + stateOffset + IntPtr.Size) = Matrix4x4.Identity;
            void** table = stackalloc void*[12];
            table[6] = (delegate* unmanaged[Thiscall]<nint, uint, uint, nint, nint, nint, int>)&FailFill;
            nint realizer = (nint)(&table);
            NativePlainPen pen = default;
            var draw = (delegate* unmanaged[Stdcall]<nint, nint, nint, nint, nint, nint, nint, int>)(*(void***)view)[10];
            Assert.AreEqual(unchecked((int)0x80070005), draw(view, (nint)context, 0, 0, (nint)(&pen), realizer, realizer));
            Assert.AreEqual(Direct3D9Factory.InvalidArgumentHResult, draw(view, (nint)context, 0, 0, (nint)(&pen), realizer, 0));
        }
        finally
        {
            Direct3D9Factory.Release(view);
            Direct3D9Factory.Release(target);
            Direct3D9Factory.Release(bitmap);
            Direct3D9Factory.Release(factory);
        }
    }
}
