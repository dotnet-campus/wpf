# M03/B/Q04 位图缓存画刷完整签名与支持

[任务](checklist-001.md#q04-expansion) · [原队列](../../plans/m03-resources/queue-001.md#L14) · [物理登记](../../inventory/m03-resources/files-001.md#L18) · [组账](../../reviews/m03-resources/q04-bitmap-cache-brush.md)。全读 F007 `BitmapCacheBrush.cpp:1–265`、F008 `BitmapCacheBrush.h:1–101`。队列无小批或方法 ID；按文件物理定义顺序登记。以下均属 `CMilBitmapCacheBrushDuce`，F008:29 的六宏成员为 protected、源体 `MemUtils.h:229–235`；共享宏本体不迁入。条件见 B06 / 支持，其他方法无本地签名分支。

- [x] <a id="q04-b01"></a>B01 · F008:M008 · `__override virtual bool CMilBitmapCacheBrushDuce::IsOfType(MIL_RESOURCE_TYPE type) const` · F008:50–53。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b01)
- [x] B01 · F008:M009 · `override virtual bool CMilBitmapCacheBrushDuce::NeedsBounds(__in_ecount(1) const BrushContext* pBrushContext) const` · F008:55–60。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b01)
- [x] <a id="q04-b02"></a>B02 · F008:M007 · `CMilBitmapCacheBrushDuce::CMilBitmapCacheBrushDuce(__in_ecount(1) CComposition* pComposition, __in_ecount(1) CMilSlaveHandleTable* pHTable)` · F008:31–39；独占。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b02)
- [x] <a id="q04-b03"></a>B03 · F007:M001 · `CMilBitmapCacheBrushDuce::~CMilBitmapCacheBrushDuce()` · F007:32–42，F008:41 virtual；独占。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b03)
- [x] <a id="q04-b04"></a>B04 · F007:M002 · `HRESULT CMilBitmapCacheBrushDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_BITMAPCACHEBRUSH* pCmd)` · F007:54–100，F008:62–65；独占。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b04)
- [x] <a id="q04-b05"></a>B05 · F007:M003 · `HRESULT CMilBitmapCacheBrushDuce::GetBrushRealizationInternal(__in_ecount(1) const BrushContext* pBrushContext, __deref_inout_ecount_opt(1) CMILBrush** ppBrushRealizationNoRef)` · F007:111–172，F008:43–46 override；独占。`DBG_COMMA_PARAM(NULL)` 改变下游实参，不增定义。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b05)
- [x] <a id="q04-b06"></a>B06 · F007:M004 · `HRESULT CMilBitmapCacheBrushDuce::GetRenderTargetBitmap(__in CComposition* pComposition, __in IRenderTargetInternal* pDestRT, __deref_out_opt IMILRenderTargetBitmap** ppRTB DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` · F007:183–221，F008:71–76；`DBG_ANALYSIS` 支路才带额外坐标参数；独占。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b06)
- [x] <a id="q04-b07"></a>B07 · F007:M005 · `HRESULT CMilBitmapCacheBrushDuce::PreCompute(__in_ecount(1) CComposition* pComposition) const` · F007:240–264，F008:80–82；独占。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b07)
- [x] <a id="q04-b08"></a>B08 · F008:M001 · `__allocator inline __bcount(cb) void* __cdecl CMilBitmapCacheBrushDuce::operator new(size_t cb)` · F008:29 → `MemUtils.h:230`。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b08)
- [x] B08 · F008:M002 · `__allocator inline __bcount(cb) void* __cdecl CMilBitmapCacheBrushDuce::operator new[](size_t cb)` · F008:29 → `MemUtils.h:231`。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b08)
- [x] <a id="q04-b09"></a>B09 · F008:M003 · `inline void __cdecl CMilBitmapCacheBrushDuce::operator delete(void* pv)` · F008:29 → `MemUtils.h:232`。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b09)
- [x] B09 · F008:M004 · `inline void __cdecl CMilBitmapCacheBrushDuce::operator delete[](void* pv)` · F008:29 → `MemUtils.h:233`。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b09)
- [x] <a id="q04-b10"></a>B10 · F008:M005 · `inline __bcount(cb) void* __cdecl CMilBitmapCacheBrushDuce::operator new(size_t cb, __bcount(cb) void* pv)` · F008:29 → `MemUtils.h:234`；独占。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b10)
- [x] <a id="q04-b11"></a>B11 · F008:M006 · `inline void __cdecl CMilBitmapCacheBrushDuce::operator delete(void* pv, void*)` · F008:29 → `MemUtils.h:235`；独占。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b11)

- [x] <a id="q04-s01"></a>S01 · F007:1–31,43–53,101–110,173–182,222–239,265 · PCH、计量及注释；计量初始化无本地方法；独占。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-s01)
- [x] <a id="q04-s02"></a>S02 · F008:1–28,30,40–49,54,61–101 · 去重声明、数据、包含与诊断配置；无更多定义。[证据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-s02)

F008 中 `GeneratedProcessUpdate`、`RegisterNotifiers`、`UnRegisterNotifiers`、`GetResource` 的外部定义分别见 `marshal_generated.cpp:6661,6797,6812,6821`，归 F097/Q51。基类、共享堆、隐式成员及外部回调不入本组；无额外自由函数、模板、局部类或匿名体。CandidateOnly：C1/C10 缓存画刷协议/实现及设备消费，不入分母。

<a id="q04-open-evidence"></a>

## 验收待证（owner M03/B/Q04）

- [ ] B01 类型/边界入口、候选消费与 ABI；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b01)。
- [ ] B02 初始化、断环与 ABI；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b02)。
- [ ] B03 析构前提、匹配解绑及引用余额；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b03)。
- [ ] B04 失败保留/回滚差异、缓存注册和通知余额；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b04)。
- [ ] B05 实际实现消费、尺寸、引用与失败输出；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b05)。
- [ ] B06 目标位图持有、设备驻留、诊断 ABI；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b06)。
- [ ] B07 预计算复用、递归与设备归属；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b07)。
- [ ] B08 清零、OOM 和数组归属；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b08)。
- [ ] B09 选中重载及归堆；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b09)。
- [ ] B10 定位写范围及缓冲归属；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b10)。
- [ ] B11 异常配置、归堆与可达性；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b11)。
- [ ] S01 有效 PCH、计量注册与归账；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-s01)。
- [ ] S02 有效包含、诊断 ABI 与数据消费；[判据](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-s02)。
- [x] <a id="q04-reconciliation"></a>[组末局部双向对账](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-reconciliation)（不替代正式门）。
