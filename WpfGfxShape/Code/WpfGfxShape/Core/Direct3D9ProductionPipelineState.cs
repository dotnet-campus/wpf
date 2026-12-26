using System.Numerics;
using Silk.NET.Direct3D9;

namespace WpfGfxShape.Core;

internal sealed class Direct3D9ProductionPipelineState(
    Direct3D9Device device, Direct3D9PipelineColorSource source, MilCompositingMode compositing, bool solid,
    Direct3D9CachedPixelShader? radialShader = null, GradientTexture? radial = null,
    Direct3D9FinalizedFixedFunctionPipeline? bitmapEffects = null)
{
    private bool _textureBindingAttempted;
    private bool _shaderBindingAttempted;

    internal unsafe int SendDeviceStates()
    {
        if (bitmapEffects is not null) return SendBitmapEffectStates(bitmapEffects);
        _textureBindingAttempted = !solid;
        int result = GeneratedHardwareBitmapOperations.SendPremultipliedState(device, source, compositing, solid);
        if (result < 0 || radialShader is null || radial is null) return result;

        float normalization = 1f / radial.Texels.Length;
        Vector2 focus = radial.Focus * normalization;
        Vector2 firstTexelCenter = radial.IsFocal
            ? focus * (1f - 0.5f / MathF.Ceiling(radial.Radius)) : default;
        ReadOnlySpan<Vector4> constants =
        [
            new(radial.Radius * normalization, 0.5f * normalization, focus.X, focus.Y),
            new(firstTexelCenter, 0, 0),
        ];
        result = device.SetPixelShaderConstants(0, constants);
        if (result < 0) return result;
        _shaderBindingAttempted = true;
        return device.SetPixelShader(radialShader.Shader);
    }

    private unsafe int SendBitmapEffectStates(Direct3D9FinalizedFixedFunctionPipeline pipeline)
    {
        int hr;
        foreach (var item in pipeline.Items)
        {
            if (item.BlendOperation != Direct3D9FixedFunctionBlendOperation.Nop)
            {
                if (!Direct3D9FixedFunctionTextureStageOperations.TryGet(item.BlendOperation, item.Source1, item.Source2, out var op))
                    return Direct3D9Factory.NotImplementedHResult;
                uint stage = item.Stage;
                hr = device.SetTextureStageState(stage, Texturestagestatetype.Colorop, (uint)op.ColorOperation);
                if (hr >= 0) hr = device.SetTextureStageState(stage, Texturestagestatetype.Colorarg1, op.ColorArgument1);
                if (hr >= 0) hr = device.SetTextureStageState(stage, Texturestagestatetype.Colorarg2, op.ColorArgument2);
                if (hr >= 0) hr = device.SetTextureStageState(stage, Texturestagestatetype.Alphaop, (uint)op.AlphaOperation);
                if (hr >= 0) hr = device.SetTextureStageState(stage, Texturestagestatetype.Alphaarg1, op.AlphaArgument1);
                if (hr >= 0) hr = device.SetTextureStageState(stage, Texturestagestatetype.Alphaarg2, op.AlphaArgument2);
                if (hr < 0) return hr;
            }
            if (item.ColorSource is not null)
            {
                hr = item.ColorSource.SendDeviceStates!(item.Stage, item.Sampler);
                if (hr < 0) return hr;
            }
        }
        hr = device.DisableTextureStage(pipeline.FirstUnusedStage);
        if (hr >= 0) hr = device.SetFlexibleVertexFormat((uint)(D3D9.FvfXyz | D3D9.FvfDiffuse | D3D9.FvfTex8));
        if (hr >= 0) hr = device.SetRenderState(Renderstatetype.Alphablendenable, compositing == MilCompositingMode.SourceOver ? 1u : 0u);
        if (hr >= 0) hr = device.SetRenderState(Renderstatetype.Srcblend, 2);
        if (hr >= 0) hr = device.SetRenderState(Renderstatetype.Destblend, 6);
        if (hr >= 0) hr = device.SetPixelShader(null);
        if (hr >= 0) hr = device.SetVertexShader(null);
        return hr;
    }

    internal unsafe int Unbind()
    {
        int result = _shaderBindingAttempted ? device.SetPixelShader(null) : 0;
        if (_textureBindingAttempted)
        {
            int unbind = device.SetTexture(0, null);
            if (result >= 0) result = unbind;
        }
        return result;
    }
}
