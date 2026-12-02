# M03/I/Q41 · CGlyphRunRealization

[同组外层与字体缓存](q41-glyph-run-resource.md) · [组任务](../../checklists/m03-resources/checklist-002.md#q41-expansion)。承接 F078:1510–1805，续核 1806–1956、F079:288–468。

## F078 · 生命周期、设备槽及 alpha

- [x] M022 `CGlyphRunRealization::CGlyphRunRealization(__in float scaleX, __in float scaleY, __in bool fAnimationQuality, __in CMilSlaveGlyphCache *pGlyphCacheSlave)`（1519–1537）：保存比例、质量和借用 cache，两帧戳取自 cache；分配宏负责其余零状态。
- [x] M023 `void CGlyphRunRealization::SetAnalysis(__in IDWriteGlyphRunAnalysis *pIDWriteGlyphRunAnalysis)`（1545–1554）：断言旧槽为空，保存并 AddRef，不支持替换。
- [x] M024 `CGlyphRunRealization::~CGlyphRunRealization()`（1565–1577）：删 alpha、删除 SW 与各 D3D 槽对象，再 Release analysis。
- [x] M025 `HRESULT CGlyphRunRealization::GetD3DGlyphRun(UINT index, CD3DGlyphRun** ppD3DGlyphRun)`（1589–1612）：已有槽返回借用地址，否则置空输出并扩到 index；Add 失败透传，已扩槽不回滚。
- [x] M026 `void CGlyphRunRealization::SetD3DGlyphRun(UINT index, CD3DGlyphRun *pRun)`（1629–1640）：断言槽已扩、为空、对象非空，然后存地址，析构负责删除；本体不加锁。
- [x] M027 `void CGlyphRunRealization::SetSWGlyphRun(CSWGlyphRun *pRun)`（1655–1660）：断言旧槽为空、保存对象；无替换清理，同样由析构删除。
- [x] M028 `HRESULT CGlyphRunRealization::EnsureValidAlphaMap(__in const EnhancedContrastTable *pECT)`（1671–1788）：未缓存才分别取得 CT/二值，双非空按子像素矩形并集复制二值后按位 OR CT，单图直接接收，最后登记 cache。第二图失败不在清理释放已取的第一图；并集分配失败发生在 has-maps 置位之后、登记之前；失败时重试及缓存余额待证。
- [x] M029 `void CGlyphRunRealization::DeleteAlphaMap()`（1798–1827）：有标志才清内存与矩形、按旧大小摘 cache、复位再令 SW/D3D 丢弃各自状态；不删除槽对象。
- [x] M030 `HRESULT CGlyphRunRealization::RealizeAlphaBoundsAndTextures(DWRITE_TEXTURE_TYPE textureType, __in_opt const EnhancedContrastTable *pECT, __out UINT32 *pTextureSize, __out RECT *pBoundingBox, __deref_out_ecount_opt(*pTextureSize) BYTE **pAlphaMap)`（1839–1946）：空边界仅写零大小和空图；非空取 DWrite 纹理，横坐标换子像素；CT 可作对比度处理，二值复制成三通道，成功转交块。失败释放局部初始块；二值扩容后的分配没有显式判空，尺寸乘法与实际可达性待证。

## F079 · COM、分配及内联

- [x] M014 `STDMETHOD_(ULONG, AddRef)(void)`（304）：委派 InternalAddRef。
- [x] M015 `STDMETHOD_(ULONG, Release)(void)`（304）：委派 InternalRelease。
- [x] M016 `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`（304）：委派 InternalQueryInterface；宏共享体见 `milcom.h:53–57`。
- [x] M017 `STDMETHOD(HrFindInterface)(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`（306–309）：固定 E_NOTIMPL，不写输出，不等同基类 QueryInterface。
- [x] M018 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`（311）：同堆零填充。
- [x] M019 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`（311）：同堆零填充数组。
- [x] M020 `inline void __cdecl operator delete(void* pv)`（311）：同堆释放。
- [x] M021 `inline void __cdecl operator delete[](void* pv)`（311）：同堆数组释放。
- [x] M022 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`（311）：清零调用者区域、返原址。
- [x] M023 `inline void __cdecl operator delete(void* pv, void*)`（311）：匹配定位构造失败释放，共享宏见 Q40。
- [x] M024 `float GetScaleX() const`（322）：返回实际 X 比例。
- [x] M025 `float GetScaleY() const`（323）：返回实际 Y 比例。
- [x] M026 `CRectF<CoordinateSpace::LocalRendering> const& GetBoundingRect() const`（324）：借用存储矩形，不求界限。
- [x] M027 `CSWGlyphRun* GetSWGlyphRun() const`（327）：借用可空 SW 槽。
- [x] M028 `UTC_TIME CreatedFrame() const`（333–336）：返回创建帧。
- [x] M029 `UTC_TIME LastUsedFrame() const`（338–341）：返回最近使用帧。
- [x] M030 `bool IsAnimationQuality() const`（343–346）：返回质量标记。
- [x] M031 `float LastFulfilledScaleX() const`（348–352）：动画断言后读 X。
- [x] M032 `float LastFulfilledScaleY() const`（354–358）：动画断言后读 Y。
- [x] M033 `void SetLastFulfilledScale(float x, float y)`（360–365）：动画断言后存请求比例，不改实现比例。
- [x] M034 `void UpdateLastUsedFrame()`（367–380）：借用 cache 更新帧，has-maps 时摘链再入链以调整顺序。
- [x] M035 `bool HasAlphaMaps()`（383–386）：读标志，不校验登记与缓冲。
- [x] M036 `void GetAlphaMap(__deref_out_ecount(*pAlphaMapSize) BYTE **ppAlphaMap, __out UINT32 *pAlphaMapSize, __out RECT *pBoundingBox)`（390–400）：断言 has-maps，返借用地址和尺寸/边界，不移交。
- [x] M037 `UINT32 GetTextureSize() const`（402–405）：读字节大小。
- [x] M038 `bool IsBiLevelOnly() const`（407–410）：读二值标志，解释须结合有效 alpha 状态。
- [x] M039 `IDWriteGlyphRunAnalysis *GetAnalysisNoRef()`（412–415）：借用分析引用。

## 支持和结算

- S01/F078：包含、计量、常量/静态缓存初值与 trace 调用；S02/F079：前置声明、状态字段、静态字体槽和 `TEXT_DEBUG` 条件语句宏（24–35）。启用时 trace 可断点，禁用为空；宏非独立方法，调用所在本体不拆键。实际配置、缓存锁和 DWrite ABI 待证。
- 原 WpfGfx 类限定名搜索无额外本体或 Q51 回挂。候选沿已定位 `GeneratedGlyphAlpha.cs:111`；未证双图并集、DPI/缓存回退、设备槽或失败时登记等价。待分别对照空图、两图、两步分配失败、重试与析构；不新增 Confirmed/NotImplemented。
- 9 外置＋26 头内＝35 定义；Q41 组 34＋35＝69 定义、2 支持片。整类显式本体已对账，正式门未勾，四格 NotRun，Stage3GlobalLocked。
