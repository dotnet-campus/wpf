# H75 共享顶点属性传输与逐字段扩展

<a id="h75-vertex-attribute-transfer-review"></a>

[组任务](checklist-004.md#h75-task) · [权威账](index.md#h75-vertex-attribute-transfer-local) · [串行索引](../../reviews/m01-av/index.md#m08-h75-vertex-attribute-transfer-next)。本片仅核共享实现和异址通用转发；[转换器选择与原地回调](methods-h75-format-expansion.md#h75-format-expansion-review)只回链。预计算索引提交、映射的设置与终结、分格不纳入。

- [x] `void CHwTVertexBuffer<TVertex>::Builder::TransferAndOrExpandVerticesInline(UINT, TVertex const *, TVertex *, MilVertexFormat, MilVertexFormatAttribute, bool, bool)` — H75a [2680–3027][entry]（下表分段），模板定义。正计数、同一 `TVertex`；同址由调用路径指定，输入跟随输出指针，不重复推进；异址分别推进。每顶点写完全部字段才处理下一顶点，不是整结构复制。生成掩码一致性、跳过位置变换时矩阵为恒等都是断言；返回 `void`，不是 HRESULT 验证入口。
- [x] `void CHwTVertexBuffer<TVertex>::Builder::TransferAndExpandVerticesGeneral(UINT, TVertex const *, TVertex *, bool)` — [H75b 1166–1182][transfer]。转交运行时生成掩码与抗锯齿缩放位置，固定走异址分支，原样传递位置变换标志；不查快路表，不另作验证、不返回 HRESULT。[预计算调用点][caller]传 `true`，这里只核转发实参，不审调用者的索引或提交。

| 顺序 | 普通路径的源码合同 |
|---|---|
| XY [2753–2795][xy] | 先按标志将输入 XY 变换到输出；不变换时只在异址复制。同址不变换则保留。后续生成 UV 取的是**输出 XY**，不是变换前的输入，也不是 Z。`DBG` 像素放大／线框写入位于这段，不并入普通数值结论。 |
| Z、Normal [2797–2816][z] | 掩码要求生成则读静态映射，否则仅在异址复制。Normal 另受 `__if_exists` 限制；模板有分支不代表普通格式支持它。 |
| Diffuse [2696–2743][base]、[2818–2890][diffuse] | 未生成时异址复制、原地保留；生成但不缩放时取已映射常量，未映射取 `0xffffffff`。生成且经 Diffuse 缩放时才把输入 `DWORD` 的位型解释成浮点覆盖率；`[0,1]` 是断言。`+0` 位型输出透明零，`1` 位型输出基色；其余先按输入位型查本次调用内缓存，不命中才算 `SmallRound(falloff * 256)`。量化值大于 255 直接取基色；其余四通道分别按 `(通道 * coverage + 128) >> 8` 缩放并回填缓存。依 [`SmallRound` 源码][round]的舍入合同，半整数向上；例如基色 `0x80402010`、覆盖率 `0.5` 按公式得 `0x40201008`（静态推算，未运行）。 |
| Specular、UV [2892–3006][uv] | Specular 同 Normal。UV 从槽 0 递增：第一个用 `UV1` 掩码，其余用相邻累计掩码之差，逐槽判定生成（[掩码定义][mask]）。生成时 [`PointToUV`][point]以该槽矩阵从输出 XY 写同下标 `ptTx`；未生成仅异址复制对应槽。`__if_exists` 按实际成员裁剪；两处[显式实例][instances]的 [UV2][layout2]／[UV8][layout8] 布局分别提供 2／8 槽，均无 Normal 或 Specular。 |

**C5 候选：`NeedsEvidence`。** [异址通用入口及循环][candidate-convert]将未 finalize、输出过短变成 HRESULT，空输入循环零次；原生这里是正计数的 `void` 合同。候选通用／快路最终进同一核心；[逐字段核心][candidate-fields]同样先定 XY 再生成 UV，但按逻辑输出槽数写入且对非生成字段赋回输入，不等同于原地不写或异址逐物理槽复制。[候选颜色][candidate-diffuse]有相同的零／一位型分流及通道公式，但以 `MathF.Floor(falloff * 256f + 0.5f)` 取整且未设重复位型缓存，不据此认定边界数值等价。[候选预计算调用点][candidate-caller]也传 `true`，只证明存在这条静态调用边。待核合法格式下同址／异址的非生成字段与剩余槽可见性、非恒等位置变换后 UV、覆盖率半阶及接近 1 的量化和连续重复值；生产绑定、有效配置及正式验收仍待证。

**去重。** 两项独立定义分属 H75a/H75b。声明、原地包装、模板实例、布局、`PointToUV` 和 `SmallRound` 仅作支持引用，不计本片；正式分母及各门不动。

[entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2680-L3027
[xy]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2753-L2795
[z]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2797-L2816
[base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2696-L2743
[diffuse]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2818-L2890
[uv]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2892-L3006
[point]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L692-L705
[instances]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L3038-L3040
[caller]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1007-L1012
[transfer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1166-L1182
[round]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/real.h#L834-L891
[mask]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/include/Generated/wgx_render_types_generated.h#L106-L113
[layout2]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvertex.h#L105-L129
[layout8]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvertex.h#L282-L326
[candidate-convert]: ../../../Code/WpfGfxShape/Core/Direct3D9ExpandedVertexConverter.cs#L255-L314
[candidate-fields]: ../../../Code/WpfGfxShape/Core/Direct3D9ExpandedVertexConverter.cs#L316-L345
[candidate-diffuse]: ../../../Code/WpfGfxShape/Core/Direct3D9ExpandedVertexConverter.cs#L348-L376
[candidate-caller]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L425-L434
