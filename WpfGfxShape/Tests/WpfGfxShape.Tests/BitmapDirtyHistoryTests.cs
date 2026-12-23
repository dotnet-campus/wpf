using System.Runtime.InteropServices;
using WpfGfxShape.Abi;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe partial class BitmapDirtyHistoryTests
{
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenCacheIsNotInstalledThenQueriesDoNotActivateHistory(bool wrapped)
    {
        using var bitmap = new BitmapOwner(wrapped);
        var first = bitmap.Query(1);
        bitmap.Add(new(1, 2, 4, 6));

        Assert.AreEqual((((byte)1, (nint)0, 0u, 1u), ((byte)0, (nint)0, 0u, 2u), 2u),
            (first, bitmap.Query(1), bitmap.Token));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenCacheIsInstalledThenQueriesBorrowStableUnsignedEdgesUntilTheNextAdd(bool wrapped)
    {
        using var bitmap = new BitmapOwner(wrapped);
        Assert.IsTrue(BitmapDirtyHistory.TryActivateForInstalledCache(bitmap.Mil));
        bitmap.Add(new(1, 2, 4, 6));
        bitmap.Add(new(2, 3, 3, 5));
        bitmap.Add(new(8, 9, 10, 12));
        var first = bitmap.Query(1);
        var repeated = bitmap.Query(1);
        Assert.AreEqual((first, (byte)1, 2u, 4u), (repeated, first.Valid, first.Count, first.Token));
        Assert.AreNotEqual((nint)0, first.Address);
        CollectionAssert.AreEqual(new uint[] { 1, 2, 4, 6, 8, 9, 10, 12 }, new ReadOnlySpan<uint>((void*)first.Address, 8).ToArray());

        bitmap.Add(new(12, 13, 15, 17));
        Assert.AreEqual(((byte)0, (nint)0, 0u, 5u), bitmap.Query(1));
        Assert.AreEqual(((byte)1, first.Address, 1u, 5u), bitmap.Query(4));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenSixDisjointRectanglesAreAddedThenHistoryCollapsesToTheirBounds(bool wrapped)
    {
        using var bitmap = new BitmapOwner(wrapped);
        Assert.IsTrue(BitmapDirtyHistory.TryActivateForInstalledCache(bitmap.Mil));
        for (int i = 1; i <= 6; i++) bitmap.Add(new(i * 2, i * 3, i * 2 + 1, i * 3 + 2));

        var result = bitmap.Query(1);
        Assert.AreEqual(((byte)1, 1u, 7u), (result.Valid, result.Count, result.Token));
        Assert.AreEqual(new Direct3D9BitmapRealizationRectangle(2, 3, 13, 20), *(Direct3D9BitmapRealizationRectangle*)result.Address);
    }

    [TestMethod]
    [DataRow(false, 0, 0)]
    [DataRow(true, 0, 0)]
    [DataRow(false, 1, 0)]
    [DataRow(true, 1, 0)]
    [DataRow(false, 2, unchecked((int)0x80070057))]
    [DataRow(true, 2, unchecked((int)0x80070057))]
    public void WhenExplicitMarkInvalidatesHistoryThenOldTokenRequiresFullUpdate(bool wrapped, int kind, int expected)
    {
        using var bitmap = new BitmapOwner(wrapped);
        Assert.IsTrue(BitmapDirtyHistory.TryActivateForInstalledCache(bitmap.Mil));
        bitmap.Add(new(1, 2, 4, 6));
        MilRectL rect = kind == 1 ? new(0, 0, 32, 32) : new(-1, 0, 2, 3);

        Assert.AreEqual(expected, bitmap.AddRaw(kind == 0 ? null : &rect));
        Assert.AreEqual(((byte)0, (nint)0, 0u, 3u), bitmap.Query(1));
    }

    [TestMethod]
    [DataRow(false, 1u, 1u, 0u, 0u, 0u)]
    [DataRow(false, 2u, 2u, 1u, 7u, 11u)]
    [DataRow(true, 2u, 1u, 0u, 0u, 0u)]
    public void WhenBitmapIsLockedThenOnlySoftwareWriteLockPublishesDirtyRect(bool wrapped, uint flags, uint token, uint count, uint right, uint bottom)
    {
        using var bitmap = new BitmapOwner(wrapped);
        Assert.IsTrue(BitmapDirtyHistory.TryActivateForInstalledCache(bitmap.Mil));
        Direct3D9BitmapSourceRectangle rect = new(3, 5, 4, 6);
        nint bitmapLock = 0;
        try
        {
            var lockBitmap = (delegate* unmanaged[Stdcall]<nint, Direct3D9BitmapSourceRectangle*, uint, nint*, int>)bitmap.Table[8];
            Assert.AreEqual(0, lockBitmap(bitmap.Mil, &rect, flags, &bitmapLock));
            var history = bitmap.Query(1);
            Assert.AreEqual(((byte)1, count, token, token), (history.Valid, history.Count, history.Token, bitmap.Token));
            ReadOnlySpan<Direct3D9BitmapRealizationRectangle> edges = new((void*)history.Address, checked((int)history.Count));
            var last = edges.ToArray().SingleOrDefault();
            Assert.AreEqual((right, bottom), (last.Right, last.Bottom));
            Release(bitmapLock);
            bitmapLock = 0;
            Assert.AreEqual(history, bitmap.Query(1));
        }
        finally { Release(bitmapLock); }
    }

    [TestMethod]
    public void WhenBitmapAlreadyHasAWriteLockThenSessionOpenFailsAndCanBeRetriedAfterRelease()
    {
        Assert.AreEqual(0, BitmapRenderTargetExports.CreateDrawingIntermediate(2, 2, out nint target, out nint bitmap, floating: false));
        nint heldLock = 0;
        try
        {
            var lockBitmap = (delegate* unmanaged[Stdcall]<nint, nint, uint, nint*, int>)(*(void***)bitmap)[8];
            Assert.AreEqual(0, lockBitmap(bitmap, 0, 2, &heldLock));

            int failed = SoftwareImageRenderSession.Open(target, 2, 2, out var failedSession);
            Assert.AreEqual((unchecked((int)0x88982F0D), (SoftwareImageRenderSession?)null), (failed, failedSession));
            Assert.AreEqual(unchecked((int)0x88982F0D), SoftwareImageRenderSession.Open(target, 2, 2, out _));
            Release(heldLock);
            heldLock = 0;

            Assert.AreEqual(0, SoftwareImageRenderSession.Open(target, 2, 2, out var reopened));
            Assert.IsNotNull(reopened);
            reopened.Dispose();
            Assert.AreEqual(0, lockBitmap(bitmap, 0, 2, &heldLock));
        }
        finally
        {
            Release(heldLock);
            Release(bitmap);
            Release(target);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenDpiChangesThenEarlierDirtyHistoryNoLongerMatches(bool wrapped)
    {
        using var bitmap = new BitmapOwner(wrapped);
        Assert.IsTrue(BitmapDirtyHistory.TryActivateForInstalledCache(bitmap.Mil));
        bitmap.Add(new(1, 2, 4, 6));
        var setResolution = (delegate* unmanaged[Stdcall]<nint, double, double, int>)bitmap.Table[10];
        Assert.AreEqual(0, setResolution(bitmap.Mil, 96, 96));
        Assert.AreEqual(2u, bitmap.Token);

        Assert.AreEqual(0, setResolution(bitmap.Mil, 120, 96));
        Assert.AreEqual(((byte)0, (nint)0, 0u, 3u), bitmap.Query(1));
    }

    [TestMethod]
    public void WhenSourceDoesNotExposeOurBitmapTableThenActivationIsRejected()
    {
        Assert.AreEqual(0, SoftwareBitmap.CreateBlackSource(32, 32, out nint source));
        try { Assert.IsFalse(BitmapDirtyHistory.TryActivateForInstalledCache(source)); }
        finally { Release(source); }
    }

    [TestMethod]
    [DataRow(0x0f, 32, false, 0, true)]
    [DataRow(0x10, 4, false, 0, true)]
    [DataRow(0x10, 32, false, 0, false)]
    [DataRow(0x0f, 4, true, 0, false)]
    [DataRow(0x10, 4, false, 1, true)]
    [DataRow(0x10, 32, false, 2, true)]
    [DataRow(0x1a, 32, false, 2, false)]
    public void WhenSoftwareDrawRequiresRealizationThenOnlyAnEligibleBitmapRecordsHistory(
        int format, int drawSize, bool clipped, int path, bool expected)
    {
        Marshal.ThrowExceptionForHR(CoInitializeEx(0, 0));
        try
        {
            using var bitmap = new BitmapOwner(wrapped: true, format);
            bool floating = path == 2;
            uint stride = floating ? 32u * 16 : 32u * 4;
            byte* pixels = stackalloc byte[32 * 32 * 16];
            using (var renderer = new Direct3D9SoftwareImageRenderer(pixels, stride * 32, stride, 32, 32, floating))
            {
                Direct3D9SurfaceRect? clip = clipped ? new(0, 0, 0, 0) : null;
                var context = new SoftwareImageDrawingContext(GeneratedImageTransform.Identity, clip, 0, MilCompositingMode.SourceCopy);
                double offset = path == 1 ? 0.5 : 0;
                Assert.AreEqual(0, renderer.DrawTransformed(bitmap.Mil, new(offset, 0, drawSize, drawSize), context, isMilSource: true));
            }

            uint original = bitmap.Token;
            bitmap.Add(new(1, 2, 4, 6));
            bool valid = Direct3D9Bitmap.GetDirtyRectangles(bitmap.Mil, original, out var rectangles, out uint updated);
            var expectedRectangles = expected ? new[] { new Direct3D9BitmapRealizationRectangle(1, 2, 4, 6) } : [];
            Assert.AreEqual((1u, expected, 2u), (original, valid, updated));
            CollectionAssert.AreEqual(expectedRectangles, rectangles.ToArray());
        }
        finally { CoUninitialize(); }
    }

    [TestMethod]
    public void WhenSoftwarePrefilterSourceFormatQueryFailsThenHistoryIsNotActivated()
    {
        void** table = stackalloc void*[5];
        table[0] = (delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)&QueryFailingFormatSource;
        table[2] = (delegate* unmanaged[Stdcall]<nint, uint>)&ReleaseFailingFormatSource;
        table[3] = (delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)&GetFailingFormatSourceSize;
        table[4] = (delegate* unmanaged[Stdcall]<nint, Guid*, int>)&GetFailingFormat;
        void** source = table;
        Assert.AreEqual(0, WicBitmapAdapter.Create((nint)(&source), out nint bitmap));
        try
        {
            byte* pixels = stackalloc byte[32 * 32 * 4];
            using var renderer = new Direct3D9SoftwareImageRenderer(pixels, 32 * 32 * 4, 32 * 4, 32, 32);
            var context = new SoftwareImageDrawingContext(GeneratedImageTransform.Identity, null, 0, MilCompositingMode.SourceCopy);
            Assert.AreEqual(unchecked((int)0x80004005), renderer.DrawTransformed(bitmap, new(0, 0, 4, 4), context, isMilSource: true));
            uint original = Direct3D9Bitmap.GetUniquenessToken(bitmap);
            MilRectL rectangle = new(1, 2, 4, 6);
            var add = (delegate* unmanaged[Stdcall]<nint, MilRectL*, int>)(*(void***)bitmap)[11];
            Assert.AreEqual(0, add(bitmap, &rectangle));
            bool valid = Direct3D9Bitmap.GetDirtyRectangles(bitmap, original, out var rectangles, out uint updated);
            Assert.AreEqual((1u, false, 0, 2u), (original, valid, rectangles.Count, updated));
        }
        finally { Release(bitmap); }
    }

    [LibraryImport("ole32.dll")]
    private static partial int CoInitializeEx(nint reserved, uint flags);

    [LibraryImport("ole32.dll")]
    private static partial void CoUninitialize();

    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static int QueryFailingFormatSource(nint source, Guid* iid, nint* output)
    {
        *output = source;
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static uint ReleaseFailingFormatSource(nint source) => 0;

    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static int GetFailingFormatSourceSize(nint source, uint* width, uint* height)
    {
        *width = *height = 32;
        return 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static int GetFailingFormat(nint source, Guid* format) => unchecked((int)0x80004005);

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenMarkingDirtyConcurrentlyThenSnapshotTokenAndRectangleDescribeTheSameWrite(bool wrapped)
    {
        using var bitmap = new BitmapOwner(wrapped);
        Assert.IsTrue(BitmapDirtyHistory.TryActivateForInstalledCache(bitmap.Mil));
        using Barrier barrier = new(2);
        int mismatches = 0;
        Parallel.Invoke(() =>
        {
            for (int i = 0; i < 512; i++)
            {
                int left = i % 16;
                barrier.SignalAndWait();
                bitmap.Add(new(left, 2, left + 1, 3));
                barrier.SignalAndWait();
            }
        }, () =>
        {
            for (int i = 0; i < 512; i++)
            {
                uint previous = bitmap.Token;
                _ = Direct3D9Bitmap.GetDirtyRectangles(bitmap.Mil, previous, out _, out _);
                barrier.SignalAndWait();
                bool valid = Direct3D9Bitmap.GetDirtyRectangles(bitmap.Mil, previous, out var rects, out uint current);
                uint left = (uint)(i % 16);
                if (!valid || (current == previous ? rects.Count != 0 : current != previous + 1
                    || rects.Count != 1 || rects[0] != new Direct3D9BitmapRealizationRectangle(left, 2, left + 1, 3)))
                    mismatches++;
                barrier.SignalAndWait();
            }
        });
        Assert.AreEqual(0, mismatches);
    }

    [TestMethod]
    public void WhenSoftwareSlotAllocationFailsThenHistoryStartsOnlyAfterInstallationSucceeds()
    {
        using var bitmap = new BitmapOwner(wrapped: true);
        ref var history = ref WicBitmapAdapter.GetDirtyHistory(bitmap.Mil);
        history.InstallSoftwareSlot(&FailSlotAllocation);
        bitmap.Add(new(1, 2, 4, 6));
        Assert.AreEqual(((byte)0, (nint)0, 0u, 2u), bitmap.Query(1));

        history.InstallSoftwareSlot();
        bitmap.Add(new(1, 2, 4, 6));
        var result = bitmap.Query(2);
        Assert.AreEqual(((byte)1, 1u, 3u), (result.Valid, result.Count, result.Token));
    }

    private static void* FailSlotAllocation() => null;

    private static void Release(nint value)
    {
        if (value != 0) ((delegate* unmanaged[Stdcall]<nint, uint>)(*(void***)value)[2])(value);
    }

    private sealed class BitmapOwner : IDisposable
    {
        internal BitmapOwner(bool wrapped, int formatCode = 0x10)
        {
            Guid format = new($"6fddc324-4e03-4bfe-b185-3d77768dc9{formatCode:x2}");
            Assert.AreEqual(0, SoftwareBitmap.Create(32, 32, 96, 96, format, out nint wic));
            try
            {
                nint mil;
                if (wrapped)
                {
                    Assert.AreEqual(0, WicBitmapAdapter.Create(wic, out mil));
                }
                else
                {
                    Guid iid = new("c46d6fde-0e59-4cfd-89b1-c935906dfbd9");
                    var query = (delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(void***)wic)[0];
                    Assert.AreEqual(0, query(wic, &iid, &mil));
                }
                Mil = mil;
            }
            finally { Release(wic); }
        }

        internal nint Mil { get; }
        internal void** Table => *(void***)Mil;
        internal uint Token => Direct3D9Bitmap.GetUniquenessToken(Mil);
        internal void Add(MilRectL rect) => Assert.AreEqual(0, AddRaw(&rect));
        internal int AddRaw(MilRectL* rect) => ((delegate* unmanaged[Stdcall]<nint, MilRectL*, int>)Table[11])(Mil, rect);

        internal (byte Valid, nint Address, uint Count, uint Token) Query(uint token)
        {
            Direct3D9BitmapRealizationRectangle* pointer = (Direct3D9BitmapRealizationRectangle*)1;
            uint count = uint.MaxValue;
            var query = (delegate* unmanaged[Stdcall]<nint, Direct3D9BitmapRealizationRectangle**, uint*, uint*, byte>)Table[12];
            byte valid = query(Mil, &pointer, &count, &token);
            return (valid, (nint)pointer, count, token);
        }

        public void Dispose() => Release(Mil);
    }
}
