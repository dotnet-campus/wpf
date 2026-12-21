using System.Runtime.InteropServices;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class MediaFoundationBufferingEventTests
{
    [TestMethod]
    public void WhenNativeBufferingEventsArriveThenOnlyThatSourceChangesState()
    {
        var callback = new MediaFoundationReaderCallback();
        var replacement = new MediaFoundationReaderCallback();
        try
        {
            var edges = new List<(bool Payload, bool Published)>();
            callback.BufferingChanged = value => edges.Add((value, callback.IsBuffering));
            Send(callback, 122, 0);
            Send(callback, 122, 0);
            bool entered = callback.IsBuffering;
            Send(callback, 123, unchecked((int)0x80004005));
            bool stillBuffering = callback.IsBuffering;
            Send(callback, 123, 0);
            bool exited = !callback.IsBuffering;
            Send(callback, 122, 0);
            callback.RequestClose();
            Send(callback, 122, 0);
            Assert.AreEqual((true, true, true, false, false),
                (entered, stillBuffering, exited, callback.IsBuffering, replacement.IsBuffering));
            CollectionAssert.AreEqual(new[] { (true, true), (false, false), (true, true) }, edges);
        }
        finally
        {
            Release(callback.Pointer);
            Release(replacement.Pointer);
        }
    }

    [TestMethod]
    public void WhenBufferingStartsBeforeSourceCommitThenCommitPrecedesThePublishedEdge()
    {
        var callback = new MediaFoundationReaderCallback();
        var publications = new List<string>();
        try
        {
            callback.DeferBufferingUntilSourceCommit();
            callback.BufferingChanged = value => publications.Add(value ? "started" : "stopped");
            Send(callback, 122, 0);
            callback.CommitBufferingSource(() => publications.Add("committed"));
            Send(callback, 122, 0);
            Send(callback, 123, 0);
            CollectionAssert.AreEqual(new[] { "committed", "started", "stopped" }, publications);
        }
        finally { Release(callback.Pointer); }
    }

    private static void Send(MediaFoundationReaderCallback callback, int kind, int status)
    {
        Guid extendedType = Guid.Empty;
        Marshal.ThrowExceptionForHR(MFCreateMediaEvent(kind, &extendedType, status, 0, out nint mediaEvent));
        try
        {
            nint pointer = callback.Pointer;
            Marshal.ThrowExceptionForHR(((delegate* unmanaged[Stdcall]<nint, uint, nint, int>)(*(nint**)pointer)[5])(pointer, uint.MaxValue, mediaEvent));
        }
        finally { Release(mediaEvent); }
    }

    private static void Release(nint pointer) => ((delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)pointer)[2])(pointer);

    [DllImport("mfplat.dll", ExactSpelling = true)]
    private static extern int MFCreateMediaEvent(int kind, Guid* extendedType, int status, nint value, out nint mediaEvent);
}
