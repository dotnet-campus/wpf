using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal static unsafe class Direct3D9DefaultState
{
    internal static int Initialize(Direct3D9Device device)
    {
        ArgumentNullException.ThrowIfNull(device);
        Caps9 capabilities = device.Capabilities;
        int result = Direct3D9RenderState.Initialize(device);
        if (result < 0)
        {
            return result;
        }

        uint maximumTextureBlendStages = Math.Min(8u, capabilities.MaxTextureBlendStages);
        result = Direct3D9TextureStageState.InitializeColorOperations(maximumTextureBlendStages, device);
        if (result < 0)
        {
            return result;
        }

        uint anisotropicFilterLevel = Math.Clamp(capabilities.MaxAnisotropy, 1u, 4u);
        result = Direct3D9SamplerState.InitializeMaximumAnisotropy(
            maximumTextureBlendStages, anisotropicFilterLevel, device);
        if (result < 0)
        {
            return result;
        }

        result = Direct3D9TextureStageState.InitializeTextureCoordinateIndices(maximumTextureBlendStages, device);
        if (result < 0)
        {
            return result;
        }

        result = Direct3D9TextureStageState.InitializeTextureTransformFlags(maximumTextureBlendStages, device);
        if (result < 0)
        {
            return result;
        }

        result = Direct3D9TransformState.InitializeIdentityTransforms(device);
        if (result < 0)
        {
            return result;
        }

        result = Direct3D9MaterialState.InitializeDefaultMaterial(device);
        if (result < 0)
        {
            return result;
        }

        result = Direct3D9TextureState.ClearTextures(maximumTextureBlendStages, device);
        if (result < 0)
        {
            return result;
        }

        result = device.ForceSetPixelShader(null);
        if (result < 0)
        {
            return result;
        }

        result = device.ForceSetStreamSource(null, 0);
        if (result < 0)
        {
            return result;
        }

        for (uint stream = 1; stream < capabilities.MaxStreams; stream++)
        {
            result = device.SetStreamSource(stream, null, 0, 0);
            if (result < 0)
            {
                return result;
            }
        }

        result = device.ForceSetIndices(null);
        if (result < 0)
        {
            return result;
        }

        device.ResetScissorAndClipCache();
        return 0;
    }
}
