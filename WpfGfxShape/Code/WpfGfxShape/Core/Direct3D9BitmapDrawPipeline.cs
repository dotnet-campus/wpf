using System.Numerics;

namespace WpfGfxShape.Core;

internal sealed class Direct3D9DrawBitmapBrush
{
    internal uint Uniqueness { get; private set; } = 1;
    internal nint BitmapSource { get; private set; }
    internal MilBitmapWrapMode WrapMode { get; private set; } = MilBitmapWrapMode.Tile;
    internal Matrix4x4 BitmapToSamplingSpace { get; private set; } = Matrix4x4.Identity;
    internal bool IsSampleSpace { get; private set; }

    internal void SetBitmap(nint bitmapSource, Matrix4x4 worldToDevice)
    {
        UpdateUniqueCount();
        BitmapSource = bitmapSource;
        WrapMode = MilBitmapWrapMode.Extend;
        BitmapToSamplingSpace = worldToDevice;
        IsSampleSpace = true;
    }

    internal void ClearBitmap()
    {
        UpdateUniqueCount();
        BitmapSource = 0;
    }

    private void UpdateUniqueCount()
    {
        Uniqueness = Uniqueness == uint.MaxValue ? 1 : Uniqueness + 1;
    }
}
