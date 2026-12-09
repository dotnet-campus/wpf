# M08 S08 PassThrough PS／S10 直接 VS

<a id="pass-through-review"></a>

[权威账](index.md#s08-s10-pass-through-local) · [S08 任务](checklist-004.md#s08-task) · [S10 任务](checklist-004.md#s10-task)。先核 S08，再核对 S10 的输出语义和直接调用选择；只合并这两条短定义，物理键不合并，owner 均为 M08（Q）。

| 原组／物理键 | 本地定义 | 静态目标／资源 |
|---|---|---|
| [S08](../../inventory/m08-device/files-003.md#L26) | [PassThroughShaderEffectPS.fx:18–21 `float4 PS(VS_OUTPUT input) : COLOR0`][ps] | [PS / `ps_2_0` → `PassThroughShaderEffectPS.psbin`][ps-target] → [S03 `PS_PassThroughShaderEffect`][rc] |
| [S10](../../inventory/m08-device/files-003.md#L28) | [ShaderEffectsVS.fx:29–35 `VS_OUTPUT VS(VS_INPUT input)`][vs] | [VS / `vs_2_0` → `ShaderEffectVS.vsbin`；VS / `vs_3_0` → `ShaderEffectVS30.vsbin`][vs-target] → [S03 `VS_ShaderEffects20`／`VS_ShaderEffects30`][rc]；同一物理定义只计一次 |

**S08 采样。** [输入声明、采样器与函数体][ps]只读取 `TEXCOORD0` 的 `UV`，对 `s0` 执行一次源码级 `tex2D`，把所得四分量原样写到 `COLOR0`。不读取输入 `POSITION` 或 `COLOR0`，不做 UV 偏移、着色、预乘或钳位。透传的是采样结果，不保证纹素到目标像素逐字节复制；寻址、过滤和目标混合不在 PS 内。

**S10 转发。** [VS 声明及函数体][vs]从 `C0–C3` 取设备矩阵，以 `mul(input.Position, deviceTransform)` 写 `POSITION`；`UV0` 原样写 `TEXCOORD0`。输出结构先清零、`COLOR0` 不再赋值；`Diffuse` 和 `UV1` 不读。结构的三项类型与语义均与 S08 的输入一致；S08 的采样只依赖经光栅化交接的 `TEXCOORD0`，不是在 PS 中重做变换。

**配置与直接选择（源码所示）。** [hw.vcxproj 的无条件导入][import]接入目标文件；上表为其声明，不以历史脚本代替当前条目。[设备选择][choose]在 `useVS30=true` 时加载／复用 `VS_ShaderEffects30`，否则加载／复用 `VS_ShaderEffects20`，再设选中的 VS。[Blur 半径为零][blur-input]以及[DropShadow 不透明度为零][shadow]的直通路径显式传 `false`（选 2.0），用原纹理作槽 0；绘制前设置[固定的直通 PS 资源][ps-select]以及宿主侧预乘 SrcOver（[Blur 绘制][blur-draw]／[DropShadow 绘制][shadow]）。[通用 ShaderEffect][generic]另按 `GetShaderMajorVersion() == 3` 选 VS，并调用自己的 `SetupShader`；该条件不意味着 S08 有 3.0 PS，也不把通用路径都归作 S08。以上只是可核的调用选择，不是已解析构建配置、二进制或设备执行的凭据。

S03 资源映射、目标条目和宿主直边只作支持证据，不重计；S09、其余 shader、生成链、实际产物与运行绑定未展开。C6 候选逐键映射与正式验收待证；四格 `NotRun`，无 `Confirmed` 或 `NotImplemented` 增量。

[ps]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/PassThroughShaderEffectPS.fx#L6-L21
[vs]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/ShaderEffectsVS.fx#L6-L35
[ps-target]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L42-L46
[vs-target]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L29-L39
[rc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/ResourceFileTemplate/EmbeddedShaders.RC#L1-L3
[import]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L131-L135
[choose]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L6575-L6616
[ps-select]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L6655-L6669
[blur-input]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L947-L972
[blur-draw]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L1012-L1016
[shadow]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L589-L632
[generic]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/ShaderEffect.cpp#L224-L234
