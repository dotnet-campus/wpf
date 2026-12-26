using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal static class Direct3D9TextureStageState
{
    private const uint TextureStageCount = 8;

    internal static int InitializeColorOperations(uint maximumTextureBlendStages, Direct3D9Device device)
    {
        ArgumentNullException.ThrowIfNull(device);
        for (uint stage = 0; stage < Math.Max(TextureStageCount, maximumTextureBlendStages); stage++)
        {
            if (stage == TextureStageCount)
            {
                continue;
            }

            int result = stage < TextureStageCount
                ? device.ForceSetTextureStageState(stage, Texturestagestatetype.Colorop, (uint) Textureop.Disable)
                : device.SetUncachedTextureStageState(stage, Texturestagestatetype.Colorop, (uint) Textureop.Disable);
            if (result < 0)
            {
                return result;
            }
        }

        return 0;
    }

    internal static int InitializeTextureCoordinateIndices(uint maximumTextureBlendStages, Direct3D9Device device)
    {
        ArgumentNullException.ThrowIfNull(device);
        for (uint stage = 0; stage < maximumTextureBlendStages; stage++)
        {
            int result = device.ForceSetTextureStageState(stage, Texturestagestatetype.Texcoordindex, stage);
            if (result < 0)
            {
                return result;
            }
        }

        return 0;
    }

    internal static int InitializeTextureTransformFlags(uint maximumTextureBlendStages, Direct3D9Device device)
    {
        ArgumentNullException.ThrowIfNull(device);
        for (uint stage = 0; stage < maximumTextureBlendStages; stage++)
        {
            int result = device.ForceSetTextureStageState(
                stage,
                Texturestagestatetype.Texturetransformflags,
                (uint) Texturetransformflags.Disable);
            if (result < 0)
            {
                return result;
            }
        }

        return 0;
    }
}
