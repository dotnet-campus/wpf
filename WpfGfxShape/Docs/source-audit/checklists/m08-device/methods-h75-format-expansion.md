# H75 顶点格式转换器选择与扩展分流

<a id="h75-format-expansion-review"></a>

[组任务](checklist-004.md#h75-task) · [权威账](index.md#h75-format-expansion-local) · [串行索引](../../reviews/m01-av/index.md#m08-h75-format-expansion-next)。范围止于转换器选择、结束构建、普通拓扑分流与三个原地回调；共享逐字段实现、异址传输、预计算提交、扫描终结与分格打包实现不纳入。

- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::SetupConverter(MilVertexFormat, MilVertexFormat, MilVertexFormatAttribute)` — [H75a 888–954][setup]。保存输入、调试输出与抗锯齿缩放位置；按 `out & ~in` 求生成掩码，断言不生成 XY，清旧回调。生成掩码仅占 Z／Diffuse／UV1 时分别加 `1/2/4`，抗锯齿位置含 Diffuse 再加 8，查两组各八项的[静态表][table]（初始化项受 `!_PREFIX_` 限制）。生成恰为 `Z|UV8` 时：输入恰为 XY 选无覆盖缩放特化；恰为 `XY|Diffuse` 且缩放位置恰为 Diffuse 选对应特化；其余落通用。生成 Normal 或 Specular 装无效回调并返 `E_NOTIMPL`，不走通用兜底。其余未选中者装通用回调。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::EndBuilding(CHwVertexBuffer **)` — [H75a 2451–2470][end]。先收尾外部扫描区；失败直接返回，未扩展、未写输出。成功才运行扩展，可选输出接收当前 `m_pVB`，本键不提交绘制。
- [x] `void CHwTVertexBuffer<TVertex>::Builder::ExpandVertices()` — [H75a 2481–2588][expand]。预计算顶点计数非零时只执行合同断言（含有索引、非分格和调试格式相同），不进入普通列表分流。普通分支按索引三角、非索引三角、条带、线列表顺序，对非空列表借地址并调用所选原地回调；分格时跳过索引三角，并在其余各列表**扩展后立即**按 3／6／2 点打包。分格条带须来自六点线替代；组长与来源检查是断言，不是 HRESULT 验证。
- [x] `void CHwTVertexBuffer<TVertex>::Builder::ExpandVerticesFast<mvfOut, mvfaScaleByFalloff>(UINT, TVertex *)` — [H75b 1124–1139][fast]。把两个编译期掩码转交共享实现，同一指针作输入和输出，原地且不变换位置。表项与 `Z|UV8` 只实例化这一个定义。
- [x] `void CHwTVertexBuffer<TVertex>::Builder::ExpandVerticesGeneral(UINT, TVertex *)` — [H75b 1150–1164][general]。同为原地、不变换位置；改传运行时生成掩码和抗锯齿缩放位置。
- [x] `void CHwTVertexBuffer<TVertex>::Builder::ExpandVerticesInvalid(UINT, TVertex *)` — [H75b 1185–1191][invalid]。只有 `RIP` 诊断，没有字段转换或 HRESULT；不与选择时的 `E_NOTIMPL` 合并为同一返回合同。

**C5 候选与待证。** [Create][candidate-create] 同样保存生成掩码，[SelectFastPath][candidate-select] 重现常用子集与 `Z|UV8` 谓词，但以布尔量表示快路，且 Create 额外要求合法的输入／输出属性、连续 UV 和合法缩放位置；拒绝时转换器为 null，而非安装无效回调。[候选收尾][candidate-end] 按相同列表次序扩展，但[复制、转换成功后才逐列表替换][candidate-expand]，会返回首错；分格打包集中在所有列表扩展之后，不是原生的逐列表交错。核对同一合法输入在快／通用边界的字段及覆盖结果、拒绝格式和空列表、预计算旁路以及分格顺序与失败可见状态；生产绑定、逐键等价、有效配置及正式验收仍 `NeedsEvidence`，以上不记为通过。

**去重。** H75a 3 键，H75b 3 键。表、模板实例、声明、数组借用、既有[写入](methods-h75-vertex-buffer-flush.md#h75-ordinary-vertex-write-review)与[提交](methods-h75-vertex-buffer-flush.md#h75-vertex-buffer-flush-review)均不另计；真实后继只在串行索引登记。正式分母不填，组及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L888-L954
[table]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L725-L757
[end]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2451-L2470
[expand]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2481-L2588
[fast]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1124-L1139
[general]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1150-L1164
[invalid]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1185-L1191
[candidate-create]: ../../../Code/WpfGfxShape/Core/Direct3D9ExpandedVertexConverter.cs#L80-L120
[candidate-select]: ../../../Code/WpfGfxShape/Core/Direct3D9ExpandedVertexConverter.cs#L379-L393
[candidate-end]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L328-L369
[candidate-expand]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L453-L469
