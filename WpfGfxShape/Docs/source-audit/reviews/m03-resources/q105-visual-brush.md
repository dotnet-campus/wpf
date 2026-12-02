# M03/B/Q105 · VisualBrush

[物理 F200/F201](../../inventory/m03-resources/files-003.md#L68) · [任务](../../checklists/m03-resources/checklist-005.md#q105-expansion)。实现至 359、头至 152，均属 `CMilVisualBrushDuce`。

- [x] B01 F200:M001 `~CMilVisualBrushDuce()`（33–37）：先删除预计算上下文，再解生成通知。
- [x] B01 F200:M002 `HRESULT DoesContainContent(BOOL* pfHasContent) const`（53–62）：仅按视觉指针是否为空判定并返回成功。
- [x] B02 F200:M003 `HRESULT GetTilePropertyResources(double* pOpacity, CMilSlaveDouble** ppOpacityAnimation, CMilTransformDuce** ppTransformResource, CMilTransformDuce** ppRelativeTransformResource, MilBrushMappingMode::Enum* pViewportUnits, MilBrushMappingMode::Enum* pViewboxUnits, MilPointAndSizeD* pViewport, CMilSlaveRect** ppViewportAnimations, MilPointAndSizeD* pViewbox, CMilSlaveRect** ppViewboxAnimations, MilStretch::Enum* pStretch, MilTileMode::Enum* pTileMode, MilHorizontalAlignment::Enum* pAlignmentX, MilVerticalAlignment::Enum* pAlignmentY, double* pCacheInvalidationThresholdMinimum, double* pCacheInvalidationThresholdMaximum) const`（73–127）：按字段写基础值、借用资源和缓存阈值，不采样动画、不增加引用。
- [x] B03 F200:M004 `HRESULT GetContentBounds(const BrushContext* pBrushContext, CMilRectF* pContentBounds)`（139–174，独占）：先预计算，失败不写输出；成功取包含变换、偏移与裁剪的视觉外界限。
- [x] B04 F200:M005 `HRESULT PreCompute(const BrushContext* pBrushContext) const`（193–220，独占）：用画刷设备惰性创建成员上下文，调用共享助手；失败传播，不在此删除已建上下文。
- [x] B05 F200:M006 `static HRESULT PreComputeHelper(CPreComputeContext* pPreComputeContext, CMilVisual* pVisual)`（233–305，独占）：无限边界，无额外脏区、合并或滚动；成功且视觉有父时，把收集到的未膨胀脏区逐一补到父节点，以免另一个树的预计算丢失失效信息。失败跳过补写。
- [x] B06 F200:M007 `HRESULT DrawIntoBaseTile(const BrushContext* pBrushContext, CMilRectF* prcSurfaceBounds, CDrawingContext* pDrawingContext)`（318–356，独占）：先预计算再更新视觉缓存，最后用透明清色调用 DrawVisualTree；首个失败即退出。本地清理指针始终未取得目标，不能据此推断外层帧清理。
- [x] B01 F201:M007 `CMilVisualBrushDuce(CComposition* pComposition, CMilSlaveHandleTable* pHTable)`（30–38）：初始化平铺及循环资源基类，清预计算指针、置 dirty。
- [x] B01 F201:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（44–47）：本类型或平铺基类判定。
- [x] B07 F201:M009 `bool NeedsBounds(const BrushContext* pBrushContext) const`（49–57）：恒真。
- [x] B07 F201:M010 `bool RealizationMayNeedNonPow2Tiling(const BrushContext* pBrushContext) const`（68–75）：忽略上下文，只问基类平铺判定。
- [x] B07 F201:M011 `bool RealizationWillHaveSourceClip() const`（77–80）：仅 None。
- [x] B07 F201:M012 `bool RealizationSourceClipMayBeEntireSource(const BrushContext* pBrushContext) const`（82–89）：断言有裁剪，返回 3D 标志；不替代 Q92 的实际裁剪分派。
- [x] B07 F201:M013 `bool IsCachingEnabled()`（132–133）：仅缓存提示为 Cache 时真。

F201:28 CLEAR 单实例沿 [Q40](q40-glyph-run-geometry-sink.md)：

- [x] B08 F201:M001 `void* operator new(size_t cb)`：计量进程堆单体清零。
- [x] B08 F201:M002 `void* operator new[](size_t cb)`：同堆数组清零。
- [x] B08 F201:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B08 F201:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B09 F201:M005 `void* operator new(size_t cb, void* pv)`：清区间并返址。
- [x] B09 F201:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F200：PCH、计量及预计算和绘图消费者边界；S02/F201：extern、前置、友元、配对声明及字段。7 外置＋7 内联＋6 宏键＝20 本地定义、2 支持片；四条外置声明仅回连 [Q51/F097:M155–M158](q51-visual-cache-dash.md)，布局留 Q20。显式本体及局部物理账闭合；循环资源约束、跨树失效、缓存及裁剪等价待证，不重审基类或 Q51。正式门未勾，四格 NotRun，Stage3GlobalLocked。
