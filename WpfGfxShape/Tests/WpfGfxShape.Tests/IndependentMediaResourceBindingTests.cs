using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using WpfGfxShape.Abi;
using WpfGfxShape.Core;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class IndependentMediaResourceBindingTests
{
    private sealed class Observation { internal int Disposals; internal int Packets; internal Action<byte[]>? Receive; }

    internal static nint CreateClient(out Func<int> disposals) => CreateClient(out disposals, out _);

    internal static nint CreateClient(out Func<int> disposals, out Func<int> packets)
        => CreateClient(out disposals, out packets, null);

    internal static nint CreateClient(out Func<int> disposals, out Func<int> packets, Action<byte[]>? receive)
    {
        Observation observation = new() { Receive = receive };
        packets = () => Volatile.Read(ref observation.Packets);
        GCHandle root = GCHandle.Alloc(observation);
        EventProxyDescriptor descriptor = new() { Dispose = &Dispose, RaiseEvent = &Receive, Handle = (nuint)GCHandle.ToIntPtr(root) };
        var method = typeof(EventProxyExports).GetMethod("Create", BindingFlags.NonPublic | BindingFlags.Static)!;
        var create = (delegate* unmanaged[Stdcall]<EventProxyDescriptor*, nint*, int>)method.MethodHandle.GetFunctionPointer();
        nint client = 0;
        Assert.AreEqual(0, create(&descriptor, &client));
        disposals = () => observation.Disposals;
        return client;
    }

    [TestMethod]
    public void WhenInternalCreateBindsTwoResourcesThenReferencesAndRegistryAreBalanced()
    {
        nint client = CreateClient(out var disposals);
        nint media = 0;
        GeneratedProtocolHandleTable table = new();
        try
        {
            Assert.AreEqual(0, SystemMediaSource.Create(client, 1, out media));
            Assert.IsNotNull(SystemMediaSource.Resolve(media));
            Assert.AreEqual(0, table.Create(1, MilResourceType.MediaPlayer));
            Assert.AreEqual(0, table.Create(2, MilResourceType.MediaPlayer));
            Assert.IsTrue(table.TryGetResource(1, out var first));
            Assert.IsTrue(table.TryGetResource(2, out var second));
            Direct3D9Factory.AddRef(media);
            Assert.AreEqual(0, ((GeneratedMediaPlayerResource)first!).ProcessCommand(GeneratedProtocolPacketWriter.WriteMediaPlayer(1, (ulong)media, 0)));
            Direct3D9Factory.AddRef(media);
            Assert.AreEqual(0, ((GeneratedMediaPlayerResource)second!).ProcessCommand(GeneratedProtocolPacketWriter.WriteMediaPlayer(2, (ulong)media, 0)));
            Assert.AreEqual(0, table.Delete(1, MilResourceType.MediaPlayer));
            Assert.IsNotNull(SystemMediaSource.Resolve(media));
            Assert.AreEqual(0, table.Delete(2, MilResourceType.MediaPlayer));
        }
        finally
        {
            Direct3D9Factory.Release(media);
            Direct3D9Factory.Release(client);
        }
        Assert.IsNull(SystemMediaSource.Resolve(media));
        Assert.AreEqual(1, disposals());
    }

    [TestMethod]
    public void WhenProviderUnregistersBoundResourceThenProductionFrameSubscriptionStops()
    {
        var media = IndependentMediaIdentity.Create();
        var other = IndependentMediaIdentity.Create();
        int scheduled = 0;
        bool scheduledUnderSubscriptionLock = false;
        object subscriptionGate = null!;
        var table = new GeneratedProtocolHandleTable(new VideoComposition(() =>
        {
            scheduledUnderSubscriptionLock = Monitor.IsEntered(subscriptionGate);
            scheduled++;
        }));
        nint provider = 0;
        try
        {
            Assert.AreEqual(0, table.Create(1, MilResourceType.MediaPlayer));
            Assert.IsTrue(table.TryGetResource(1, out var entry));
            var resource = (GeneratedMediaPlayerResource)entry!;
            subscriptionGate = typeof(GeneratedMediaPlayerResource)
                .GetField("_systemGate", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(resource)!;
            byte[] packet = GeneratedProtocolPacketWriter.WriteMediaPlayer(1, (ulong)media.Pointer, 1);
            Direct3D9Factory.AddRef(media.Pointer);
            Assert.AreEqual(0, resource.ProcessCommand(packet));
            nint token = resource.SurfaceResourceToken;
            Assert.AreNotEqual((nint)0, token);
            int previous = resource.ChangeCount;
            Assert.IsFalse(media.Source.RequestComposition(changed: true, invalidateResources: true));
            Assert.AreEqual((previous + 1, 1, true), (resource.ChangeCount, scheduled, scheduledUnderSubscriptionLock));

            Guid iid = new("e6f1cc74-a0eb-4ebe-8241-089d1cb079d7");
            nint* vt = *(nint**)media.Pointer;
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)vt[0])(media.Pointer, &iid, &provider));
            Assert.AreNotEqual((nint)0, provider);
            nint* pv = *(nint**)provider;
            var register = (delegate* unmanaged[Stdcall]<nint, nint, int>)pv[4];
            var unregister = (delegate* unmanaged[Stdcall]<nint, nint, int>)pv[5];
            Assert.AreEqual(Direct3D9Factory.InvalidArgumentHResult, register(provider, -1));
            Assert.AreEqual(0, unregister(provider, token));
            previous = resource.ChangeCount;
            Assert.IsFalse(media.Source.RequestComposition(changed: true, invalidateResources: true));
            media.Source.NotifyFrame();
            Assert.AreEqual((previous, 1), (resource.ChangeCount, scheduled));

            Assert.AreEqual(0, register(provider, token));
            Direct3D9Factory.AddRef(media.Pointer);
            Assert.AreEqual(0, resource.ProcessCommand(packet));
            Direct3D9Factory.AddRef(other.Pointer);
            Assert.AreEqual(Direct3D9Factory.InvalidArgumentHResult, resource.ProcessCommand(
                GeneratedProtocolPacketWriter.WriteMediaPlayer(1, (ulong)other.Pointer, 1)));
            previous = resource.ChangeCount;
            Assert.IsFalse(other.Source.RequestComposition(changed: true, invalidateResources: true));
            Assert.IsFalse(media.Source.RequestComposition(changed: true, invalidateResources: true));
            Assert.AreEqual((previous + 1, 2), (resource.ChangeCount, scheduled));

            Assert.AreEqual(0, table.Delete(1, MilResourceType.MediaPlayer));
            Assert.AreEqual(Direct3D9Factory.InvalidArgumentHResult, unregister(provider, token));
        }
        finally
        {
            table.ReleaseAll();
            Direct3D9Factory.Release(provider);
            Direct3D9Factory.Release(other.Pointer);
            Direct3D9Factory.Release(media.Pointer);
        }
    }

    [TestMethod]
    public void WhenOpaqueIdentityIsResolvedThenItIsRejectedWithoutDereference()
        => Assert.IsNull(SystemMediaSource.Resolve(1));

    [DataTestMethod]
    [DataRow((byte)0)]
    [DataRow((byte)1)]
    [DataRow((byte)2)]
    public void WhenClientIsNullThenInternalCreateClearsOutput(byte canOpen)
    {
        Assert.AreEqual((unchecked((int)0x80070057), (nint)0), Create(0, canOpen));
    }

    [TestMethod]
    public void WhenListenerUnsubscribesReentrantlyThenLaterNotificationsAreRejected()
    {
        IndependentMediaIdentity identity = IndependentMediaIdentity.Create();
        int count = 0;
        Action? listener = null;
        listener = () => { count++; identity.Source.Unsubscribe(listener!); };
        try
        {
            identity.Source.Subscribe(listener);
            identity.Source.Subscribe(listener);
            identity.Source.NotifyFrame();
            identity.Source.NotifyFrame();
            Assert.AreEqual(1, count);
        }
        finally { Direct3D9Factory.Release(identity.Pointer); }
    }

    private static (int, nint) Create(nint client, byte canOpen)
    {
        int hr = SystemMediaSource.Create(client, canOpen, out nint output);
        return (hr, output);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static void Dispose(EventProxyDescriptor* descriptor)
    {
        GCHandle root = GCHandle.FromIntPtr((nint)descriptor->Handle);
        Interlocked.Increment(ref ((Observation)root.Target!).Disposals);
        root.Free();
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int Receive(EventProxyDescriptor* descriptor, byte* bytes, uint length)
    {
        var observation = (Observation)GCHandle.FromIntPtr((nint)descriptor->Handle).Target!;
        observation.Receive?.Invoke(new ReadOnlySpan<byte>(bytes, checked((int)length)).ToArray());
        Interlocked.Increment(ref observation.Packets);
        return 0;
    }
}
