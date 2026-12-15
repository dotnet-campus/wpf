using System.Diagnostics;
using System.Runtime.InteropServices;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    private static readonly Guid SurfaceProviderId = new("E6F1CC74-A0EB-4EBE-8241-089D1CB079D7");
    private static readonly Guid SurfaceRendererId = new("90830AE8-7B8B-46BC-9854-1B256548A928");
    private static readonly Guid SurfaceUnknownId = new("00000000-0000-0000-C000-000000000046");

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenSurfaceProviderRetainsPlayerThenMediaAndProviderShareIdentity(bool candidate)
    {
        using var player = new SystemMedia(candidate);
        nint media = player.Media, provider = 0, mediaUnknown = 0, providerUnknown = 0;
        nint renderer = 0, rendererInterface = 0, rendererUnknown = 0;
        try
        {
            provider = QuerySurfaceInterface(media, SurfaceProviderId);
            mediaUnknown = QuerySurfaceInterface(media, SurfaceUnknownId);
            providerUnknown = QuerySurfaceInterface(provider, SurfaceUnknownId);
            TestContext.WriteLine($"{(candidate ? "candidate" : "original")}: pointer size={IntPtr.Size}; media=0x{media:X}; provider=0x{provider:X}; IUnknown(media)=0x{mediaUnknown:X}; IUnknown(provider)=0x{providerUnknown:X}");
            Assert.AreEqual(mediaUnknown, providerUnknown);
            Assert.AreNotEqual(media, provider);
            Assert.AreNotEqual(media, mediaUnknown);
            Assert.AreNotEqual(provider, mediaUnknown);

            Release(mediaUnknown); mediaUnknown = 0;
            Release(providerUnknown); providerUnknown = 0;
            _ = player.ReleaseCallerReference();

            providerUnknown = QuerySurfaceInterface(provider, SurfaceUnknownId);
            Release(providerUnknown); providerUnknown = 0;
            renderer = GetSurfaceRenderer(provider);
            rendererInterface = QuerySurfaceInterface(renderer, SurfaceRendererId);
            rendererUnknown = QuerySurfaceInterface(rendererInterface, SurfaceUnknownId);
            Assert.AreEqual(renderer, rendererInterface);
            TestContext.WriteLine($"renderer=0x{renderer:X}; IUnknown(renderer)=0x{rendererUnknown:X}");
        }
        finally
        {
            Release(rendererUnknown);
            Release(rendererInterface);
            Release(renderer);
            Release(providerUnknown);
            Release(mediaUnknown);
            if (player.Media == 0)
                _ = ((delegate* unmanaged[Stdcall]<nint, int>)(*(void***)media)[22])(media);
            Release(provider);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenSurfaceRendererHasNoMediaThenSoftwareLeaseReturnsBlackBitmap(bool candidate)
    {
        using var player = new SystemMedia(candidate);
        nint provider = 0, renderer = 0;
        try
        {
            provider = QuerySurfaceInterface(player.Media, SurfaceProviderId);
            renderer = GetSurfaceRenderer(provider);
            void** table = *(void***)renderer;
            SurfaceRectF floatRect = default;
            SurfaceRect intRect = default;
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, SurfaceRectF*, int>)table[7])(renderer, &floatRect));
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, SurfaceRect*, int>)table[8])(renderer, &intRect));
            Assert.AreEqual((0f, 0f, 320f, 200f), (floatRect.X, floatRect.Y, floatRect.Width, floatRect.Height));
            Assert.AreEqual((0, 0, 320, 200), (intRect.X, intRect.Y, intRect.Width, intRect.Height));

            // Use a non-default timestamp so an accidental write is observable.
            AssertBlackSample(ReadSoftwareSurface(renderer, 123), 123);
            AssertBlackSample(ReadSoftwareSurface(renderer, 456), 456);
        }
        finally
        {
            Release(renderer);
            Release(provider);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenPureVideoAviIsPlayedThenSoftwareLeaseReturnsDecodedPixels(bool candidate)
    {
        const uint red = 0x00ff0000;
        string path = Path.Combine(Path.GetTempPath(), $"wpf-surface-abi-{Guid.NewGuid():N}.avi");
        WriteSolidVideo(path, red);
        using var player = new SystemMedia(candidate);
        nint provider = 0, renderer = 0;
        try
        {
            provider = QuerySurfaceInterface(player.Media, SurfaceProviderId);
            void** media = *(void***)player.Media;
            fixed (char* name = path)
                Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, char*, int>)media[3])(player.Media, name));
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, double, int>)media[8])(player.Media, 1));

            Stopwatch deadline = Stopwatch.StartNew();
            SurfaceSample sample = default;
            do
            {
                player.WaitForNotification(TimeSpan.FromMilliseconds(20));
                renderer = GetSurfaceRenderer(provider);
                try { sample = ReadSoftwareSurface(renderer, -1); }
                finally { Release(renderer); renderer = 0; }
                if (sample is { Ready: 1, Width: 2, Height: 1, FirstPixel: red, SecondPixel: red })
                    break;
            } while (deadline.Elapsed < TimeSpan.FromSeconds(15));

            TestContext.WriteLine($"AVI: {path}; sample={sample}; events={string.Join("; ", player.Events)}");
            Assert.AreEqual((true, 1, 2u, 1u, red, red),
                (sample.Timestamp >= 0, sample.Ready, sample.Width, sample.Height, sample.FirstPixel, sample.SecondPixel));
        }
        finally
        {
            Release(provider);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenProviderQueryHasNoOutputThenItReturnsInvalidArgumentWithoutRetainingPlayer(bool candidate)
    {
        using var player = new SystemMedia(candidate);
        nint media = player.Media;
        Guid iid = SurfaceProviderId;
        void** table = *(void***)media;
        uint before = ProbeSurfaceReferenceCount(media);
        int hr = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)table[0])(media, &iid, null);
        uint after = ProbeSurfaceReferenceCount(media);

        TestContext.WriteLine($"Provider QI with ppv=null: hr=0x{hr:X8}; references={before}->{after}");
        Assert.AreEqual((unchecked((int)0x80070057), before), (hr, after));
    }

    [TestMethod]
    [DataRow(false, "IMILMedia", unchecked((int)0x80004002))]
    [DataRow(true, "IMILMedia", unchecked((int)0x80004002))]
    [DataRow(false, "IMILSurfaceRendererProvider", 0)]
    [DataRow(true, "IMILSurfaceRendererProvider", 0)]
    [DataRow(false, "IUnknown", 0)]
    [DataRow(true, "IUnknown", 0)]
    public void WhenFactoryMediaIsQueriedThenOutputAndReferencesMatchOriginal(bool candidate, string interfaceName, int expectedHr)
    {
        using var player = new SystemMedia(candidate);
        nint media = player.Media, output = -1;
        Guid iid = interfaceName switch
        {
            "IMILMedia" => new("00000141-a8f2-4877-ba0a-fd2b6645fb94"),
            "IMILSurfaceRendererProvider" => SurfaceProviderId,
            "IUnknown" => SurfaceUnknownId,
            _ => throw new ArgumentOutOfRangeException(nameof(interfaceName))
        };
        uint before = ProbeSurfaceReferenceCount(media);
        int hr = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(void***)media)[0])(media, &iid, &output);
        uint during = ProbeSurfaceReferenceCount(media);
        bool wroteInterface = output != 0 && output != -1;
        if (hr >= 0 && wroteInterface) Release(output);
        uint after = ProbeSurfaceReferenceCount(media);

        TestContext.WriteLine($"{interfaceName} QI: hr=0x{hr:X8}; media=0x{media:X}; output=0x{output:X}; references={before}->{during}->{after}");
        var expected = expectedHr == 0 ? (0, true, before + 1, before) : (expectedHr, true, before, before);
        var actual = (hr, expectedHr == 0 ? wroteInterface && output != media : output == 0, during, after);
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenDummyRendererIsQueriedThenItHasItsOwnUnknownAddress(bool candidate)
    {
        using var player = new SystemMedia(candidate);
        nint provider = 0, renderer = 0, playerUnknown = 0, dummyUnknown = 0;
        try
        {
            provider = QuerySurfaceInterface(player.Media, SurfaceProviderId);
            renderer = GetSurfaceRenderer(provider);
            playerUnknown = QuerySurfaceInterface(provider, SurfaceUnknownId);
            dummyUnknown = QuerySurfaceInterface(renderer, SurfaceUnknownId);
            TestContext.WriteLine($"renderer=0x{renderer:X}; IUnknown(dummy)=0x{dummyUnknown:X}; IUnknown(player)=0x{playerUnknown:X}");
            Assert.AreNotEqual(renderer, dummyUnknown);
            Assert.AreNotEqual(playerUnknown, dummyUnknown);
            Assert.AreNotEqual(player.Media, dummyUnknown);
            Assert.AreNotEqual(provider, dummyUnknown);
        }
        finally
        {
            Release(dummyUnknown);
            Release(playerUnknown);
            Release(renderer);
            Release(provider);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenPlayerShutsDownThenRetainedProviderStillReturnsRenderer(bool candidate)
    {
        using var player = new SystemMedia(candidate);
        nint provider = 0, renderer = 0;
        try
        {
            provider = QuerySurfaceInterface(player.Media, SurfaceProviderId);
            Assert.AreEqual(0, ShutdownSurfacePlayer(player.Media), "Shutdown");
            _ = player.ReleaseCallerReference();
            renderer = GetSurfaceRenderer(provider);
        }
        finally
        {
            Release(renderer);
            Release(provider);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenPlayerReferencesAreReleasedThenRetainedInitialRendererStillReturnsBlackBitmap(bool candidate)
    {
        using var player = new SystemMedia(candidate);
        nint provider = 0, renderer = 0;
        try
        {
            provider = QuerySurfaceInterface(player.Media, SurfaceProviderId);
            renderer = GetSurfaceRenderer(provider);
            Assert.AreEqual(0, ShutdownSurfacePlayer(player.Media), "Shutdown");
            _ = player.ReleaseCallerReference();
            Release(provider); provider = 0;

            AssertBlackSample(ReadSoftwareSurface(renderer, 123), 123);
        }
        finally
        {
            Release(renderer);
            Release(provider);
        }
    }

    private static uint ProbeSurfaceReferenceCount(nint instance)
    {
        void** table = *(void***)instance;
        _ = ((delegate* unmanaged[Stdcall]<nint, uint>)table[1])(instance);
        return ((delegate* unmanaged[Stdcall]<nint, uint>)table[2])(instance);
    }

    private static int ShutdownSurfacePlayer(nint media) =>
        ((delegate* unmanaged[Stdcall]<nint, int>)(*(void***)media)[22])(media);

    private static nint QuerySurfaceInterface(nint instance, Guid iid)
    {
        nint result = 0;
        int hr = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(void***)instance)[0])(instance, &iid, &result);
        Assert.AreEqual(0, hr, $"QueryInterface({iid})");
        Assert.AreNotEqual((nint)0, result);
        return result;
    }

    private static nint GetSurfaceRenderer(nint provider)
    {
        nint renderer = 0;
        Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint*, int>)(*(void***)provider)[3])(provider, &renderer));
        Assert.AreNotEqual((nint)0, renderer);
        return renderer;
    }

    private static SurfaceSample ReadSoftwareSurface(nint renderer, long timestamp)
    {
        void** table = *(void***)renderer;
        nint bitmap = 0;
        int ready = -1, endRender = 0, endComposition = 0;
        bool renderBegun = false;
        uint width = 0, height = 0, first = 0, second = 0;
        int format = 0;
        try
        {
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, nint, int, int, long*, int*, int>)table[3])(
                renderer, 0, 0, 1, &timestamp, &ready), "BeginComposition");
            int render = ((delegate* unmanaged[Stdcall]<nint, nint, nint*, int>)table[4])(renderer, 0, &bitmap);
            renderBegun = render >= 0;
            Assert.AreEqual(0, render, "BeginRender");
            if (bitmap != 0)
            {
                void** source = *(void***)bitmap;
                Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)source[3])(bitmap, &width, &height));
                Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int*, int>)source[4])(bitmap, &format));
                if (width >= 2 && height >= 1)
                {
                    SurfaceRect area = new() { Width = 2, Height = 1 };
                    uint* pixels = stackalloc uint[2] { uint.MaxValue, uint.MaxValue };
                    Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, SurfaceRect*, uint, uint, byte*, int>)source[7])(
                        bitmap, &area, 8, 8, (byte*)pixels));
                    first = pixels[0] & 0x00ffffff;
                    second = pixels[1] & 0x00ffffff;
                }
            }
        }
        finally
        {
            if (renderBegun) endRender = ((delegate* unmanaged[Stdcall]<nint, int>)table[5])(renderer);
            endComposition = ((delegate* unmanaged[Stdcall]<nint, nint, int>)table[6])(renderer, 0);
            Release(bitmap);
        }
        Assert.AreEqual(0, endRender, "EndRender");
        Assert.AreEqual(0, endComposition, "EndComposition");
        return new(timestamp, ready, width, height, format, first, second);
    }

    private static void AssertBlackSample(SurfaceSample sample, long timestamp)
    {
        const int bgr32 = 0x0e;
        Assert.AreEqual(new SurfaceSample(timestamp, 0, 320, 200, bgr32, 0, 0), sample);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SurfaceRect
    {
        internal int X, Y, Width, Height;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SurfaceRectF
    {
        internal float X, Y, Width, Height;
    }

    private readonly record struct SurfaceSample(long Timestamp, int Ready, uint Width, uint Height,
        int Format, uint FirstPixel, uint SecondPixel);
}
