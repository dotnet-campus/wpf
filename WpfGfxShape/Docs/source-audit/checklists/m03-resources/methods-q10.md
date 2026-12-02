# M03/B/Q10 中间画刷缓存签名索引

[任务](checklist-001.md#q10-expansion) · [队列](../../plans/m03-resources/queue-001.md#L20) · [F018/F019](../../inventory/m03-resources/files-001.md#L29) · [组账](../../reviews/m03-resources/q10-brush-cache.md)。C=`CBrushIntermediateCache`。F018 `BrushIntermediateCache.cpp:1–605` 按限定名、声明及分片核定 7 个定义与支持覆盖；F019 `BrushIntermediateCache.h:1–133` 逐段辨认，3 个显式内联及 6 个 `DECLARE_METERHEAP_ALLOC` 成员。共享宏本体不重计，计量分支不增定义；F018:95–103 `DBG` 只影响 Store 的断言。

- [x] <a id="q10-b01"></a>B01 · F019:M001 `CBrushIntermediateCache()` · 54–58。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b01)
- [x] B01 · F018:M001 `HRESULT C::Create(__deref_out_ecount(1) CBrushIntermediateCache** ppBrushIntermediateCache)` · F018:51–63，F019:69–71 static。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b01)
- [x] <a id="q10-b02"></a>B02 · F019:M008 `virtual ~CBrushIntermediateCache()` · 64–67；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b02)
- [x] <a id="q10-b03"></a>B03 · F019:M009 `VOID InvalidateCache()` · 90–94；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b03)
- [x] <a id="q10-b04"></a>B04 · F018:M002 `VOID C::StoreIntermediate(__in_ecount(1) IWGXBitmapSource* pCacheableIntermediate, UINT uRealizationCacheIndex, __in_ecount(1) CachedBrushRealizationState& cachedState)` · 80–108，F019:84–88；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b04)
- [x] <a id="q10-b05"></a>B05 · F018:M003 `VOID C::FindIntermediate(UINT uAdapterIndex, __in_ecount(1) const BrushCachingParameters* pCachingParams, __in_ecount_opt(1) const CMILMatrix* pmatScaleOfViewportToWorld, __in_ecount(1) const CMILMatrix& matScaleOfWorldToSampleSpace, __in_ecount(1) const CMILMatrix& matRenderedTile_SurfaceSpaceToBaseTile_SampleScaledViewportSpace, __in_ecount(1) const CMilRectF& rcIntermediateBounds_SurfaceSpace, __deref_out_ecount_opt(1) IWGXBitmapSource** ppBitmapSource, __out_ecount(1) CachedBrushRealizationState* pCachedRealizationState)` · 124–196，F019:73–82；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b05)
- [x] <a id="q10-b06"></a>B06 · F018:M004 `VOID C::FindValidIntermediate(UINT uAdapterIndex, __deref_out_ecount_opt(1) IWGXBitmapSource** ppValidIntermediate)` · 214–252，F019:98–101；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b06)
- [x] <a id="q10-b07"></a>B07 · F018:M005 `VOID C::CalculateCachedBrushRealizationState(__in_ecount(1) const CMilRectF& rcCurrentContentBounds_ViewportSpace, __in_ecount(1) const CMilRectF& rcIntermediateBounds_SurfaceSpace, __in_ecount_opt(1) const CMILMatrix* pmatScaleOfViewportToWorld, __in_ecount(1) const CMILMatrix& matScaleOfWorldToSampleSpace, __in_ecount(1) const CMILMatrix& matRenderedTile_SurfaceSpaceToBaseTile_SampleScaledViewportSpace, __out_ecount(1) CachedBrushRealizationState* pCachedRealizationState)` · 266–317，F019:103–110；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b07)
- [x] <a id="q10-b08"></a>B08 · F018:M006 `bool C::CanIntermediateBeReused(__in_ecount(1) CMilRectF& rcCurrentContentBounds_SampleScaledViewportSpace, __in_ecount(1) CMilRectF& rcCurrentIntermediateBounds_SampleScaledViewportSpace, float rCacheInvalidationThresholdMinimum, float rCacheInvalidationThresholdMaximum)` · 403–519，F019:112–117；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b08)
- [x] <a id="q10-b09"></a>B09 · F018:M007 `bool C::IsDimensionWithinCachingThreshold(float originalValue, float newValue, float shrinkThreshold, float expandThreshold)` · 542–602，F019:119–124 static；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b09)
- [x] <a id="q10-b10"></a>B10 · F019:M002 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)` · 62 → `MemUtils.h:222`。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b10)
- [x] B10 · F019:M003 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)` · 62 → `MemUtils.h:223`。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b10)
- [x] <a id="q10-b11"></a>B11 · F019:M004 `inline void __cdecl operator delete(void* pv)` · 62 → `MemUtils.h:224`。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b11)
- [x] B11 · F019:M005 `inline void __cdecl operator delete[](void* pv)` · 62 → `MemUtils.h:225`。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b11)
- [x] <a id="q10-b12"></a>B12 · F019:M006 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)` · 62 → `MemUtils.h:226`；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b12)
- [x] <a id="q10-b13"></a>B13 · F019:M007 `inline void __cdecl operator delete(void* pv, void*)` · 62 → `MemUtils.h:227`；独占。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-b13)

- [x] <a id="q10-s01"></a>S01 · F018 PCH、计量及物理分片。[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-s01)
- [x] <a id="q10-s02"></a>[证据](../../reviews/m03-resources/q10-brush-cache.md#q10-s02) · S02 · F019 的 `CachedBrushRealizationState`、声明、持有字段、包含合同；不重计对应定义及隐式成员。候选 C10 与 Q11 交叉引用不入分母。

<a id="q10-open-evidence"></a>

- [ ] B01 分配、默认态及实际映射；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b01)。
- [ ] B02 释放及设备寿命；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b02)。
- [ ] B03 失效触发及旧引用；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b03)。
- [ ] B04 同址引用与快照写入；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b04)。
- [ ] B05 命中移交、未命中状态及映射；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b05)。
- [ ] B06 SW/HW 查找和设备有效性；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b06)。
- [ ] B07 矩形空间及实际消费；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b07)。
- [ ] B08 复用阈值与裁剪；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b08)。
- [ ] B09 零尺寸与浮点环境；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b09)。
- [ ] B10 普通/数组实际绑定；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b10)。
- [ ] B11 重载与归堆；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b11)。
- [ ] B12 定位调用与缓冲；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b12)。
- [ ] B13 匹配释放、异常配置；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-b13)。
- [ ] S01 计量与实际配置；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-s01)。
- [ ] S02 三矩形、持有字段与实际 ABI；[判据](../../reviews/m03-resources/q10-brush-cache.md#q10-s02)。
- [x] <a id="q10-reconciliation"></a>[组末物理覆盖与双向对账](../../reviews/m03-resources/q10-brush-cache.md#q10-reconciliation)（不替代正式验收）。
