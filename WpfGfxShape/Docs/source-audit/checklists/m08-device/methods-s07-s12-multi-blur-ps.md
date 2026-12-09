# M08 S07／S12 双输入 Blur 像素着色器

<a id="multi-blur-ps-review"></a>

[权威账](index.md#s07-s12-multi-blur-ps-local) · [S07 任务](checklist-004.md#s07-task) · [S12 任务](checklist-005.md#s12-task)。先核 S07，再对照 S12：签名、寄存器、循环、累加顺序及输出相同，仅交换偏移轴；两个短入口可合成一个有限包，仍按物理定义分键。

| 原组／物理键 | 审查定义 | 从输入 UV `(u,v)` 取得第 `i` 个 `s0` 样本 | 静态目标条目 |
| --- | --- | --- | --- |
| [S07](../../inventory/m08-device/files-003.md#L25) | [HorizontalBlurMulti.fx:56–69 `float4 PS(VS_OUTPUT input) : COLOR0`][hps] | `(u + (sampleStart + i) / size, v)`；沿 X，尺寸取宽 | [PS / ps_2_0 → HorizontalBlurMulti.psbin][htarget] |
| [S12](../../inventory/m08-device/files-003.md#L30) | [VerticalBlurMulti.fx:55–68 `float4 PS(VS_OUTPUT input) : COLOR0`][vps] | `(u, v + (sampleStart + i) / size)`；沿 Y，尺寸取高 | [PS / ps_2_0 → VerticalBlurMulti.psbin][vtarget] |

**采样与混合顺序。** 仅取 `TEXCOORD0`，先在未偏移的 UV 从 `s1` 读一次上一批的累积 RGBA，作为初值，不乘核权重；再按 `i = 0…14` 升序，从 `s0` 采样，每次乘 `weights[i%4][i/4]` 后立即加到初值，最后返回完整 `COLOR0`。轴步长是 `1 / size`；另一轴始终不变。区别于已结转的 S06／S11 从零开始，Multi 是 shader 内逐分量加法，不是按 alpha 插值或将 `s1` 放到循环末尾合成；源码不另作输出钳位或权重归一化。

**权重与采样边界。** 两份 FX 的 16–35 行分别声明 `c0.x` 尺寸、`c1.x` 首样本偏移、`c2.x` 批次样本数、`c3` 起的列主序矩阵及两个采样器。固定 15 次循环不读 `numSamples`，不访问第 16 个权重。尺寸直接作分母，PS 不检查尺寸、不钳位 UV。[直接宿主上传][setup]选择 Multi 槽 2／3（横／纵），按 `abs(weightIndex)` 取核权重并逐槽递增，16 个标量中未用槽补零；尾批的零权对普通有限样本无额外颜色贡献，不等于少执行采样。15 个核样本外另有一个累积输入的源码采样，不外推编译器展开或设备指令数。[宿主采样设置][samplers]及[直接助手][sampler-state]为中间批的 `s0/s1` 请求 U/V clamp 及 MIN/MAG point；边界寻址由采样状态承担，不是 FX 内裁剪，也不是实机状态验收。

**上一批写入与下一批读取（静态直边）。** [质量分支][quality]要求 Quality 与 128 位浮点纹理支持，使用 B/C 两个浮点中间件，X/Y 分别[传宽][horizontal]、[传高][vertical]；每轴以 `-radius` 起步，按每批有效样本数推进，批上限 [15][limit]。[批次顺序][passes]为：先绑 `s1` 和另一张输出目标，再清输出、选入口并绘制。第一批用单输入 PS，写 B 而不读 `s1`；第二批用 Multi，读 B 写 C；后续奇数批读 C 写 B，偶数批读 B 写 C。循环结束时已递增的 `passNumber` 为奇数，表示最后完成偶数批，选 C，否则选 B，交到槽 0。性能批仍用单输入与宿主加法混合，不计为此处 `s1` 合成；半径零也不进入该质量批次。上述是源码中的绑定、写读先后，不声称 GPU 执行、同步或读回验证。

仅计两条 PS；两个同文件 `VS` 及 S06／S11 不重计。参数结构、寄存器、宿主直边和目标条目不另计。有效配置、生成链、二进制、资源／生产绑定、C6 候选逐键映射与正式验收未证；四格 `NotRun`，无 `Confirmed` 或 `NotImplemented` 增量。

[hps]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/HorizontalBlurMulti.fx#L56-L69
[vps]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/VerticalBlurMulti.fx#L55-L68
[htarget]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L57-L61
[vtarget]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L62-L66
[setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L1535-L1607
[passes]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L1379-L1442
[limit]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.h#L268
[samplers]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L951-L970
[sampler-state]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/Effect.cpp#L247-L294
[quality]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L1017-L1051
[horizontal]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L1071-L1085
[vertical]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L1108-L1141
