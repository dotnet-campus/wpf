# Q14 / F025:4298–EOF：遍历、效果与渲染入口

[进度](q14-expansion-progress.md) · [索引](q14-definition-index.md)。唯一 owner M02/C/Q14。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。下表仅登记定点核对的定义首尾与完整签名（SAL 可回查原位），不是 Reviewed 或正式分母。表中成员均属 `CDrawingContext`；`static`/默认参数以头声明为准。

| F025 定义 | C++ 签名（省略 SAL） | F026 声明 |
| --- | --- | --- |
| 4298–4350 | `HRESULT Pop()` | 122，virtual |
| 4366–4435 | `HRESULT DrawVisualTree(CMilVisual *pRoot, MilColorF const *pClearColor, CMilRectF const &dirtyRect, bool fDrawingIntoVisualBrush)` | 268–273，默认 false |
| 4446–4522 | `HRESULT DrawCacheVisualTree(CMilVisual *pRoot, MilColorF const *pClearColor, CMilRectF const &dirtyRect, bool fDrawingIntoVisualBrush)` | 275–280，默认 true |
| 4530–4607 | `bool CanUseCacheAsEffectInput(CMilVisual const *pNode, CRectF<CoordinateSpace::LocalRendering> const *prcBoundsNotInflated)` | 483–486，参数名不同 |
| 4616–4726 | `HRESULT DrawEffect(CMilVisual const *pNode, CRectF<CoordinateSpace::LocalRendering> const *prcBounds)` | 488–491 |
| 4736–5089 | `HRESULT PreSubgraph(BOOL *pfVisitChildren)` | 418 |
| 5097–5199 | `HRESULT PostSubgraph()` | 419 |
| 5210–5219 | `HRESULT PushDummyLayer(CRectF<CoordinateSpace::LocalRendering> *pBounds)` | 512–514 |
| 5231–5254 | `HRESULT PopLayerIfDummy()` | 516 |
| 5265–5294 | `static void CheckEffectSupport(bool *pHasHardwareSupport, bool *pHasSoftwareSupport, bool requiresPS30)` | 476，参数名不同 |
| 5334–5441 | `HRESULT DetermineEffectCompositionMode(CMilEffectDuce *pEffect, EffectCompositionMode *pEffectCompositionMode)` | 478–481 |
| 5450–5481 | `HRESULT DrawRectangle(MilColorF const *pColor, MilPointAndSizeF const *pRect)` | 305–308，与 h:54–59 重载区分 |
| 5493–5546 | `HRESULT GetBrushRealizer(CMilSlaveResource *pBrush, const BrushContext *pBrushContext, CBrushRealizer **ppBrushRealizer)` | 234–238 |
| 5548–5585 | `static HRESULT GetBitmapSource(CMilSlaveResource *pImage, CMilRectF *prcSrc, IWGXBitmapSource **ppBitmapSource)` | 318–322 |
| 5594–5620 | `HRESULT ChangeRenderTarget(IRenderTargetInternal *pirtNew DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` | 360–363 |
| 5622–5627 | `VOID GetWorldTransform(CMILMatrix *pMatrix)` | 150 |
| 5629–5633 | `HRESULT GetState(CRenderState **ppRenderState)` | 228 |
| 5635–5651 | `VOID Get3DBrushContext(const CRectF<CoordinateSpace::BaseSampling> &rcBrushSizingBounds, const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::IdealSampling> *pmatWorldToIdealSampleSpace, BrushContext **ppBrushContext)` | 244–248 |
| 5660–5704 | `HRESULT PreCompute(CMilVisual *pRoot, const CMilRectF *prcSurfaceBounds, UINT uNumInvalidTargetRegions, MilRectF const *rgInvalidTargetRegions, float allowedDirtyRegionOverhead, BOOL fFullRender, ScrollArea *pScrollArea)` | 328–336 |
| 5720–5849 | `HRESULT Render3D(CMilVisual3D *pRootVisual3D, CMilCameraDuce *pCamera, const MilPointAndSizeD *pViewport, const CRectF<CoordinateSpace::LocalRendering> &rcBounds)` | 217–222 |
| 5855–5866 | `static VOID DbgReadControlFlags()` | 184；媒体控制是运行门 |
| 5887–6032 | `HRESULT Render(CMilVisual *pRoot, IMILRenderTarget *pIRenderTarget, MilColorF const *pClearColor, CMilRectF const &rcSurfaceBounds, BOOL fFullRender, UINT uNumInvalidTargetRegions, MilRectF const *rgInvalidTargetRegions, bool fCanAccelerateScroll, BOOL *pfNeedsFullPresent)` | 205–215 |
| 6046–6059 | `const MilRectF* GetUninflatedDirtyRegions()` | 202，SAL 返回数量关联 |
| 6067–6078 | `UINT GetDirtyRegionCount() const` | 203 |
| 6089–6112 | `HRESULT DrawRectangleOverlay(CMilRectF const *renderBounds)` | 465–467；6113–6117 为文件尾空白 |

前后定义之间的窗口均已实读至下一定义，未见新增文件级定义。已知条件分支：`Pop` 的 4341–4345 DBG/else，`ChangeRenderTarget` 的参数宏与 5607–5614 DBG_ANALYSIS，另见 `DrawEffect` 在 4708 条件实参宏；这些归原签名。`DbgReadControlFlags` 无本地编译门。使用既有 4294–4311、4326–4354、5589–5670、6040–6117 的实读证据，新增窗口覆盖表内其余首尾。未逐读方法内部，不把未见新增局部体视为无遗漏证明。

F025 后段的现有索引候选首尾已推进至 EOF。清单闭环还需用全文件非类名形态、局部类/匿名体及宏交叉排查，再做双向去重、支持项分类与有限分批。无正式登记计数、方法批或 Reviewed 净增；正式门未勾、四格 NotRun、Stage3GlobalLocked。
