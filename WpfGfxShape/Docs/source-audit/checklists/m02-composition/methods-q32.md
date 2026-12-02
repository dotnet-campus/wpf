# M02-S2-Q32：通用/打印渲染目标

[组](checklist-002.md#q32-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L16) · [物理登记](../../inventory/m02-composition/files-002.md#L21) · [组账](../../reviews/m02-composition/q32-print-target.md) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/D/Q32。

F058 `core/uce/printtarget.cpp:1–176` 六个类外定义；F059 `printtarget.h:1–69` 一个内联及 h:29 六个 `DECLARE_METERHEAP_CLEAR` 实例（`MemUtils.h:229–235`）。签名均属 `CSlaveGenericRenderTarget`，省略 SAL。F058:83 的 DBG_ANALYSIS 参数分支不单计；配对声明、共享模板及 Q35 基类不重计。

- [x] <a id="q32-b01"></a>B01 · F058:M001 `CSlaveGenericRenderTarget(CComposition* pComposition)` · 25–32。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b01)
- [x] B01 · F058:M002 `virtual ~CSlaveGenericRenderTarget()` · 38–41。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b01)
- [x] <a id="q32-b02"></a>B02 · F058:M005 `HRESULT ProcessCreate(CMilSlaveHandleTable* pHandleTable, const MILCMD_GENERICTARGET_CREATE* pCmd)` · 136–147，独占。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b02)
- [x] <a id="q32-b03"></a>B03 · F058:M003 `HRESULT Render(bool* pfPresentNeeded)` · 47–115，独占。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b03)
- [x] <a id="q32-b04"></a>B04 · F058:M004 `HRESULT Present()` · 125–128。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b04)
- [x] B04 · F058:M006 `HRESULT GetBaseRenderTargetInternal(IRenderTargetInternal** ppIRT)` · 157–174。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b04)
- [x] B04 · F059:M007 `bool IsOfType(MIL_RESOURCE_TYPE type) const` · h:36–39。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b04)
- [x] <a id="q32-b05"></a>B05 · F059:M001 `inline void* __cdecl operator new(size_t cb)` · h:29。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b05)
- [x] B05 · F059:M002 `inline void* __cdecl operator new[](size_t cb)` · h:29。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b05)
- [x] B05 · F059:M003 `inline void __cdecl operator delete(void* pv)` · h:29。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b05)
- [x] B05 · F059:M004 `inline void __cdecl operator delete[](void* pv)` · h:29。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b05)
- [x] <a id="q32-b06"></a>B06 · F059:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:29。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b06)
- [x] B06 · F059:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:29。[证据](../../reviews/m02-composition/q32-print-target.md#q32-b06)

- [x] <a id="q32-s01"></a>S01 · F058 编译、计量及绘制分派支持。[证据](../../reviews/m02-composition/q32-print-target.md#q32-s01)
- [x] <a id="q32-s02"></a>S02 · F059 布局、声明及堆/包含支持。[证据](../../reviews/m02-composition/q32-print-target.md#q32-s02)
- [x] <a id="q32-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q32-print-target.md#q32-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收；四格 NotRun，Stage3GlobalLocked。
