using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal static class Direct3D9SamplerState
{
    internal static int InitializeMaximumAnisotropy(
        uint maximumTextureBlendStages,
        uint anisotropicFilterLevel,
        Direct3D9Device device)
    {
        ArgumentNullException.ThrowIfNull(device);

        int result = 0;
        for (uint stage = 0; stage < maximumTextureBlendStages; stage++)
        {
            result = device.ForceSetSamplerState(
                stage,
                Samplerstatetype.Maxanisotropy,
                anisotropicFilterLevel);
            if (result < 0)
            {
                return result;
            }
        }

        return result;
    }
}
