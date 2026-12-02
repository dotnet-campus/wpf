# M03/G/Q16 组合几何签名及支持

[任务](checklist-001.md#q16-expansion) · [物理](../../inventory/m03-resources/files-001.md#L41) · [队列](../../plans/m03-resources/queue-001.md#L26) · [证据](../../reviews/m03-resources/q16-combined-geometry.md)。F030 `combinedgeometry.cpp:1–135`、F031 `CombinedGeometry.h:1–69` 分段核读。以下成员均归 `CMilCombinedGeometryDuce`。F031:29 为六个 CLEAR 宏调用点，计量条件不增定义；共享体、隐式成员不迁入。F031:49–56 四声明配对 F097（5254,5351,5364,5371），不在本组重复计数。无本地自由函数、模板或匿名定义。

- [x] <a id="q16-b01"></a>B01 · F031:M007 `CMilCombinedGeometryDuce(__in_ecount(1) CComposition* pComposition, __in_ecount(1) CMilSlaveHandleTable* pHTable)` · 31–38；独占。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b01)
- [x] <a id="q16-b02"></a>B02 · F031:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · 44–47。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b02)
- [x] <a id="q16-b03"></a>B03 · F030:M001 `~CMilCombinedGeometryDuce()` · 28–31，F031:40 virtual；独占。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b03)
- [x] <a id="q16-b04"></a>B04 · F030:M002 `HRESULT GetShapeDataCore(__deref_out_ecount(1) IShapeData** ppShapeData)` · 41–132，F031:64 virtual；独占。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b04)
- [x] <a id="q16-b05"></a>B05 · F031:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)` · 29 → `MemUtils.h:230`。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b05)
- [x] B05 · F031:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)` · 29 → 宏:231。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b05)
- [x] <a id="q16-b06"></a>B06 · F031:M003 `inline void __cdecl operator delete(void* pv)` · 29 → 宏:232。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b06)
- [x] B06 · F031:M004 `inline void __cdecl operator delete[](void* pv)` · 29 → 宏:233。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b06)
- [x] <a id="q16-b07"></a>B07 · F031:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)` · 29 → 宏:234；独占。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b07)
- [x] <a id="q16-b08"></a>B08 · F031:M006 `inline void __cdecl operator delete(void* pv, void*)` · 29 → 宏:235；独占。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b08)

- [x] <a id="q16-s01"></a>S01 · F030:1–27,32–40,133–135 · PCH、计量及注释分隔。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-s01)
- [x] <a id="q16-s02"></a>S02 · F031:1–28,30,39–43,48–69 · 声明配对、缓存形状、生成数据及包含；候选 C2 不计定义。[证据](../../reviews/m03-resources/q16-combined-geometry.md#q16-s02)

<a id="q16-open-evidence"></a>

- [ ] B01–B04 循环寿命、几何消费、失败与曲线；[判据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b01)。
- [ ] B05–B08 实际重载、归堆及异常 ABI；[判据](../../reviews/m03-resources/q16-combined-geometry.md#q16-b05)。
- [ ] S01/S02 实际配置、计量、布局及包含；[判据](../../reviews/m03-resources/q16-combined-geometry.md#q16-s01)。
- [x] <a id="q16-reconciliation"></a>[组末局部对账](../../reviews/m03-resources/q16-combined-geometry.md#q16-reconciliation)（不替代正式门）。
