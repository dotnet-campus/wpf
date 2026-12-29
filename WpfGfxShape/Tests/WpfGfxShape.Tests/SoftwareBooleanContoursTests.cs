using WpfGfxShape.Abi;
using WpfGfxShape.Core;
using Figure = WpfGfxShape.Core.SoftwareStrokeContours.Figure;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class SoftwareBooleanContoursTests
{
    [TestMethod]
    [DataRow((int)MilCombineMode.Union, 7)]
    [DataRow((int)MilCombineMode.Intersect, 1)]
    [DataRow((int)MilCombineMode.Xor, 6)]
    [DataRow((int)MilCombineMode.Exclude, 3)]
    public void WhenSquaresOverlapThenCombinedAreaMatchesMode(int mode, int expectedArea)
    {
        Assert.IsTrue(SoftwareBooleanContours.TryCombine([Square(0)], MilFillMode.Winding,
            [Square(1)], MilFillMode.Alternate, (MilCombineMode)mode, out var figures));

        double twiceArea = 0;
        foreach (var figure in figures)
        {
            var points = figure.Points;
            Assert.AreEqual(points[0], points[^1]);
            for (int i = 1; i < points.Length; i++)
                twiceArea += points[i - 1].X * points[i].Y - points[i].X * points[i - 1].Y;
        }
        Assert.AreEqual((double)expectedArea, twiceArea / 2, 1e-6);
    }

    [TestMethod]
    public void WhenSquaresTouchAtOneCornerThenUnionKeepsSeparateContours()
    {
        Assert.IsTrue(SoftwareBooleanContours.TryCombine([Square(0)], MilFillMode.Winding,
            [Square(2)], MilFillMode.Winding, MilCombineMode.Union, out var figures));
        Assert.HasCount(2, figures);
    }

    [TestMethod]
    public void WhenSecondOperandHasNonFiniteVerticesThenCombinationFails()
    {
        Assert.IsFalse(SoftwareBooleanContours.TryCombine([Square(0)], MilFillMode.Winding,
            [new([new(0, 0), new(1, 0), new(double.PositiveInfinity, 1)], true)],
            MilFillMode.Winding, MilCombineMode.Union, out _));
    }

    // M04-0007: StrictRender 10.0.13 original and original-repeat agreed on x64 and x86.
    [TestMethod]
    [DataRow((int)MilFillMode.Alternate, 0, "0111110", true, 0x405F000000000000L)]
    [DataRow((int)MilFillMode.Alternate, 1, "1000010", false, 0x4051000000000000L)]
    [DataRow((int)MilFillMode.Alternate, 2, "1000010", false, 0x4051000000000000L)]
    [DataRow((int)MilFillMode.Winding, 0, "0111110", true, 0x405F000000000000L)]
    [DataRow((int)MilFillMode.Winding, 1, "1111110", false, 0x4060000000000000L)]
    [DataRow((int)MilFillMode.Winding, 2, "1000010", false, 0x4051000000000000L)]
    public void WhenButterflyEdgesOverlapThenSourceAndOutlineMatchOriginal(
        int fillMode, int column, string expectedHits, bool expectedHole, long expectedAreaBits)
    {
        var rule = (MilFillMode)fillMode;
        var source = Butterfly(column);
        MilPoint2D[] samples = [new(8, 13), new(6, 13), new(10, 13), new(8, 11), new(8, 15), new(8, 3), new(2, 8)];

        Assert.AreEqual(0, GeometryUtility.Normalize(source, rule, out var contours));
        // The outline callback emits single-precision coordinates before the second area scan.
        var outline = contours.Select(f => new Figure(
            f.Points.Select(p => new MilPoint2D((float)p.X, (float)p.Y)).ToArray(), f.Closed)).ToList();
        Assert.AreEqual(0, GeometryUtility.Normalize(outline, rule, out var rescanned));

        Verify(source, contours, "source");
        Verify(outline, rescanned, "outline");

        void Verify(List<Figure> path, List<Figure> normalized, string stage)
        {
            bool[] hits = samples.Select(p => GeometryUtility.Hit(path, rule, p, 0.01)).ToArray();
            Assert.AreEqual(expectedHits, new string(hits.Select(hit => hit ? '1' : '0').ToArray()), stage);
            Assert.AreEqual(expectedHole, !hits[0] && hits[1] && hits[2] && hits[3] && hits[4], stage);
            Assert.AreEqual(expectedAreaBits, BitConverter.DoubleToInt64Bits(GeometryUtility.Area(normalized)), stage);
        }
    }

    private static List<Figure> Butterfly(int column)
    {
        List<Figure> figures =
        [
            new([new(0, 0), new(16, 16), new(0, 16), new(16, 0)], true),
            new([new(7, 12), new(7, 14), new(9, 14), new(9, 12)], true)
        ];
        if (column == 1) figures.Add(new([new(8, 8), new(16, 16), new(0, 16)], true));
        if (column == 2) figures.Add(new([new(8, 8), new(0, 16), new(16, 16)], true));
        return figures;
    }

    private static SoftwareStrokeContours.Figure Square(double offset) => new(
        [new(offset, offset), new(offset + 2, offset), new(offset + 2, offset + 2), new(offset, offset + 2)], true);
}
