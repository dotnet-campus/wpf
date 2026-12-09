# H42／R／C7：窗口目标失效登记、清空与可用性判定

[物理账](../../inventory/m08-device/files-001.md#L67-L68) · [原队列](../../plans/m08-device/queue-001.md#L42) · [签名框](checklist-002.md#h42-invalidation-review) · [权威账](index.md#h42-invalidation-local) · [动态入口](../../reviews/m01-av/index.md#m08-h42-invalidation-next)

H42a＝[`hwdisplayrt.cpp`][cpp]，H42b＝[`hwdisplayrt.h`][h]。只审窗口目标的失效状态职责；继承实现、交换链资源与外层调用仅核直接接缝，不迁账。键取函数名行，H42b:156 是有函数体的内联定义，不是配对声明。

| 新增键／签名 | 完整定义／配对声明 | 有限静态合同 |
|---|---|---|
| H42a:513 `HRESULT CHwDisplayRenderTarget::InvalidateRect(CMILSurfaceRect const *)` | a:512–526／b:152–154 | 禁用渲染时返回 `S_OK`，不读矩形、不改变失效状态。启用时直接调用基类并返回其结果；不检查交换链或 `PresentRetainContents`，不把登记当成提交。 |
| H42b:156 `STDMETHOD(ClearInvalidatedRects)()` | b:156–160 | 不受渲染开关或链有效性门控；直接返回基类结果，不重写 HRESULT，不改变渲染开关或交换链。 |
| H42a:589 `bool CHwDisplayRenderTarget::IsValid() const` | a:588–593／b:184 | 先有链非空断言；返回表达式在禁用时短路为 `false`，启用时读取链的有效性。不以断言当运行时空链回退，不读脏区、不更新状态、不返回 HRESULT。 |

## 状态、失败和顺序

- **登记。** [`BaseSurfRT.h` 60–63][basesurf] 连接到 `CBaseRenderTarget`。[`BaseRT.cpp` 251–288][base] 对空矩形只置 `m_fHaveEmptyRegionsBeenInvalidated`，不清已有区域，也不调用 GDI；非空输入先更新临时矩形区域，再 `RGN_OR` 到累计区域，随后才按 `NULLREGION`／`COMPLEXREGION` 更新两项区域标志。任一受检查的 Win32 调用失败即在更新这两项标志前返回；源码无回滚，不能断言失败后区域数据原样保留。外层 [`desktoprt.cpp` 933–967][desktop] 可把未相交的空矩形作为有失效通知但无区域的信号，`IFC` 接收登记失败；H42 不自行裁剪或平移。
- **清空。** [`BaseRT.cpp` 292–306][base] 先清累计区域，再清临时区域，两步成功才把空／复杂／非空三项标志清为 `false`。第一步失败跳过第二步和标志复位；第二步失败时累计区域已清，但标志未复位；不宣称原子清空。登记与清空的 `IFCW32` 失败边见 [`instrumentationapi.h` 597–611、737–742][macros]：转换 `GetLastError()`，若转换仍为成功则使用 `WGXERR_WIN32ERROR`；不静态预测具体环境错误码。
- **调用方策略不同。** [既审 `Present` 合同](checklist-002.md#h42-present-caller)仅回链：公共清理尝试清空但忽略清空结果，原呈现结果不被替换。另一处是 [`hwhwndrt.cpp` 281–354][hwnd]：零尺寸先释放链后禁用渲染，不到清空点；非零路径在取得新链及后备缓冲后清空，`IFC` 失败直达 `Cleanup` 返回，不走 `SubCleanup1` 的开关更新，区别于建链／取缓冲的 `IFCSUB1` 失败路径。这里只核调用顺序和返回边，不扩审 H46 重设。
- **可用性独立。** 交换链类型派生自 `CD3DResource`（[`d3dswapchain.h` 28][swap]），普通链继承的 [`CD3DResource::IsValid` 357–361][resource] 只读 `m_fResourceValid`。因此启用且链有效才通过；“禁用时表达式短路”不表示前置断言被跳过，区域是否清空也不决定资源是否可用。不据此证明实际模式切换、资源回收或线程保护时机。

## 去重与待证

- [呈现底账](checklist-002.md#h42-present-caller) H42a `{360,537}` 和[生命周期底账](methods-h42-display-target-create.md) H42a `{41,153,184,228}` 只回链，不重审、不重计。仅新增 H42a `{513,589}`、H42b `{156}`；局部 known／原生静态 Reviewed 各 **6 → 9**（a 8、b 1）。基础类、宏、外组、配对声明不增账。
- 普通显式余键：H42a `{258,277,306,334,1079,1112,1149,1188,1222,1250,1284,1314}`；H42b 已定位普通显式余键为空。步进条件、COM 宏、自由函数、纯虚声明及 DBG 支持沿用前批处置，不算本批覆盖。后继只由动态入口登记；余键列表不是并行排程。
- C7 生产选路与实际绑定、DBG／步进有效配置、x86/x64 原生及托管绑定、实际 HRESULT／状态可见性与资源回收时机、候选等价仍待证。H42 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。仅文档静态审查，无运行验证。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.cpp
[h]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdisplayrt.h
[basesurf]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/targets/BaseSurfRT.h#L60-L63
[base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/targets/BaseRT.cpp#L251-L306
[desktop]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktoprt.cpp#L933-L967
[hwnd]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwhwndrt.cpp#L281-L354
[swap]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dswapchain.h#L28
[resource]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dresource.h#L357-L361
[macros]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L597-L742
