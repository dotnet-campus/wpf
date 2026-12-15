using System.Runtime.InteropServices;

namespace WpfGfxShape.Tests;

internal static unsafe class H264Mp4Fixture
{
    private static readonly Guid MajorType = new("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
    private static readonly Guid Subtype = new("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
    private const int Pixels = 64 * 48;
    private const long FrameDuration = 1_000_000;

    internal static void Write(string path, uint numerator, uint denominator, bool withAudio = false)
    {
        Check(CoInitializeEx(0, 0), "CoInitializeEx");
        try
        {
            Check(MFStartup(0x20070, 0), "MFStartup");
            nint writer = 0;
            try
            {
                Check(MFCreateSinkWriterFromURL(path, 0, 0, out writer), "Create MP4 writer");
                uint video = AddStream(writer, type => SetVideoFormat(type, numerator, denominator, true),
                    type => SetVideoFormat(type, numerator, denominator, false));
                uint audio = withAudio ? AddStream(writer, type => SetAudioFormat(type, true), type => SetAudioFormat(type, false)) : 0;
                Check(((delegate* unmanaged[Stdcall]<nint, int>)Slot(writer, 5))(writer), "Begin writing");
                for (int frame = 0; frame < 12; frame++)
                {
                    WriteSample(writer, video, frame, Pixels * 3 / 2, Pixels, (byte)(32 + 8 * frame), 128);
                    if (withAudio) WriteSample(writer, audio, frame, 8_820, 8_820, 0, 0);
                }
                Check(((delegate* unmanaged[Stdcall]<nint, int>)Slot(writer, 11))(writer), "Finalize MP4");
            }
            finally
            {
                Release(writer);
                Check(MFShutdown(), "MFShutdown");
            }
        }
        finally { CoUninitialize(); }
    }

    private static uint AddStream(nint writer, Action<nint> setOutput, Action<nint> setInput)
    {
        nint output = 0, input = 0;
        try
        {
            Check(MFCreateMediaType(out output), "Create output type");
            setOutput(output);
            uint stream;
            Check(((delegate* unmanaged[Stdcall]<nint, nint, uint*, int>)Slot(writer, 3))(writer, output, &stream), "Add output stream");
            Check(MFCreateMediaType(out input), "Create input type");
            setInput(input);
            Check(((delegate* unmanaged[Stdcall]<nint, uint, nint, nint, int>)Slot(writer, 4))(writer, stream, input, 0), "Set input type");
            return stream;
        }
        finally
        {
            Release(input);
            Release(output);
        }
    }

    private static void SetVideoFormat(nint type, uint numerator, uint denominator, bool encoded)
    {
        SetGuid(type, MajorType, FourCc(0x73646976));
        SetGuid(type, Subtype, FourCc(encoded ? 0x34363248 : 0x3231564E));
        SetPair(type, new("1652c33d-d6b2-4012-b834-72030849a37d"), 64, 48);
        SetPair(type, new("c459a2e8-3d2c-4e44-b132-fee5156c7bb0"), 10, 1);
        SetPair(type, new("c6376a1e-8d0a-4027-be45-6d9a0ad39bb6"), numerator, denominator);
        SetUInt32(type, new("e2724bb8-e676-4806-b4b2-a8d6efb44ccd"), 2);
        if (encoded) SetUInt32(type, new("20332624-fb0d-4d9e-bd0d-cbf6786c102e"), 200_000);
    }

    private static void SetAudioFormat(nint type, bool encoded)
    {
        SetGuid(type, MajorType, FourCc(0x73647561));
        SetGuid(type, Subtype, FourCc(encoded ? 0x1610 : 1));
        SetUInt32(type, new("37e48bf5-645e-4c5b-89de-ada9e29b696a"), 1);
        SetUInt32(type, new("5faeeae7-0290-4c31-9e8a-c534f68d9dba"), 44_100);
        SetUInt32(type, new("f2deb57f-40fa-4764-aa33-ed4f2d1ff669"), 16);
        SetUInt32(type, new("1aab75c8-cfef-451c-ab95-ac034b8e1731"), encoded ? 12_000u : 88_200u);
        if (!encoded) SetUInt32(type, new("322de230-9eeb-43bd-ab7a-ff412251541d"), 2);
    }

    private static void WriteSample(nint writer, uint stream, int frame, int size, int firstLength, byte first, byte rest)
    {
        nint buffer = 0, sample = 0;
        try
        {
            Check(MFCreateMemoryBuffer(size, out buffer), "Create buffer");
            byte* data;
            Check(((delegate* unmanaged[Stdcall]<nint, byte**, uint*, uint*, int>)Slot(buffer, 3))(buffer, &data, null, null), "Lock buffer");
            new Span<byte>(data, firstLength).Fill(first);
            new Span<byte>(data + firstLength, size - firstLength).Fill(rest);
            Check(((delegate* unmanaged[Stdcall]<nint, int>)Slot(buffer, 4))(buffer), "Unlock buffer");
            Check(((delegate* unmanaged[Stdcall]<nint, int, int>)Slot(buffer, 6))(buffer, size), "Set sample length");
            Check(MFCreateSample(out sample), "Create sample");
            Check(((delegate* unmanaged[Stdcall]<nint, nint, int>)Slot(sample, 42))(sample, buffer), "Attach sample buffer");
            Check(((delegate* unmanaged[Stdcall]<nint, long, int>)Slot(sample, 36))(sample, frame * FrameDuration), "Set sample time");
            Check(((delegate* unmanaged[Stdcall]<nint, long, int>)Slot(sample, 38))(sample, FrameDuration), "Set sample duration");
            Check(((delegate* unmanaged[Stdcall]<nint, uint, nint, int>)Slot(writer, 6))(writer, stream, sample), "Write sample");
        }
        finally
        {
            Release(sample);
            Release(buffer);
        }
    }

    private static Guid FourCc(int value) => new(value, 0, 0x0010, 0x80, 0, 0, 0xAA, 0, 0x38, 0x9B, 0x71);
    private static void* Slot(nint instance, int index) => (*(void***)instance)[index];
    private static void Release(nint instance) { if (instance != 0) ((delegate* unmanaged[Stdcall]<nint, uint>)Slot(instance, 2))(instance); }
    private static void SetGuid(nint type, Guid key, Guid value) => Check(((delegate* unmanaged[Stdcall]<nint, Guid*, Guid*, int>)Slot(type, 24))(type, &key, &value), $"Set GUID {key}");
    private static void SetUInt32(nint type, Guid key, uint value) => Check(((delegate* unmanaged[Stdcall]<nint, Guid*, uint, int>)Slot(type, 21))(type, &key, value), $"Set UINT32 {key}");
    private static void SetPair(nint type, Guid key, uint high, uint low) => Check(((delegate* unmanaged[Stdcall]<nint, Guid*, ulong, int>)Slot(type, 22))(type, &key, ((ulong)high << 32) | low), $"Set pair {key}");

    private static void Check(int hr, string operation)
    {
        if (hr < 0) throw new InvalidOperationException($"{operation}: 0x{hr:X8}", Marshal.GetExceptionForHR(hr));
    }

    [DllImport("ole32.dll", ExactSpelling = true)]
    private static extern int CoInitializeEx(nint reserved, uint flags);
    [DllImport("ole32.dll", ExactSpelling = true)]
    private static extern void CoUninitialize();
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
}
