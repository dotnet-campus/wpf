# M02-S2-Q19：字形缓存桥

[组](checklist-001.md#q19-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L30) · [物理登记](../../inventory/m02-composition/files-001.md#L45) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/E/Q19。

已实读 `core/uce/glyphcacheslave.cpp:1–317` 与 `glyphcacheslave.h:1–114`；配对声明去重，F033 枚举 11 个定义，F034 含两个类内方法及六个类内宏运算符。签名省略 SAL。计量声明/定义、`IFC_NO_REPORT` 分支宏、数据成员、typedef 和 PCH 是支持证据，不另计方法。宏定义源 `shared/util/UtilLib/MemUtils.h:229–235` 不迁移 owner，八个头定义只计本类实例。

- [x] <a id="q19-b01"></a>B01 · **F033:M001** `CMilSlaveGlyphCache::CMilSlaveGlyphCache(CComposition* pComposition)` · 29–39。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b01)
- [x] **F033:M003** `CMilSlaveGlyphCache::~CMilSlaveGlyphCache()` · 84–87，同 B01。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b01)
- [x] <a id="q19-b02"></a>B02 · **F033:M002** `static HRESULT CMilSlaveGlyphCache::Create(CComposition* pComposition, CMilSlaveGlyphCache** ppGlyphCache)` · 48–75，独占。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b02)
- [x] <a id="q19-b03"></a>B03 · **F033:M004** `void CMilSlaveGlyphCache::TrimCache()` · 96–132，独占；`#ifdef DBG` 计量断言。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b03)
- [x] <a id="q19-b04"></a>B04 · **F033:M005** `void CMilSlaveGlyphCache::ProcessPendingAnimations()` · 144–171，独占。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b04)
- [x] <a id="q19-b05"></a>B05 · **F033:M006** `UTC_TIME CMilSlaveGlyphCache::GetCurrentRealizationFrame()` · 182–196。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b05)
- [x] **F033:M011** `UINT CMilSlaveGlyphCache::FindAnimatingGlyphRunIndex(const CGlyphRunResource* pGlyphRunResource) const` · 304–315，同 B05。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b05)
- [x] <a id="q19-b06"></a>B06 · **F033:M007** `HRESULT CMilSlaveGlyphCache::RequestSubsequentPass(CGlyphRunResource* pGlyphRunResource)` · 207–229，独占。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b06)
- [x] <a id="q19-b07"></a>B07 · **F033:M008** `void CMilSlaveGlyphCache::UnRegisterForSubsequentPass(const CGlyphRunResource* pGlyphRunResource)` · 240–255；`#ifdef DBG` 核 RemoveAt 结果。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b07)
- [x] <a id="q19-b08"></a>B08 · **F033:M009** `void CMilSlaveGlyphCache::AddRealization(CGlyphRunRealization* pRealization, UINT32 textureSize)` · 265–276。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b08)
- [x] **F033:M010** `void CMilSlaveGlyphCache::RemoveRealization(CGlyphRunRealization* pRealization, UINT32 textureSize)` · 285–294，同 B08。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b08)
- [x] <a id="q19-b09"></a>B09 · **F034:M001** `inline void* __cdecl CMilSlaveGlyphCache::operator new(size_t cb)` · h:27 / 宏。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b09)
- [x] **F034:M002** `inline void* __cdecl CMilSlaveGlyphCache::operator new[](size_t cb)` · h:27 / 宏。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b09)
- [x] **F034:M003** `inline void __cdecl CMilSlaveGlyphCache::operator delete(void* pv)` · h:27 / 宏。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b09)
- [x] **F034:M004** `inline void __cdecl CMilSlaveGlyphCache::operator delete[](void* pv)` · h:27 / 宏。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b09)
- [x] <a id="q19-b10"></a>B10 · **F034:M005** `inline void* __cdecl CMilSlaveGlyphCache::operator new(size_t cb, void* pv)` · h:27 / 宏。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b10)
- [x] **F034:M006** `inline void __cdecl CMilSlaveGlyphCache::operator delete(void* pv, void*)` · h:27 / 宏，同 B10。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b10)
- [x] <a id="q19-b11"></a>B11 · **F034:M007** `void CMilSlaveGlyphCache::ValidateCache()` · h:40–43。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b11)
- [x] **F034:M008** `IDWriteFactory* CMilSlaveGlyphCache::GetDWriteFactoryNoRef()` · h:74–77，同 B11。[证据](../../reviews/m02-composition/q19-glyph-cache.md#q19-b11)
- [x] <a id="q19-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q19-glyph-cache.md#q19-reconciliation)，不代替正式验收。

- [ ] 支持/映射正式处置：PCH、计量与实际 DBG 条件，缓存对象/借用指针、DWrite、帧与后续回调的真实生产绑定及 ABI；四格 NotRun，Stage3GlobalLocked。
