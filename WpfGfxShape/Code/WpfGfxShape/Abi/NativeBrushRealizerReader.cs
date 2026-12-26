namespace WpfGfxShape.Abi;

internal static unsafe class NativeBrushRealizerReader
{
    internal static int Realize(nint realizer, nint brushContext, nint context, nint creator,
        out nint brush, out nint effects)
    {
        effects = 0;
        int result = RealizeBrush(realizer, uint.MaxValue, brushContext, context, creator, out brush);
        if (result < 0) return result;
        void** table = *(void***)realizer;
        nint effect = 0;
        result = ((delegate* unmanaged[Thiscall]<nint, nint*, int>)table[11])(realizer, &effect);
        if (result < 0) return result;
        effects = effect;
        return 0;
    }

    internal static int RealizeBrush(nint realizer, uint display, nint brushContext, nint context, nint creator, out nint brush)
    {
        void** table = *(void***)realizer;
        int result = ((delegate* unmanaged[Thiscall]<nint, uint, uint, nint, nint, nint, int>)table[6])(
            realizer, Core.Direct3D9ImmediateBrushRealizer.SoftwareRealizationCacheIndex, display, brushContext, context, creator);
        brush = result < 0 ? 0 : ((delegate* unmanaged[Thiscall]<nint, byte, nint>)table[10])(realizer, 0);
        return result;
    }
}
