using System.Reflection;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed class MediaShutdownAcknowledgmentTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    [TestMethod]
    [DataRow("shutdown")]
    [DataRow("close")]
    [DataRow("replace")]
    public async Task WhenVideoControlIsPendingThenShutdownWaitsForSettlement(string action)
    {
        var media = IndependentMediaIdentity.Create();
        var owner = new IndependentVideoPlaybackOwner();
        typeof(IndependentMediaIdentity).GetField("_owner", PrivateInstance)!.SetValue(media, owner);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var proceed = new ManualResetEventSlim();
        Task running = owner.EnqueueTransients(() => { entered.SetResult(); Assert.IsTrue(proceed.Wait(Timeout)); });
        Task<int>? shutdown = null;
        Task? pending = null;
        try
        {
            await entered.Task.WaitAsync(Timeout);
            pending = owner.EnqueueTransients(() => Assert.Fail("Queued control must not run after close."));
            if (action == "close") Assert.AreEqual(0, Call(media.Pointer, 5));
            if (action == "replace")
                Assert.AreEqual(0, Open(media.Pointer, Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.avi")));
            shutdown = Task.Run(() => Call(media.Pointer, 22));
            Assert.IsTrue(SpinWait.SpinUntil(() => media.Owner is null, Timeout));
            Assert.IsFalse(pending.IsCompleted);
            Assert.IsFalse(shutdown.IsCompleted);
            proceed.Set();
            Assert.AreEqual(0, await shutdown.WaitAsync(Timeout));
            Assert.IsTrue(running.IsCompletedSuccessfully);
            Assert.IsTrue(pending.IsCanceled);
            Assert.AreEqual(0, Call(media.Pointer, 22));
        }
        finally
        {
            proceed.Set();
            if (shutdown is not null) await shutdown.WaitAsync(Timeout);
            Assert.AreEqual(0u, Release(media.Pointer));
            await media.Completion.WaitAsync(Timeout);
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task WhenVideoWorkerReentersShutdownThenItDoesNotWaitForItself(bool replaceFirst)
    {
        var media = IndependentMediaIdentity.Create();
        var owner = new IndependentVideoPlaybackOwner();
        typeof(IndependentMediaIdentity).GetField("_owner", PrivateInstance)!.SetValue(media, owner);
        try
        {
            await owner.EnqueueTransients(() =>
            {
                if (replaceFirst)
                    Assert.AreEqual(0, Open(media.Pointer, Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.avi")));
                Assert.AreEqual(unchecked((int)0x8000000A), Call(media.Pointer, 22));
                Assert.IsFalse(owner.CloseAcknowledged.IsCompleted);
            }).WaitAsync(Timeout);
            Assert.AreEqual(0, await Task.Run(() => Call(media.Pointer, 22)).WaitAsync(Timeout));
        }
        finally
        {
            Assert.AreEqual(0u, Release(media.Pointer));
            await media.Completion.WaitAsync(Timeout);
        }
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(unchecked((int)0x80004005))]
    public async Task WhenAudioInitializationIsBlockedThenShutdownSettlesTheAdmittedControl(int closeResult)
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.wav");
        using (var writer = new BinaryWriter(File.Create(path)))
        {
            writer.Write("RIFF"u8); writer.Write(16036); writer.Write("WAVEfmt "u8);
            writer.Write(16); writer.Write((ushort)1); writer.Write((ushort)1);
            writer.Write(8000); writer.Write(16000); writer.Write((ushort)2); writer.Write((ushort)16);
            writer.Write("data"u8); writer.Write(16000); writer.Write(new byte[16000]);
        }
        var media = IndependentMediaIdentity.Create();
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var proceed = new ManualResetEventSlim();
        var owner = new IndependentAudioPlaybackOwner(path, initiallyPaused: true,
            sourceOpened: () => { entered.SetResult(); if (!proceed.Wait(Timeout)) throw new InvalidOperationException(); },
            closeReader: reader =>
            {
                int actual = reader.Close();
                return actual < 0 ? actual : closeResult;
            });
        typeof(IndependentMediaIdentity).GetField("_audioOwner", PrivateInstance)!.SetValue(media, owner);
        Task<int>? shutdown = null;
        try
        {
            await entered.Task.WaitAsync(Timeout);
            Task<int> control = owner.SetVolumeAsync(0.75);
            shutdown = Task.Run(() => Call(media.Pointer, 22));
            Assert.IsTrue(SpinWait.SpinUntil(() => media.Completion != Task.CompletedTask, Timeout));
            Assert.IsFalse(control.IsCompleted);
            Assert.IsFalse(shutdown.IsCompleted);
            proceed.Set();
            Assert.AreEqual(closeResult, await shutdown.WaitAsync(Timeout));
            Assert.IsTrue(control.IsCompletedSuccessfully);
            Assert.AreEqual(unchecked((int)0x800704c7), await control.WaitAsync(Timeout));
            Assert.AreEqual(closeResult, Call(media.Pointer, 22));
        }
        finally
        {
            proceed.Set();
            if (shutdown is not null) await shutdown.WaitAsync(Timeout);
            Assert.AreEqual(0u, Release(media.Pointer));
            await media.Completion.WaitAsync(Timeout);
        }
    }

    [TestMethod]
    public void WhenCloseAcknowledgmentFailsThenShutdownReturnsHResultAndReleaseStillWorks()
    {
        var media = IndependentMediaIdentity.Create();
        var failure = new InvalidOperationException();
        Assert.AreEqual(0, Call(media.Pointer, 5));
        var retiring = (List<(Thread, Task)>)typeof(IndependentMediaIdentity).GetField("_retiringOwners", PrivateInstance)!.GetValue(media)!;
        retiring.Add((Thread.CurrentThread, Task.FromException(failure)));
        try
        {
            Assert.AreEqual(failure.HResult, Call(media.Pointer, 22));
            Assert.AreEqual(failure.HResult, Call(media.Pointer, 22));
        }
        finally { Assert.AreEqual(0u, Release(media.Pointer)); }
    }

    private static unsafe int Open(nint media, string path)
    {
        fixed (char* value = path)
            return ((delegate* unmanaged[Stdcall]<nint, char*, int>)(*(nint**)media)[3])(media, value);
    }

    private static unsafe int Call(nint media, int slot) => ((delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)media)[slot])(media);
    private static unsafe uint Release(nint media) => ((delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)media)[2])(media);
}
