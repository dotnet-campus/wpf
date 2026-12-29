using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Abi;
using WpfGfxShape.Core;
using Figure = WpfGfxShape.Core.SoftwareStrokeContours.Figure;
using Segment = WpfGfxShape.Core.SoftwareStrokeContours.Segment;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class BooleanCurveRecoveryTests
{
    private sealed record Ring(bool Filled, bool Closed, float[] Points, byte[] Types);
    [ThreadStatic] private static List<Ring>? received;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static void Receive(int filled, int closed, float* points, uint count, byte* types, uint segments)
    {
        received?.Add(new(filled != 0, closed != 0, new ReadOnlySpan<float>(points, (int)count * 2).ToArray(),
            new ReadOnlySpan<byte>(types, (int)segments).ToArray()));
    }

    private static Segment Line(double x, double y, bool smooth = false) => new([new(x, y)], smooth, false);
    private static Figure Arch(bool smooth = false) => new([new(0, 0)], true, Segments:
        [new([new(0, 16), new(16, 16), new(16, 0)], smooth, false), Line(16, -4), Line(0, -4)]);

    private static Ring Intersect(Figure shape, double left, double right, double top = -10, double bottom = 22)
    {
        var rectangle = new Figure([new(left, top)], true, Segments: [Line(right, top), Line(right, bottom), Line(left, bottom)]);
        var identity = GeneratedImageTransform.Identity;
        Assert.IsTrue(SoftwareBooleanContours.TryCombineWithCurves([shape], MilFillMode.Winding, identity,
            [rectangle], MilFillMode.Winding, identity, identity, MilCombineMode.Intersect, 0.01, false, out var result));
        received = [];
        try
        {
            GeometryUtility.EmitCombined(result, (nint)(delegate* unmanaged[Stdcall]<int, int, float*, uint, byte*, uint, void>)&Receive);
            return received.Single();
        }
        finally { received = null; }
    }

    private static int Rotation(Ring expected, Ring actual)
    {
        if (!expected.Closed || !actual.Closed || expected.Filled != actual.Filled || expected.Types.Length != actual.Types.Length
            || expected.Points.Length != actual.Points.Length) return -1;
        static int Width(byte type) => (type & 3) switch { 1 => 2, 2 => 6, _ => throw new InvalidDataException() };
        static bool Valid(Ring ring) => ring.Points.Length == 2 + ring.Types.Sum(Width)
            && ring.Points.AsSpan(0, 2).SequenceEqual(ring.Points.AsSpan(^2));
        if (!Valid(expected) || !Valid(actual)) return -1;
        var left = MemoryMarshal.Cast<float, int>(expected.Points.AsSpan());
        var right = MemoryMarshal.Cast<float, int>(actual.Points.AsSpan());
        int offset = 0;
        for (int shift = 0; shift < actual.Types.Length; shift++)
        {
            int a = 0, b = offset;
            for (int i = 0; i < expected.Types.Length; i++)
            {
                byte type = expected.Types[i];
                int width = Width(type);
                if (type != actual.Types[(shift + i) % actual.Types.Length]
                    || !left.Slice(a, width + 2).SequenceEqual(right.Slice(b, width + 2))) break;
                a += width;
                b = (b + width) % (right.Length - 2);
                if (i == expected.Types.Length - 1) return shift;
            }
            offset += Width(actual.Types[shift]);
        }
        return -1;
    }

    // A 32-unit workspace makes the t=1/4 and 3/4 vertices exact. TrimBetween gives the two controls.
    private static Ring QuarterArch() => new(true, true,
        [13.5f, 9, 10.5f, 13, 5.5f, 13, 2.5f, 9, 2.5f, -4, 13.5f, -4, 13.5f, 9], [2, 1, 1, 1]);

    [TestMethod]
    public void WhenRectangleCutsAtQuarterParametersThenReversedControlsAndClosureAreExact()
    {
        Assert.IsTrue(Rotation(QuarterArch(), Intersect(Arch(), 2.5, 13.5)) >= 0);
    }

    [TestMethod]
    public void WhenSourceDirectionChangesThenRecoveredRingStillHasTheSameDirectedSegments()
    {
        var reversed = new Figure([new(16, 0)], true, Segments:
            [new([new(16, 16), new(0, 16), new(0, 0)], false, false), Line(0, -4), Line(16, -4)]);
        Assert.IsTrue(Rotation(QuarterArch(), Intersect(reversed, 2.5, 13.5)) >= 0);
    }

    [TestMethod]
    [DataRow(3.0, 13.0)]
    [DataRow(2.5, 13.5)]
    public void WhenClipSplitsChordsThenOnlyIntactFragmentsRecover(double left, double right)
    {
        var ring = Intersect(Arch(), left, right, -6, 18);
        Assert.AreEqual(1, ring.Types.Count(type => (type & 3) == 2));
        Assert.IsTrue(ring.Closed && ring.Filled);
    }

    [TestMethod]
    public void WhenIntersectionIsInsideAChordThenItsClippedRemainderIsALine()
    {
        // At tolerance .01 the first intact sample after x=3 is t=9/32, and the last is 23/32.
        var ring = Intersect(Arch(), 3, 13);
        int curve = Array.IndexOf(ring.Types, (byte)2);
        Assert.IsTrue(curve >= 0);
        Assert.HasCount(6, ring.Types);
        Assert.AreEqual(5, ring.Types.Count(type => type == 1));
        CollectionAssert.AreEqual(new float[] { 12.9150390625f, 9.703125f, 10.0849609375f, 12.765625f,
            5.9150390625f, 12.765625f, 3.0849609375f, 9.703125f }, ring.Points.AsSpan(2 * curve, 8).ToArray());
    }

    [TestMethod]
    [DataRow(false, 1)]
    [DataRow(true, 9)]
    public void WhenTraversedBackwardsThenSmoothBelongsToTheArrivalVertex(bool smooth, int expectedType)
    {
        var ring = Intersect(Arch(smooth), 2.5, 18);
        int curve = Array.IndexOf(ring.Types, (byte)2);
        Assert.IsTrue(curve >= 0);
        Assert.AreEqual((byte)expectedType, ring.Types[(curve + ring.Types.Length - 1) % ring.Types.Length]);
    }

    [TestMethod]
    public void WhenTwoParentsMeetThenTheirCurvesRemainSeparate()
    {
        var arch = new Figure([new(0, 0)], true, Segments:
        [
            new([new(0, 8), new(4, 12), new(8, 12)], true, false),
            new([new(12, 12), new(16, 8), new(16, 0)], false, false), Line(16, -4), Line(0, -4)
        ]);
        var ring = Intersect(arch, 2.5, 13.5);
        Assert.AreEqual(2, ring.Types.Count(type => (type & 3) == 2));
        Assert.AreEqual(1, ring.Types.Count(type => type == 10));
    }

    [TestMethod]
    public void WhenAdaptiveStepsChangeThenSamplesKeepTheirActualCubicParameters()
    {
        var samples = SoftwareBezierFlattener.FlattenWithParameters(new(0, 0), new(1, 0), new(2, 0), new(3, 16), 0.01).ToArray();
        Assert.AreEqual(1d, samples[^1].T);
        Assert.IsTrue(samples[0].T > 1 - samples[^2].T);
        foreach (var (point, t) in samples)
            Assert.AreEqual(new SoftwareBezierFlattener.Point(3 * t, 16 * t * t * t), point);
    }

    [TestMethod]
    public void WhenACubicCollapsesToOneVertexThenItDoesNotEmitAPhantomSegment()
    {
        var shape = new Figure([new(0, 0)], true, Segments:
            [new([new(0, 0), new(0, 0), new(0, 0)], false, false), Line(16, 0), Line(16, 16), Line(0, 16)]);
        CollectionAssert.AreEqual(new byte[] { 1, 1, 1, 1 }, Intersect(shape, -1, 17).Types);
    }

    [TestMethod]
    public void WhenAllEdgesAreLinesThenNoCurveIsInvented()
    {
        var square = new Figure([new(0, 0)], true, Segments: [Line(16, 0), Line(16, 16), Line(0, 16)]);
        CollectionAssert.AreEqual(new byte[] { 1, 1, 1, 1 }, Intersect(square, 3, 13).Types);
    }

    [TestMethod]
    public void WhenOnlyTheStartingSegmentChangesThenTheRotationIsReported()
    {
        var rotated = new Ring(true, true, [2.5f, 9, 2.5f, -4, 13.5f, -4, 13.5f, 9, 10.5f, 13, 5.5f, 13, 2.5f, 9], [1, 1, 1, 2]);
        Assert.AreEqual(3, Rotation(QuarterArch(), rotated));
    }

    [TestMethod]
    public void WhenAnySegmentContractChangesThenRotationCannotHideIt()
    {
        var expected = QuarterArch();
        var changed = QuarterArch();
        changed.Points[2] = float.BitIncrement(changed.Points[2]);
        Assert.AreEqual(-1, Rotation(expected, changed));
        Assert.AreEqual(-1, Rotation(expected, expected with { Types = [10, 1, 1, 1] }));
        Assert.AreEqual(-1, Rotation(expected, expected with { Closed = false }));
        Assert.AreEqual(-1, Rotation(expected, expected with { Types = [1, 1, 1, 1, 1, 1] }));
        Assert.AreEqual(-1, Rotation(expected, expected with { Points = [2.5f, 9, 5.5f, 13, 10.5f, 13, 13.5f, 9, 13.5f, -4, 2.5f, -4, 2.5f, 9] }));
    }
}
