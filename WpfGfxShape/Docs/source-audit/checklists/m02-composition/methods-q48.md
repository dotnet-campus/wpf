# M02-S2-Q48：VisualCacheManager

[组](checklist-002.md#q48-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L32) · [物理登记](../../inventory/m02-composition/files-002.md#L49) · [组账](../../reviews/m02-composition/q48-visual-cache-manager.md)。owner M02/E/Q48。

F086 `VisualCacheManager.cpp:1–291` 九个类外定义；F087 `VisualCacheManager.h:1–75` 六个清零堆实例（h:30）。签名均属 `CVisualCacheManager`，省略 SAL。DBG_ANALYSIS 归所属定义，声明、共享模板和 Q47/Q49 调用不重计。

- [x] <a id="q48-b01"></a>B01 · F086:M001 `CVisualCacheManager(CComposition* pComposition, CMILFactory* pFactory)` · 26。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b01)
- [x] B01 · F086:M002 `virtual ~CVisualCacheManager()` · 42。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b01)
- [x] <a id="q48-b02"></a>B02 · F086:M003 `static HRESULT Create(CComposition* pComposition, CMILFactory* pFactory, CVisualCacheManager** ppVisualCacheManager)` · 58，独占。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b02)
- [x] <a id="q48-b03"></a>B03 · F086:M004 `HRESULT MarkCacheForUpdate(CMilVisualCacheSet* pCache)` · 89。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b03)
- [x] B03 · F086:M006 `HRESULT RegisterVisualCache(CMilVisualCacheSet* pVisualCaches)` · 178。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b03)
- [x] B03 · F086:M007 `bool UnregisterVisualCache(CMilVisualCacheSet* pVisualCaches)` · 201。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b03)
- [x] <a id="q48-b04"></a>B04 · F086:M005 `HRESULT UpdateCaches()` · 110，独占。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b04)
- [x] <a id="q48-b05"></a>B05 · F086:M008 `void NotifyDeviceLost()` · 221，独占。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b05)
- [x] <a id="q48-b06"></a>B06 · F086:M009 `HRESULT GetBaseRenderInterface(IRenderTargetInternal** ppIRT DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum* pdbgTargetCoordSpaceId))` · 240，独占。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b06)
- [x] <a id="q48-b07"></a>B07 · F087:M001 `inline void* __cdecl operator new(size_t cb)` · h:30。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b07)
- [x] B07 · F087:M002 `inline void* __cdecl operator new[](size_t cb)` · h:30。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b07)
- [x] B07 · F087:M003 `inline void __cdecl operator delete(void* pv)` · h:30。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b07)
- [x] B07 · F087:M004 `inline void __cdecl operator delete[](void* pv)` · h:30。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b07)
- [x] <a id="q48-b08"></a>B08 · F087:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:30。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b08)
- [x] B08 · F087:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:30。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-b08)

- [x] <a id="q48-s01"></a>S01 · F086 PCH、计量和调用边。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-s01)
- [x] <a id="q48-s02"></a>S02 · F087 声明、布局、弱引用和包含。[证据](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-s02)
- [x] <a id="q48-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q48-visual-cache-manager.md#q48-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
