# M08 H51 普通色源实现与设备状态提交

<a id="h51-pipeline-device-state-review"></a>

[组任务](checklist-002.md#h51-task) · [H51／P／C5](../../plans/m08-device/queue-001.md#L51) · [串行入口](../../reviews/m01-av/index.md#m08-h51-pipeline-device-state-next) · [权威账](index.md#h51-pipeline-device-state-local)。只核已组装管线的普通色源实现、状态提交顺序、首个失败与资源交接。

## 逐键证据

- [x] H51a:243 `HRESULT CHwPipeline::RealizeColorSources()`（[a:242–279][realize]／[b:339–343][base]）。按条目顺序，空槽跳过；`PrecomputedComponent`、`Constant`、`Programmatic` 在此不调用 `Realize`；仅 `Texture` 与 `Texture | Constant` 调用虚 `Realize()`。未识别类型走诊断后以 `WGXERR_INTERNALERROR` 退出；实现失败原样返回，不再处理后续条目，已实现资源不在此撤销。无条目或全跳过返回 `S_OK`。
- [x] H51a:414 `HRESULT CHwFFPipeline::SendDeviceStates(const CHwVertexBuffer *)`（[a:413–440][ff]／[b:419–421][ff-decl]）。按条目调用 `SendFFStageState`，再用 `m_dwFirstUnusedStage` 禁用该纹理阶段、提交顶点格式、调用 `SendRenderStates`。本实现无条件解引用 `pVB`，即使配对声明标为可选；不能把着色器 3D 的空缓冲合同套到固定功能。首个失败停止后续提交；不在此绘制或清理资源。
- [x] H51a:452 `HRESULT CHwFFPipeline::SendRenderStates()`（[a:451–463][ff-render]／[b:414][ff-decl]）。按 `SetAlphaBlendMode(m_pABM)` → `SetPixelShader(NULL)` → `SetVertexShader(NULL)` 提交；清空的是设备绑定，不是管线持有的包装。若清 PS 失败，不再清 VS；不撤销已提交的混合状态。
- [x] H51a:476 `HRESULT CHwFFPipeline::SendFFStageState(HwPipelineItem &)`（[a:475–526][ff-stage]／[b:415–417][ff-decl]）。非 `HBO_Nop` 时用操作和两个混合参数查[静态表][ff-table]；索引范围是断言，空表项经诊断返回 `E_NOTIMPL`，不送阶段操作或该条目色源状态，本体不做回退。有效表项先按 `dwStage` 设阶段操作，成功后才对非空色源按 `(dwStage, dwSampler)` 送状态。`HBO_Nop` 只跳过阶段操作，不跳过非空色源；无操作且无色源返回 `S_OK`。色源提交失败不回滚已设阶段操作。
- [x] H51a:695 `HRESULT CHwShaderPipeline::SendDeviceStates(const CHwVertexBuffer *)`（[a:694–735][shader]／[b:478–484][shader-decl]）。断言包装存在；按条目跳过空色源，非空先以 `(dwSampler, dwSampler)` 送设备状态，成功才向同一包装送 `SendShaderData`。2D 断言缓冲非空并提交顶点格式；3D 不读取该缓冲。再设混合，最后调用包装 `SetState(m_f2D)`；任何一步失败都不继续，不回滚已送状态，不归还包装引用。

## 同一状态链与资源边界

- [执行与清理](methods-h51-pipeline-execute.md#h51-pipeline-execute-review)只回链：首次提交由桥先实现色源、成功才派发；已有缓冲重放直接派发状态，成功才绘制，不重做实现。非 2D 着色器执行走桥、不在此绘制。首个失败沿 `IFC`／`RRETURN` 交回；上述五键没有 `AddRef`、`Release` 或资源回滚。管线条目、builder 与借用缓冲的归还／清槽仍由既审清理负责；设备解绑不等同于归还管线引用。
- [H75 顶点格式](h75-local-reconciliation.md#L75)与[包装绑定及下层状态](methods-pipeline-shader-consumer.md#pipeline-shader-consumer-review)仅交接：包装按 2D／3D 变换（起始寄存器 0）→ VS → PS → 默认纹理坐标索引，失败停止、不回滚。未据此推断下层缓存、设备引用语义或运行结果。

**结转边界。** 只新增 H51a `{243,414,452,476,695}`；H51b 配对声明、固定功能操作表、共享宏、H75 与包装／色源虚调用均不重计；局部 `E_NOTIMPL` 分支不新增 `NotImplemented`。不展开色源派生实现、设备实现、组装／重初始化、着色器代码生成。H51 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，有效配置、C5 生产绑定、候选映射及验收 `NeedsEvidence`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[realize]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L242-L279
[base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.h#L339-L343
[ff]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L413-L440
[ff-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.h#L413-L421
[ff-render]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L451-L463
[ff-stage]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L475-L526
[ff-table]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L314-L402
[shader]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L694-L735
[shader-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.h#L478-L484
