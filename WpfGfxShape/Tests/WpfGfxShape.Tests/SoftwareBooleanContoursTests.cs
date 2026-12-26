using WpfGfxShape.Core;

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

    private static SoftwareStrokeContours.Figure Square(double offset) => new(
        [new(offset, offset), new(offset + 2, offset), new(offset + 2, offset + 2), new(offset, offset + 2)], true);
}
