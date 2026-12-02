# M03/B/Q14 缓存模式基类签名、支持与待证

[任务](checklist-001.md#q14-expansion) · [队列](../../plans/m03-resources/queue-001.md#L24) · [物理](../../inventory/m03-resources/files-001.md#L37) · [组账](../../reviews/m03-resources/q14-cache-mode.md)。F026 `CacheMode.cpp:1–16` 仅 PCH、计量及注释；F027 `CacheMode.h:1–50` 有三个显式内联和 31 行六个 CLEAR 宏成员。已全文核对两文件。计量条件不改变定义数；宏体、隐式成员和派生定义不重计。以下签名均属 `CMilCacheModeDuce`。

- [x] <a id="q14-b01"></a>B01 · F027:M007 `CMilCacheModeDuce(__in_ecount(1) CComposition* pComposition)` · 33–36，protected。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b01)
- [x] B01 · F027:M008 `CMilCacheModeDuce()` · 38，protected。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b01)
- [x] B01 · F027:M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · 43–46。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b01)
- [x] <a id="q14-b02"></a>B02 · F027:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)` · 31 → `MemUtils.h:230`。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b02)
- [x] B02 · F027:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)` · 31 → 宏:231。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b02)
- [x] <a id="q14-b03"></a>B03 · F027:M003 `inline void __cdecl operator delete(void* pv)` · 31 → 宏:232。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b03)
- [x] B03 · F027:M004 `inline void __cdecl operator delete[](void* pv)` · 31 → 宏:233。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b03)
- [x] <a id="q14-b04"></a>B04 · F027:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)` · 31 → 宏:234；独占。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b04)
- [x] <a id="q14-b05"></a>B05 · F027:M006 `inline void __cdecl operator delete(void* pv, void*)` · 31 → 宏:235；独占。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-b05)

- [x] <a id="q14-s01"></a>S01 · F026 全段，PCH/计量；零方法。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-s01)
- [x] <a id="q14-s02"></a>S02 · F027:1–30,32,37,39–42,47–50：声明、布局及包含；无额外定义。[证据](../../reviews/m03-resources/q14-cache-mode.md#q14-s02)

<a id="q14-open-evidence"></a>

- [ ] B01 实际初始化、组合寿命及类型映射；[判据](../../reviews/m03-resources/q14-cache-mode.md#q14-b01)。
- [ ] B02–B05 实际重载、归堆及异常 ABI；[判据](../../reviews/m03-resources/q14-cache-mode.md#q14-b02)。
- [ ] 两支持片实际配置、包含与组合字段布局；[判据](../../reviews/m03-resources/q14-cache-mode.md#q14-s01)。
- [x] <a id="q14-reconciliation"></a>[局部双向对账](../../reviews/m03-resources/q14-cache-mode.md#q14-reconciliation)（不替代正式验收）。
