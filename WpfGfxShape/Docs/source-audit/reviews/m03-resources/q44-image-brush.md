# M03/B/Q44 · ImageBrush 类组账

[物理 F084/F085](../../inventory/m03-resources/files-002.md#L21) · [队列](../../plans/m03-resources/queue-002.md#L15) · [组任务](../../checklists/m03-resources/checklist-003.md#q44-expansion)。实现核至 F084:801，头核至 F085:232。以下签名均属 `CMilImageBrushDuce`；保留 C++ 类型，省略 SAL 注解，实际注解以所引定义行为准。

## F084 · 状态、内容与 DPI

- [x] M001 `~CMilImageBrushDuce()`（39–42）：生成解绑，不重计其本体。
- [x] M002 `HRESULT GetBrushRealizationInternal(const BrushContext *pBrushContext, CMILBrush **ppBrushRealizationNoRef)`（55–89）：委派 TileBrush，成功且非中间面才缓存 sizing bounds；DBG 其他路径清缓存边界；透传 HRESULT。
- [x] M003 `void FreeRealizationResources()`（102 起）：仅标作中间实现时委派释放，不清普通实现。
- [x] M004 `HRESULT DoesContainContent(BOOL *pfHasContent) const`（126 起）：置 false，源非空且 HasContent 才 true；固定 S_OK。
- [x] M005 `HRESULT GetTilePropertyResources(double *pOpacity, CMilSlaveDouble **ppOpacityAnimation, CMilTransformDuce **ppTransformResource, CMilTransformDuce **ppRelativeTransformResource, MilBrushMappingMode::Enum *pViewportUnits, MilBrushMappingMode::Enum *pViewboxUnits, MilPointAndSizeD *pViewport, CMilSlaveRect **ppViewportAnimations, MilPointAndSizeD *pViewbox, CMilSlaveRect **ppViewboxAnimations, MilStretch::Enum *pStretch, MilTileMode::Enum *pTileMode, MilHorizontalAlignment::Enum *pAlignmentX, MilVerticalAlignment::Enum *pAlignmentY, double *pCacheInvalidationThresholdMinimum, double *pCacheInvalidationThresholdMaximum) const`（153–207）：复制基值及借用指针，固定 S_OK；不求动画现值。
- [x] M006 `HRESULT GetContentToViewboxScale(REAL *pScaleX, REAL *pScaleY) const`（219–277）：分辨率失败传错，不写比例；收窄到 float 后负值/近零轴按 96，输出各轴 96/DPI。非有限输入另待证。
- [x] M007 `HRESULT GetContentBounds(const BrushContext *pBrushContext, CMilRectF *pContentBounds)`（289–321）：取源 bounds 后取 DPI 比例，只缩放 right/bottom；第二步失败不回滚原输出。DBG 要求已判内容。

## F084 · 直接平铺、裁剪与中间面

- [x] M008 `HRESULT NeedsIntermediateSurfaceRealization(const BrushContext *pBrushContext, const CMILMatrix *pContentToViewport, const CMILMatrix *pmatViewportToWorld, const MilPointAndSizeD *pViewport, MilTileMode::Enum tileMode, BOOL *pfNeedsIntermediateSurfaceRealization, BOOL *pfBrushIsEmpty)`（335–440）：双输出先 false；无位图时按能否中间绘制分流到中间面或空；有位图仅在 tiling 且变换边界不近似时要中间面；释放局部位图，透传失败。
- [x] M009 `HRESULT SourceClipApproximatesContentBounds(const CMilRectF *prcViewport, IWGXBitmapSource *pImageSource, const CMILMatrix *pmatWorldToSampleSpace, const CMILMatrix *pContentToViewport, const CMILMatrix *pmatViewportToWorld, CMilRectF *prcContentBoundsViewportSpace, BOOL *pfSourceClipApproximatesContentBounds) const`（468 起）：取源边界，映到 viewport，用 viewport→world→sample 及 `INSIGNIFICANT_PIXEL_COVERAGE_SRGB/2` 作近似。失败不承诺判定输出。
- [x] M010 `HRESULT GetBaseTile(const CMILMatrix *pmatWorldToSampleSpace, const CMILMatrix *pContentToViewport, const CMILMatrix *pmatViewportToWorld, const MilPointAndSizeD *pViewport, MilTileMode::Enum tileMode, IWGXBitmapSource **ppBaseTile, CMILMatrix *pmatBaseTileToXSpace, BOOL *pfTileIsEmpty, BOOL *pfUseSourceClip, BOOL *pfSourceClipIsEntireSource, CParallelogram *pSourceClipXSpace, XSpaceDefinition *pXSpaceDefinition)`（555 起）：初始空且无 clip，取位图后用 WorldSpace，None 才计算 clip。成功记录动态源的中间寿命处理；clip 失败可能已写位图输出，本层不释放，待核调用方余额。
- [x] M011 `HRESULT CalculateSourceClip(IWGXBitmapSource *pImageSource, const CMILMatrix *pmatWorldToSampleSpace, const CMILMatrix *pContentToViewport, const CMILMatrix *pmatViewportToWorld, const MilPointAndSizeD *pViewport, CParallelogram *pSourceClipWorldSpace, BOOL *pfSourceClipIsEntireSource) const`（684 起）：先作近似全源判断，再做 viewport/content 相交，转换平行四边形并映到 world；近似标志不是严格相等。
- [x] M012 `HRESULT DrawIntoBaseTile(const BrushContext *pBrushContext, CMilRectF *prcSurfaceBounds, CDrawingContext *pDrawingContext)`（766 起）：应用状态，按 tile wrap 委派源 Draw，成功才置中间面标志；未用前两参数，不分配表面。

## F085 · 内联与分配

- [x] M007 `CMilImageBrushDuce(CComposition* pComposition)`（35–38）：仅转交基类。
- [x] M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（44–47）：本类型或基类。
- [x] M009 `bool NeedsBounds(const BrushContext *pBrushContext) const`（49–75）：固定 true。
- [x] M010 `bool RealizationMayNeedNonPow2Tiling(const BrushContext *pBrushContext) const`（92–99）：按 tileMode 判断，不读 context。
- [x] M011 `bool RealizationWillHaveSourceClip() const`（101–104）：None 才真。
- [x] M012 `BOOL HasRealizationContextChanged(const BrushContext *pBrushContext) const`（106–122）：中间面总变化；否则仅相对 viewport 且 sizing bounds 精确不等才变化。
- [x] M013 `bool IsCachingEnabled()`（191–192）：仅 Cache 枚举。
- [x] M001 `void* operator new(size_t cb)`（33）：CLEAR 同堆零填充。
- [x] M002 `void* operator new[](size_t cb)`（33）：同堆零填充数组。
- [x] M003 `void operator delete(void* pv)`（33）：同堆释放。
- [x] M004 `void operator delete[](void* pv)`（33）：同堆数组释放。
- [x] M005 `void* operator new(size_t cb, void* pv)`（33）：清指定区间返原址。
- [x] M006 `void operator delete(void* pv, void*)`（33）：匹配定位失败释放；完整共享宏 ABI 见 [Q40](q40-glyph-run-geometry-sink.md)。

S01/F084：PCH、计量、条件断言；S02/F085：计量 extern、字段、声明，布局归 Q20。原 WpfGfx 类限定名搜索另见 Q51/F097 `marshal_generated.cpp:6083 ProcessUpdate、6248 RegisterNotifiers、6264 UnRegisterNotifiers`，不计。沿 Q28 与 Q91/Q06 核源寿命、非零原点、临界裁剪、设备及生成绑定；候选入口 `GeneratedBrushResources.cs` 仅定位，不能证明直接/中间面行为等价。

本地 12 外置＋7 内联＋6 宏＝25 定义、2 支持片，整类部分；正式门未勾，四格 NotRun，Stage3GlobalLocked。
