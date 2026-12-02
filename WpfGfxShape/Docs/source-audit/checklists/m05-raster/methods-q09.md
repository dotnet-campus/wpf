# M05 Q09：缓存键 → 实现寿命 → 失效

[组门](checklist-001.md#L47) · [类进度](class-progress.md)。F017=`core/sw/swlib/SwBitmapCache.cpp`，F018=`core/sw/SwBitmapCache.h`。仅正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q09-entry"></a>
## B01 · `CSwBitmapCache::FormatCacheEntry` 与 `CacheEntry`

- [x] `CSwBitmapCache::FormatCacheEntry::FormatCacheEntry()` · F017:270–277 ↔ F018:128 · [B01](#q09-entry)：格式 Undefined；DBG 才将轮转淘汰索引置零。
- [x] `CSwBitmapCache::FormatCacheEntry::~FormatCacheEntry()` · F017:289–296 ↔ F018:129 · [B01](#q09-entry)：归还每个尺寸项持有的源引用。
- [x] `inline void * __cdecl CSwBitmapCache::FormatCacheEntry::operator new(size_t, void *pv)` · F018:125 · [B01](#q09-entry)：placement 直接返回给定地址，用于原地重建。
- [x] `inline void __cdecl CSwBitmapCache::FormatCacheEntry::operator delete(void *, void *)` · F018:126 · [B01](#q09-entry)：空 placement 释放重载，不释放外层对象存储。
- [x] `bool CSwBitmapCache::FormatCacheEntry::CheckSizeLayoutMatch(__in_ecount(1) CSwBitmapColorSource::CacheSizeLayoutParameters &oCachedParams, __in_ecount(1) CSwBitmapColorSource::CacheSizeLayoutParameters &oNewParams, __out_ecount(1) bool &fNewParamsNotContained)` · F017:307–335 ↔ F018:137–141 · [B01](#q09-entry)：宽高相等即匹配，外部布尔始终 false；对子矩形只断言，不宣称实现子矩形校验。
- [x] `void CSwBitmapCache::FormatCacheEntry::GetSetBitmapColorSource(__inout_ecount(1) CSwBitmapColorSource::CacheParameters &oParams, __deref_inout_ecount_opt(1) CSwBitmapColorSource * &pbcs)` · F017:351–537 ↔ F018:130–133 · [B01](#q09-entry)：外层先择格式槽；非空 pbcs 替换存储，空 pbcs 命中有效实现则回填尺寸参数并 AddRef；失效实现 Release 并清槽。未匹配时可建占位/存储并持引用；AddMultiple 未成功不发布新项，无 HRESULT。强制子矩形失效路径在当前匹配器输出下不触发。DBG 可按 tag 限制增长并轮转淘汰，另有增长诊断；不当成发布配置。

`CSwBitmapCache::CacheEntry`（F018:105–109）由尺寸布局与源指针组成，是尺寸槽布局，未见显式方法；引用由 FormatCacheEntry 管理，独立计一个布局结构。以上无独立锁、设备调用或跨组引用计数实现扩审。**Q09-NE01（owner M05/Q09）**：沿原 C4 候选范围，`SoftwareBrushRealization.cs:20–37` 只证明 bitmap cache brush 进入捕获，不证明按格式/宽高复用。下一步沿调用者核缓存键及实现；对照重复同尺寸、尺寸/格式切换、已失效同键及重新获取的像素与引用存续。局部 6 个定义、1 个嵌套方法类、1 布局结构；外层缓存见 B02。

<a id="q09-closeout"></a>
## B02 · `CSwBitmapCache` 外层归属、寿命与局部组末

以下均为 `CSwBitmapCache` 成员，[本批证据](#q09-closeout)。

- [x] `HRESULT GetBitmapColorSource(__inout_ecount(1) IWGXBitmapSource *pIBitmapSource, __inout_ecount(1) IWGXBitmap *pBitmap, __inout_ecount(1) CSwBitmapColorSource::CacheParameters &oParams, __deref_out_ecount(1) CSwBitmapColorSource * &pbcs, __inout_ecount_opt(1) IMILResourceCache *pICacheAlternate)` · F017:48–76 ↔ F018:24 起：先取缓存再取实现，清理临时缓存引用并透传结果。
- [x] `HRESULT GetCache(__inout_ecount_opt(1) IWGXBitmap *pBitmap, __inout_ecount_opt(1) IMILResourceCache *pICacheAlternate, __deref_out_ecount(1) CSwBitmapCache **ppSwBitmapCache)` · F017:94–154 ↔ F018:34 起：优先位图 QI 支持的资源缓存，否则取备用；退回暂取引用，按软件 realization 索引读取。无缓存返回 WGXERR_GENERIC_IGNORE；无既有项则创建，SetResource 失败不覆盖当前对象可返回的结果。
- [x] `CSwBitmapCache(__in_ecount_opt(1) IWGXBitmap *pBitmap)` · F017:167–179 · 保留不持引用的位图，在 DBG 以该位图初始化源关联，其他为空。
- [x] `~CSwBitmapCache()` · F017:191–193 · 空体，嵌套成员析构归 B01。
- [x] `HRESULT ChooseBitmapColorSource(__inout_ecount(1) IWGXBitmapSource *pIBitmapSource, __inout_ecount(1) CSwBitmapColorSource::CacheParameters &oParams, __out_ecount(1) CSwBitmapColorSource * &pbcs)` · F017:206–257 · 源身份变化时在非首次使用下清缓存；按浮点/其他选二槽之一，命中走 B01，未命中创实现后尝试缓存。
- [x] `bool IsValid() const` · F018 `IsValid` 内联：外层缓存返回 true，不代表内部实现都有效。
- [x] `MIL_FORCEINLINE void CleanCache()` · F018 `CleanCache` 内联：两个格式成员各原地析构并重建。
- [x] `STDMETHOD_(ULONG, AddRef)(void)` · F018 `DEFINE_REF_COUNT_BASE` / `RefCountBase.h:75`：转基类引用递增。
- [x] `STDMETHOD_(ULONG, Release)(void)` · 同调用点 / 展开 76：转基类释放。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · F018 堆宏 / `MemUtils.h:222`：本类 tag 进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · 同宏 / 223：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)` · 同宏 / 224：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)` · 同宏 / 225：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · 同宏 / 226：返回给定地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)` · 同宏 / 227：对应 placement 释放重载。

F017 项目列于 `sw.vcxproj:66`，PCH → `sw.h:75` 引 F018；DBG tag/阈值只作支持。F018 声明、内联与宏调用点归本组，源实现属 Q10。两文件共 **21 个签名、2 个方法类、1 个布局结构、2 个支持片**（F017 9、F018 12；其中新增 6 个堆宏与 2 个引用计数宏成员）。无独立设备操作或锁。候选 `SoftwareBrushRealization.cs:20–37` 尚不足以证明相同缓存所有者、位图替换清理及跨格式复用；NE01 保留这些判据和配置待证。本地对账完成，不勾正式门，不阻塞 Q10。
