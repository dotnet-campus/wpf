using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    /// <summary>Compares preroll metadata with the verified pixel aspect ratio of a real MP4.</summary>
    [TestMethod]
    [DataRow(2u, 3u)]
    [DataRow(1u, 128u)]
    public void WhenNonSquareMp4IsPrerolledThenNaturalDimensionsMatch(uint numerator, uint denominator)
    {
        string fixture = CreateParFixture(NewParRoot(), numerator, denominator);
        ParObservation original = ObservePar(candidate: false, fixture)[0];
        ParObservation candidate = ObservePar(candidate: true, fixture)[0];
        CompareParQueries(original, candidate, new(64 * numerator / denominator, 48, 1));
        CompareParLength(original, candidate);
    }

    /// <summary>Reopens a normal-ratio MP4 on the same public player after a zero-width preroll.</summary>
    [TestMethod]
    public void WhenNonSquareMp4IsReplacedOnSamePlayerThenBothNaturalDimensionsRecover()
    {
        string root = NewParRoot();
        string narrow = CreateParFixture(Path.Combine(root, "narrow"), 1, 128);
        string normal = CreateParFixture(Path.Combine(root, "normal"), 2, 3);
        ParObservation[] original = ObservePar(candidate: false, narrow, normal);
        ParObservation[] candidate = ObservePar(candidate: true, narrow, normal);
        CompareParQueries(original[0], candidate[0], new(0, 48, 1));
        CompareParQueries(original[1], candidate[1], new(42, 48, 1));
        CompareParLength(original[0], candidate[0]);
        CompareParLength(original[1], candidate[1]);
    }

    /// <summary>Verifies that closing a zero-width presentation returns the existing black source without a refresh.</summary>
    [TestMethod]
    public void WhenZeroNaturalWidthMp4ClosesThenExistingBlackSourceIsSelected()
    {
        string fixture = CreateParFixture(NewParRoot(), 1, 128);
        ParObservation original = ObservePar(candidate: false, closeAfterPreroll: true, fixture)[0];
        ParObservation candidate = ObservePar(candidate: true, closeAfterPreroll: true, fixture)[0];
        CompareParQueries(original, candidate, new(0, 48, 1));
        Assert.AreEqual(new SurfaceSample(123, 0, 320, 200, 0x0e, 0, 0), original.ClosedSample);
        Assert.AreEqual(original.ClosedSample, candidate.ClosedSample);
        Assert.AreEqual(new ParMetadata(0, 0, 0, 0, 0, 0), original.ClosedMetadata);
        Assert.AreEqual(original.ClosedMetadata, candidate.ClosedMetadata);
        CompareParLength(original, candidate);
    }

    private static string NewParRoot() => Path.Combine(AcceptancePaths.Results, $"m01-0014-{Guid.NewGuid():N}");

    private static string CreateParFixture(string root, uint numerator, uint denominator)
    {
        Directory.CreateDirectory(root);
        string fixture = Path.Combine(root, "video.mp4");
        var expected = new VideoFormat(64, 48, numerator, denominator);
        var actual = PixelAspectFixture.WriteAndRead(fixture, expected);
        File.WriteAllText(Path.Combine(root, "fixture.json"), JsonSerializer.Serialize(new
        {
            Expected = expected, Actual = actual.Format, actual.VideoSubtype, actual.AudioStreamHr, Sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(fixture)))
        }));
        Assert.AreEqual((expected, new Guid("34363248-0000-0010-8000-00aa00389b71"), unchecked((int)0xC00D36B3)),
            actual, "The reopened MP4 must expose the requested frame size and PAR, H.264, and no audio stream.");
        return fixture;
    }

    private static void CompareParQueries(ParObservation original, ParObservation candidate, ParDimensions expected)
    {
        Assert.AreNotEqual(original.Sha256, candidate.Sha256, "The comparison requires distinct native binaries.");
        RequireParQueries(original);
        RequireParQueries(candidate);
        Assert.AreEqual(expected, original.Dimensions);
        Assert.AreEqual(original.Dimensions, candidate.Dimensions);
        Assert.AreEqual(new ParRectangles(0, 0, 64, 48, 0f, 0f, 64f, 48f), original.Rectangles);
        Assert.AreEqual(original.Rectangles, candidate.Rectangles);
    }

    private static void RequireParQueries(ParObservation result)
    {
        string detail = JsonSerializer.Serialize(result);
        Assert.AreEqual(0, result.OpenHr, detail);
        Assert.IsNotNull(result.Preroll, detail);
        Assert.IsFalse(result.Events.Any(e => e.StartsWith("type=8;", StringComparison.Ordinal)), detail);
        Assert.AreEqual((0, 0, 0, 0), (result.WidthHr, result.HeightHr, result.VideoHr, result.LengthHr), detail);
    }

    private static void CompareParLength(ParObservation original, ParObservation candidate)
    {
        Assert.IsTrue(original.LengthTicks > 0, "Original preroll must publish a nonzero duration.");
        Assert.AreEqual(original.LengthTicks, candidate.LengthTicks, "Preroll media length in 100 ns ticks.");
    }

    private ParObservation[] ObservePar(bool candidate, params string[] fixtures) => ObservePar(candidate, false, fixtures);

    private ParObservation[] ObservePar(bool candidate, bool closeAfterPreroll, params string[] fixtures)
    {
        string path = candidate ? AcceptancePaths.AotDll : AcceptancePaths.OriginalDll;
        using FileStream binary = File.OpenRead(path);
        string sha256 = candidate ? AcceptancePaths.ValidateCandidateIdentity(path) : Convert.ToHexString(SHA256.HashData(binary));
        using var source = new SystemMedia(candidate);
        nint module = NativeLibrary.Load(path);
        try
        {
            var open = (delegate* unmanaged[Stdcall]<nint, char*, int>)NativeLibrary.GetExport(module, "MILMediaOpen");
            var width = (delegate* unmanaged[Stdcall]<nint, uint*, int>)NativeLibrary.GetExport(module, "MILMediaGetNaturalWidth");
            var height = (delegate* unmanaged[Stdcall]<nint, uint*, int>)NativeLibrary.GetExport(module, "MILMediaGetNaturalHeight");
            var video = (delegate* unmanaged[Stdcall]<nint, byte*, int>)NativeLibrary.GetExport(module, "MILMediaHasVideo");
            var length = (delegate* unmanaged[Stdcall]<nint, long*, int>)NativeLibrary.GetExport(module, "MILMediaGetMediaLength");
            var close = (delegate* unmanaged[Stdcall]<nint, int>)NativeLibrary.GetExport(module, "MILMediaClose");
            return fixtures.Select(ObserveOpen).ToArray();

            ParObservation ObserveOpen(string fixture)
            {
                int previousEvents = source.Events.Count;
                int openHr;
                fixed (char* file = fixture) openHr = open(source.Media, file);
                var clock = Stopwatch.StartNew();
                string? preroll = null;
                while (openHr >= 0)
                {
                    string[] events = source.Events.Skip(previousEvents).ToArray();
                    preroll = events.FirstOrDefault(e => e.StartsWith("type=11;", StringComparison.Ordinal));
                    if (preroll is not null || events.Any(e => e.StartsWith("type=8;", StringComparison.Ordinal))) break;
                    TimeSpan remaining = TimeSpan.FromSeconds(15) - clock.Elapsed;
                    if (remaining <= TimeSpan.Zero) break;
                    source.WaitForNotification(remaining);
                }

                uint w = uint.MaxValue, h = uint.MaxValue;
                byte hasVideo = byte.MaxValue;
                int? widthHr = null, heightHr = null, videoHr = null, lengthHr = null;
                long ticks = long.MinValue;
                if (preroll is not null)
                {
                    widthHr = width(source.Media, &w);
                    heightHr = height(source.Media, &h);
                    videoHr = video(source.Media, &hasVideo);
                    lengthHr = length(source.Media, &ticks);
                }
                var result = new ParObservation(path, sha256, openHr, preroll, source.Events.Skip(previousEvents).ToArray(),
                    widthHr, heightHr, videoHr, lengthHr, ticks, new(w, h, hasVideo), preroll is null ? null : ReadParRectangles(source.Media));
                if (closeAfterPreroll && preroll is not null)
                {
                    Assert.AreEqual(0, close(source.Media));
                    w = h = uint.MaxValue;
                    ticks = long.MinValue;
                    var closed = new ParMetadata(width(source.Media, &w), w, height(source.Media, &h), h,
                        length(source.Media, &ticks), ticks);
                    result = result with { ClosedMetadata = closed, ClosedSample = ReadClosedParSurface(source.Media) };
                }
                string role = candidate ? "candidate" : "original";
                string evidence = JsonSerializer.Serialize(result);
                File.WriteAllText(Path.Combine(Path.GetDirectoryName(fixture)!, $"{role}.json"), evidence);
                TestContext.WriteLine($"{role}: {fixture}; {evidence}");
                return result;
            }
        }
        finally
        {
            source.Dispose();
            NativeLibrary.Free(module);
        }
    }

    private sealed record ParObservation(string Dll, string Sha256, int OpenHr, string? Preroll, string[] Events,
        int? WidthHr, int? HeightHr, int? VideoHr, int? LengthHr, long LengthTicks, ParDimensions Dimensions,
        ParRectangles? Rectangles, SurfaceSample? ClosedSample = null, ParMetadata? ClosedMetadata = null);

    private sealed record ParMetadata(int WidthHr, uint Width, int HeightHr, uint Height, int LengthHr, long LengthTicks);

    private sealed record ParRectangles(int X, int Y, int Width, int Height, float FloatX, float FloatY, float FloatWidth, float FloatHeight);

    private static ParRectangles ReadParRectangles(nint media)
    {
        nint provider = QuerySurfaceInterface(media, SurfaceProviderId), renderer = 0;
        try
        {
            renderer = GetSurfaceRenderer(provider);
            void** table = *(void***)renderer;
            SurfaceRect rect = default;
            SurfaceRectF rectF = default;
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, SurfaceRect*, int>)table[8])(renderer, &rect));
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, SurfaceRectF*, int>)table[7])(renderer, &rectF));
            return new(rect.X, rect.Y, rect.Width, rect.Height, rectF.X, rectF.Y, rectF.Width, rectF.Height);
        }
        finally
        {
            Release(renderer);
            Release(provider);
        }
    }

    private static SurfaceSample ReadClosedParSurface(nint media)
    {
        nint provider = QuerySurfaceInterface(media, SurfaceProviderId);
        try
        {
            var clock = Stopwatch.StartNew();
            // Native Close queues presenter removal; query the provider anew on each pass.
            do
            {
                nint renderer = GetSurfaceRenderer(provider);
                try
                {
                    SurfaceRect rect = default;
                    Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, SurfaceRect*, int>)(*(void***)renderer)[8])(renderer, &rect));
                    if ((rect.Width, rect.Height) == (320, 200)) return ReadSoftwareSurface(renderer, 123);
                }
                finally { Release(renderer); }
                Thread.Sleep(20);
            } while (clock.Elapsed < TimeSpan.FromSeconds(10));
            throw new TimeoutException("Close did not select the original 320x200 dummy surface.");
        }
        finally { Release(provider); }
    }

    private sealed record ParDimensions(uint Width, uint Height, byte HasVideo);

    private sealed record VideoFormat(uint Width, uint Height, uint Numerator, uint Denominator);

    private static class PixelAspectFixture
    {
        private static readonly Guid MajorType = new("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
        private static readonly Guid Subtype = new("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
        private static readonly Guid FrameSize = new("1652c33d-d6b2-4012-b834-72030849a37d");
        private static readonly Guid FrameRate = new("c459a2e8-3d2c-4e44-b132-fee5156c7bb0");
        private static readonly Guid PixelAspect = new("c6376a1e-8d0a-4027-be45-6d9a0ad39bb6");
        private static readonly Guid InterlaceMode = new("e2724bb8-e676-4806-b4b2-a8d6efb44ccd");
        private static readonly Guid AverageBitrate = new("20332624-fb0d-4d9e-bd0d-cbf6786c102e");

        internal static (VideoFormat Format, Guid VideoSubtype, int AudioStreamHr) WriteAndRead(string path, VideoFormat format,
            int frameCount = 12, long lastFrameDuration = 1_000_000)
        {
            int apartment = CoInitializeEx(0, 0);
            if (apartment != unchecked((int)0x80010106)) Check(apartment, "CoInitializeEx");
            try
            {
                Check(MFStartup(0x00020070, 0), "MFStartup");
                try
                {
                    Write(path, format, frameCount, lastFrameDuration);
                    return Read(path);
                }
                finally { Check(MFShutdown(), "MFShutdown"); }
            }
            finally { if (apartment >= 0) CoUninitialize(); }
        }

        private static void Write(string path, VideoFormat format, int frameCount, long lastFrameDuration)
        {
            nint writer = 0, output = 0, input = 0;
            try
            {
                Check(MFCreateSinkWriterFromURL(path, 0, 0, out writer), "Create sink writer");
                Check(MFCreateMediaType(out output), "Create output type");
                SetFormat(output, format, FourCc(0x34363248)); // H264
                SetUInt32(output, AverageBitrate, 200_000);
                uint stream;
                Check(((delegate* unmanaged[Stdcall]<nint, nint, uint*, int>)Slot(writer, 3))(writer, output, &stream), "Add H.264 output");
                Check(MFCreateMediaType(out input), "Create input type");
                SetFormat(input, format, FourCc(0x3231564E)); // NV12
                Check(((delegate* unmanaged[Stdcall]<nint, uint, nint, nint, int>)Slot(writer, 4))(writer, stream, input, 0), "Set NV12 input");
                Check(((delegate* unmanaged[Stdcall]<nint, int>)Slot(writer, 5))(writer), "Begin writing");
                for (int i = 0; i < frameCount; i++)
                    WriteFrame(writer, stream, checked((int)(format.Width * format.Height)), i, i * 1_000_000L,
                        i == frameCount - 1 ? lastFrameDuration : 1_000_000L);
                Check(((delegate* unmanaged[Stdcall]<nint, int>)Slot(writer, 11))(writer), "Finalize MP4");
            }
            finally
            {
                Release(writer);
                Release(input);
                Release(output);
            }
        }

        private static void WriteFrame(nint writer, uint stream, int pixels, int frame, long timestamp, long duration)
        {
            nint buffer = 0, sample = 0;
            try
            {
                int size = pixels * 3 / 2;
                Check(MFCreateMemoryBuffer(size, out buffer), "Create frame buffer");
                byte* data;
                Check(((delegate* unmanaged[Stdcall]<nint, byte**, uint*, uint*, int>)Slot(buffer, 3))(buffer, &data, null, null), "Lock frame buffer");
                new Span<byte>(data, pixels).Fill((byte)(32 + 8 * frame));
                new Span<byte>(data + pixels, size - pixels).Fill(128);
                Check(((delegate* unmanaged[Stdcall]<nint, int>)Slot(buffer, 4))(buffer), "Unlock frame buffer");
                Check(((delegate* unmanaged[Stdcall]<nint, int, int>)Slot(buffer, 6))(buffer, size), "Set frame length");
                Check(MFCreateSample(out sample), "Create sample");
                Check(((delegate* unmanaged[Stdcall]<nint, nint, int>)Slot(sample, 42))(sample, buffer), "Attach frame buffer");
                Check(((delegate* unmanaged[Stdcall]<nint, long, int>)Slot(sample, 36))(sample, timestamp), "Set sample time");
                Check(((delegate* unmanaged[Stdcall]<nint, long, int>)Slot(sample, 38))(sample, duration), "Set sample duration");
                Check(((delegate* unmanaged[Stdcall]<nint, uint, nint, int>)Slot(writer, 6))(writer, stream, sample), "Write sample");
            }
            finally
            {
                Release(sample);
                Release(buffer);
            }
        }

        private static (VideoFormat Format, Guid VideoSubtype, int AudioStreamHr) Read(string path)
        {
            nint reader = 0, type = 0, audioType = 0;
            try
            {
                Check(MFCreateSourceReaderFromURL(path, 0, out reader), "Reopen completed MP4");
                const uint firstVideoStream = 0xFFFFFFFC;
                const uint firstAudioStream = 0xFFFFFFFD;
                var getNativeType = (delegate* unmanaged[Stdcall]<nint, uint, uint, nint*, int>)Slot(reader, 5);
                Check(getNativeType(reader, firstVideoStream, 0, &type), "Read native video type");
                Guid key = Subtype, videoSubtype;
                Check(((delegate* unmanaged[Stdcall]<nint, Guid*, Guid*, int>)Slot(type, 10))(type, &key, &videoSubtype), "Read native video subtype");
                int audioHr = getNativeType(reader, firstAudioStream, 0, &audioType);
                ulong size = GetUInt64(type, FrameSize);
                ulong par = GetUInt64(type, PixelAspect);
                return (new((uint)(size >> 32), (uint)size, (uint)(par >> 32), (uint)par), videoSubtype, audioHr);
            }
            finally
            {
                Release(audioType);
                Release(type);
                Release(reader);
            }
        }

        private static void SetFormat(nint type, VideoFormat format, Guid subtype)
        {
            SetGuid(type, MajorType, FourCc(0x73646976)); // vids
            SetGuid(type, Subtype, subtype);
            SetUInt64(type, FrameSize, Pair(format.Width, format.Height));
            SetUInt64(type, FrameRate, Pair(10, 1));
            SetUInt64(type, PixelAspect, Pair(format.Numerator, format.Denominator));
            SetUInt32(type, InterlaceMode, 2); // Progressive
        }

        private static ulong Pair(uint high, uint low) => ((ulong)high << 32) | low;
        private static Guid FourCc(int value) => new(value, 0, 0x0010, 0x80, 0, 0, 0xAA, 0, 0x38, 0x9B, 0x71);
        private static void* Slot(nint instance, int index) => (*(void***)instance)[index];
        private static void SetGuid(nint type, Guid key, Guid value) => Check(((delegate* unmanaged[Stdcall]<nint, Guid*, Guid*, int>)Slot(type, 24))(type, &key, &value), $"Set GUID {key}");
        private static void SetUInt32(nint type, Guid key, uint value) => Check(((delegate* unmanaged[Stdcall]<nint, Guid*, uint, int>)Slot(type, 21))(type, &key, value), $"Set UINT32 {key}");
        private static void SetUInt64(nint type, Guid key, ulong value) => Check(((delegate* unmanaged[Stdcall]<nint, Guid*, ulong, int>)Slot(type, 22))(type, &key, value), $"Set UINT64 {key}");

        private static ulong GetUInt64(nint type, Guid key)
        {
            ulong value;
            Check(((delegate* unmanaged[Stdcall]<nint, Guid*, ulong*, int>)Slot(type, 8))(type, &key, &value), $"Read UINT64 {key}");
            return value;
        }

        private static void Check(int hr, string operation)
        {
            if (hr < 0) throw new InvalidOperationException($"{operation}: 0x{hr:X8}", Marshal.GetExceptionForHR(hr));
        }

        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFStartup(uint version, uint flags);
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFShutdown();
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFCreateMediaType(out nint type);
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFCreateMemoryBuffer(int size, out nint buffer);
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFCreateSample(out nint sample);
        [DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int MFCreateSinkWriterFromURL(string url, nint byteStream, nint attributes, out nint writer);
        [DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int MFCreateSourceReaderFromURL(string url, nint attributes, out nint reader);
    }
}
