# M08 H51 普通硬件管线执行、几何提交与清理

<a id="h51-pipeline-execute-review"></a>

[组任务](checklist-002.md#h51-task) · [H51a/H51b](../../inventory/m08-device/files-002.md#L27-L28) · [P/C5](../../plans/m08-device/queue-001.md#L51) · [权威账](index.md#h51-pipeline-execute-local)。只核已组装管线到一次执行及其清理交接，不核组装、设备状态实现或跨组构件。

## 派发与提交

- [x] H51a:85 `HRESULT CHwPipeline::Execute()`（[a:84–136][execute]／b:310–311）。入口断言有 builder 或缓冲且有生成器；断言不是 HRESULT 校验。

| 路径 | 提交顺序与出口 |
| --- | --- |
| 已有 `m_pVB` | 先虚派发 `SendDeviceStates(m_pVB)`，再 `DrawPrimitive(m_pDevice)`；不重建几何，不直接重新实现色源，不清该缓冲指针。 |
| 无 `m_pVB` | `BeginBuilding()` → `SendGeometry(m_pVBB)` → 按条件 `FlushTryGetVertexBuffer(&m_pVB)`。几何生成可以触发中途 flush；末尾 flush 不是唯一提交点。末尾 flush 成功后才删除 builder 并清空 `m_pVBB`；缓冲若未写回仍为空。 |
| `SendGeometry` 返回 `WGXHR_EMPTYFILL` | 这是成功码；本层将其改为 `S_OK`。不需要外部补形时直接退出，不做末尾 flush、保留 builder；需要补形时继续 flush，其结果决定返回。这个出口不撤销此前已完成的工作。 |
| `IFC` 失败 | 按调用顺序跳到 `Cleanup`，经 `RRETURN` 返回当前 `hr`，不会执行后续步骤；该标签不释放引用、重置 builder 或回滚设备状态。末尾 flush 失败跳过本层的 builder 删除，即使下层已经写回缓冲指针。 |

- [x] H51a:291 `HRESULT CHwPipeline::RealizeColorSourcesAndSendState(const CHwVertexBuffer *)`（[a:290–303][prepare]／b:316–320）。提交侧轻量桥：先实现色源，成功才以原缓冲指针虚派发状态；首个失败即返回，不增持引用。重放路径只调用状态派发，不经过此桥。
- [x] H51a:837 `HRESULT CHwShaderPipeline::Execute()`（[a:836–852][dispatch]／b:476）。轻量分路：2D 限定调用基类 `Execute`；非 2D 只调用上述桥，不在此生成或提交几何。两路均转交结果。固定功能类继承基类 `Execute`（[b:391–422][ff-decl]）。

**几何与返回直接边（不重计）。** [H75 构建、flush 与普通缓冲提交](methods-h75-vertex-buffer-flush.md#h75-vertex-buffer-flush-review)：首个需要的 flush 先经上述桥送状态，成功才清无引用管线指针，随后结束构建并提交几何。输出式 flush 仅在自本轮 `BeginBuilding` 未发生重置式 flush 时写回设备管理的缓冲，不增持引用，且写回不以 HRESULT 成功为条件；不能将非空输出当成提交或重放成功。`HasOutsideBounds` 只转交[外部补形开关](methods-h75-outside-scan-closeout.md)。[共享宏][ifc]写入实际 HRESULT，失败跳转；[RRETURN][rreturn]检查后返回原值。固定功能 3D 的[生成器][3d-gg]不发几何但返回 `S_OK`，不等于 `WGXHR_EMPTYFILL`；实际网格提交留给[调用侧 renderer][ff-call]。

## 同次清理与引用

- [x] H51a:151 `void CHwPipeline::ReleaseExpensiveResources()`（[a:150–173][release]／b:313–314）。逐条归还色源引用并清槽，将条目计数置零；有 builder 才删除并清空；生成器由调用者控制、缓冲由设备抽象控制，均只清借用指针。它不释放派生 shader 包装，也不恢复设备状态。清理后再次进入初始化，而非直接重放。
- [x] H51a:58 `CHwPipeline::~CHwPipeline()`（[a:58–67][destruct]／b:308）。最终归还剩余条目的色源引用并删除 builder，不处置借用的生成器或缓冲；若已显式清理，则计数为零且 builder 为空。[派生析构归还 shader 包装](methods-pipeline-shader-consumer.md#pipeline-shader-consumer-review)仅回链，区别于清色源和设备解绑。

**调用侧只取清理边。** [2D 填充调用][2d-call]在初始化、执行的共同出口显式清理；[固定功能 3D][ff-call]与[着色器 3D][shader-call]在正常 pass 后清理，共同出口再清理；首个失败跳到共同出口。`Execute` 本身不调用显式清理，调用侧清理不覆盖已取得的 HRESULT。

**结转边界。** 只新增 H51a `{58,85,151,291,837}` 五个原定义键，H51b 仅配对声明与派发旁证，计 0。H75、调用侧、派生 shader 所有权与既审状态消费不重计。构造、组装/重初始化、具体色源实现与状态提交、条件支持留后；正式分母 `Unknown / MethodInventoryIncomplete`，C5 有效配置、生产绑定、候选映射与验收 `NeedsEvidence`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[execute]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L84-L136
[prepare]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L290-L303
[dispatch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L836-L852
[ff-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.h#L391-L422
[ifc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L695-L707
[rreturn]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L304-L312
[3d-gg]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw3dgeometrystreambuffer.cpp#L1401-L1410
[ff-call]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwshader.cpp#L260-L290
[release]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L150-L173
[destruct]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L58-L67
[2d-call]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L956-L977
[shader-call]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwshader.cpp#L157-L185
