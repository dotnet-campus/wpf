namespace WpfGfxShape.Core;

internal static class Direct3D9TextureState
{
    internal static unsafe int ClearTextures(uint maximumTextureBlendStages, Direct3D9Device device)
    {
        ArgumentNullException.ThrowIfNull(device);

        for (uint stage = 0; stage < maximumTextureBlendStages; stage++)
        {
            int result = device.ForceSetTexture(stage, null);
            if (result < 0)
            {
                return result;
            }
        }

        return 0;
    }
}
