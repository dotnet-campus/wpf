# M02-S2-Q47：VisualCache

[组](checklist-002.md#q47-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L31) · [证据账](../../reviews/m02-composition/q47-visual-cache.md)。owner M02/E/Q47。

F084 `VisualCache.cpp:1–948` 有 19 个类外定义；F085 `VisualCache.h:1–160` 有三个内联与六个清零堆实例（30，`MemUtils.h:229–235`）。均为 `CMilVisualCache` 成员，省略 SAL。DBG_ANALYSIS_COMMA_PARAM 签名分支已列，配对声明、诊断数据及共享宏不重计。

- [x] <a id="q47-b01"></a>B01 · F084:M001 `CMilVisualCache(CComposition* pComposition, CMilVisual* pVisual)` · 36。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b01)
- [x] B01 · F084:M002 `~CMilVisualCache()` · 56。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b01)
- [x] <a id="q47-b02"></a>B02 · F084:M005 `static HRESULT Create(CComposition* pComposition, CMilVisual* pVisual, CMilVisualCache** ppCache)` · 110，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b02)
- [x] <a id="q47-b03"></a>B03 · F084:M003 `virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · 74。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b03)
- [x] B03 · F084:M004 `virtual BOOL OnChanged(CMilSlaveResource* pSender, NotificationEventArgs::Flags e)` · 91。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b03)
- [x] B03 · F085:M007 `CMilBitmapCacheDuce* GetCacheMode()` · h:40。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b03)
- [x] <a id="q47-b04"></a>B04 · F084:M007 `void SetCacheMode(CMilCacheModeDuce* pCacheMode)` · 174，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b04)
- [x] <a id="q47-b05"></a>B05 · F084:M006 `void ReleaseDeviceResources()` · 151。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b05)
- [x] B05 · F084:M013 `void NotifyDeviceLost()` · 407。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b05)
- [x] B05 · F084:M012 `bool IsValid() const` · 391。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b05)
- [x] <a id="q47-b06"></a>B06 · F084:M011 `void Invalidate(bool fFullInvalidate, const MilRectF* prcLocalBounds)` · 355，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b06)
- [x] <a id="q47-b07"></a>B07 · F084:M008 `float GetScaleInflation()` · 206。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b07)
- [x] B07 · F085:M008 `void GetLocalBounds(MilRectF* pBounds) const` · h:104。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b07)
- [x] <a id="q47-b08"></a>B08 · F084:M009 `HRESULT GetRealizationDimensions(IRenderTargetInternal* pIRTInternal, MilRectF* pBounds)` · 232，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b08)
- [x] <a id="q47-b09"></a>B09 · F084:M010 `void GetLocalToSurfaceTransform(CMILMatrix* pTransform)` · 329。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b09)
- [x] B09 · F085:M009 `inline bool HasRenderingModeChanged(DWORD parentType) const` · h:118。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b09)
- [x] <a id="q47-b10"></a>B10 · F084:M014 `HRESULT Update(IRenderTargetInternal* pIRTInternal, CDirtyRegion2* pDirtyRegion DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · 424，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b10)
- [x] <a id="q47-b11"></a>B11 · F084:M018 `HRESULT EnsureDisplaySet()` · 893，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b11)
- [x] <a id="q47-b12"></a>B12 · F084:M015 `HRESULT GetRenderTargetBitmap(IMILRenderTargetBitmap** ppIRTB, IRenderTargetInternal* pDestRT DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · 675，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b12)
- [x] <a id="q47-b13"></a>B13 · F084:M016 `HRESULT GetBitmapSource(IWGXBitmapSource** const ppIBitmapSource, IRenderTargetInternal* pDestRT DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · 771，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b13)
- [x] <a id="q47-b14"></a>B14 · F084:M017 `HRESULT Render(CDrawingContext* pDC, IRenderTargetInternal* pDestRT, float opacity DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · 810，独占。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b14)
- [x] <a id="q47-b15"></a>B15 · F084:M019 `static HRESULT DrawRectangleOverlay(CDrawingContext* pDC, const CMilRectF* renderBounds)` · 921。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b15)
- [x] <a id="q47-b16"></a>B16 · F085:M001 `inline void* __cdecl operator new(size_t cb)` · h:30。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b16)
- [x] B16 · F085:M002 `inline void* __cdecl operator new[](size_t cb)` · h:30。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b16)
- [x] B16 · F085:M003 `inline void __cdecl operator delete(void* pv)` · h:30。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b16)
- [x] B16 · F085:M004 `inline void __cdecl operator delete[](void* pv)` · h:30。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b16)
- [x] <a id="q47-b17"></a>B17 · F085:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:30。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b17)
- [x] B17 · F085:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:30。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-b17)

- [x] <a id="q47-s01"></a>S01 · F084 PCH、计量、诊断数据与图层/设备依赖。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-s01)
- [x] <a id="q47-s02"></a>S02 · F085 声明、布局、字段寿命与包含。[证据](../../reviews/m02-composition/q47-visual-cache.md#q47-s02)
- [x] <a id="q47-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q47-visual-cache.md#q47-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
