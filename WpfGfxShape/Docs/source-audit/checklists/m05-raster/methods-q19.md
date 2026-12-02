# M05 Q19：软件表面状态、绘制与层

[组门](checklist-001.md#L96) · [类进度](class-progress.md)。F037=`core/sw/swlib/swsurfrt.cpp`，F038=`core/sw/swsurfrt.h`。仅正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q19-layer-data"></a>
## B01 · `CSwRenderTargetLayerData` 的层位图寿命

- [x] `CSwRenderTargetLayerData::CSwRenderTargetLayerData()` · F038:22–25 · [B01](#q19-layer-data)：`m_pSourceBitmap` 置空，未取得源引用。
- [x] `CSwRenderTargetLayerData::~CSwRenderTargetLayerData()` · F038:27–30 · [B01](#q19-layer-data)：若有持有的源接口则释放；不推断何时复制或重新绑定层数据。

F038:19–36 是有显式方法的结构类型，仅计一次，不再另计纯布局；F038:39–42 用它参数化表面目标基类。无本地宏、锁、设备操作。候选 `Direct3D9SoftwareRenderTargetSurface.cs:336–347` 已见锁定区域与目标执行，但不是层位图所有权证据。**Q19-NE01**：须沿原/候选 BeginLayer、EndLayer 确认谁建立及持有层源；对照正常开始、提交、空层与销毁时的状态，并以源释放与可见像素作验收。本片 1 类型、2 定义，物理支持留组内。

<a id="q19-surface-lifetime"></a>
## B02 · `CSwRenderTargetSurface` 绑定、锁和释放

- [x] `CSwRenderTargetSurface::CSwRenderTargetSurface(DisplayId associatedDisplay)` · F037:22–36 · [B02](#q19-surface-lifetime)：显示标识交基类；表面、锁、位数据及 3D 目标置空；DBG_ANALYSIS 初始化 3D 区间标记。
- [x] `void CSwRenderTargetSurface::CleanUp(BOOL fRelease3DRT)` · F037:38–58 · [B02](#q19-surface-lifetime)：释放表面和中间缓冲，按标志释放 3D 目标；要求调用前已解锁，不把置空当成释放活动锁。
- [x] `CSwRenderTargetSurface::~CSwRenderTargetSurface()` · F037:60–63 · [B02](#q19-surface-lifetime)：以 TRUE 调清理，包含 3D 目标。
- [x] `HRESULT CSwRenderTargetSurface::SetSurface(__in_ecount(1) IWGXBitmap *pISurface)` · F037:65–151 · [B02](#q19-surface-lifetime)：先清旧表面但暂留 3D 目标，持新表面引用并更新 resize token；查询尺寸、格式与 DPI，设置设备变换/每像素字节，分配中间缓冲、初始化基类并按需调整 3D 尺寸。失败全清，不恢复旧表面；scRGB 调用与 Q18 B05 目前 setter 能力须分开判读。
- [x] `HRESULT CSwRenderTargetSurface::LockInternalSurface(__in_ecount_opt(1) const WICRect *pRect, DWORD dwLockFlags)` · F037:164–212 · [B02](#q19-surface-lifetime)：默认全表面，透传区域及 flags，保存锁、stride 与借用地址；失败经 Unlock 清理。DBG 校验锁尺寸，不当成发布校验。
- [x] `void CSwRenderTargetSurface::UnlockInternalSurface()` · F037:226–232 · [B02](#q19-surface-lifetime)：先清借用地址再归还锁；可在锁失败后调用。

候选读取边界 `Direct3D9SoftwareRenderTargetSurface.cs:321–347` 仅证锁定范围和地址步进消费者。Q19-NE01 对照正常换表面、锁/释放、失败后状态、DPI 变换及中间缓冲生命周期，不以对象表示相同作为验收。6 条定义，类仍部分完成。

<a id="q19-clear-3d"></a>
## B03 · 清屏、裁剪和 3D 区间

以下均为 `CSwRenderTargetSurface` 成员，[本批证据](#q19-clear-3d)。

- [x] `STDMETHODIMP Clear(__in_ecount_opt(1) const MilColorF *pColor, __in_ecount_opt(1) const CAliasedClip *pAliasedClip)` · F037:247–276：空色不清，其他取写锁后调用清屏体；统一解锁，步进诊断在其后。
- [x] `HRESULT ClearLockedSurface(__in_ecount(1) const MilColorF *pColor, __in_ecount_opt(1) const CAliasedClip *pAliasedClip)` · F037:278–396：clip 与表面取交，空交不写。32 位快速按行填色并标脏，PBGRA 才预乘；其余走 Q18 栅格器，浮点分支的 RIP 不是另一条快速写入。调用要求已锁。
- [x] `STDMETHODIMP Begin3D(__in_ecount(1) MilRectF const &rcBounds, MilAntiAliasMode::Enum AntiAliasMode, bool fUseZBuffer, FLOAT rZ)` · F037:407–515：锁读写，按需建 3D 目标，传裁剪范围及 Z 参数；失败解锁，创建阶段 NOTAVAILABLE/NOTFOUND 可转成不绘制成功。步进和 ANALYSIS 仅各自条件启用。
- [x] `STDMETHODIMP End3D()` · F037:525 起：无 3D 目标跳过；有目标而无缓冲返回 INVALIDCALL，否则委托合成；统一解锁及清理 3D 资源，重置条件诊断标志。
- [x] `bool UpdateCurrentClip(__in_ecount(1) const CAliasedClip &aliasedClip, __out_ecount(1) CRectClipper *pRectClipperOut)` · F037:588 附近：基类成功才复制当前 clip 给 Q11 clipper，失败不写。
- [x] `bool HasAlpha() const` · F037:612 附近：断言 32 位 PBGRA/BGR，按 PBGRA 判真，不泛化为任意格式的 alpha 查询。

候选 `Direct3D9SoftwareRenderTargetSurface.cs:954–955,1069 起` 有颜色转换入口，不证明清屏范围、锁或 3D 合同。NE01 对照空交、正常 clip、预乘和失效区；3D 以成功结束、不可用时不绘制及锁归还为验收，实际调用链待证。

<a id="q19-draw"></a>
## B04 · 位图、网格与路径绘制

以下均归 `CSwRenderTargetSurface`，[本批证据](#q19-draw)。`C`=`__inout_ecount(1) CContextState *pContextState`，`B`=`__inout_ecount_opt(1) BrushContext *pBrushContext`，`E`=`__inout_ecount_opt(1) IMILEffectList *pIEffect`，`Pen`=`__inout_ecount_opt(1) CPlainPen *pPen`，`Stroke`/`Fill`=`__inout_ecount_opt(1) CBrushRealizer *pStrokeBrush`/`*pFillBrush`。

- [x] `STDMETHODIMP DrawBitmap(C, __inout_ecount(1) IWGXBitmapSource *pIBitmap, E)` · F037:635–683：空 clip 不绘制，否则读写锁后转 Q18；无论是否进入绘制都走解锁出口。
- [x] `STDMETHODIMP DrawMesh3D(C, B, __inout_ecount(1) CMILMesh3D *pMesh3D, __inout_ecount_opt(1) CMILShader *pShader, E)` · F037:699 起：媒体禁用或未建 3D 目标时跳过，否则转已有目标；统一清理 3D 资源。步进调试可暂时合成、展示并续开，不作正常绘制的额外步骤。
- [x] `HRESULT DrawPathInternal(C, B, __inout_ecount_opt(1) const IShapeData *pShape, __inout_ecount_opt(1) const CPlainPen *pPen, Stroke, Fill)` · F037:795 起：先裁剪、再锁读写；有填充刷才填，有笔且有描边刷时加宽为设备路径后再填，后者传空变换。清理归一不绘制 HRESULT、解锁，成功才做步进诊断。
- [x] `STDMETHODIMP DrawPath(C, B, __inout_ecount(1) IShapeData *pShape, Pen, Stroke, Fill)` · F037:911 附近：原样转内部路径函数。
- [x] `STDMETHODIMP DrawInfinitePath(C, __inout_ecount(1) BrushContext *pBrushContext, __inout_ecount(1) CBrushRealizer *pFillBrush)` · F037:941–955：传空形状、笔及描边刷，使用内部无限填充分支。

这些入口借用参数；不扩大到 Q18 和几何所有者的内部实现。候选 `Direct3D9SoftwareImageRenderer.Affine.cs:108–138` 仅证位图邻近颜色/覆盖路径。NE01 对照空裁剪、只填/只描、设备变换及绘制后解锁；3D 实际路由与不绘制归一仍待证。

<a id="q19-consumers"></a>
## B05 · 效果、字形、视频与中间目标

- [x] `STDMETHODIMP CSwRenderTargetSurface::ComposeEffect(C, __in_ecount(1) CMILMatrix *pScaleTransform, __inout_ecount(1) CMilEffectDuce* pEffect, UINT uIntermediateWidth, UINT uIntermediateHeight, __in_opt IMILRenderTargetBitmap* pImplicitInputRTB)` · F037:964–1031 · [B05](#q19-consumers)：可选输入先试 meta QI，成功择软件子目标，失败按既有软件目标合同借用；取位图后转软件效果。归还 meta 与位图引用，不归还借用子目标。
- [x] `STDMETHODIMP CSwRenderTargetSurface::DrawGlyphs(__inout_ecount(1) DrawGlyphsParameters &pars)` · F037:1042–1122 · [B05](#q19-consumers)：裁剪未空才实现刷子，空刷不画；由 ClearType hint 或无 alpha 目标计算支持，读写锁后转 Q18。统一归一不绘制 HRESULT、解锁，成功再步进诊断。
- [x] `STDMETHODIMP CSwRenderTargetSurface::CreateRenderTargetBitmap(UINT width, UINT height, IntermediateRTUsage usageInfo, MilRTInitialization::Flags dwFlags, __deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap, __in_opt DynArray<bool> const *pActiveDisplays)` · F037:1135–1164 · [B05](#q19-consumers)：以当前格式/显示构造 Q16 creator，转尺寸、用途及标志，忽略传入显示列表；步进父对象为条件参数，创建失败透传。
- [x] `STDMETHODIMP CSwRenderTargetSurface::DrawVideo(C, __inout_ecount(1) IAVSurfaceRenderer *pSurfaceRenderer, __inout_ecount(1) IWGXBitmapSource *pBitmapSource, __inout_ecount_opt(1) IMILEffectList *pIEffect)` · F037:1637–1687 · [B05](#q19-consumers)：先保存预滤，BeginRender 成功才配对 EndRender；有源才关预滤并走 DrawBitmap，无视频帧可不写。忽略 EndRender HRESULT，释放临时源并恢复原预滤状态。

条件调试不计新定义。候选只回链已读 `Direct3D9SoftwareRenderTargetSurface.cs:305–319` 与 `Direct3D9SoftwareIntermediateRenderTargetCreator.cs:5–151` 的文字请求/创建合同，视频帧与效果所有权尚无同一路由证据。NE01 比较正常空刷/无帧、有无隐式输入、失败后的预滤与引用归还，以及实际像素。

<a id="q19-layers"></a>
## B06 · 层捕获与合成

- [x] `HRESULT CSwRenderTargetSurface::BeginLayerInternal(__inout_ecount(1) CRenderTargetLayer *pNewLayer)` · F037:1182–1340 · [B06](#q19-layers)：有 alpha 掩码或目标有 alpha 时 E_NOTIMPL；依 `GetPartialLayerCaptureRects` 选择整层备份、只复制需要的矩形或不建备份。部分捕获按层相对偏移写入备份位图，退出归还备份锁，位图由 B01 的层数据持有；DBG 填充仅诊断。
- [x] `HRESULT CSwRenderTargetSurface::EndLayerInternal()` · F037:1352–1607 · [B06](#q19-layers)：借用当前层备份，锁目标，按层范围与左上平移建立最近邻、无预滤临时刷子。非 AA 几何掩码用 XOR 反区；AA 掩码以补集和层 alpha 处理，并避免再应用常量修复。需要单独调整不透明度时用 `1−layer.rAlpha` 的 AlphaScale 复原原色。退出解锁；步进诊断仅成功后。补集像素映射仍归 Q01 待证。

Q19-NE01 仍需定位候选真实 Begin/EndLayer 所有权及输出；已读 `Direct3D9SoftwareRenderTargetSurface.cs:336–347` 仅是锁区消费。验收对照正常整层/局部捕获、空捕获、几何掩码 AA/非 AA、常量 opacity 与最终像素；不把原不支持的 alpha 掩码分支标为候选缺实现。

<a id="q19-span"></a>
## B07 · 扫描管线输出与状态访问

均为 `CSwRenderTargetSurface` 成员，[本批证据](#q19-span)。

- [x] `HRESULT GetNumQueuedPresents(__out_ecount(1) UINT *puNumQueuedPresents)` · F037:1618–1626 ↔ F038:161–163：写零并返回成功。
- [x] `void AddDirtyRect(__in_ecount(1) const MilPointAndSizeL *prc)` · F037:1697–1701 ↔ F038:168：基类本地体为空，不推断下游虚调用也不更新。
- [x] `void OutputSpan(INT y, INT xMin, INT xMax)` · F037:1713–1748 ↔ F038:167：已锁、在界内且非空为断言前提；以 stride 和每像素字节定位目标，按半开 X 的长度调用 Run，无源缓冲；DBG_ANALYSIS 额外传容量。
- [x] `VOID SetAntialiasedFiller(__inout_ecount(1) CAntialiasedFiller *pFiller)` · F037:1756–1761 ↔ F038:191：转 Q08，借用不持有。
- [x] `HRESULT SetupPipeline(MilPixelFormat::Enum fmtColorData, __in_ecount(1) CColorSource *pColorSource, BOOL fPPAA, bool fComplementAlpha, MilCompositingMode::Enum eCompositingMode, __in_ecount(1) CSpanClipper *pSpanClipper, __in_ecount_opt(1) IMILEffectList *pIEffectList, __in_ecount_opt(1) const CMatrix<CoordinateSpace::Effect,CoordinateSpace::Device> *pmatEffectToDevice, __in_ecount(1) const CContextState *pContextState)` · F037:1769–1802 ↔ F038:170–180：忽略传入颜色格式，从 clipper 取宽度并转当前目标格式、中间缓冲与效果/AA 参数，透传 HRESULT。
- [x] `HRESULT SetupPipelineForText(__in_ecount(1) CColorSource *pColorSource, MilCompositingMode::Enum eCompositingMode, __inout_ecount(1) CSWGlyphRunPainter &painter, bool fNeedsAA)` · F037:1813–1828 ↔ F038:182–187：以表面格式与中间缓冲调用文字管线，借用 painter。
- [x] `VOID ReleaseExpensiveResources()` · F037:1836–1839 ↔ F038:189：委托管线清理，不释放活动表面锁。
- [x] `void Cleanup3DResources()` · F037:1850–1857 ↔ F038:195：存在 3D 目标才转 CleanupFreedResources，不销毁该目标。
- [x] `STDMETHOD(GetType)(__out DWORD *pRenderTargetType)` · F038:149–153：报告 SWRasterRenderTarget 并返回成功。
- [x] `UINT GetRealizationCacheIndex()` · F038:156–159：返回软件 realization 槽。
- [x] `void DbgGetSurfaceBitmapNoRef(__deref_out_ecount_opt(1) IWGXBitmap **ppSurfaceBitmap) const` · F038:293–298：仅步进调试，返回借用表面。
- [x] `void DbgGetTargetSurface(__deref_out_ecount_opt(1) CD3DSurface **ppD3DSurface) const` · F038:299–304：仅步进调试，写空。
- [x] `UINT DbgTargetWidth() const` · F038:305：仅步进调试，返回宽。
- [x] `UINT DbgTargetHeight() const` · F038:306：仅步进调试，返回高。

候选 `Direct3D9SoftwareRenderTargetSurface.cs:279–347` 已读转发渲染/文字请求以及地址计算。候选入口显式拒绝无效范围，原此体依赖上游；NE01 比较正常已裁 span、stride 及目标、AA 绑定与管线清理次序，不要求内部缓冲同形。本类共 37 条定义，步进宏和基类不重计；物理支持见 B08。

<a id="q19-closeout"></a>
## B08 · `CSwRenderTargetBitmap` 与组末

以下均为本类成员，[本批证据](#q19-closeout)。`O`=`__deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap`，`D`=`DBG_STEP_RENDERING_COMMA_PARAM(__inout_ecount_opt(1) ISteppedRenderingDisplayRT *pDisplayRTParent)`。

- [x] `HRESULT Create(__in_ecount(1) IWGXBitmap *pIBitmap, DisplayId associatedDisplay, O D)` · F037:1869–1931 ↔ F038:329–334：先将输出清空，分配并持临时引用、绑定表面、QI 输出接口，再归还临时引用。成功才增媒体计数；步进分支另绑定父对象并 AddRef，不由此推断失败时所有调试分支行为。
- [x] `CSwRenderTargetBitmap(DisplayId associatedDisplay)` · F037:1943–1948 ↔ F038:399：只转基类构造。
- [x] `virtual ~CSwRenderTargetBitmap()` · F038:400：空体，基类执行表面清理；本地未见父指针清理。
- [x] `HRESULT Create(UINT width, UINT height, MilPixelFormat::Enum format, FLOAT dpiX, FLOAT dpiY, DisplayId associatedDisplay, O D)` · F037:1959–2000 ↔ F038:336–345：清输出，造清空的非动态系统位图，设 DPI，再转前重载；退出归还临时位图。
- [x] `STDMETHODIMP HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · F037:2011–2033 ↔ F038:354：认位图目标接口，其余交基类；空输出为 E_INVALIDARG。
- [x] `STDMETHODIMP_(VOID) GetBounds(__out_ecount(1) MilRectF * const pBounds)` · F037:2046–2051 ↔ F038:360–362：转表面 bounds。
- [x] `STDMETHODIMP Clear(__in_ecount_opt(1) const MilColorF *pColor, __in_ecount_opt(1) const CAliasedClip *pAliasedClip)` · F037:2062–2072 ↔ F038:364–367：转表面清屏。
- [x] `STDMETHODIMP Begin3D(__in_ecount(1) MilRectF const &rcBounds, MilAntiAliasMode::Enum AntiAliasMode, bool fUseZBuffer, FLOAT rZ)` · F037:2085–2094 ↔ F038:369–374：透传表面结果。
- [x] `STDMETHODIMP End3D()` · F037:2096–2101 ↔ F038:376：透传表面结果。
- [x] `VOID TintBitmapSource()` · F037:2113–2157 ↔ F038:403：媒体诊断用读写锁，仅受支持 32 位格式和属性查询均成功时着色，退出归还锁，不是常规像素变换。
- [x] `HRESULT GetBitmapSource(__deref_out_ecount(1) IWGXBitmapSource ** const ppIBitmapSource)` · F037:2169–2189 ↔ F038:382–384：可选诊断后交内部表面并 AddRef。
- [x] `HRESULT GetCacheableBitmapSource(__deref_out_ecount(1) IWGXBitmapSource ** const ppIBitmapSource)` · F037:2201–2211 ↔ F038:386–388：同一位图访问，不另复制。
- [x] `HRESULT GetBitmap(__deref_out_ecount(1) IWGXBitmap ** const ppIBitmap)` · F037:2222–2234 ↔ F038:390–392：交内部位图并增引用，无诊断着色调用。
- [x] `HRESULT GetNumQueuedPresents(__out_ecount(1) UINT *puNumQueuedPresents)` · F037:2245–2253 ↔ F038:394–396：转表面零队列结果。

F038:352 的 COM 展开沿用 Q04；F038:347 的分配宏沿用 Q03 B02，按本类调用点计：

- [x] `STDMETHOD_(ULONG, AddRef)(void)` · COM 展开 54：转 InternalAddRef。
- [x] `STDMETHOD_(ULONG, Release)(void)` · COM 展开 55：转 InternalRelease。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` · COM 展开 56–57：转 InternalQueryInterface，不等同查找辅助。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · 展开 222：本类 tag 进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · 展开 223：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)` · 展开 224：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)` · 展开 225：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226：返回传入地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)` · 展开 227：对应 placement 释放重载。

候选 `Direct3D9SoftwareIntermediateRenderTargetCreator.cs:27–94` 可见创建请求与包装/临时释放；NE01 待对照同一有效格式、DPI、位图源身份、重复取引用与清理，不由包装合同推断所有 COM 入口。

支持：F037:12–19 使用 PCH、效果头与三个计量；`sw.vcxproj:73` 列源，`precomp.hpp:64` → `sw.h:65` → F038。F038 的步进接口仅在对应分支生效（:279–320），宏回调不计新方法。局部 **62 条定义（F037 44、F038 18）、3 个方法类型、2 个支持片**；B01 结构不重复计布局，宏及声明按所有者去重。候选绑定与配置仍待证，正式门不勾，不阻塞 Q20。
