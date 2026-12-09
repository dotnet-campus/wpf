# M08 S03／S04 效果着色器资源模板与 ID 声明

<a id="s03-s04-effect-resource-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-s03-s04-effect-resource-next)。按[原物理账](../../inventory/m08-device/files-003.md#L21-L22)，S03 是 `EmbeddedShaders.RC` 仓库模板（TPL），S04 是效果专用 `Shaders.h`（NE）。两份实读至文件末：S03 L1–10 只有八条 `RCDATA` 声明，S04 L1–22 只有八个 ID 宏、注释和空行，均无本地方法定义或条件分支。此前 [H24](support-h23-h24-hardware-header-resource.md) 只取样回链，不另计。

| S04 符号／值（行） | S03 模板行／`ShaderAssemblies\Binary\` 下文件名 | H79 `OutputFileName` 行 |
|---|---|---:|
| `VS_ShaderEffects20` = 900（12） | 1 · `ShaderEffectVS.vsbin` | 33 |
| `VS_ShaderEffects30` = 901（13） | 2 · `ShaderEffectVS30.vsbin` | 38 |
| `PS_PassThroughShaderEffect` = 902（14） | 3 · `PassThroughShaderEffectPS.psbin` | 45 |
| `PS_BlurH` = 903（16） | 5 · `HorizontalBlur.psbin` | 50 |
| `PS_BlurV` = 904（17） | 6 · `VerticalBlur.psbin` | 55 |
| `PS_BlurHMulti` = 905（18） | 7 · `HorizontalBlurMulti.psbin` | 60 |
| `PS_BlurVMulti` = 906（19） | 8 · `VerticalBlurMulti.psbin` | 65 |
| `PS_DropShadow` = 907（21） | 10 · `DropShadow.psbin` | 72 |

[模板 S03][template]、[头 S04][ids] 与 [目标声明 H79][targets] 三方文本逐项配对：八个符号、数值和文件名分别唯一，模板文件名与目标条目无差集。H79 两个 VS 条目共享源和入口 `VS`，profile 为 `vs_2_0`／`vs_3_0`；六个 PS 条目声明 `PS`／`ps_2_0`。H79 L11–19,76–84 把二进制位置声明在中间树 `hw\ShaderAssemblies\Binary`，模板以原文件名复制至中间树 `hw\ShaderAssemblies`。[H24 L8–11][rc] 先包含文字资源头和 RC，再包含效果头、最后包含 `ShaderAssemblies\EmbeddedShaders.RC`；最后一条不是仓库模板路径，不能据此证明包含解析或复制已发生。

**直接消费边（不计方法）：** [H02 两个 VS 分支][vs] 在对应指针为空时分别把 901／900 的符号传给 `CreateVertexShaderFromResource`；[H02 直通 PS][ps] 在缓存为空时把 902 传给 `CreatePixelShaderFromResource`，[PixelShader 同一符号][pixel] 还用于取得字节码指针和长度。[BlurEffect][blur] 按水平、垂直、水平多输入、垂直多输入依次把 903–906 传给 `LockResource` 并将所得指针和长度传给创建入口；[DropShadowEffect][shadow] 对 907 同样传递。这些是源码调用，不是资源已装载的证据。

**停止点：** 仅结转一包、两个原文件键，八组声明配对，新增 known／原生静态 Reviewed 均为 0；调用、目标、文字资源、着色器体及生成器不重计。S03／S04 分别保留 CA／C6 原归属，保持 `PendingExpansion`。有效导入及目标执行顺序、RC 包含与相对路径解析、嵌入载荷、生产绑定和候选映射仍待证；不核产物、不推生成豁免或验收。正式分母仍 `Unknown / MethodInventoryIncomplete`；四格 `NotRun`，`Stage3=GlobalLocked`。见[局部权威账](index.md#s03-s04-effect-resource-local)。

[template]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/ResourceFileTemplate/EmbeddedShaders.RC#L1-L10
[ids]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Shaders.h#L12-L21
[targets]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L11-L84
[rc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.rc#L8-L11
[vs]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L6588-L6603
[ps]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L6660-L6665
[pixel]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/PixelShader.cpp#L370-L382
[blur]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L137-L155
[shadow]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L60-L64
