using System.Reflection;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

public sealed partial class MediaFoundationResourceTests
{
    /// <summary>Exercises the production submission with a temporary rejection on this source's proxy only.</summary>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task WhenPrerollSubmissionFailsThenSameSourceVolumeRetriesOnceAsync(bool failCallback)
    {
        const BindingFlags members = BindingFlags.Instance | BindingFlags.NonPublic;
        TimeSpan timeout = TimeSpan.FromSeconds(10);
        var media = IndependentMediaIdentity.Create();
        var owner = new IndependentVideoPlaybackOwner();
        var trace = new PrerollTrace(media.Pointer, failCallback);
        Type identity = typeof(IndependentMediaIdentity);
        try
        {
            AttachPrerollTrace(media, trace);
            var registered = (EventProxy)identity.GetField("_registeredProxy", members)!.GetValue(media)!;
            Assert.AreEqual(0, MediaEventProxy.Create(registered, out MediaEventProxy? events));
            Assert.IsNotNull(events);
            identity.GetField("_events", members)!.SetValue(media, events);
            identity.GetField("_owner", members)!.SetValue(media, owner);

            typeof(IndependentVideoPlaybackOwner).GetProperty("Width", members)!.SetValue(owner, 2u);
            typeof(IndependentVideoPlaybackOwner).GetProperty("Height", members)!.SetValue(owner, 1u);
            FieldInfo presenterSize = typeof(IndependentVideoPlaybackOwner).GetField("_presenterDisplaySize", members)!;
            presenterSize.SetValue(owner, (2UL << 32) | 1UL);
            typeof(IndependentVideoPlaybackOwner).GetProperty("Duration100ns", members)!.SetValue(owner, 40000000L);
            typeof(IndependentVideoPlaybackOwner).GetProperty("Characteristics", members)!.SetValue(owner, 4u);
            typeof(IndependentVideoPlaybackOwner).GetProperty("HasAudio", members)!.SetValue(owner, false);
            identity.GetProperty("State", members)!.SetValue(media, IndependentMediaState.Opening);
            Assert.IsTrue((bool)identity.GetMethod("TryCommitOpen", members)!.Invoke(media, [owner])!);
            var opened = new PrerollMetadata(0, 1, 0, 0, 0, 1, 0, 40000000, 0, 2, 0, 1);
            Assert.AreEqual(opened, await trace.FirstOpened.Task.WaitAsync(timeout));
            await FencePrerollEventsAsync(timeout);

            // Distinguish the preroll refresh from metadata already published at Opened.
            presenterSize.SetValue(owner, (4UL << 32) | 3UL);
            var expected = opened with { Width = 4, Height = 3 };
            object gate = identity.GetField("_gate", members)!.GetValue(media)!;
            FieldInfo invalidated = typeof(MediaEventProxy).GetField("_invalidated", members)!;
            object proxyLock = typeof(MediaEventProxy).GetField("_lock", members)!.GetValue(events)!;
            int result;
            lock (gate)
            {
                events.Invalidate();
                try
                {
                    result = (int)identity.GetMethod("SubmitPrerollIfPending", members)!.Invoke(media, [owner])!;
                }
                finally { lock (proxyLock) invalidated.SetValue(events, false); }
            }

            Assert.AreEqual((unchecked((int)0x80070006), IndependentMediaState.Opened, true, expected),
                (result, media.State, ReferenceEquals(owner, media.Owner), ReadPrerollMetadata(media.Pointer)));
            await FencePrerollEventsAsync(timeout);
            CollectionAssert.AreEqual(new uint[] { 1 }, trace.Packets.Select(packet => packet.Kind).ToArray());

            Task<int> firstVolume = Task.Run(() => SubmitPrerollTestVolume(media.Pointer, 0.25));
            Task<int[]>? volumeCalls = null;
            try
            {
                volumeCalls = Task.WhenAll(firstVolume, Task.Run(() => SubmitPrerollTestVolume(media.Pointer, 0.75)));
                int[] admitted = await volumeCalls.WaitAsync(timeout).ConfigureAwait(false);
                CollectionAssert.AreEqual(new[] { 0, 0 }, admitted);
            }
            finally
            {
                // A timed-out wait does not stop the native calls; drain them before Close and Release.
                await (volumeCalls ?? (Task)firstVolume).ConfigureAwait(false);
            }
            Assert.AreEqual(expected, await trace.FirstPreroll.Task.WaitAsync(timeout));
            await FencePrerollEventsAsync(timeout);
            Assert.AreEqual((failCallback ? PrerollCallbackFailure : 0, IndependentMediaState.Opened, 0),
                (events.LastDispatchResult, media.State, media.Failure));

            Assert.AreEqual(0, SubmitPrerollTestVolume(media.Pointer, 0.5));
            await FencePrerollEventsAsync(timeout);
            CollectionAssert.AreEqual(new uint[] { 1, 11 }, trace.Packets.Select(packet => packet.Kind).ToArray());
        }
        finally
        {
            try
            {
                IdentityCall(media.Pointer, 5);
                await media.Completion.ConfigureAwait(false);
                await owner.CloseAsync().ConfigureAwait(false);
            }
            finally { IdentityRef(media.Pointer, 2); }
        }
    }

    private static unsafe int SubmitPrerollTestVolume(nint self, double volume)
        => ((delegate* unmanaged[Stdcall]<nint, double, int>)(*(nint**)self)[9])(self, volume);
}
