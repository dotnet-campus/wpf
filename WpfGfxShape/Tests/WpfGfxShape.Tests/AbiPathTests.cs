using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Abi;
using WpfGfxShape.Core;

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
        Assert.AreEqual((1, 5f, 6f, 0, 0, 1), ReadSegment(figure));
    }

    private static (int, float, float, int, int, int) ReadSegment(nint figure)
    {
        void** table = *(void***)figure;
        byte type;
        nint data;
        byte last = ((delegate* unmanaged<nint, byte*, nint*, byte>)table[16])(figure, &type, &data);
        float* end = (float*)data + (type == 2 ? 4 : 0);
        return (type, end[0], end[1], ((delegate* unmanaged<nint, byte>)table[5])(figure),
            ((delegate* unmanaged<nint, byte>)table[7])(figure), last);
    }

    [TestMethod]
    public void WhenExplicitCubicIsExportedThenSegmentMetadataTakesPrecedence()
    {
        using var path = new NativeGeneratedPath(Snapshot(new([new(0, 0), new(7, 8)], false,
            Segments: [new([new(1, 2), new(3, 4), new(7, 8)], true, true)])));
        Assert.AreEqual((2, 7f, 8f, 1, 1, 1), ReadSegment(FirstFigure(path)));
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
