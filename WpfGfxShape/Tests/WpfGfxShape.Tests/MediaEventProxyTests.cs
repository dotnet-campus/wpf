using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class MediaEventProxyTests
{
    private const uint ScriptCommand = 12;
    private const int FailurePayload = unchecked((int)0x80070002);

    [TestMethod]
    [DataRow(null, null, "", "")]
    [DataRow("", "", "", "")]
    [DataRow(null, "value", "", "value")]
    [DataRow("type", null, "type", "")]
    [DataRow("type\0ignored", "value\0ignored", "type", "value")]
    [DataRow("\0ignored", "value", "", "value")]
    public async Task WhenStringsAreSubmittedThenPacketUsesOnlyTheirNullTerminatedPrefixes(
        string? type, string? param, string expectedType, string expectedParam)
    {
        Observation observation = await SubmitAsync(type, param);

        AssertPacket(observation.Packets.Single(), expectedType, expectedParam);
    }

    [TestMethod]
    public async Task WhenPacketIs4096BytesThenItIsDelivered()
    {
        string type = new('a', 1024);
        string param = new('b', 1014);

        Observation observation = await SubmitAsync(type, param);

        AssertPacket(observation.Packets.Single(), type, param);
    }

    [TestMethod]
    public async Task WhenPacketIs4098BytesThenOnlyDispatchFails()
    {
        Observation observation = await SubmitAsync(new string('a', 2038), "b", unchecked((int)0x80070057));

        Assert.AreEqual(0, observation.Packets.Count);
    }

    private static async Task<Observation> SubmitAsync(string? type, string? param, int expectedDispatch = 0)
    {
        Observation observation = new();
        EventProxy proxy = CreateProxy(observation);
        try
        {
            Assert.AreEqual(0, MediaEventProxy.Create(proxy, out MediaEventProxy? events));
            int submitted;
            using (events!)
            {
                submitted = events!.RaiseEvent(ScriptCommand, type, param, FailurePayload);
            }

            await events!.Completion.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.AreEqual(0, submitted);
            Assert.AreEqual(expectedDispatch, events.LastDispatchResult);
            Assert.AreEqual(0, observation.Releases);
        }
        finally
        {
            Assert.AreEqual(0u, proxy.Release());
        }

        Assert.AreEqual(1, observation.Releases);
        return observation;
    }

    private static void AssertPacket(byte[] packet, string type, string param)
    {
        Assert.AreEqual(20 + 2 * (type.Length + param.Length), packet.Length);
        Assert.AreEqual(ScriptCommand, BinaryPrimitives.ReadUInt32LittleEndian(packet));
        Assert.AreEqual(FailurePayload, BinaryPrimitives.ReadInt32LittleEndian(packet.AsSpan(4)));
        Assert.AreEqual((uint)type.Length, BinaryPrimitives.ReadUInt32LittleEndian(packet.AsSpan(8)));
        Assert.AreEqual((uint)param.Length, BinaryPrimitives.ReadUInt32LittleEndian(packet.AsSpan(12)));
        byte[] strings = Encoding.Unicode.GetBytes(type + param + '\0');
        CollectionAssert.AreEqual(strings, packet.AsSpan(16, strings.Length).ToArray());
    }

    private static unsafe EventProxy CreateProxy(Observation observation)
    {
        GCHandle root = GCHandle.Alloc(observation);
        EventProxyDescriptor descriptor = new() { Dispose = &Release, RaiseEvent = &Receive, Handle = (nuint)GCHandle.ToIntPtr(root) };
        int result = EventProxy.Create(descriptor, out EventProxy? proxy);
        if (result < 0) root.Free();
        Assert.AreEqual(0, result);
        return proxy!;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe void Release(EventProxyDescriptor* descriptor)
    {
        GCHandle root = GCHandle.FromIntPtr((nint)descriptor->Handle);
        ((Observation)root.Target!).Releases++;
        root.Free();
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe int Receive(EventProxyDescriptor* descriptor, byte* bytes, uint length)
    {
        var observation = (Observation)GCHandle.FromIntPtr((nint)descriptor->Handle).Target!;
        observation.Packets.Add(new ReadOnlySpan<byte>(bytes, (int)length).ToArray());
        return 0;
    }

    private sealed class Observation
    {
        internal readonly List<byte[]> Packets = [];
        internal int Releases;
    }
}
