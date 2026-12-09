# M08 H57 D3D9Ex 专用状态交接

<a id="h57-ex-handoff-review"></a>

[唯一串行记录](../../reviews/m01-av/index.md#m08-h57-ex-handoff-next) · [组任务](checklist-003.md#h57-task) · [局部权威账](index.md#h57-ex-handoff-local) · [物理归属](../../inventory/m08-device/files-002.md#L38-L39)

- [x] `HRESULT CHwRenderStateManager::SetConvolutionMonoKernel(UINT width, UINT height)` · [H57b 508–511][handoff]（签名及完整内联定义，静态 Reviewed）。在持有有效 Ex 接口的正常路径上，原样传递宽和高，两组权重指针均传 `NULL`，直接返回设备的 `HRESULT`。本层不校验或归一化尺寸、不做同值短路，也不保存核参数、不更新或失效任何 H57 缓存槽。设备返回失败时同样原样返回，无重试、回退或本地回滚；不能据此断言设备失败前后内部状态相同。具体合法尺寸、空权重的设备语义及实际设备结果未验收。
- **接口取得与寿命（既有定义，仅回链）。** [构造][ctor] 将 Device9 和 Ex 指针置空；[Init 99–104][query] 对 Device9 `AddRef`，在同一接口上查询 `IID_IDirect3DDevice9Ex`，忽略查询返回值。查询成功取得的 Ex 引用单独持有；不支持 Ex 不会仅因此使初始化失败。[Create][create] 仅在 Init 成功后发布管理器，失败走清理；[析构][dtor] 分别释放 Device9 和 Ex。本入口无 Ex 空值检查、无非 Ex 替代路径；成功创建管理器并不证明 Ex 可用，调用前须已有有效的 Ex 接口且管理器仍存活。接口未取得的情形不等同于设备已接收调用并返回失败。
- **直接调用边。** [CD3DRenderState 的转发][wrapper] 原样传两个参数并返回结果，无额外前置检查。[包装初始化][wrapper-init] 将 Device9 交给 `Create` 并接收管理器；[包装析构][wrapper-dtor] 释放管理器。在 `src/Microsoft.DotNet.Wpf/src` 的同名文本定位中，未找到包装以上的生产调用点；AV 包装声明和 ShaderGen 桩不是调用证据。这不是不可达证明。实际生产调用、能力守卫、有效配置、候选逐键映射及运行验收仍待证。

**结转边界。** 对照此前十二片逐键账，只新增 H57b **1** 个原定义（同物理文件、限定名及参数类型，无重键）；H57a **0**。外层转发、生命周期、接口字段、桩与支持边不另计，不补 methodId。H57 保留 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；不动组子门、D、M08 或全局正式门。

[handoff]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L508-L511
[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L232-L235
[query]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L99-L104
[create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L43-L78
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L261-L265
[wrapper]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.h#L234-L240
[wrapper-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.cpp#L716-L748
[wrapper-dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.cpp#L626-L634
