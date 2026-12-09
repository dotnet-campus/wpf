# M08 S06／S11 单输入 Blur 像素着色器

<a id="single-input-blur-ps-review"></a>

[权威账](index.md#s06-s11-single-input-blur-ps-local) · [S06 任务](checklist-004.md#s06-task) · [S11 任务](checklist-004.md#s11-task)。两条 PS 共享一个有界静态合同，按原组分别计键：

| 原组／物理键 | 审查定义 | 采样步进（输入 UV 为 `(u,v)`） | 静态目标条目 |
| --- | --- | --- | --- |
| [S06](../../inventory/m08-device/files-003.md#L24) | [HorizontalBlur.fx：`float4 PS(VS_OUTPUT input) : COLOR0`][hps] | 保持 `v`，取 `(u + (sampleStart + i) / size, v)`；步长 `1 / size` 沿 X | [PS / ps_2_0 → HorizontalBlur.psbin][htarget] |
| [S11](../../inventory/m08-device/files-003.md#L29) | [VerticalBlur.fx：`float4 PS(VS_OUTPUT input) : COLOR0`][vps] | 保持 `u`，取 `(u, v + (sampleStart + i) / size)`；步长 `1 / size` 沿 Y | [PS / ps_2_0 → VerticalBlur.psbin][vtarget] |

两 PS 只读输入 `TEXCOORD0`；从零向量开始，按源码顺序对 `i = 0…14` 的 `s0` 采样乘 `weights[i%4][i/4]` 后累加，返回完整 RGBA。矩阵按源码所注明的默认列主序解释，四列对应 `c3` 起的四个寄存器；第 16 个标量不由这两条源码读取。`c0.x` 是轴尺寸，`c1.x` 是首样本相对偏移；`c2.x` 的 `numSamples` 虽声明但未用于循环。两入口只交换变化轴，不另作归一化或坐标钳位；固定 15 次是源码循环合同，不推断设备指令或实际取样次数。

[直接宿主参数][setup]的单输入槽是水平 `0`／垂直 `1`；`c0.x` 上传 `destinationSize`（宿主合同为水平宽、垂直高），`c1.x` 上传有符号 `samplingIndex`，`c2.x` 仍上传批次样本数。每个有效槽取核权重 `arrSamplingWeights[abs(weightIndex)]`，索引逐槽递增，剩余槽补零，16 个标量从 `c3` 上传。零权补齐意味着尾批对普通有限样本没有额外颜色贡献，不意味着 PS 按 `c2` 缩短循环。[普通宿主步进][passes]从 `-radius` 开始，按每批有效样本数把首索引推进；[每批上限][limit]为 15。所见调用在性能批及质量首批选择单输入入口；不展开 Multi 的职责。

静态范围仅两组各一条 PS、同入口参数直边及目标条目，不重计结构、寄存器或宿主。两份 FX 的 `VS` 不属于所见目标条目，后由[效果源内 VS 批](methods-s05-s06-s07-s11-s12-effects-vs.md#effects-vs-support-review)按原组另行结转；S07／S12 Multi 见[独立 PS 批](methods-s07-s12-multi-blur-ps.md#multi-blur-ps-review)，均不计入本批。目标条目仅为文本配置，不验有效配置、二进制、资源／生产绑定、状态和设备结果；C6 候选逐键映射及正式验收待证。四格 `NotRun`，不登记 `Confirmed` 或 `NotImplemented`。

[hps]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/HorizontalBlur.fx#L54-L67
[vps]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/Source/VerticalBlur.fx#L54-L67
[htarget]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L47-L51
[vtarget]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets#L52-L56
[setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L1535-L1607
[passes]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.cpp#L1379-L1435
[limit]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/BlurEffect.h#L268
