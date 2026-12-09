# M05 类进度（有限静态交付）

[模块门](index.md) · [共享类规模粗盘点](../../inventory/module-class-scale.md#m05-raster) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。粗估不是正式分母；本页是局部动态计数权威，方法数、类数与支持项分别统计。

| 原组/物理归属 | 类型 | 局部进度 |
|---|---|---|
| Q01/F002，定义分布 F001/F002 | `CCoverageBuffer` | 本地显式方法文本完成： [B01 生命周期](methods-q01.md#q01-lifetime)、[B02 扩容](methods-q01.md#q01-grow)、[B03 区间累积](methods-q01.md#q01-add)、[B04 边填充](methods-q01.md#q01-fill)；[借用输出](methods-q01.md#q01-layout-output)已核，映射待证 |
| Q01/F002 | `CCoverageInterval`、`CCoverageIntervalBuffer` | [本地布局交付](methods-q01.md#q01-layout-output)：两个显式结构，各无显式方法体 |
| Q02/F004 | `CEdge`、`CInactiveEdge`、`CEdgeAllocation`、`CInitializeEdgesContext` | [本地布局交付](methods-q02.md#q02-edge-layout)：四个显式结构，无显式方法体 |
| Q02/F004，方法分布 F003/F004 | `CEdgeStore` | [本地显式方法文本完成](methods-q02.md#q02-edge-store)；映射待证 |
| Q02/F003 | `CAntialiasedFiller` | 本地显式方法文本完成：[生命周期与子扫描行](methods-q02.md#q02-aa-lifetime)、[扫描驱动与输出](methods-q02.md#q02-aa-output)；映射待证 |
| Q02/F003 | `CAliasedFiller` | [本地显式方法文本完成](methods-q02.md#q02-aliased)；映射待证 |
| Q03/F006，方法分布 F005/F006 | `CResampleSpan<TColor>` | [本地显式方法文本完成](methods-q03.md#q03-resample-base)，别名不另计；映射待证 |
| Q03/F006，方法分布 F005/F006 | `CNearestNeighborSpan` | [本地方法与分配宏调用点交付](methods-q03.md#q03-nearest-srgb)；映射待证 |
| Q03/F006，方法分布 F005/F006 | `CNearestNeighborSpan_scRGB` | [本地方法与分配宏调用点交付](methods-q03.md#q03-nearest-scrgb)；映射待证 |
| Q03/F006，方法分布 F005/F006 | `CBilinearSpan_scRGB` | [本地方法与分配宏调用点交付](methods-q03.md#q03-bilinear-scrgb)；映射待证 |
| Q03/F006，方法分布 F005/F006 | `CIdentitySpan` | [本地方法与分配宏调用点交付](methods-q03.md#q03-identity)；映射待证 |
| Q03/F006，方法分布 F005/F006 | `CBilinearSpan` | [初始化与固定点参数](methods-q03.md#q03-bilinear-init)、[路径分派](methods-q03.md#q03-bilinear-dispatch)、[周期寻址](methods-q03.md#q03-bilinear-wrap)、[标量采样](methods-q03.md#q03-bilinear-scalar)、[SSE2](methods-q03.md#q03-bilinear-sse2)、[分配及类内对账](methods-q03.md#q03-bilinear-close)；本地文本完成，映射待证 |
| Q03/F006，方法分布 F005/F006 | `CUnoptimizedBilinearSpan` | [本地方法与分配宏调用点交付](methods-q03-002.md#q03-unoptimized)；映射待证 |
| Q03/F006，方法分布 F005/F006 | `CBilinearSpan_MMX` | [初始化与绑定](methods-q03-002.md#q03-mmx-init)、[输出与分配](methods-q03-002.md#q03-mmx-output)；本地文本完成，映射待证 |
| Q03/F006，方法分布 F005/F006 | `CConstantAlphaSpan`、`CConstantAlphaSpan_scRGB` | [两类本地方法与分配宏完成](methods-q03-002.md#q03-constant-alpha)，友元独立计；映射待证 |
| Q03/F006，方法分布 F005/F006 | `CMaskAlphaSpan`、`CMaskAlphaSpan_scRGB` | [两类本地方法与分配宏完成](methods-q03-002.md#q03-mask-alpha)，友元独立计；映射待证 |
| Q04/F008，方法分布 F007/F008 | `CSwRenderTargetGetBounds` | [寿命与 bounds 状态](methods-q04.md#q04-bounds-state)、[位图与累积](methods-q04.md#q04-bitmap)、[网格/路径/字形](methods-q04.md#q04-draw-bounds)、[视频与能力](methods-q04.md#q04-interfaces)、[宏与局部组末](methods-q04.md#q04-closeout)；本地文本完成，映射待证 |
| Q05/F010，方法分布 F009/F010 | `CConstantColorBrushSpan` | [本地文本完成](methods-q05.md#q05-solid)，友元另计；映射待证 |
| Q05/F010，方法分布 F009/F010 | `CGradientBrushSpan` | [本地文本完成](methods-q05.md#q05-gradient-base)；子类和映射另核 |
| Q05/F010，方法分布 F009/F010 | `CLinearGradientBrushSpan` | [本地文本完成](methods-q05.md#q05-linear)，友元另计；映射待证 |
| Q05/F010，方法分布 F009/F010 | `CLinearGradientBrushSpan_MMX` | [本地文本完成](methods-q05.md#q05-linear-mmx)，友元另计；配置/映射待证 |
| Q05/F010，方法分布 F009/F010 | `CRadialGradientBrushSpan` | [本地文本完成](methods-q05.md#q05-radial)，友元另计；配置/映射待证 |
| Q05/F009 | `TypeSSE`、`TypeNoSSE` | [两个标记类型](methods-q05.md#q05-radial)，无显式方法，不计方法完成类 |
| Q05/F010，方法分布 F009/F010 | `CFocalGradientBrushSpan` | [焦点初始化](methods-q05.md#q05-focal-init)、[采样与分配](methods-q05.md#q05-focal-output)；本地文本完成，映射待证 |
| Q05/F010，方法分布 F009/F010 | `CShaderEffectBrushSpan` | [本地文本完成](methods-q05.md#q05-shader)，友元另计；映射待证 |
| Q06/F012，方法在 F011 | `CSwDoubleBufferedBitmap` | [缓冲身份与寿命](methods-q06.md#q06-lifetime)、[更新与写保护](methods-q06.md#q06-publish)、[局部组末](methods-q06.md#q06-closeout)；本地文本完成，验收待证 |
| Q07/F014，方法分布 F013/F014 | `RenderingBuilder` | [构建输入](methods-q07.md#q07-builder-input)、[拼接及组末](methods-q07.md#q07-closeout)；本地文本完成，验收待证 |
| Q08/F016，方法分布 F015/F016 | `CScanPipelineRendering` | [状态寿命与 filler](methods-q08.md#q08-state)、[普通渲染](methods-q08.md#q08-render)、[文字及组末](methods-q08.md#q08-closeout)；本地文本完成，验收待证 |
| Q09/F018，方法分布 F017/F018 | `CSwBitmapCache::FormatCacheEntry`、`CSwBitmapCache::CacheEntry` | [嵌套方法类与布局各一](methods-q09.md#q09-entry)，[外层与组末](methods-q09.md#q09-closeout)也已交付；验收待证 |
| Q10/F020，方法在 F019 | `CSwBitmapColorSource` 与六个参数结构 | [布局、来源与寿命](methods-q10.md#q10-lifetime)、[参数与分派](methods-q10.md#q10-derive)、[创建与刷新](methods-q10.md#q10-refresh)、[宏与组末](methods-q10.md#q10-closeout)；本地文本完成，验收待证 |
| Q11/F022，方法分布 F021/F022 | `CRectClipper` | [本地文本完成与组末](methods-q11.md#q11-closeout)；映射待证 |
| Q12/F024，方法分布 F023/F024 | `CSWGlyphRunPainter` | [初始化与分派](methods-q12.md#q12-painter-init)、[覆盖与合成](methods-q12.md#q12-alpha)、[扫描与局部组末](methods-q12.md#q12-closeout)；本地文本完成，验收待证 |
| Q13/F026，方法分布 F025/F026 | `CSWGlyphRun` | [本地文本与局部组末](methods-q13.md#q13-closeout)；验收待证 |
| Q14/F028，方法分布 F027/F028 | `CSwPresenterBase` | [本地文本完成](methods-q14.md#q14-presenter-base)；窗口目标另核 |
| Q14/F028，方法分布 F027/F028 | `CSwRenderTargetHWND` | [构造与绑定](methods-q14.md#q14-window-lifetime)、[尺寸与呈现](methods-q14.md#q14-window-present)、[宏与组末](methods-q14.md#q14-closeout)；本地文本完成，验收待证 |
| Q16/F032，定义在 F031 | `CSwIntermediateRTCreator` | [本地文本与局部组末](methods-q16.md#q16-closeout)；验收待证 |
| Q17/F034，定义在 F033 | `CReusableBitmapLock` | [本地文本完成](methods-q17.md#q17-reusable-lock)；映射待证 |
| Q17/F034，定义在 F033 | `CSwPresenter32bppGDI` | [绑定、尺寸与清理](methods-q17.md#q17-presenter-lifetime)、[后缓冲及像素访问](methods-q17.md#q17-buffers)、[格式与转换](methods-q17.md#q17-format)、[滚动与呈现](methods-q17.md#q17-present)、[宏与组末](methods-q17.md#q17-closeout)；本地文本完成，验收待证 |
| Q18/F036，定义分布 F035/F036 | `CColorSource`、`COutputSpan`、`CColorSourceCreator` | [三个抽象方法类的本地文本完成](methods-q18.md#q18-interfaces)；clipper/sink 仅接口支持 |
| Q18/F036，定义在 F035 | `CResampleSpanCreator_sRGB` | [本地文本完成](methods-q18.md#q18-resample)；映射及架构绑定待证 |
| Q18/F036，定义分布 F035/F036 | `CColorSourceCreator_sRGB` | [本地文本完成](methods-q18.md#q18-srgb-source)；映射待证 |
| Q18/F036，定义分布 F035/F036 | `CResampleSpanCreator_scRGB`、`CColorSourceCreator_scRGB` | [两类本地能力边界完成](methods-q18.md#q18-scrgb)，实际分派待证 |
| Q18/F036，定义分布 F035/F036 | `CSoftwareRasterizer` | [寿命、格式与画刷](methods-q18.md#q18-raster-state)、[清屏及位图](methods-q18.md#q18-bitmap-clear)、[文字扫描](methods-q18.md#q18-text)、[路径与组末](methods-q18.md#q18-closeout)；本地文本完成，验收待证 |
| Q19/F038 | `CSwRenderTargetLayerData` | [有显式方法的结构，文本完成](methods-q19.md#q19-layer-data)，不再计纯布局 |
| Q19/F038，定义在 F037 | `CSwRenderTargetSurface` | [绑定、锁与释放](methods-q19.md#q19-surface-lifetime)、[清屏、裁剪与 3D](methods-q19.md#q19-clear-3d)、[位图、网格与路径](methods-q19.md#q19-draw)、[效果、文字与视频](methods-q19.md#q19-consumers)、[层捕获与合成](methods-q19.md#q19-layers)、[管线与状态](methods-q19.md#q19-span)；本地文本完成，验收待证 |
| Q19/F038，定义分布 F037/F038 | `CSwRenderTargetBitmap` | [本地文本及组末](methods-q19.md#q19-closeout)；验收待证 |
| Q21/F041 | `PipelineItemProxy`、`CScanPipelineRendering::Builder2` | [代理布局与构建登记](methods-q21.md#q21-proxy)、[关联与提交](methods-q21.md#q21-closeout)；Builder2 本地文本完成，验收待证 |
| Q24/F045，定义在 F044 | `CWGXBitmapLockState` | [本地文本完成](methods-q24.md#q24-lock-state)；位图和锁对象另核 |
| Q24/F045，定义分布 F044/F045 | `CBaseWGXBitmap` | [身份与脏区历史已核](methods-q24.md#q24-base)；验收待证 |
| Q24/F045 | `CWGXBitmap` | [构造与元数据](methods-q24.md#q24-metadata)、[像素及锁交接](methods-q24.md#q24-pixels)、[分配宏](methods-q24.md#q24-lock-object)；本地文本完成 |
| Q24/F045，定义分布 F044/F045 | `CWGXBitmapLock`、`CWGXBitmapLock::SurfaceData` | [普通锁及布局](methods-q24.md#q24-lock-object)；验收待证 |
| Q24/F045，定义分布 F044/F045 | `CWGXBitmapLockUnaligned` | [非对齐与组末](methods-q24.md#q24-closeout)；验收待证 |
| Q25/F047，定义分布 F046/F047 | `CWGXWrapperBitmapSource` | [本地文本完成](methods-q25.md#q25-wgx-source)；双向选择自由函数另计 |
| Q25/F047，定义分布 F046/F047 | `CWGXWrapperBitmapLock` | [锁包装文本完成](methods-q25.md#q25-wgx-lock)；验收待证 |
| Q25/F047，定义分布 F046/F047 | `CWGXWrapperBitmap` | [完整位图包装已核](methods-q25.md#q25-wgx-bitmap)；验收待证 |
| Q25/F047，定义分布 F046/F047 | `CWICWrapperBitmapLock`、`CWICWrapperBitmapSource`、`CWICWrapperBitmap` | [反向包装及局部组末](methods-q25.md#q25-closeout)；验收待证 |
| Q26/F048 | `ColorPalette`、`BitmapData` | [两个布局类型](support-q26.md#q26-closeout)，无显式方法 |
| Q28/F052 | `OpSpecificData`、`COwnedOSD` | [调试 RTTI 与多态销毁](methods-q28.md#q28-params)，两方法类本地文本完成；验收待证 |
| Q28/F052 | `PipelineParams`、`ScanOpParams`、`OSDPalette` | [三布局类型](methods-q28.md#q28-params)，无显式方法 |
| Q29/F054 | `CSPIntermediateBuffers`、`PipelineItem` | [缓冲类本地文本完成、一个布局类型](methods-q29.md#q29-buffers)，寿命验收待证 |
| Q29/F054，定义分布 F053/F054 | `CScanPipeline` | [执行与端点重绑本地文本完成](methods-q29.md#q29-closeout)，验收待证 |
| Q30/F056，定义分布 F055/F056 | `ScanPipelineBuilder` | [初始化与连接](methods-q30.md#q30-builder)、[转换及收尾](methods-q30.md#q30-closeout)本地文本完成；验收待证 |

| Q40/F068，定义分布 F067/F068 | `CSystemMemoryBitmap`、`CClientMemoryBitmap`、`CDummySource` | [三类本地文本完成](methods-q40.md#q40-closeout)，验收待证 |

| Q41/F070，定义分布 F069/F070 | `CWriteProtectedBitmap` | [本地文本完成](methods-q41.md#q41-closeout)，实际恢复与绑定待证 |

合计：本地显式方法文本完成 **70 类**，部分 **0 类**，本地布局交付 **21 个纯布局类型及 2 个标记类**；独立静态签名 **996 条**（含 234 条分配宏成员、42 条 COM 宏成员及 2 条引用计数宏成员；自由函数 [Q02 30 条](methods-q02.md)、Q03 23 条（[B08](methods-q03.md#q03-bilinear-wrap)、[B15–B17](methods-q03-002.md#q03-constant-alpha)）、[Q05 6 条](methods-q05.md)、[Q15 2 条](methods-q15.md#q15-closeout)、[Q18 1 条](methods-q18.md#q18-raster-state)、[Q21 3 条](methods-q21.md#q21-proxy)、[Q24 1 条](methods-q24.md#q24-closeout)、[Q25 2 条](methods-q25.md#q25-wgx-source)、[Q27 9 条](methods-q27.md#q27-closeout)、[Q28 6 条](methods-q28.md#q28-closeout)、[Q30 1 条](methods-q30.md#q30-closeout)、[Q31 6 条](methods-q31.md#q31-closeout)、[Q32 10 条](methods-q32.md#q32-closeout)、[Q33 3 条](methods-q33.md#q33-closeout)、[Q34 20 条](methods-q34.md#q34-closeout)、[Q35 9 条](methods-q35.md#q35-closeout)、[Q36 8 条](methods-q36.md#q36-closeout)、[Q37 6 条](methods-q37.md#q37-closeout)、[Q38 14 条](methods-q38.md#q38-closeout)，不计类），独立支持处置 **74 片**（[Q01](methods-q01.md#q01-reconciliation)、[Q02](methods-q02.md#q02-closeout)、[Q03](methods-q03-002.md#q03-closeout)、[Q04](methods-q04.md#q04-closeout)、[Q05](methods-q05.md#q05-closeout)、[Q06](methods-q06.md#q06-closeout)、[Q07](methods-q07.md#q07-closeout)、[Q08](methods-q08.md#q08-closeout)、[Q09](methods-q09.md#q09-closeout)、[Q10](methods-q10.md#q10-closeout)、[Q11](methods-q11.md#q11-closeout)、[Q12](methods-q12.md#q12-closeout)、[Q13](methods-q13.md#q13-closeout)、[Q14](methods-q14.md#q14-closeout)、[Q15](methods-q15.md#q15-closeout)、[Q16](methods-q16.md#q16-closeout)、[Q17](methods-q17.md#q17-closeout)、[Q18](methods-q18.md#q18-closeout)、[Q19](methods-q19.md#q19-closeout)、[Q20](support-q20.md#q20-closeout) 各两片，[Q21](methods-q21.md#q21-closeout)、[Q22](support-q22.md#q22-closeout)、[Q23](support-q23.md#q23-closeout) 各一片，[Q24](methods-q24.md#q24-closeout)、[Q25](methods-q25.md#q25-closeout) 各两片，[Q26](support-q26.md#q26-closeout) 一片、[Q27](methods-q27.md#q27-closeout)、[Q28](methods-q28.md#q28-closeout)、[Q29](methods-q29.md#q29-closeout)、[Q30](methods-q30.md#q30-closeout) 各两片，[Q31](methods-q31.md#q31-closeout)、[Q32](methods-q32.md#q32-closeout)、[Q33](methods-q33.md#q33-closeout)、[Q34](methods-q34.md#q34-closeout)、[Q35](methods-q35.md#q35-closeout) 各一片，[Q36](methods-q36.md#q36-closeout) 两片、[Q37](methods-q37.md#q37-closeout)、[Q38](methods-q38.md#q38-closeout)、[Q39](support-q39.md#q39-closeout) 各一片，[Q40](methods-q40.md#q40-closeout) 与 [Q41](methods-q41.md#q41-closeout) 各两片，[Q42](support-q42.md#q42-closeout) 两片、[Q43](support-q43.md#q43-closeout)、[Q44](support-q44.md#q44-closeout) 各一片）。正式方法/类分母仍 Unknown / MethodInventoryIncomplete；Q01–Q44 PendingExpansion，正式组、子域、模块与全局门均未勾。[局部文本对账已闭合](methods-q01.md#q01-reconciliation)；[普通 SourceCopy 已补证](methods-q01.md#q01-sourcecopy)，[补集有界核查与验收待证](methods-q01.md#q01-complement)。四格 NotRun，Stage3GlobalLocked。
