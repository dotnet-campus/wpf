using WpfGfxShape.Abi;
using WpfGfxShape.Core;

namespace WpfGfxShape.Tests;

[TestClass]
public unsafe class BlackSourceAbiTests
{
    private const int InvalidArgument = unchecked((int)0x80070057);
    private const int NoInterface = unchecked((int)0x80004002);
    private const int InsufficientBuffer = unchecked((int)0x88982F8C);
    private const int ValueOverflow = unchecked((int)0x80070216);
    private const string SourceIid = "dd0bf622-0650-4a1e-b20f-4b4ab6edfca3";
    private const string BitmapIid = "c46d6fde-0e59-4cfd-89b1-c935906dfbd9";
    private const string UnknownIid = "00000000-0000-0000-c000-000000000046";

    [TestMethod]
    [DataRow(SourceIid)]
    [DataRow(UnknownIid)]
    [DataRow(BitmapIid)]
    public void QueryInterfaceWithNullOutputReturnsInvalidArgument(string iid)
    {
        nint source = CreateSource();
        try
        {
            Assert.AreEqual(InvalidArgument, Query(source, new Guid(iid), null));
        }
        finally { Direct3D9Factory.Release(source); }
    }

    [TestMethod]
    public void QueryInterfaceForBitmapRejectsLockableInterfaceAndClearsOutput()
    {
        nint source = CreateSource();
        try
        {
            nint output = source;
            int result = Query(source, new Guid(BitmapIid), &output);

            Assert.AreEqual((NoInterface, (nint)0), (result, output));
        }
        finally { Direct3D9Factory.Release(source); }
    }

    [TestMethod]
    public void QueryInterfaceRoundTripsThroughTheControllingUnknown()
    {
        nint source = CreateSource();
        nint unknown = 0, queriedSource = 0, queriedUnknown = 0;
        try
        {
            Guid unknownId = new(UnknownIid);
            Assert.AreEqual(0, Query(source, unknownId, &unknown));
            Assert.AreEqual(0, Query(unknown, new Guid(SourceIid), &queriedSource));
            Assert.AreEqual(0, Query(unknown, unknownId, &queriedUnknown));

            Assert.AreEqual((true, source, unknown), (unknown != source, queriedSource, queriedUnknown));
        }
        finally
        {
            Direct3D9Factory.Release(queriedUnknown);
            Direct3D9Factory.Release(queriedSource);
            Direct3D9Factory.Release(unknown);
            Direct3D9Factory.Release(source);
        }
    }

    [TestMethod]
    public void GetPixelFormatReturnsBgr32()
    {
        nint source = CreateSource();
        try
        {
            int format = 0;
            var getFormat = (delegate* unmanaged[Stdcall]<nint, int*, int>)(*(nint**)source)[4];
            int result = getFormat(source, &format);

            Assert.AreEqual((0, 0x0E), (result, format));
        }
        finally { Direct3D9Factory.Release(source); }
    }

    [TestMethod]
    public void CopyPixelsClearsOnlyTheRequestedPixelBytes()
    {
        nint source = CreateSource();
        try
        {
            byte* pixels = stackalloc byte[12];
            var bytes = new Span<byte>(pixels, 12);
            bytes.Fill(0xFF);
            Direct3D9BitmapSourceRectangle rectangle = new(1, 1, 1, 2);

            Assert.AreEqual(0, CopyPixels(source, &rectangle, 6, 10, pixels));
            CollectionAssert.AreEqual(new byte[] { 0, 0, 0, 0, 255, 255, 0, 0, 0, 0, 255, 255 }, bytes.ToArray());
        }
        finally { Direct3D9Factory.Release(source); }
    }

    [TestMethod]
    public void CopyPixelsWithNullRectangleReturnsInvalidArgument()
    {
        nint source = CreateSource();
        try
        {
            byte* pixels = stackalloc byte[36];

            Assert.AreEqual(InvalidArgument, CopyPixels(source, null, 12, 36, pixels));
        }
        finally { Direct3D9Factory.Release(source); }
    }

    [TestMethod]
    [DataRow(0, 0, 0, 2, 8u, 16u, InvalidArgument)]
    [DataRow(0, 0, 2, 0, 8u, 16u, InvalidArgument)]
    [DataRow(2, 0, 2, 2, 8u, 16u, InvalidArgument)]
    [DataRow(0, 0, 2, 2, 7u, 16u, InvalidArgument)]
    [DataRow(0, 0, 2, 2, 8u, 15u, InsufficientBuffer)]
    [DataRow(0, 0, 2, 2, uint.MaxValue, 16u, ValueOverflow)]
    public void CopyPixelsReturnsTheNativeFailure(int x, int y, int width, int height, uint stride, uint size, int expected)
    {
        nint source = CreateSource();
        try
        {
            byte* pixels = stackalloc byte[16];
            Direct3D9BitmapSourceRectangle rectangle = new(x, y, width, height);

            Assert.AreEqual(expected, CopyPixels(source, &rectangle, stride, size, pixels));
        }
        finally { Direct3D9Factory.Release(source); }
    }

    private static nint CreateSource()
    {
        Assert.AreEqual(0, SoftwareBitmap.CreateBlackSource(3, 3, out nint source));
        return source;
    }

    private static int Query(nint source, Guid iid, nint* output) =>
        ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(nint**)source)[0])(source, &iid, output);

    private static int CopyPixels(nint source, Direct3D9BitmapSourceRectangle* rectangle, uint stride, uint size, byte* pixels) =>
        ((delegate* unmanaged[Stdcall]<nint, Direct3D9BitmapSourceRectangle*, uint, uint, byte*, int>)(*(nint**)source)[7])(source, rectangle, stride, size, pixels);
}
