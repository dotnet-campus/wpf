# M08 S05／S06／S07／S11／S12 效果源内 VS（有限静态）

<a id="effects-vs-support-review"></a>

[权威结转](index.md#effects-vs-support-local) · [物理清单](../../inventory/m08-device/files-003.md#L23-L30) · [有限队列](../../plans/m08-device/queue-002.md#L15-L22) · [C6 候选入口](../../plans/m08-device/mapping.md#L17)。唯一串行批按 S05 → S06 → S07 → S11 → S12 核对五个物理定义；同签名不同文件，分别计键。

## 共性表

| 共同合同 | 源码静态口径 |
|---|---|
| 输入和输出 | 三个值参数：`float4 position : POSITION`、`float4 color : COLOR0`、`float2 texcoord : TEXCOORD0`。`VS_OUTPUT` 分别以 `float4 Pos : POSITION`、`float4 Color : COLOR0`、`float2 TexCoord : TEXCOORD0` 承接；结构不是另一条入口。 |
| 位置例外 | 五份都以 `(VS_OUTPUT)0` 初始化，再在关闭 3206 与恢复默认警告的 pragma 之间写 `output.Pos.x = position`。文本只写位置的 x 标量，不是整向量赋值或矩阵变换；按源码的向量到标量截断读取第一个分量，`Pos.yzw` 无后续写入，仍取初始化值（包括 w 为 0）。不据此断言实编译结果或屏幕位置。 |
| 颜色、纹理与轴 | `Color = color`、`TexCoord = texcoord` 原样转发，没有条件分支、UV 交换／偏移、采样或资源读写。横／纵、阴影偏移及 Multi 的累加是已有 PS 证据的职责，不属于这些 VS。 |
| 目标选择 | [H79 的 `Shader` 声明][s10-target]将 `VS` 指向独立的 S10 `ShaderEffectsVS.fx`，对应 `vs_2_0` 和 `vs_3_0`；下表五个同文件目标都明确选 `PS / ps_2_0`，没有选各自的 `VS`。这是目标文本事实，不是所有配置下不可达的结论。S10 的矩阵变换和直接选择见[既审证据](methods-s08-s10-pass-through.md#pass-through-review)，本批不重审、不重计。 |

## 逐物理入口与例外

五个定义体均无 `#if` 变体；表中已审 PS 的轴和采样只作职责旁证。各行位置收窄及 UV 原样转发均与共性表一致，无 VS 单独例外。

| 原组／文件键 | 声明与完整定义 | 该文件的轴／转发例外及静态目标 |
|---|---|---|
| [S05](checklist-004.md#s05-task) | [`DropShadow.fx` 26–31、36–45][s05] | VS 无偏移；已审 PS 按 `offset.x/y` 双轴移动阴影采样，原纹理用原 UV；[目标 69–73][t05]仅选 PS。 |
| [S06](checklist-004.md#s06-task) | [`HorizontalBlur.fx` 29–34、39–48][s06] | VS 不改 U/V；已审 PS 沿 X／宽度，Y 保持；[目标 47–51][t06]仅选 PS。 |
| [S07](checklist-004.md#s07-task) | [`HorizontalBlurMulti.fx` 30–35、40–49][s07] | VS 不改 U/V；已审 PS 沿 X／宽度，累积输入取原 UV；[目标 57–61][t07]仅选 PS。 |
| [S11](checklist-004.md#s11-task) | [`VerticalBlur.fx` 29–34、39–48][s11] | VS 不改 U/V；已审 PS 沿 Y／高度，X 保持；[目标 52–56][t11]仅选 PS。 |
| [S12](checklist-005.md#s12-task) | [`VerticalBlurMulti.fx` 30–35、40–49][s12] | VS 不改 U/V；已审 PS 沿 Y／高度，累积输入取原 UV；[目标 62–66][t12]仅选 PS。 |

- [x] S05 / `DropShadow.fx:36–45` — `VS_OUTPUT VS(float4 position : POSITION, float4 color : COLOR0, float2 texcoord : TEXCOORD0)` · [本批证据](#effects-vs-support-review)
- [x] S06 / `HorizontalBlur.fx:39–48` — `VS_OUTPUT VS(float4 position : POSITION, float4 color : COLOR0, float2 texcoord : TEXCOORD0)` · [本批证据](#effects-vs-support-review)
- [x] S07 / `HorizontalBlurMulti.fx:40–49` — `VS_OUTPUT VS(float4 position : POSITION, float4 color : COLOR0, float2 texcoord : TEXCOORD0)` · [本批证据](#effects-vs-support-review)
- [x] S11 / `VerticalBlur.fx:39–48` — `VS_OUTPUT VS(float4 position : POSITION, float4 color : COLOR0, float2 texcoord : TEXCOORD0)` · [本批证据](#effects-vs-support-review)
- [x] S12 / `VerticalBlurMulti.fx:40–49` — `VS_OUTPUT VS(float4 position : POSITION, float4 color : COLOR0, float2 texcoord : TEXCOORD0)` · [本批证据](#effects-vs-support-review)

**证据边界与待证。** 核读五份定义、输入输出声明以及 `ShaderAssemblies.targets` 29–74 的条目；候选定位只沿现有 C6 文件级清单（shader、资源、常量状态及效果消费者），未建立这五条源内 VS 的候选签名或调用者，不用 S10 冒充对等项。没有证据表明正常生产路径会调用这些源内 VS，不能把位置收窄记为已确认的渲染问题，也不判缺实现。逐组保留 `NeedsEvidence`：下一次获准取证时，先核有效配置是否有其他 VS 入口选择，再沿相关生产消费者补 C6 的逐键合同及实际绑定；正式验收仍待证。已审 [S05 PS](methods-s05-drop-shadow-ps.md#s05-drop-shadow-ps-review)、[S06／S11 PS](methods-s06-s11-single-input-blur-ps.md#single-input-blur-ps-review)、[S07／S12 PS](methods-s07-s12-multi-blur-ps.md#multi-blur-ps-review)只回链，不另计。当前不审生成／发射、二进制或漏洞利用；正式组门及四格 `NotRun` 不变。

[s05]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/DropShadow.fx#L26-L45
[s06]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/HorizontalBlur.fx#L29-L48
[s07]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/HorizontalBlurMulti.fx#L30-L49
[s11]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/VerticalBlur.fx#L29-L48
[s12]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/VerticalBlurMulti.fx#L30-L49
[s10-target]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L29-L39
[t05]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L69-L73
[t06]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L47-L51
[t07]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L57-L61
[t11]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L52-L56
[t12]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L62-L66
