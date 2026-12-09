# M08 H75 顶点缓冲提交与重用

<a id="h75-vertex-buffer-flush-review"></a>

[组任务](checklist-004.md#h75-task) · [物理键](../../inventory/m08-device/files-002.md#L74-L75) · [权威账](index.md#h75-vertex-buffer-flush-local) · [动态索引](../../reviews/m01-av/index.md#m08-h75-vertex-buffer-flush-next)。只核普通图形提交与本地重用交接。

- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::FlushInternal(CHwVertexBuffer **)` — [H75a 2606–2660][flush]，模板的一条实际定义。若有待提交管线，先实现色源并发送状态；该步成功才清 `m_pPipelineNoRef`。随后 `EndBuilding(NULL)`，再按预计算顶点指针是否非空，在预计算索引三角提交与 `m_pVB->DrawPrimitive` 之间二选一。任一步失败即跳过后续步骤，走同一清理出口并返回失败；不回滚已提交状态或几何。
- [x] `HRESULT CHwVertexBuffer::Builder::FlushReset()` — [H75b 727–730][reset-entry]，内联定义，将空输出传给虚入口。共同出口不区分成功与失败：置 `m_fHasFlushed = true`，重置缓冲，并清预计算顶点／索引的两个指针和两个计数。
- [x] `HRESULT CHwVertexBuffer::Builder::FlushTryGetVertexBuffer(CHwVertexBuffer **)` — [H75b 742–747][get-entry]，内联定义，转交输出地址并原样返回结果。非空输出时不重置；自最近一次 `BeginBuilding` 未走重置式 flush 才写 `m_pVB`，否则保留调用方原值。写回在共同出口，不看 HRESULT，不新增引用；失败返回时不能把写出的指针当作重放成功。该条件也不区分本轮绘制分支，不单凭指针写回判定预计算几何可重放。

**直接边，只回链。** [重新开始构建][begin]清 flush 标记并重置；[容量跨界][capacity]先走 `FlushReset`，提交成功后才继续当前批的写入；[缓冲重置][reset-body]清五类逻辑计数并登记 builder，而非交还存储。[收尾][end]先封外缘再扩展；[管线状态][state]先实现色源再发送设备状态。[管线消费][execute]取得可复用缓冲后，后续执行先送状态再用 `DrawPrimitive`；未保留缓冲则重新构建。复用 H02 [B17 已绑定提交](checklist-001.md#h02-b17)、[B18 UP 提交](checklist-001.md#h02-b18)，H57 [FVF／顶点与索引流](methods-vertex-input-state.md#vertex-input-state-review)及[视口](methods-viewport-state.md#viewport-state-review)；不重审绘制分流、管线、填充、分格或设备实现。

**去重与待证。** H75a 一键、H75b 两键；两条 `FlushInternal` 声明（含基类纯虚）和模板实例不另计。候选逐键映射、有效配置、生产调用与验收仍待证：须分别核对未发生／发生重置时的输出、失败后返回码与输出是否独立，以及后续 pass 的重放或重建。组及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[flush]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2606-L2660
[reset-entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L727-L730
[get-entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L742-L747
[begin]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1356-L1375
[capacity]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L255-L276
[reset-body]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L191-L205
[end]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2451-L2470
[state]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L290-L303
[execute]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L85-L136

<a id="h75-ordinary-draw-review"></a>
## H75 普通缓冲的图元分流与有序提交

[组任务](checklist-004.md#h75-task) · [权威账](index.md#h75-ordinary-draw-local) · [串行索引](../../reviews/m01-av/index.md#m08-h75-ordinary-draw-next)。按原 [H75b 物理键](../../inventory/m08-device/files-002.md#L75) 记一条模板内联定义，不另计拓扑分支、实例或基类声明。

- [x] `HRESULT CHwTVertexBuffer<TVertex>::DrawPrimitive(CD3DDeviceLevel1 *) const` — [H75b:330–420][ordinary-draw]。以 `S_OK` 起步；四个分支独立判空，固定按下表次序提交，所有调用的顶点步幅为 `sizeof(TVertex)`。

| 次序与拓扑 | 跳过条件 | 交给设备入口的数据 |
| --- | --- | --- |
| 1. 索引三角列表 | 顶点或索引任一为空；仅有顶点不阻止后续拓扑 | `DrawIndexedTriangleListUP`：顶点全数、索引数 / 3、索引与顶点起点；断言索引数为 3 的倍数。 |
| 2. 非索引三角列表 | 顶点为空 | `DrawPrimitiveUP(TRIANGLELIST)`：顶点起点、顶点数 / 3；断言顶点数为 3 的倍数。 |
| 3. 三角条带 | 顶点为空 | `DrawPrimitiveUP(TRIANGLESTRIP)`：从第二个顶点读，图元数为原顶点数 − 4，即提交原顶点数 − 2 个顶点。断言至少 5 点，首对和尾对分别 XY 相等；只在提交参数中略去首尾各一点，不改缓冲，也不裁内部退化连接。 |
| 4. 线列表 | 顶点为空 | `DrawPrimitiveUP(LINELIST)`：顶点起点、顶点数 / 2；本方法无偶数断言。 |

**返回与清理。** 设备指针、整组及条带前提中的断言不是本地 HRESULT 校验。每次 [IFC][ordinary-ifc] 用实际调用结果更新 `hr`，首个失败直接到 `Cleanup`，不提交后续拓扑；全跳过返回 `S_OK`，否则返回末次实际提交结果。该出口只返回，不改计数、释放、回滚或恢复状态；调用者侧重置或保留由[首包](#h75-vertex-buffer-flush-review)说明。设备入口内部的状态和错误处理仅回链 [H02 B18](checklist-001.md#h02-b18) 与 [H57](methods-vertex-input-state.md#vertex-input-state-review)。这里的顺序是缓冲到设备入口的调用顺序，不推断驱动内部执行。

**C5 候选与待证。** 在候选 `Core` 按 `DrawIndexedTriangleListUP|DrawPrimitiveUP` 和批类型定位，核读 [Builder 的普通分支及批助手][candidate-builder]、[设备适配][candidate-draw] 与 [位图画刷接线][candidate-bind]。普通分支同序、索引缺失跳过、负返回停止；空批助手返回成功并参与后续结果赋值，故末段为空时与原实现保留末次实际提交成功码的规则不同。适配层每个非空批先请求设置 FVF，并另做整组校验；不能用这些局部事实推出状态时序或错误等价。[条带追加入口][candidate-strip]本身不裁剪，批助手传整段，适配按传入顶点数 − 2 从首点提交；若传入与原端点重复的同一序列，则计数与起点不同。候选实际生产者是否交付预裁序列、有效绑定、布局及逐键验收仍 `NeedsEvidence`。后续取证应从已定位画刷接线核对实际条带生产者与提交参数，并对全空、仅索引顶点、四路混合、首尾退化及各路首错的调用轨迹与返回码作映射；本轮不验证执行结果，也不判缺实现。

本批止于普通绘制入口；预计算索引、容量与写入、顶点填充及分格不展开，不重计首包。组及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[ordinary-draw]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L330-L420
[ordinary-ifc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L692-L707
[candidate-builder]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L436-L451
[candidate-draw]: ../../../Code/WpfGfxShape/Core/Direct3D9ProductionVertexDraw.cs#L18-L78
[candidate-bind]: ../../../Code/WpfGfxShape/Core/GeneratedHardwareBitmapOperations.cs#L107-L125
[candidate-strip]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L237-L241

<a id="h75-buffer-reservation-review"></a>
## H75 普通缓冲的顶点空间预留与容量跨界

[组任务](checklist-004.md#h75-task) · [H75a 物理键](../../inventory/m08-device/files-002.md#L74) · [权威账](index.md#h75-buffer-reservation-local) · [串行索引](../../reviews/m01-av/index.md#m08-h75-buffer-reservation-next)。仅四个相邻普通顶点预留定义；索引写入、图元填充和预计算索引另属合同。

- [x] `HRESULT CHwTVertexBuffer<TVertex>::AddTriListVertices(UINT uDelta, TVertex **ppVertices, WORD *pwIndexStart)` — [H75a 242–280][reserve-indexed]。已有计数大于 `SHRT_MAX` 则返回 `WGXERR_INVALIDPARAMETER`，不提交；正常追加达到阈值时仍留在当前批，超过才调用 `FlushReset`。提交重置成功后，本次追加从计数和输出起始索引 0 开始；只做这一次交接，然后按所需容量预留。成功才登记新计数，写出 `WORD` 批内起始索引及首顶点地址。[直接调用边][reserve-add-vertex]传入 1，成功才填顶点，不计其定义。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::AddTriStripVertices(UINT uCount, TVertex **ppVertices)` — [H75a 289–322][reserve-strip]。按条带独立计数追加，无索引阈值或提交；仅在 `DBG` 且请求数不为 6 时先置诊断标志，即使其后预留失败也已置位。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::AddNonIndexedTriListVertices(UINT uCount, TVertex **ppVertices)` — [H75a 331–354][reserve-unindexed]。按非索引三角列表独立计数追加，无索引阈值、提交或三点整组检查；只返回首顶点地址，不返回索引。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::AddLineListVertices(UINT uCount, TVertex **ppVertices)` — [H75a 363–388][reserve-line]。按线列表独立计数追加，无索引阈值、提交或二点整组检查；输出同为首顶点地址。

**共同容量与寿命。** 顶点数组各自持有存储；只有所需计数大于容量才调用 `ReserveSpace`，传入追加量而非总量。[数组合同][reserve-array]将增长与逻辑计数分开；[增长实现][reserve-growth]可分配或重新分配，成功后更新存储地址与容量，故输出为借用地址，不转移所有权，也不承诺跨后续增长有效。四入口本身不填图元。`FlushReset` 经[首包](#h75-vertex-buffer-flush-review)的共同出口重置所有普通拓扑及索引计数（不释放其容量），所以先前批的地址和索引不得当作新批数据重用。容量失败在登记本次计数和写出参数之前返回，不清调用方输出；若已触发 flush，失败不会恢复旧批。flush 自身失败也会重置旧批，但不再尝试本次预留或写出。提交顺序只回链[已交付的图元分流](#h75-ordinary-draw-review)。

**C5 候选与待证。** 在候选 `Core` 按 `short.MaxValue` 和四路追加名核读 [Builder][reserve-candidate]、[Owner 转发][reserve-owner]及[既有位图调用点][reserve-bitmap]。候选普通索引入口消费顶点及索引 span，在超过 `short.MaxValue` 时于追加前抛 `ArgumentOutOfRangeException`，不在该入口提交重置；未跨界时内部用已有顶点数重定位索引，不交出可写地址或起始索引。候选条带直接追加；非索引三角和线列表的非分格路径追加输入，但可因不需要内部几何而不追加。它们是调用合同的局部对应，不是逐键等价。实际生产路径是否在调用上游拆批、失败怎样映射、旧批是否已提交以及非索引批是否保留，均 `NeedsEvidence`；后续应对照达到阈值、再追加一顶点、普通扩容和失败交接的批次、结果及输出可用性，不把静态差异判作缺实现或验收通过。

四定义均记 H75a；H75b 对应四声明、模板实例、数组助手、调用者与既有提交定义不另计。组及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[reserve-indexed]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L242-L280
[reserve-strip]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L289-L322
[reserve-unindexed]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L331-L354
[reserve-line]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L363-L388
[reserve-add-vertex]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1399-L1410
[reserve-array]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarray.h#L277-L292
[reserve-growth]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarrayimpl.cpp#L222-L316
[reserve-candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L172-L255
[reserve-owner]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexPipelineOwner.cs#L134-L140
[reserve-bitmap]: ../../../Code/WpfGfxShape/Core/GeneratedHardwareBitmapOperations.cs#L92-L100

<a id="h75-ordinary-vertex-write-review"></a>
## H75 普通顶点写入与批内索引交接

[组任务](checklist-004.md#h75-task) · [H75a 物理键](../../inventory/m08-device/files-002.md#L74) · [权威账](index.md#h75-ordinary-vertex-write-local) · [串行索引](../../reviews/m01-av/index.md#m08-h75-ordinary-vertex-write-next)。同批只覆盖六个写入与分流定义。它们共享 XY 与暂存于 `Diffuse` 的覆盖写入，以及按拓扑预留后填充的合同；最终格式扩展、预计算索引、扫描线／梯形生成及分格实现不纳入。

- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::AddVertex(const MilPoint2F &ptPosition, WORD *pIndex)` — [H75a 1388–1414][write-vertex]。断言无需外部几何且输入格式为 `MILVFAttrXY`。借[索引顶点预留](#h75-buffer-reservation-review)取得一顶点及当前批 `WORD` 索引；成功才填 `ptPt` 与 `Diffuse = FLOAT_ONE`（浮点 1 的位表示），其余字段留给后续扩展。预留失败时不填；索引只属于预留成功时所在批，跨批不继承。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::AddTriangle(DWORD i1, DWORD i2, DWORD i3)` — [H75a 1461–1509][write-triangle-dispatch]。断言无需外部几何。普通分支按原顺序转 `WORD` 后交索引写入；分格分支从当前索引顶点数组借地址和计数，断言三索引在当前批内，将 XY 取成三个覆盖均为 1 的 `PointXYA`，按原顺序交分格 sink，不走普通索引追加。分格内部仅回链 [H83](methods-h83-waffler.md#h83-triangle-waffler-package)；两支都传回调用失败。
- [x] `MIL_FORCEINLINE HRESULT CHwVertexBuffer::AddTriangle(WORD i1, WORD i2, WORD i3)` — [H75a 118–146][write-index-triplet]。`AddMultiple(3)` 成功才将三个索引按输入顺序写入，不重定位，也不在本键执行注释中的顶点计数检查；失败直接返回，不回滚先前已加入的顶点。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::AddTriangle(const PointXYA &v0, const PointXYA &v1, const PointXYA &v2)` — [H75a 155–185][write-point-triangle]。预留非索引列表三顶点，保持来点顺序；各写 XY 和 `a` 的 `DWORD` 位表示，而非数值转成最终颜色。`E_OUTOFMEMORY` 先走 `DebugBreak()`，预留失败不填。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::AddLine(const PointXYA &v0, const PointXYA &v1)` — [H75a 194–233][write-point-line]。断言水平；`v0.y < GetViewportTop() + 1` 时先将两端写入栈上暂存顶点，交下键，不占线列表；等于阈值或更低屏幕位置走二顶点线列表。每端保留 XY 与其各自覆盖位，预留或条带写入失败沿共同出口返回。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::AddLineAsTriangleStrip(const TVertex *pBegin, const TVertex *pEnd)` — [H75a 1714–1779][write-line-strip]。断言两端同 Y、同覆盖；先取两端 X、起点 Y 与覆盖，预留六顶点，失败不填。两 X 各减半像素，Y 上下各偏半像素；以 `TL, TL, BL, TR, BR, BR` 顺序写一像素高的四边形，六点均用起点覆盖。重复首尾供相邻条带以退化图元衔接；最终裁剪与提交只回链[图元分流](#h75-ordinary-draw-review)。

**C5 候选与待证。** 在候选 `Core` 定位了 [Builder 的普通列表入口][write-candidate]、[Owner 的索引转发][reserve-owner]、[已读的位图三角调用点][reserve-bitmap]和 [ComplexScan 六点条带][write-candidate-strip]。索引候选直接接收展开顶点与 `ushort` 索引 span，按追加前的顶点数重定位，不返回供下一调用使用的批内索引；输入索引检查在顶点加入后逐项执行，不能将其参数异常视为原先分次写入的 HRESULT 或原子提交等价。非分格三角和线入口将已展开顶点加入相应列表，可因不需要内部几何而略过；ComplexScan 基础及展开条带的六点顺序、坐标偏移、起点覆盖相符，但仅证明该候选路径的写形，不证明任意普通线调用都走同一视口分支。批内索引交接／跨批、覆盖到最终颜色、分格导向及首行替代在生产上的映射仍 `NeedsEvidence`。后续对照普通三角的索引与顺序、顶行阈值两侧的图元列表／条带和覆盖，以及容量失败时的批次状态；不把这些判据记为通过。

**去重。** 六键都在 H75a；H75b 声明、`GetTriListVertices` 借用助手、模板实例及已交付的预留／提交定义不另计。本批不填完整分母；组及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[write-vertex]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1388-L1414
[write-triangle-dispatch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1461-L1509
[write-index-triplet]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L118-L146
[write-point-triangle]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L155-L185
[write-point-line]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L194-L233
[write-line-strip]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1714-L1779
[write-candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L172-L256
[write-candidate-strip]: ../../../Code/WpfGfxShape/Core/Direct3D9ComplexScanBuilder.cs#L187-L249
