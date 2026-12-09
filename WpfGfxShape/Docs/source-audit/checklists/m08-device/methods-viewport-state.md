# M08 H57 普通视口提交与请求缓存读回

<a id="viewport-state-review"></a>

[唯一串行交付记录](../../reviews/m01-av/index.md#m08-viewport-state-next) · [H57 组任务](checklist-003.md#h57-task) · [H57a／H57b](../../inventory/m08-device/files-002.md#L38-L39) · [权威账](index.md#viewport-state-local)。仅核正常有界输入、设备返回和请求缓存。下列是 `CHwRenderStateManager` 的完整原定义，未见定义级条件分支。

- [x] `HRESULT SetViewport(const MilPointAndSizeL *)` · [H57a 1391–1415](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1391-L1415)：必填输入；将请求的 X、Y、Width、Height 直接填入 `D3DVIEWPORT9`，固定 `MinZ=0.0f`、`MaxZ=1.0f`。不比较旧值，每次调用设备的 `SetViewport`。正常成功及 `IFC` 转入的失败路径都经过 `Cleanup`，按值将请求写入 `m_rcViewport`，再以 `RRETURN(hr)` 返回；不吞提交失败，不保留旧缓存或回滚设备，也不保留输入指针。[H57b 533–535](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L533-L535) 只配声明。
- [x] `MilPointAndSizeL GetViewport() const` · [H57b 537–538](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L537-L538)：按值返回 `m_rcViewport`，不查询设备、不检查上次提交结果，也不读取逻辑裁剪。它反映最后写入的请求，而不是设备已接受该视口的证明。

**只回链直接边。** [设备包装 454–464](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.h#L454-L464) 原样转发；[顶点缓冲构建读端 1366–1372](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1366-L1372) 假定视口已设置且构建结果不换视口使用，只取读回的 Y 作 `m_iViewportTop`。[H02 B08](checklist-001.md#h02-b08) 普通目标绑定显式提交全目标视口，效果入口不显式同步；[H02 B10](checklist-001.md#h02-b10) 无硬件 scissor 时先提交视口、成功才进入矩阵更新，逻辑裁剪的记账另有成功条件。既有[裁剪](methods-scissor-clip-state.md#scissor-clip-state-review)／[变换](methods-transform-state.md#transform-state-review)不重审。

**计数与停止点。** 按物理文件＋限定名＋参数类型及 `const` 去重，只计 H57a **1**、H57b **1**，与既有六片无重键；H02 对这两条的引用、配对声明、包装和消费边均不计。沿用 B08／B10 已记候选边，不认定逐键映射；生产绑定、设备实际状态、候选等价及运行验收仍待证。未审渲染目标、变换或绘制余项，不补造 methodId 或完整方法分母。
