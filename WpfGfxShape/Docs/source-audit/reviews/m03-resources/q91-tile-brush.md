# M03/B/Q91 · TileBrush

[物理 F172/F173](../../inventory/m03-resources/files-003.md#L40) · [组任务](../../checklists/m03-resources/checklist-005.md#q91-expansion)。实现至 655、头至 365；定义均属 `CMilTileBrushDuce`。`BrushCachingParameters` 只有数据字段，不计执行类型。

### 寿命与默认值（B01）

- [x] F172:M001 `CMilTileBrushDuce(CComposition* pComposition)`（40–46）：转基类构造，中间缓存置空。
- [x] F173:M007 `~CMilTileBrushDuce()`（65–68）：删除中间缓存。
- [x] F173:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（72–75）：本类型或基类判定。
- [x] F172:M004 `void FreeRealizationResources()`（486–494）：清实现位图引用，缓存若存在仍可能持引用。
- [x] F172:M005 `HRESULT GetContentToViewboxScale(REAL* pScaleX, REAL* pScaleY) const`（506–517）：两轴写 1，成功返回。

### 实现与属性（B02–B04，各自独占）

- [x] F172:M002 `HRESULT GetBrushRealizationInternal(const BrushContext* pBrushContext, CMILBrush** ppBrushRealizationNoRef)`（56–411，B02）：先判有内容，取当前属性和缩放；仅相对 Viewbox 或启用缓存时求内容界限，空界限提前退出。Q92 计算 Content→Viewbox→Viewport→World 映射；按派生类判定选中间纹理或直接底片，空结果写 null。中间缓存懒建，dirty 先失效，只在启用缓存的中间底片取得非空成功后取消退出时失效；直接底片、空结果或此前失败仍使现存缓存失效。按位图、矩阵/空间、wrap、源裁剪、opacity 顺序更新成员，成功返回借用；后段失败可留下部分修改，不一律清输出，也不一律使缓存失效。所有出口释放局部底片引用。
- [x] F172:M003 `VOID SetupCachingParameters(CMILMatrix& matContentToViewport, CMilRectF& rcContentBoundsF, double& rCacheInvalidationThresholdMinimumD, double& rCacheInvalidationThresholdMaximumD, BrushCachingParameters& brushCachingParams)`（423–471，B03）：借用缓存、把当前内容界限转换到 viewport；先窄化，低阈钳到 [0,1]、高阈至少 1，比较不改 NaN。
- [x] F172:M006 `HRESULT GetTilePropertyCurrentValues(FLOAT* pOpacity, const CMILMatrix** ppTransform, const CMILMatrix** ppRelativeTransform, MilBrushMappingMode::Enum* pViewportUnits, MilBrushMappingMode::Enum* pViewboxUnits, MilPointAndSizeD* pViewport, MilPointAndSizeD* pViewbox, MilStretch::Enum* pStretch, MilTileMode::Enum* pTileMode, MilHorizontalAlignment::Enum* pAlignmentX, MilVerticalAlignment::Enum* pAlignmentY, double* pCacheInvalidationThresholdMinimum, double* pCacheInvalidationThresholdMaximum) const`（530–653，B04）：由派生类取基础值与资源，将非动画属性直接写调用方输出；再依次求 opacity、绝对/相对变换和两矩形当前值。第一个失败立即返回，不回滚已写输出。

### 派生类协议（B05–B06）

- [x] F173:M009 `HRESULT NeedsIntermediateSurfaceRealization(const BrushContext* pBrushContext, const CMILMatrix* pContentToViewport, const CMILMatrix* pmatViewportToWorld, const MilPointAndSizeD* pViewport, MilTileMode::Enum tileMode, BOOL* pfNeedsIntermediateSurfaceRealization, BOOL* pfBrushIsEmpty)`（187–213，B05）：默认需要中间表面并判非空，返回成功。
- [x] F173:M010 `HRESULT GetBaseTile(const CMILMatrix* pmatWorldToSampleSpace, const CMILMatrix* pContentToViewport, const CMILMatrix* pmatViewportToWorld, const MilPointAndSizeD* pViewport, MilTileMode::Enum tileMode, IWGXBitmapSource** ppBaseTile, CMILMatrix* pmatBaseTileToXSpace, BOOL* pfTileIsEmpty, BOOL* pfUseSourceClip, BOOL* pfSourceClipIsEntireSource, CParallelogram* pSourceClipXSpace, XSpaceDefinition* pXSpaceDefinition)`（245–281，B06）：默认直接底片路径不应到达，RIP 后返回 E_NOTIMPL，不写输出；不是迁移差项。
- [x] F173:M011 `static bool IsTiling(MilTileMode::Enum tileMode)`（283–295，B05）：仅 FlipX、FlipY、FlipXY、Tile 为真。
- [x] F173:M012 `BOOL DbgHasContent() const`（337–342，B05，仅 `#if DBG`）：忽略内容探测 HRESULT，直接返回其 out 局部值；失败时值是否已写由派生类保证，不推断 Release 分支等价。

### 分配宏（B07–B08）

F173:61 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例。

- [x] F173:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] F173:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F173:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] F173:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] F173:M005 `void* operator new(size_t cb, void* pv)`：清区间并返址。
- [x] F173:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F172：PCH、计量与 ETW 调用边界；S02/F173：extern、友元、纯数据布局、成员字段和声明。五个纯虚声明仅作契约，派生类和 Q92 工具本体不计，无 Q51 生成成员回挂。18 定义、2 支持片，显式本体完成。候选须分别证明空与失败、中间缓存失效、裁剪坐标空间及取得/释放引用的时序。正式门未勾，四格 NotRun，Stage3GlobalLocked。
