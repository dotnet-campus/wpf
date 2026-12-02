# M02-S2-Q49：VisualCacheSet

[组](checklist-002.md#q49-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L33) · [物理登记](../../inventory/m02-composition/files-002.md#L51) · [组账](../../reviews/m02-composition/q49-visual-cache-set.md)。owner M02/E/Q49。

F088 `VisualCacheSet.cpp:1–914` 有 25 个类外定义；F089 `VisualCacheSet.h:1–180` 有 h:34 六个清零堆实例，无其他显式内联。下列签名均属 `CMilVisualCacheSet`，省略 SAL。DBG 析构诊断及 DBG_ANALYSIS 参数归所属定义；声明、共享宏、静态默认模式和 BrushCacheToken 字段不加键。Q47/Q48 定义只引用。

- [x] <a id="q49-b01"></a>B01 · F088:M001 `CMilVisualCacheSet(CComposition* pComposition, CMilVisual* pVisual)` · 27。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b01)
- [x] <a id="q49-b02"></a>B02 · F088:M006 `static HRESULT Create(CComposition* pComposition, CMilVisual* pVisual, CMilVisualCacheSet** ppCache)` · 137，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b02)
- [x] <a id="q49-b03"></a>B03 · F088:M002 `~CMilVisualCacheSet()` · 43，独占；DBG。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b03)
- [x] <a id="q49-b04"></a>B04 · F088:M003 `virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · 78。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b04)
- [x] B04 · F088:M004 `UINT GetCount() const` · 94。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b04)
- [x] B04 · F088:M005 `BOOL OnChanged(CMilSlaveResource* pSender, NotificationEventArgs::Flags e)` · 118。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b04)
- [x] B04 · F088:M007 `CMilBitmapCacheDuce* GetNodeCacheMode()` · 180。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b04)
- [x] <a id="q49-b05"></a>B05 · F088:M008 `HRESULT SetNodeCacheMode(CMilCacheModeDuce* pCacheMode)` · 202，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b05)
- [x] <a id="q49-b06"></a>B06 · F088:M009 `bool IsNodeCacheValid() const` · 274。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b06)
- [x] B06 · F088:M011 `float GetNodeCacheScaleInflation()` · 320。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b06)
- [x] B06 · F088:M013 `bool IsValid() const` · 367。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b06)
- [x] <a id="q49-b07"></a>B07 · F088:M010 `HRESULT GetNodeCacheRenderTargetBitmap(IMILRenderTargetBitmap** ppIRTB, IRenderTargetInternal* pDestRT DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · 296。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b07)
- [x] B07 · F088:M012 `HRESULT RenderNodeCache(CDrawingContext* pDC, IRenderTargetInternal* pDestRT, float opacity DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · 341。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b07)
- [x] <a id="q49-b08"></a>B08 · F088:M014 `void BeginPartialInvalidate(float allowedDirtyRegionOverhead, CDirtyRegion2** ppDirtyRegionsNoRef)` · 398。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b08)
- [x] <a id="q49-b09"></a>B09 · F088:M015 `HRESULT EndPartialInvalidate(const MilRectF* prcLocalBounds)` · 419，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b09)
- [x] <a id="q49-b10"></a>B10 · F088:M016 `HRESULT FullInvalidate(const MilRectF* prcLocalBounds)` · 469，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b10)
- [x] <a id="q49-b11"></a>B11 · F088:M017 `void NotifyDeviceLost()` · 505，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b11)
- [x] <a id="q49-b12"></a>B12 · F088:M018 `HRESULT Update(IRenderTargetInternal* pIRTInternal DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · 531，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b12)
- [x] <a id="q49-b13"></a>B13 · F088:M019 `HRESULT AddCache(CMilBitmapCacheDuce* pBitmapCacheMode)` · 571。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b13)
- [x] B13 · F088:M021 `bool RemoveCache(const CMilBitmapCacheDuce* pBitmapCacheMode)` · 679。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b13)
- [x] <a id="q49-b14"></a>B14 · F088:M020 `HRESULT AddCacheInternal(CMilBitmapCacheDuce* pBitmapCacheMode, UINT refCount)` · 588，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b14)
- [x] <a id="q49-b15"></a>B15 · F088:M022 `bool RemoveCacheInternal(const CMilBitmapCacheDuce* pBitmapCacheMode, UINT refCount)` · 697，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b15)
- [x] <a id="q49-b16"></a>B16 · F088:M023 `HRESULT GetBitmapSource(const CMilBitmapCacheDuce* pCacheMode, IRenderTargetInternal* pIRT, IWGXBitmapSource** const ppIBitmapSource)` · 766，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b16)
- [x] <a id="q49-b17"></a>B17 · F088:M024 `HRESULT GetRenderTargetBitmap(const CMilBitmapCacheDuce* pCacheMode, IMILRenderTargetBitmap** ppIRTB, IRenderTargetInternal* pDestRT DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · 832，独占。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b17)
- [x] <a id="q49-b18"></a>B18 · F088:M025 `BrushCacheToken* LookupCache(const CMilBitmapCacheDuce* pCacheModeForLookup)` · 899。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b18)
- [x] <a id="q49-b19"></a>B19 · F089:M001 `inline void* __cdecl operator new(size_t cb)` · h:34。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b19)
- [x] B19 · F089:M002 `inline void* __cdecl operator new[](size_t cb)` · h:34。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b19)
- [x] B19 · F089:M003 `inline void __cdecl operator delete(void* pv)` · h:34。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b19)
- [x] B19 · F089:M004 `inline void __cdecl operator delete[](void* pv)` · h:34。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b19)
- [x] <a id="q49-b20"></a>B20 · F089:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:34。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b20)
- [x] B20 · F089:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:34。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-b20)

- [x] <a id="q49-s01"></a>S01 · F088 PCH、计量、静态默认模式及分派。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-s01)
- [x] <a id="q49-s02"></a>S02 · F089 结构、声明、布局与寿命支持。[证据](../../reviews/m02-composition/q49-visual-cache-set.md#q49-s02)
- [x] <a id="q49-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q49-visual-cache-set.md#q49-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
