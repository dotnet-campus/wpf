using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal enum Direct3D9TextureBlendArgument
{
    None,
    Diffuse,
    Specular
}

internal sealed unsafe partial class Direct3D9Device
{
    internal int TestLevel1Device()
    {
        int result = Direct3D9HardwareCapabilities.CheckDeviceLevel1(Capabilities);
        if (result < 0) return result;

        for (uint masks = 0; masks <= 1; masks++)
        {
            result = SetAlphaSolidBrushState();
            if (result < 0) return result;

            for (Direct3D9TextureBlendArgument argument = Direct3D9TextureBlendArgument.None;
                argument <= Direct3D9TextureBlendArgument.Specular; argument++)
            {
                result = SetTextureState(Direct3D9TextureBlendMode.Default, argument, MilBitmapInterpolationMode.NearestNeighbor, masks);
                if (result < 0) return result;
                result = SetTextureState(Direct3D9TextureBlendMode.Default, argument, MilBitmapInterpolationMode.Linear, masks);
                if (result < 0) return result;
                result = SetTextureState(Direct3D9TextureBlendMode.Default, argument, MilBitmapInterpolationMode.TriLinear, masks);
                if (result < 0) return result;
            }
        }

        return result;
    }

    internal int SetAlphaSolidBrushState()
    {
        int result = SetAlphaBlendMode(Direct3D9TextureBlendMode.Default);
        if (result >= 0) result = SetPixelShader(null);
        if (result >= 0) result = SetVertexShader(null);
        if (result >= 0) result = SetTextureStageOperation(0, Textureop.Selectarg1, D3D9.TADiffuse, D3D9.TACurrent, Textureop.Selectarg1, D3D9.TADiffuse);
        if (result >= 0) result = SetD3DTexture(0, null);
        if (result >= 0) result = DisableTextureStage(1);
        return result;
    }

    internal int SetTextureState(Direct3D9TextureBlendMode blendMode, Direct3D9TextureBlendArgument argument,
        MilBitmapInterpolationMode interpolation, uint maskCount)
    {
        Texturefiltertype filter;
        Texturefiltertype mip = Texturefiltertype.None;
        switch (interpolation)
        {
            case MilBitmapInterpolationMode.NearestNeighbor:
                filter = Texturefiltertype.Point;
                break;
            case MilBitmapInterpolationMode.Linear:
                filter = Texturefiltertype.Linear;
                break;
            case MilBitmapInterpolationMode.TriLinear:
                filter = mip = Texturefiltertype.Linear;
                break;
            default:
                return Direct3D9Factory.GenericFailureHResult;
        }

        int result = SetPixelShader(null);
        if (result >= 0) result = SetVertexShader(null);
        if (result >= 0) result = SetFilterMode(0, filter, mip);
        if (result >= 0) result = SetAlphaBlendMode(blendMode);
        if (result >= 0) result = SetTextureStageOperation(0,
            argument == Direct3D9TextureBlendArgument.None ? Textureop.Selectarg1 : Textureop.Modulate,
            D3D9.TATexture, (uint) (argument == Direct3D9TextureBlendArgument.Specular ? D3D9.TASpecular : D3D9.TACurrent),
            Textureop.Selectarg1, D3D9.TATexture);
        if (result >= 0) result = SetTextureStageState(0, Texturestagestatetype.Texturetransformflags, (uint) Texturetransformflags.Disable);
        for (uint stage = 1; result >= 0 && stage <= maskCount; stage++)
        {
            result = SetFilterMode(stage, filter, mip);
            if (result >= 0) result = SetTextureStageOperation(stage, Textureop.Modulate,
                D3D9.TATexture | D3D9.TAAlphareplicate, D3D9.TACurrent, Textureop.Modulate, D3D9.TATexture);
            if (result >= 0) result = SetTextureStageState(stage, Texturestagestatetype.Texturetransformflags, (uint) Texturetransformflags.Disable);
        }

        if (result >= 0) result = DisableTextureStage(maskCount + 1);
        if (result >= 0) result = SetTextureStageState(maskCount + 1, Texturestagestatetype.Colorop, (uint) Textureop.Disable);
        return result;
    }

    private int SetFilterMode(uint stage, Texturefiltertype filter, Texturefiltertype mip)
    {
        int result = SetSamplerState(stage, Samplerstatetype.Magfilter, (uint) filter);
        if (result >= 0) result = SetSamplerState(stage, Samplerstatetype.Minfilter, (uint) filter);
        if (result >= 0) result = SetSamplerState(stage, Samplerstatetype.Mipfilter, (uint) mip);
        return result;
    }

    private int SetAlphaBlendMode(Direct3D9TextureBlendMode blendMode)
    {
        (uint enabled, Blend source, Blend destination) = blendMode switch
        {
            Direct3D9TextureBlendMode.Copy => (0u, Blend.One, Blend.Zero),
            Direct3D9TextureBlendMode.ApplyVectorAlpha => (1u, Blend.Zero, Blend.Invsrccolor),
            Direct3D9TextureBlendMode.AddColors => (1u, Blend.One, Blend.One),
            _ => (1u, Blend.One, Blend.Invsrcalpha)
        };
        int result = SetRenderState(Renderstatetype.Alphablendenable, enabled);
        if (result >= 0) result = SetRenderState(Renderstatetype.Srcblend, (uint) source);
        if (result >= 0) result = SetRenderState(Renderstatetype.Destblend, (uint) destination);
        return result;
    }

    private int SetTextureStageOperation(uint stage, Textureop color, uint color1, uint color2, Textureop alpha, uint alpha1)
    {
        int result = SetTextureStageState(stage, Texturestagestatetype.Colorop, (uint) color);
        if (result >= 0) result = SetTextureStageState(stage, Texturestagestatetype.Colorarg1, color1);
        if (result >= 0) result = SetTextureStageState(stage, Texturestagestatetype.Colorarg2, color2);
        if (result >= 0) result = SetTextureStageState(stage, Texturestagestatetype.Alphaop, (uint) alpha);
        if (result >= 0) result = SetTextureStageState(stage, Texturestagestatetype.Alphaarg1, alpha1);
        if (result >= 0) result = SetTextureStageState(stage, Texturestagestatetype.Alphaarg2, D3D9.TACurrent);
        return result;
    }
}
