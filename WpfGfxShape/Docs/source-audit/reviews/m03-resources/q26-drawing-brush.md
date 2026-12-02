# M03/B/Q26 · DrawingBrush 类组账

[物理 F048/F049](../../inventory/m03-resources/files-001.md#L59) ↔ [队列](../../plans/m03-resources/queue-001.md#L36) ↔ [任务](../../checklists/m03-resources/checklist-002.md#q26-expansion)。`drawingbrush.cpp:1–187`、`.h:1–129` 全读。键前缀 M03；原类 `CMilDrawingBrushDuce` 手写，整类**部分**。

## 内容、属性与绘制（F048）

- [x] M001 `CMilDrawingBrushDuce::~CMilDrawingBrushDuce()`（33–36；F049:33 virtual）：调用生成解绑；本体无设备、锁或错误出口。
- [x] M002 `HRESULT CMilDrawingBrushDuce::DoesContainContent(__out_ecount(1) BOOL *pfHasContent) const`（52–61；F049:85–87）：只判 drawing 指针，写结果并返回 S_OK；不证像素非空。
- [x] M003 `HRESULT CMilDrawingBrushDuce::GetTilePropertyResources(__out_ecount(1) double *pOpacity, __out_ecount(1) CMilSlaveDouble **ppOpacityAnimation, __out_ecount(1) CMilTransformDuce **ppTransformResource, __out_ecount(1) CMilTransformDuce **ppRelativeTransformResource, __out_ecount(1) MilBrushMappingMode::Enum *pViewportUnits, __out_ecount(1) MilBrushMappingMode::Enum *pViewboxUnits, __out_ecount(1) MilPointAndSizeD *pViewport, __out_ecount(1) CMilSlaveRect **ppViewportAnimations, __out_ecount(1) MilPointAndSizeD *pViewbox, __out_ecount(1) CMilSlaveRect **ppViewboxAnimations, __out_ecount(1) MilStretch::Enum *pStretch, __out_ecount(1) MilTileMode::Enum *pTileMode, __out_ecount(1) MilHorizontalAlignment::Enum *pAlignmentX, __out_ecount(1) MilVerticalAlignment::Enum *pAlignmentY, __out_ecount(1) double *pCacheInvalidationThresholdMinimum, __out_ecount(1) double *pCacheInvalidationThresholdMaximum) const`（72–126；F049:89–106）：只复制基值与借用资源，不求动画、不 AddRef、不验证输出、固定 S_OK；缓存上下限也原样交回。
- [x] M004 `HRESULT CMilDrawingBrushDuce::GetContentBounds(__in_ecount(1) const BrushContext *pBrushContext, __out_ecount(1) CMilRectF *pContentBounds)`（138–156；F049:108–111）：调用 bounder 并传播输出/HRESULT；DBG 断言内容，非 DBG 不额外判空，不接管 drawing。
- [x] M005 `HRESULT CMilDrawingBrushDuce::DrawIntoBaseTile(__in_ecount(1) const BrushContext *pBrushContext, __in_ecount(1) CMilRectF *prcSurfaceBounds, __inout_ecount(1) CDrawingContext *pDrawingContext)`（169–184；F049:113–117）：drawing 非空是断言前提；直接虚调 Q25 的 Draw 合同并传错，不读前两个参数，不分配/裁剪表面。

## 类内与分配（F049）

- [x] M007 `CMilDrawingBrushDuce(__in_ecount(1) CComposition* pComposition)`（28–31）：转发 TileBrush 基类，无额外初始化；CLEAR 提供普通分配的零填充。
- [x] M008 `override bool IsOfType(MIL_RESOURCE_TYPE type) const`（37–40）：本类型或基类。
- [x] M009 `override bool NeedsBounds(__in_ecount(1) const BrushContext *pBrushContext) const`（42–50）：固定 true。
- [x] M010 `override bool RealizationMayNeedNonPow2Tiling(__in_ecount(1) const BrushContext *pBrushContext) const`（60–67）：忽略 context，委托 TileBrush 的平铺谓词。
- [x] M011 `override bool RealizationWillHaveSourceClip() const`（69–72）：只在 `None`。
- [x] M012 `override bool RealizationSourceClipMayBeEntireSource(__in_ecount(1) const BrushContext *pBrushContext) const`（74–81）：断言前置裁剪，使用 3D 标志，不保证实际裁剪覆盖。
- [x] M013 `override bool IsCachingEnabled()`（119–122）：仅 `Cache` 枚举开启，不证明命中。

以下六键均在 F049:26 实例化，`MemUtils.h:230–235` 共享本体不重计；实际数组/定位及异常配置待证。

- [x] M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：CLEAR 同堆零填充。
- [x] M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：CLEAR 同堆零填充。
- [x] M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还。
- [x] M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零合法调用者区间并返原址。
- [x] M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位失败清理归堆。

## 归属与闭环

- Q51/F097 `marshal_generated.cpp:6274、6439、6455` 分别拥有 `HRESULT ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_DRAWINGBRUSH* pCmd)`、`HRESULT RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`、`void UnRegisterNotifiers()`；这里只回接 F049:52–58，不分配键。F049:126 `_Data` 归 Q20/F038。基类及绘制调用不迁入。
- S01/F048：18 PCH、20/22 计量、分隔和注释；M004 的 DBG 断言不新增定义。S02/F049：声明、友元及数据占位，未见自由函数、模板或附加类型。实际配置、布局、设备和引用时序待证。
- `GeneratedBrushResources.cs:250` 是候选入口，不证明 drawing→bounds→base tile、裁剪/缓存和 HRESULT 一致；沿 Q25/Q27/Q91 及实际目标消费者补证。5 外置、7 内联、6 宏键各唯一，新增 known/Reviewed 各 18，2 个支持片另列；正式门未勾，四格 NotRun，Stage3GlobalLocked。
