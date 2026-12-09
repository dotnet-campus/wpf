# M08 S05 DropShadow 像素着色器

<a id="s05-drop-shadow-ps-review"></a>

[组任务](checklist-004.md#s05-task) · [物理归属](../../inventory/m08-device/files-003.md#L23) · [权威账](index.md#s05-drop-shadow-ps-local)。

- [x] **S05 `float4 PS(VS_OUTPUT input) : COLOR0`**（[定义][ps]）：仅计这一条源定义。PS 只读取 `TEXCOORD0`，不读位置或顶点颜色；`COLOR0` 输出是合成后的 RGBA。寄存器声明、输入结构和宿主直边均不另计；同文件 `VS` 不是所见 DropShadow 目标入口，留 S05 待处置，不计本片。

## 普通采样与合成

先在 `s0` 按原 UV 取源像素 `S`。源 alpha 恰为 `1.0` 时，源码分支原样返回 `S`；否则在 `s1` 按 `UV - offset` 采样，只用该样本 alpha。令 `a = s1.a × opacity`，阴影为预乘形式 `(shadowColor.rgb × a, a)`；输出为 `S + (1 - S.a) × 阴影`，权重作用于 RGBA 四通道。透明的预乘源得到阴影本身；半透明源保留原 RGBA，并按剩余覆盖率叠加阴影。阴影样本 alpha 为零或常量 opacity 为零时，无阴影贡献。PS 不做模糊、不钳位坐标或颜色、不把源转为预乘；`S.a == 1` 是源码结果合同，不推断实际设备是否省略第二次取样。

## 宿主参数与状态直边

| 槽 | 所见宿主约定 |
| --- | --- |
| `c0.xy` | [方向与深度][offset]换算为度数对应的余弦／正弦分量，深度先乘 X/Y 缩放较小值；[上传][setup]为 `(offsetX / width, -offsetY / height)`，使屏幕向上的 Y 偏移对应纹理坐标方向。宽高来自中间纹理尺寸，上传处未另作零值检查。 |
| `c1.rgb`、`c2.x` | [宿主取值][values]可来自动画；颜色上传 RGBA，但 PS 不读颜色 alpha。opacity 在宿主钳位至 `[0,1]` 后上传，只控制阴影，不缩放源。 |
| `s0`、`s1` | [硬件路径][passes]分别绑定已实现的源纹理与宿主 Gaussian 模糊中间纹理；不将其他 blur 入口或核选择计入 S05。[宿主请求][samplers]初始化两槽 U/V Clamp 与点采样；最终 pass 在插值模式非 NearestNeighbor 或变换不只是平移／缩放时请求双线性。[助手][sampler-state]只在请求时写 U/V，并设置 MIN/MAG；这不是 PS 中写死的状态。 |

宿主 opacity 恰为零走[独立直通分支][bypass]，不使用 S05；不能据此推断 PS 自身有零 opacity 早退。[最终目标][draw]使用预乘 SrcOver，这是 PS 返回之后的目标混合，与 PS 内部的源盖在阴影上不是同一次合成。

## 静态配置边界与待证项

[本地项目导入][project]与[目标条目][target]把 `DropShadow.fx` 的 `PS` 指为 `ps_2_0`，并声明输出 `DropShadow.psbin`；[RC 模板][rc]关联 `PS_DropShadow`，由[标识头][id]给出 ID `907`；[宿主初始化][init]按该标识取资源并请求 `HardwareOnly`。这些是文本配置和同入口调用的直边，不是实际目标展开、二进制一致性、生产绑定或设备执行证据。S03/S04 与宿主留原组，只引直边；S01/S02 不展开，其他 shader 不合批。C6 只作候选定位，逐键映射、有效配置／资源绑定、采样与量化结果及正式验收均待证；四格 `NotRun`，不登记 `Confirmed` 或 `NotImplemented`。

[ps]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/DropShadow.fx#L18-L75
[offset]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L867-L895
[setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L1013-L1045
[values]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L929-L999
[passes]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L638-L682
[samplers]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L559-L602
[sampler-state]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/Effect.cpp#L247-L298
[bypass]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L604-L631
[draw]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L684-L688
[project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L132-L135
[target]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L68-L73
[rc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/ResourceFileTemplate/EmbeddedShaders.RC#L10
[id]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Shaders.h#L21
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/DropShadowEffect.cpp#L43-L68
