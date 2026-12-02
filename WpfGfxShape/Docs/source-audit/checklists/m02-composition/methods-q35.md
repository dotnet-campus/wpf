# M02-S2-Q35：渲染目标基类

[组](checklist-002.md#q35-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L19) · [物理登记](../../inventory/m02-composition/files-002.md#L27) · [组账](../../reviews/m02-composition/q35-render-target.md)。owner M02/D/Q35。

F064 `rendertarget.cpp:1–168` 六类外定义；F065 `RenderTarget.h:1–151` 十个显式内联和 h:28 六个清零堆实例（`MemUtils.h:229–235`）。下列成员均属 `CRenderTarget`，省略 SAL；无本地条件定义，共享诊断宏、纯虚声明、Q24/Q32 覆盖不重计。

- [x] <a id="q35-b01"></a>B01 · F064:M001 `CRenderTarget(CComposition* pComposition)` · 24–32。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b01)
- [x] B01 · F064:M002 `virtual ~CRenderTarget()` · 38–45。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b01)
- [x] <a id="q35-b02"></a>B02 · F064:M003 `HRESULT Initialize(CComposition* pComposition)` · 55–72。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b02)
- [x] B02 · F064:M004 `void ReleaseDrawingContext()` · 78–85。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b02)
- [x] <a id="q35-b03"></a>B03 · F064:M005 `HRESULT GetDrawingContext(CDrawingContext** pDrawingContext, bool allowCreation = true)` · 92–131，独占。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b03)
- [x] <a id="q35-b04"></a>B04 · F064:M006 `virtual HRESULT ProcessSetRoot(CMilSlaveHandleTable* pHandleTable, const MILCMD_TARGET_SETROOT* pctx)` · 138–167，独占。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b04)
- [x] <a id="q35-b05"></a>B05 · F065:M007 `virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · h:44–47。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b05)
- [x] B05 · F065:M008 `virtual HRESULT Render(bool* pfNeedsPresent)` · h:49–55。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b05)
- [x] B05 · F065:M009 `virtual HRESULT Present()` · h:57–61。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b05)
- [x] <a id="q35-b06"></a>B06 · F065:M010 `inline virtual HRESULT NotifyDisplaySetChange(bool, int, int)` · h:63–66。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b06)
- [x] B06 · F065:M011 `inline virtual BOOL PostDisplayAvailabilityMessage(int)` · h:68–71。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b06)
- [x] B06 · F065:M012 `virtual HRESULT UpdateRenderTargetFlags()` · h:73–76。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b06)
- [x] <a id="q35-b07"></a>B07 · F065:M013 `virtual HRESULT ProcessSetClearColor(CMilSlaveHandleTable* pHandleTable, const MILCMD_TARGET_SETCLEARCOLOR* pCmd)` · h:96–102。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b07)
- [x] B07 · F065:M014 `virtual HRESULT ProcessInvalidate(CMilSlaveHandleTable* pHandleTable, const MILCMD_TARGET_INVALIDATE* pCmd, LPCVOID pPayload, UINT cbPayload)` · h:104–112。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b07)
- [x] B07 · F065:M015 `virtual HRESULT ProcessSetFlags(CMilSlaveHandleTable* pHandleTable, const MILCMD_TARGET_SETFLAGS* pCmd)` · h:114–120。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b07)
- [x] B07 · F065:M016 `virtual HRESULT ProcessUpdateWindowSettings(CMilSlaveHandleTable* pHandleTable, const MILCMD_TARGET_UPDATEWINDOWSETTINGS* pCmd)` · h:122–128。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b07)
- [x] <a id="q35-b08"></a>B08 · F065:M001 `inline void* __cdecl operator new(size_t cb)` · h:28。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b08)
- [x] B08 · F065:M002 `inline void* __cdecl operator new[](size_t cb)` · h:28。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b08)
- [x] B08 · F065:M003 `inline void __cdecl operator delete(void* pv)` · h:28。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b08)
- [x] B08 · F065:M004 `inline void __cdecl operator delete[](void* pv)` · h:28。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b08)
- [x] <a id="q35-b09"></a>B09 · F065:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:28。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b09)
- [x] B09 · F065:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:28。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b09)

- [x] <a id="q35-s01"></a>S01 · F064 编译、计量与绘制上下文/根分派支持。[证据](../../reviews/m02-composition/q35-render-target.md#q35-s01)
- [x] <a id="q35-s02"></a>S02 · F065 头部布局、纯虚声明及堆/包含支持。[证据](../../reviews/m02-composition/q35-render-target.md#q35-s02)
- [x] <a id="q35-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q35-render-target.md#q35-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
