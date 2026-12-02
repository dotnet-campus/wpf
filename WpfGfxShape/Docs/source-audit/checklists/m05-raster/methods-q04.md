# M05 Q04 紧凑组账：bounds 状态 → 绘制入口 → 结果

[组门](checklist-001.md#L22) · [原队列](../../plans/m05-raster/queue-001.md#L15) · [物理归属](../../inventory/m05-raster/files-001.md#L18-L19) · [类进度](class-progress.md)。F007=`core/sw/swlib/boundsrt.cpp`，F008=`core/sw/boundsrt.h`。仅正常兼容性静态交付；四格 NotRun，Stage3GlobalLocked。

<a id="q04-bounds-state"></a>
## B01 · `CSwRenderTargetGetBounds`：寿命、对象身份及 bounds 状态

- [x] `HRESULT CSwRenderTargetGetBounds::Create(__deref_out_ecount(1) CSwRenderTargetGetBounds **ppRT)` · F007:38–59 ↔ F008:187–189 · [B01](#q04-bounds-state)：分配后 AddRef、初始化，再交出引用；失败经统一清理，不发布对象。
- [x] `STDMETHODIMP CSwRenderTargetGetBounds::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · F007:71–93 ↔ F008:215 · [B01](#q04-bounds-state)：识别内部及 MIL 渲染目标接口；不匹配为 E_NOINTERFACE，空输出为 E_INVALIDARG；辅助体不自行 AddRef。
- [x] `HRESULT CSwRenderTargetGetBounds::GetNumQueuedPresents(__out_ecount(1) UINT *puNumQueuedPresents)` · F007:105–113 ↔ F008:39–41 · [B01](#q04-bounds-state)：写零并返回成功，本对象不排队呈现。
- [x] `CSwRenderTargetGetBounds::CSwRenderTargetGetBounds()` · F007:125–129 ↔ F008:31 · [B01](#q04-bounds-state)：单位设备矩阵与空累积范围。
- [x] `CSwRenderTargetGetBounds::~CSwRenderTargetGetBounds()` · F007:141–143 ↔ F008:32 · [B01](#q04-bounds-state)：析构体无自有设备清理；基类寿命另归属。
- [x] `HRESULT CSwRenderTargetGetBounds::HrInit()` · F007:155–164 ↔ F008:219 · [B01](#q04-bounds-state)：更新唯一计数，重置单位矩阵和累积范围，返回 S_OK。
- [x] `STDMETHODIMP_(VOID) CSwRenderTargetGetBounds::GetBounds(__out_ecount(1) MilRectF * const pBounds)` · F007:176–182 ↔ F008:45–47 · [B01](#q04-bounds-state)：带未使用诊断，写无限范围，不是累积结果接口。
- [x] `__outro_ecount(1) const CMILMatrix *CSwRenderTargetGetBounds::GetDeviceTransform() const` · F007:268–271 ↔ F008:69 · [B01](#q04-bounds-state)：返回随对象存续的只读单位矩阵指针，不转移所有权。
- [x] `VOID CSwRenderTargetGetBounds::ResetBounds()` · F008:179–181 · [B01](#q04-bounds-state)：累积置空，不创建目标表面。
- [x] `const MilRectF &CSwRenderTargetGetBounds::GetAccumulatedBounds() const` · F008:183–185 · [B01](#q04-bounds-state)：借用内部累积状态，并非复制快照。

上述定义无局部预处理、设备操作或锁；COM/堆宏与绘制另片。**Q04-NE01（owner M05/Q04）**：候选根按 `CSwRenderTargetGetBounds|class GeneratedGeometryBounds` 搜得 `Core/GeneratedGeometryBounds.cs`，实际核 :5–21：每次 TryGet 新建累积器，空结果出 default，按值交出矩形；它是几何入口，不证明覆盖整个原渲染目标/COM 合同。静态验收先匹配实际消费者，再比较空/重置/连续绘制的累积结果和矩阵约定；弥合有效范围语义，不把无限 GetBounds 与空累积混作同一接口。

<a id="q04-bitmap"></a>
## B02 · `CSwRenderTargetGetBounds`：位图范围与累积

- [x] `STDMETHODIMP CSwRenderTargetGetBounds::DrawBitmap(__inout_ecount(1) CContextState *pContextState, __inout_ecount(1) IWGXBitmapSource *pIBitmap, __inout_ecount_opt(1) IMILEffectList *pIEffect)` · F007:283–333 ↔ F008:73–77 · [B02](#q04-bitmap)：源矩形有效标志置位则使用该矩形，否则取位图尺寸，按 `[0,width]×[0,height]` 构造局部范围。由 `WorldToDevice` 变换外包矩形，再交同一上下文的 aliased clip；`GetSize` 失败时直接返回，不向累积写入。此体不应用 effect，不读写像素。
- [x] `void CSwRenderTargetGetBounds::AddBounds(__in_ecount(1) const CMilRectF &rcBounds, __in_ecount(1) const CAliasedClip &aliasedClip)` · F007:725–755 ↔ F008:193–196 · [B02](#q04-bitmap)：忽略非良序边界；null clip 直接并入，有 clip 则先交再并，不把 clip 自身当绘制范围。

不转移位图或裁剪所有权，无本地条件分支、锁或设备调用。候选实读 `Direct3D9SoftwareImageRenderer.cs:144–151,325–339` 是查询位图尺寸并输出像素的邻近入口，不是已证 bounds-only 映射；B01 的几何累积器也不是位图消费者证明。Q04-NE01 以默认/显式源矩形、仿射变换、裁剪相交/全裁及连续两次绘制的并集作为静态验收判据，先定位同一目标消费者。

<a id="q04-draw-bounds"></a>
## B03 · `CSwRenderTargetGetBounds`：网格、路径及字形边界

- [x] `STDMETHODIMP CSwRenderTargetGetBounds::DrawMesh3D(__inout_ecount(1) CContextState *pContextState, __inout_ecount_opt(1) BrushContext *pBrushContext, __inout_ecount(1) CMILMesh3D *pMesh3D, __inout_ecount_opt(1) CMILShader *pShader, __inout_ecount_opt(1) IMILEffectList *pIEffect)` · F007:345–406 ↔ F008:81–87 · [B03](#q04-draw-bounds)：合成 3D 上下文变换、取网格包围盒并投影到 PageInPixels，然后做 B02 裁剪并集。此处不以 shader 非空为条件；取盒 HRESULT 透传，投影抛出进入 E_FAIL；不宣称可拦截终止进程。
- [x] `STDMETHODIMP CSwRenderTargetGetBounds::DrawPath(__inout_ecount(1) CContextState *pContextState, __inout_ecount_opt(1) BrushContext *pBrushContext, __inout_ecount(1) IShapeData *pShape, __inout_ecount_opt(1) CPlainPen *pPen, __inout_ecount_opt(1) CBrushRealizer *pStrokeBrush, __inout_ecount_opt(1) CBrushRealizer *pFillBrush)` · F007:419–467 ↔ F008:91–98 · [B03](#q04-draw-bounds)：无画刷不累积；有填充或描边时按 WorldToDevice 取紧边界，描边才传 pen，Flat dash cap 使用本地 solid 副本；成功后裁剪并入，失败透传。
- [x] `STDMETHODIMP CSwRenderTargetGetBounds::DrawGlyphs(__inout_ecount(1) DrawGlyphsParameters &pars)` · F007:492–507 ↔ F008:120–122 · [B03](#q04-draw-bounds)：仅有画刷才把已有的 PageInPixels 字形范围按上下文裁剪并入；不重复布局，返回 S_OK。

均不取得参数所有权、不更新像素表面，不新增锁或设备操作，无方法内预处理。候选 `GeneratedGeometryBounds.cs:5–42` 仅证几何累积入口；本窗口未证 3D、字形或原 paint 路由对应。Q04-NE01 分别对照投影盒裁剪、无画刷跳过和实线描边紧边界；与 M04、M07、M09 的实际调用绑定仍待证，不改变其归属。

<a id="q04-interfaces"></a>
## B04 · 视频与边界目标能力

以下均为 `CSwRenderTargetGetBounds` 的成员，[本批证据](#q04-interfaces)。

- [x] `STDMETHODIMP DrawVideo(__inout_ecount(1) CContextState *pContextState, __inout_ecount_opt(1) IAVSurfaceRenderer *pSurfaceRenderer, __inout_ecount_opt(1) IWGXBitmapSource *pBitmapSource, __inout_ecount_opt(1) IMILEffectList *pIEffect)` · F007:646–711 ↔ F008:124–129：显式源矩形优先，否则采表面内容矩形或位图尺寸；变换到设备坐标后裁剪并入。查询失败透传，不写累积；不取帧或应用效果。
- [x] `STDMETHODIMP Clear(__in_ecount_opt(1) const MilColorF *pColor, __in_ecount_opt(1) const CAliasedClip *pAliasedClip)` · F007:194–205 ↔ F008:49–52：诊断后 E_NOTIMPL，不清空累积。
- [x] `STDMETHODIMP Begin3D(__in_ecount(1) MilRectF const &rcBounds, MilAntiAliasMode::Enum AntiAliasMode, bool fUseZBuffer, FLOAT rZ)` · F007:219–238 ↔ F008:54–59：忽略传入范围及 Z，返回成功，不创建 3D 表面。
- [x] `STDMETHODIMP End3D()` · F007:250–255 ↔ F008:61–62：无状态，返回成功。
- [x] `HRESULT DrawInfinitePath(__inout_ecount(1) CContextState *pContextState, __inout_ecount(1) BrushContext *pBrushContext, __inout_ecount(1) CBrushRealizer *pFillBrush)` · F007:469–480 ↔ F008:102–106：诊断后 E_NOTIMPL，不累积无限范围。
- [x] `STDMETHOD(ComposeEffect)(__inout_ecount(1) CContextState *pContextState, __in_ecount(1) CMILMatrix *pScaleTransform, __inout_ecount(1) CMilEffectDuce *pEffect, UINT uIntermediateWidth, UINT uIntermediateHeight, __in_opt IMILRenderTargetBitmap *pImplicitInput)` · F008:108–115：E_NOTIMPL，不合成。
- [x] `STDMETHODIMP CreateRenderTargetBitmap(UINT width, UINT height, IntermediateRTUsage usageInfo, MilRTInitialization::Flags dwFlags, __deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap, __in_opt DynArray<bool> const *pActiveDisplays)` · F007:520–533 ↔ F008:131–138：断言后 E_NOTIMPL，不创建输出。
- [x] `STDMETHODIMP BeginLayer(__in_ecount(1) MilRectF const &LayerBounds, MilAntiAliasMode::Enum AntiAliasMode, __in_ecount_opt(1) IShapeData const *pGeometricMask, __in_ecount_opt(1) CMILMatrix const *pGeometricMaskToTarget, FLOAT flAlphaScale, __in_ecount_opt(1) CBrushRealizer *pAlphaMask)` · F007:546–563 ↔ F008:140–147：E_NOTIMPL，不压层。
- [x] `STDMETHODIMP EndLayer()` · F007:576–580 ↔ F008:149–150：E_NOTIMPL，不弹层。
- [x] `STDMETHODIMP_(void) EndAndIgnoreAllLayers()` · F007:593–597 ↔ F008:152–153：空操作。
- [x] `STDMETHODIMP ReadEnabledDisplays(__inout DynArray<bool> *pEnabledDisplays)` · F007:609–618 ↔ F008:155–157：断言后 E_NOTIMPL，不修改数组。
- [x] `UINT GetRealizationCacheIndex()` · F007:629–635 ↔ F008:177：诊断后返回 InvalidToken。
- [x] `STDMETHOD(GetType)(__out DWORD *pRenderTargetType)` · F008:162–166：写 BoundsRenderTarget 并成功。
- [x] `STDMETHOD(SetClearTypeHint)(__in bool forceClearType)` · F008:170–175：接受提示但不改变结果，返回成功。

无方法内配置分支、额外锁或设备资源所有权。B01 候选 `GeneratedGeometryBounds.cs:5–21` 只证值累积入口，不能映射视频来源和此目标的能力返回值。NE01 对照显式/默认视频源矩形及裁剪后的累积，再核调用方是否避开不支持的层、效果及呈现能力；不把原 E_NOTIMPL 冒充候选缺实现。

<a id="q04-closeout"></a>
## B05 · COM／堆宏与局部组末

以下为 `CSwRenderTargetGetBounds` 成员。[本批证据](#q04-closeout)：F008:37 对应 `common/shared/milcom.h:53–57`；F008:35 的分配宏与 Q03 B02 同源。

- [x] `STDMETHOD_(ULONG, AddRef)(void)` · COM 展开 54：转 `InternalAddRef`，返回基类计数结果。
- [x] `STDMETHOD_(ULONG, Release)(void)` · COM 展开 55：转 `InternalRelease`，不在包装器中追加引用。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` · COM 展开 56–57：转 `InternalQueryInterface`，不将 B01 的查找辅助等同整个 QI 合同。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · 堆展开 222：以本类 tag 在 ProcessHeap 分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · 堆展开 223：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)` · 堆展开 224：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)` · 堆展开 225：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · 堆展开 226：返回原地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)` · 堆展开 227：对应 placement 释放重载。

物理支持：F007:23–25 使用 `precomp.hpp` 并定义计量 tag，`swlib/sw.vcxproj:62` 明列 F007；PCH :64 引 `sw.h`，其 :67 引 F008。F008 的声明与 F007 定义去重，内联和宏按调用点计，不展开到基类方法或共享堆体。计量条件沿用 Q01 B06，实际构建绑定未验证。

局部对账：F007 24 个手写体，F008 5 个手写内联及 9 个宏成员，共 38 个定义、1 类、2 物理支持片，无新增布局或自由函数。B01 候选是托管值累积器，不是原 COM 生命周期的证明；NE01 仍需匹配实际消费者与视频、网格、路径、字形边界语义。Q04 局部文本已对账，正式门不勾；不阻塞 Q05 独立刷子片。
