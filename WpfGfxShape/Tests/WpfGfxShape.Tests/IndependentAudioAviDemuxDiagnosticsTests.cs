using System.Buffers.Binary;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

public sealed partial class IndependentAudioTests
{
    /// <summary>Verifies that an AVI 1.0 index does not change the audio returned by the production reader.</summary>
    [TestMethod]
    public void WhenAviHasAnIndexThenDecodedAudioMatchesUnindexedAvi()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Results", "avi-index-comparison", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string originalPath = Path.Combine(root, "original.avi");
        string indexedPath = Path.Combine(root, "indexed.avi");
        MediaFoundationResourceTests.WriteAudioOracleAvi(originalPath);
        byte[] original = File.ReadAllBytes(originalPath);
        byte[] indexed = AddAviIndex(original);
        byte[] indexedPcm = ParseRiff(indexed, "AVI ").Where(c => c.Parent == "movi" && c.Id == "01wb")
            .SelectMany(c => indexed.AsSpan(c.Data, c.Size).ToArray()).ToArray();
        CollectionAssert.AreEqual(ExtractFixedSourceAudio(original, out _), indexedPcm);
        File.WriteAllBytes(indexedPath, indexed);

        var originalAudio = ReadAviIndexComparisonAudio(originalPath);
        var indexedAudio = ReadAviIndexComparisonAudio(indexedPath);

        Assert.AreEqual(originalAudio.FirstPts, indexedAudio.FirstPts);
        CollectionAssert.AreEqual(originalAudio.Pcm, indexedAudio.Pcm);
    }

    private static byte[] AddAviIndex(byte[] original)
    {
        const uint HasIndex = 0x10;
        const uint KeyFrame = 0x10;
        var chunks = ParseRiff(original, "AVI ");
        var main = chunks.Single(c => c.Id == "avih");
        var movie = chunks.Single(c => c.Id == "LIST" && original.AsSpan(c.Data, 4).SequenceEqual("movi"u8));
        var packets = chunks.Where(c => c.Parent == "movi").ToArray();
        int indexSize = packets.Length * 16;
        byte[] indexed = new byte[original.Length + 8 + indexSize];
        original.CopyTo(indexed, 0);
        void WriteUInt32(int offset, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(indexed.AsSpan(offset), value);

        WriteUInt32(4, (uint)(indexed.Length - 8));
        WriteUInt32(main.Data + 12, BinaryPrimitives.ReadUInt32LittleEndian(original.AsSpan(main.Data + 12)) | HasIndex);
        "idx1"u8.CopyTo(indexed.AsSpan(original.Length));
        WriteUInt32(original.Length + 4, (uint)indexSize);
        int entry = original.Length + 8;
        foreach (var packet in packets)
        {
            original.AsSpan(packet.Header, 4).CopyTo(indexed.AsSpan(entry));
            WriteUInt32(entry + 4, KeyFrame);
            // Index offsets are relative to the movi FOURCC.
            WriteUInt32(entry + 8, (uint)(packet.Header - movie.Data));
            WriteUInt32(entry + 12, (uint)packet.Size);
            entry += 16;
        }
        return indexed;
    }

    private static (long FirstPts, byte[] Pcm) ReadAviIndexComparisonAudio(string path)
    {
        Assert.AreEqual(0, MediaFoundationAudioReader.Create(path, out var reader), path);
        Assert.IsNotNull(reader, path);
        using (reader)
        using (MemoryStream pcm = new())
        {
            byte[] block = new byte[65536];
            long? firstPts = null;
            for (int i = 0; i < 200 && !reader.Ended; i++)
            {
                Assert.AreEqual(0, reader.Read(block, out int length, out long pts, out _, out _), path);
                if (length == 0) continue;
                firstPts ??= pts;
                pcm.Write(block, 0, length);
            }
            Assert.IsTrue(reader.Ended, path);
            Assert.IsNotNull(firstPts, path);
            Assert.IsTrue(pcm.Length > 0, path);
            return (firstPts.Value, pcm.ToArray());
        }
    }
}
