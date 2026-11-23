# Q14：生命周期与基础状态

[总清单](methods-q14.md) · [前段定义证据](../../reviews/m02-composition/q14-expansion-progress.md)。审查状态以各签名及报告为准。所属类 `CDrawingContext`，原生路径见总清单。SAL 原样见定义/声明；单项批只领一签名。条件或声明信息不另计定义。

<a id="drawing-context-constructor-next"></a>

| 批次 | 独立签名 | 定义；条件/配对 |
| --- | --- | --- |
| B01 独占 | [x] **M02-F025-M001** `CDrawingContext(CComposition * const pComposition)` · [review](../../reviews/m02-composition/M02-F025-M001.md) | cpp:51–84，h:178–180；WHEN_DBG_ANALYSIS:72 |
| <a id="drawing-context-initialize-next"></a>B02 独占 | [x] **M02-F025-M002** `HRESULT Initialize()` · [review](../../reviews/m02-composition/M02-F025-M002.md) | cpp:90–135，h:181 |
| <a id="drawing-context-uninitialize-next"></a>B03 独占 | [x] **M02-F025-M003** `VOID Uninitialize()` · [review](../../reviews/m02-composition/M02-F025-M003.md) | cpp:140–150，h:182 |
| <a id="drawing-context-factory-next"></a>B04 独占 | [x] **M02-F025-M009** `static HRESULT Create(CComposition *pDevice, CDrawingContext **ppDrawingContext)` · [review](../../reviews/m02-composition/M02-F025-M009.md) | cpp:356–380，h:191–194 |
| <a id="drawing-context-destructor-next"></a>B05 独占 | [x] **M02-F025-M010** `virtual ~CDrawingContext()` · [review](../../reviews/m02-composition/M02-F025-M010.md) | cpp:386–397，h:187 |
| <a id="drawing-context-release-layers-next"></a>B06 独占 | [x] **M02-F025-M011** `VOID ReleaseLayers()` · [review](../../reviews/m02-composition/M02-F025-M011.md) | cpp:408–423，h:365；条件实参 416 |
| <a id="drawing-context-begin-frame-next"></a>B07 独占 | [x] **M02-F025-M004** `HRESULT BeginFrame(IMILRenderTarget *pIRenderTarget DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · [review](../../reviews/m02-composition/M02-F025-M004.md) | cpp:156–197，h:259–262；DBG:185–192，条件实参 171 |
| <a id="drawing-context-end-frame-next"></a>B08 独占 | [x] **M02-F025-M005** `VOID EndFrame(bool fNestedDrawingContext = false)` · [review](../../reviews/m02-composition/M02-F025-M005.md) | cpp:203–240，h:264；NEVER:206–216，默认仅声明 |
| <a id="drawing-context-current-visual-next"></a>B09 | [x] **M02-F025-M006** `CMilVisual* GetCurrentVisual() const` · [review](../../reviews/m02-composition/M02-F025-M006.md) | cpp:247–252，h:266 |
| <a id="drawing-context-begin-3d-next"></a>B10 独占 | [x] **M02-F025-M007** `HRESULT Begin3D(const CRectF<CoordinateSpace::LocalRendering> &rcViewportRect, const CRectF<CoordinateSpace::LocalRendering> &rcBoundsNode)` · [review](../../reviews/m02-composition/M02-F025-M007.md) | cpp:273–325，h:458–461（参数名不同） |
| <a id="drawing-context-end-3d-next"></a>B11 | [x] **M02-F025-M008** `HRESULT End3D()` · [review](../../reviews/m02-composition/M02-F025-M008.md) | cpp:338–350，h:463 |
| <a id="drawing-context-apply-state-next"></a>B12 独占 | [x] **M02-F025-M012** `virtual void ApplyRenderState()` · [review](../../reviews/m02-composition/M02-F025-M012.md) | cpp:441–540，h:147；DBG_ANALYSIS:460–515 |
| <a id="drawing-context-clip-bounds-next"></a>B13 | [x] **M02-F025-M013** `void GetClipBoundsWorld(CRectF<CoordinateSpace::PageInPixels> *pClipBounds)` · [review](../../reviews/m02-composition/M02-F025-M013.md) | cpp:550–556，h:338 |
| <a id="drawing-context-temporary-transform-next"></a>B14 | [x] **M02-F025-M014** `VOID TemporarilySetWorldTransform(const CMatrix<CoordinateSpace::LocalRendering,CoordinateSpace::PageInPixels> &matTempWorld)` · [review](../../reviews/m02-composition/M02-F025-M014.md) | cpp:567–580，h:367；DBG_ANALYSIS:573–578 |
| <a id="drawing-context-allocation-next"></a>B15 常规分配 | [x] **M02-F026-M001** `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · [review](../../reviews/m02-composition/M02-F026-M001-M004.md) | h:186，MemUtils.h:230 |
| B15 | [x] **M02-F026-M002** `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · [review](../../reviews/m02-composition/M02-F026-M001-M004.md) | h:186，MemUtils.h:231 |
| B15 | [x] **M02-F026-M003** `inline void __cdecl operator delete(void *pv)` · [review](../../reviews/m02-composition/M02-F026-M001-M004.md) | h:186，MemUtils.h:232 |
| B15 | [x] **M02-F026-M004** `inline void __cdecl operator delete[](void *pv)` · [review](../../reviews/m02-composition/M02-F026-M001-M004.md) | h:186，MemUtils.h:233 |
| <a id="drawing-context-placement-next"></a>B16 定位分配 | [x] **M02-F026-M005** `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · [review](../../reviews/m02-composition/M02-F026-M005-M006.md) | h:186，MemUtils.h:234 |
| B16 | [x] **M02-F026-M006** `inline void __cdecl operator delete(void *pv, void*)` · [review](../../reviews/m02-composition/M02-F026-M005-M006.md) | h:186，MemUtils.h:235 |
| <a id="drawing-context-is-of-type-next"></a>B17 | [x] **M02-F026-M007** `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · [review](../../reviews/m02-composition/M02-F026-M007.md) | h:197–200 |
| <a id="drawing-context-is-bounding-next"></a>B18 | [x] **M02-F026-M008** `override BOOL IsBounding()` · [review](../../reviews/m02-composition/M02-F026-M008.md) | h:253–256 |
| <a id="drawing-context-invalidate-clip-next"></a>B19 | [x] **M02-F026-M009** `VOID InvalidateClipRealization()` · [review](../../reviews/m02-composition/M02-F026-M009.md) | h:340–345 |
| <a id="drawing-context-invalidate-transform-next"></a>B20 | [x] **M02-F026-M010** `VOID InvalidateTransformRealization()` · [review](../../reviews/m02-composition/M02-F026-M010.md) | h:347–352 |
| <a id="drawing-context-content-bounder-next"></a>B21 | [x] **M02-F026-M011** `CContentBounder* GetContentBounder()` · [review](../../reviews/m02-composition/M02-F026-M011.md) | h:375–378 |
| <a id="drawing-context-dpi-provider-next"></a>B22 | [x] **M02-F026-M012** `inline void UpdateDpiProvider(IDpiProvider* pDpiProvider)` · [review](../../reviews/m02-composition/M02-F026-M012.md) | h:380–383 |
| <a id="drawing-context-rendered-regions-next"></a>B23 | [x] **M02-F026-M013** `const CMilRectF* GetRenderedRegions(UINT *renderedRegionCount) const` · [review](../../reviews/m02-composition/M02-F026-M013.md) | h:390–396；SAL 返回数量关联 |
| <a id="drawing-context-default-aa-next"></a>B24 | [x] **M02-F026-M014** `virtual MilAntiAliasMode::Enum GetDefaultAntiAliasMode()` · [review](../../reviews/m02-composition/M02-F026-M014.md) | h:452–455 |
