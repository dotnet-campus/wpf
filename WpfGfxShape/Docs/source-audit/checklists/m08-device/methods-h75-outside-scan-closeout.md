# H75 外部扫描区收尾

<a id="h75-outside-scan-closeout-review"></a>

[组任务](checklist-004.md#h75-task) · [权威账](index.md#h75-outside-scan-closeout-local) · [本包串行记录](../../reviews/m01-av/index.md#m08-h75-outside-scan-closeout-next)。只核外部边界启停、分层补形和末层封口；签名均属 `CHwTVertexBuffer<TVertex>::Builder`，模板定义及可执行内联各计一次。正式方法 ID 与完整分母未建立。

- [x] `void SetOutsideBounds(const CMILSurfaceRect *, bool)` — [H75a 1325–1347][set]。非空按值复制矩形，开启补形并保存内部几何选择；为空只关闭补形、恢复需要内部几何，不清存储的矩形或分层游标。不保存调用者指针。不得与分格同用是断言，不是 HRESULT 校验。
- [x] `bool HasOutsideBounds() const` — [H75b 965–968][has]。原样返回外部补形开关，不另检验矩形。基类纯虚声明不计。[管线消费][pipeline]在生成器返回 `WGXHR_EMPTYFILL` 时改为 `S_OK`，仅开关为真才继续刷新，允许空形状补满外框。
- [x] `bool NeedOutsideGeometry() const` — [H75b 1212–1215][need]。直接读开关，不修改状态。
- [x] `float OutsideLeft() const` — [H75b 1304][bounds]。按值转换矩形左边界供补形使用，不裁剪。
- [x] `float OutsideRight() const` — [H75b 1305][bounds]。按值转换矩形右边界供补形使用，不裁剪。
- [x] `float OutsideTop() const` — [H75b 1306][bounds]。按值转换矩形上边界，供尚未生成首层时计算缺口。
- [x] `float OutsideBottom() const` — [H75b 1307][bounds]。按值转换矩形下边界，供终止层坐标及终止判定使用。
- [x] `HRESULT PrepareStratum(float, float, bool, float = 0, float = 0)` — [H75b 1034–1051][prepare]。关停时直接 `S_OK`、不推进游标；开启才原样交接参数和结果。两个梯形边界默认值为零。
- [x] `HRESULT PrepareStratumSlow(float, float, bool, float, float)` — H75a [2261–2326][slow-start]、[2327–2378][slow-gap]、[2380–2419][slow-end]。区间次序及非终止层的底边不后退由断言约束。上下均等于外框底边时视为终止层，断言不是梯形；即使底边相同也进入换层。非终止、同底边时跳过下面的追加，仍执行状态更新。
- [x] `HRESULT EndBuildingOutside()` — [H75a 2432–2441][finish]。以 `(OutsideBottom(), OutsideBottom(), false)` 进入包内分流；关闭时不生成几何，开启时封最后的梯形层并补到外框底部。已有 [`EndBuilding`](methods-h75-format-expansion.md#h75-format-expansion-review) 只回链：先调用此入口，失败跳过扩展且不写输出。

**几何与顺序。** 构造器的初值为层顶 `FLT_MAX`、层底与最后梯形右界 `-FLT_MAX`（[初始化支持边][init]）。每次换层按下列次序追加零覆盖三角条带：

1. **封右边。** 旧层顶非 `FLT_MAX` 表示尚有梯形层，按 `max(外框右, 最后梯形右)` 写顶、底、重复底三点，不把伸出的梯形裁回外框。
2. **填层间缺口。** `新层顶 - 旧层底 > 0` 时按外框左右边界追加六点；矩形顶取旧层底，尚未出层则取外框顶。点序为左上、左上、左下、右上、右下、右下。空形状的终止层因此填整框；无正缺口不追加此块。
3. **开左边。** 新层为梯形才按 `min(外框左, 新梯形左)` 写顶、重复顶、底三点。所有追加结束后才记录新层上下边界，只有梯形更新最后右界；非梯形层顶回到 `FLT_MAX`。

**失败与清理。** 三次预留各经 `IFC`，第一处失败直接到 `Cleanup` 返回 HRESULT，后续块与最终游标更新不执行；之前成功写入的条带顶点不会回滚。已有[条带预留](methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review)返回借用位置，本包当场写入、不留地址；没有新引用、释放或补偿动作。已有[刷新出口](methods-h75-vertex-buffer-flush.md#h75-vertex-buffer-flush-review)在收尾失败时跳过绘制；无输出时重置普通缓冲计数并清借用登记，有输出时不在该出口重置。两者都不在此清理外部层游标；不能把 `Cleanup` 当作整次几何生成回滚。

**C5 候选与待证。** [设置][candidate-set]、[分层][candidate-prepare]和[结束构建][candidate-end]提供局部对照：3/6/3 点块顺序一致；候选先提交待处理条带和线再做外部收尾，并短路已结束构建。无外框且要求省略内部几何时，候选抛出参数异常，原生空指针分支恢复内部几何；候选将逆序层输入作为参数 HRESULT，追加使用 [EnsureMutable 与 AddRange][candidate-append]，不是原生逐块 HRESULT 预留。候选[重置][candidate-reset]会重置分层游标。读到[生产管线静态接线][candidate-production]及[所有者转发][candidate-owner]，不据此判有效配置绑定或行为等价。待证重点：空形状、同层再追加、伸出外框、末层无缺口、后续预留失败后的部分几何及调用方清理。

**去重与状态。** H75a 3 键，H75b 7 键；构造器在此仅作初值支持边，已有扩展入口、刷新、条带预留和外部调用方不重计；扫描线主体、梯形主体及其专用助手未交付。C5 生产绑定、配置、逐键等价与验收仍 `NeedsEvidence`；四格 `NotRun`，`Stage3=GlobalLocked`。正式门不动，续接只看串行索引。

[set]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1325-L1347
[has]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L965-L968
[need]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1212-L1215
[bounds]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1304-L1307
[prepare]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1034-L1051
[slow-start]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2261-L2326
[slow-gap]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2327-L2378
[slow-end]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2380-L2419
[finish]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2432-L2441
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L872-L879
[pipeline]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L112-L135
[candidate-set]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L90-L99
[candidate-prepare]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L108-L170
[candidate-end]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L328-L369
[candidate-append]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L237-L241
[candidate-reset]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L592-L620
[candidate-production]: ../../../Code/WpfGfxShape/Core/Direct3D9ProductionPipeline.cs#L157-L187
[candidate-owner]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexPipelineOwner.cs#L93-L113
