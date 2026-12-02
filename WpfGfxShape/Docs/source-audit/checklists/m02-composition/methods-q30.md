# M02-S2-Q30：预计算上下文

[组](checklist-002.md#q30-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L14) · [物理登记](../../inventory/m02-composition/files-002.md#L17) · [组账](../../reviews/m02-composition/q30-precompute.md) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q30。

F054 `core/uce/precompctx.cpp:1–1270`：16 个类外定义；F055 `precompctx.h:1–239`：8 个显式内联、h:94 六个 `DECLARE_METERHEAP_CLEAR` 运算符实例（`MemUtils.h:229–235`）。配对声明、共享模板、ScrollArea 布局与包含不重计。下列签名均属 `CPreComputeContext`，省略 SAL；位置为定义首行。F054 的 DBG==1 检查及 F055 的条件 friend 不另立键。候选比较边不计入原分母。

- [x] <a id="q30-b01"></a>B01 · F054:M002 `CPreComputeContext()` · 54。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b01)
- [x] B01 · F054:M003 `~CPreComputeContext()` · 61。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b01)
- [x] <a id="q30-b02"></a>B02 · F054:M001 `static HRESULT Create(CComposition* pDevice, CPreComputeContext** ppPreComputeContext)` · 24，独占。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b02)
- [x] <a id="q30-b03"></a>B03 · F054:M004 `HRESULT PreCompute(CMilVisual* pRoot, const CMilRectF* prcSurfaceBounds, UINT uNumInvalidTargetRegions, const MilRectF* rgInvalidTargetRegions, float allowedDirtyRegionOverhead, MilBitmapInterpolationMode::Enum defaultInterpolationMode, ScrollArea* pScrollArea, BOOL fDisableDirtyRegionOptimization)` · 74，独占；头声明末参默认 FALSE。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b03)
- [x] <a id="q30-b04"></a>B04 · F054:M005 `HRESULT PreSubgraph(BOOL* pfVisitChildren)` · 173，独占；DBG==1 / DBG。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b04)
- [x] <a id="q30-b05"></a>B05 · F054:M006 `HRESULT PostSubgraph()` · 336，独占；DBG==1。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b05)
- [x] <a id="q30-b06"></a>B06 · F054:M007 `HRESULT AddToDirtyRegion(CDirtyRegion2* pDirtyRegion, const CMilRectF* pBoundsLocalSpace)` · 510。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b06)
- [x] B06 · F054:M008 `void TransformBoundsToWorldAndClip(const CMilRectF* pBoundsLocalSpace, CRectF<CoordinateSpace::PageInPixels>* pBboxWorld)` · 530。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b06)
- [x] <a id="q30-b07"></a>B07 · F054:M009 `static HRESULT ConvertInnerToOuterBounds(CMilVisual* pNode)` · 558，独占。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b07)
- [x] <a id="q30-b08"></a>B08 · F054:M010 `HRESULT CollectAlphaMaskDirtyRegions(CDirtyRegion2* pDirtyRegion, CMilVisual* pNode, const CMilRectF* pNodeInnerBounds)` · 623，独占。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b08)
- [x] <a id="q30-b09"></a>B09 · F054:M011 `HRESULT PushBoundsAffectingProperties(CMilVisual* pNode)` · 676，独占。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b09)
- [x] <a id="q30-b10"></a>B10 · F054:M012 `void PopBoundsAffectingProperties(const CMilVisual* pNode)` · 757，独占。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b10)
- [x] <a id="q30-b11"></a>B11 · F054:M013 `HRESULT PushCache(CMilVisual* pNode)` · 794，独占。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b11)
- [x] <a id="q30-b12"></a>B12 · F054:M014 `HRESULT PopCache(CMilVisual* pNode)` · 825，独占。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b12)
- [x] <a id="q30-b13"></a>B13 · F054:M015 `HRESULT ScrollableAreaHandling(CMilVisual* pNode, CDirtyRegion2* pDirtyRegion, bool* pScrollOccurred)` · 1066，独占。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b13)
- [x] <a id="q30-b14"></a>B14 · F054:M016 `bool ScrollHandlingRequired(const CMilVisual* pNode)` · 1256。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b14)
- [x] B14 · F055:M009 `bool IsAcceleratedScrollEnabled() const` · h:133。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b14)
- [x] B14 · F055:M010 `bool ScrollHasCompleted() const` · h:134。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b14)
- [x] B14 · F055:M011 `bool ScrollHasBegun() const` · h:135。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b14)
- [x] <a id="q30-b15"></a>B15 · F055:M007 `const MilRectF* GetUninflatedDirtyRegions()` · h:102。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b15)
- [x] B15 · F055:M008 `UINT GetDirtyRegionCount() const` · h:108。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b15)
- [x] B15 · F055:M012 `bool EffectsInParentChain() const` · h:183。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b15)
- [x] B15 · F055:M013 `void PushEffect()` · h:188。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b15)
- [x] B15 · F055:M014 `void PopEffect()` · h:193。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b15)
- [x] <a id="q30-b16"></a>B16 · F055:M001 `inline void* __cdecl operator new(size_t cb)` · h:94。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b16)
- [x] B16 · F055:M002 `inline void* __cdecl operator new[](size_t cb)` · h:94。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b16)
- [x] B16 · F055:M003 `inline void __cdecl operator delete(void* pv)` · h:94。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b16)
- [x] B16 · F055:M004 `inline void __cdecl operator delete[](void* pv)` · h:94。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b16)
- [x] <a id="q30-b17"></a>B17 · F055:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:94。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b17)
- [x] B17 · F055:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:94。[证据](../../reviews/m02-composition/q30-precompute.md#q30-b17)

- [x] <a id="q30-s01"></a>S01 · F054 编译/计量与条件诊断支持。[证据](../../reviews/m02-composition/q30-precompute.md#q30-s01)
- [x] <a id="q30-s02"></a>S02 · F055 声明、ScrollArea/栈布局、计量与包含支持。[证据](../../reviews/m02-composition/q30-precompute.md#q30-s02)
- [x] <a id="q30-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q30-precompute.md#q30-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收：`mapping=NeedsEvidence / finding=NeedsEvidence`；四格 NotRun，Stage3GlobalLocked。
