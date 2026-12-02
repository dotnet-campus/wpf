# M05 Q17：GDI 资源、更新区与呈现

[组门](checklist-001.md#L86) · [类进度](class-progress.md)。F033=`core/sw/swlib/swpresentgdi.cpp`，F034=`core/sw/swpresentgdi.h`。正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q17-reusable-lock"></a>
## B01 · `CReusableBitmapLock` 引用与解锁

- [x] `CReusableBitmapLock::CReusableBitmapLock()` · F033:40–44 ↔ F034:40 · [B01](#q17-reusable-lock)：调用基类构造，将本类引用计数置零；不在此申请位图锁。
- [x] `ULONG STDMETHODCALLTYPE CReusableBitmapLock::AddRef(void)` · F033:56–60 ↔ F034:42 · [B01](#q17-reusable-lock)：原子递增并返回更新后的计数。
- [x] `ULONG STDMETHODCALLTYPE CReusableBitmapLock::Release(void)` · F033:73–90 ↔ F034:43 · [B01](#q17-reusable-lock)：要求持有引用，原子递减，归零时调用 Unlock 而不销毁锁对象。原子计数不证明 presenter 整体可并发读写；无本地条件编译或资源分配。

F034:34–44 无其余手写定义或本类分配宏，基类及 presenter 调用方另核。**Q17-NE01（owner M05/Q17）**：候选 `Direct3D9SoftwareGdiPresenter.cs:132–198` 先建立 GDI 资源并另分配托管像素数组，尚未绑定到原可复用 COM 锁的生命周期。需追两端实际消费者，以正常取得、成对释放、再次锁定及 resize 后可用缓冲为判据，而非要求相同对象分配策略。本片 1 类、3 条定义；不勾组门，物理支持留组内。

<a id="q17-presenter-lifetime"></a>
## B02 · `CSwPresenter32bppGDI` 绑定、尺寸与清理

- [x] `CSwPresenter32bppGDI::CSwPresenter32bppGDI(__in_ecount(1) CDisplay const *pIdealDisplay, MilPixelFormat::Enum fmtBackBuffer)` · F033:131–148 ↔ F034:60–63 · [B02](#q17-presenter-lifetime)：把格式交基类、持有理想显示引用，呈现格式初为 DontCare，层类型初为 NotLayered；格式集合由断言表达。
- [x] `CSwPresenter32bppGDI::~CSwPresenter32bppGDI()` · F033:160–167 ↔ F034:64 · [B02](#q17-presenter-lifetime)：要求未锁，先释放资源再归还显示引用。
- [x] `void CSwPresenter32bppGDI::Init(__in_ecount_opt(1) HWND hwnd, MilWindowLayerType::Enum eWindowLayerType, MilRTInitialization::Flags nFlags)` · F033:363–373 ↔ F034:87–91 · [B02](#q17-presenter-lifetime)：交 HWND 与标志给 MILDC，缓存层类型，本体无 HRESULT。
- [x] `HRESULT CSwPresenter32bppGDI::Resize(UINT nWidth, UINT nHeight)` · F033:385–410 ↔ F034:93–96 · [B02](#q17-presenter-lifetime)：先释放旧资源，再取前 DC 并创建后缓冲；成功才保存新尺寸。已取得的前 DC 在退出时归还，不把失败写成可恢复旧缓冲。
- [x] `void CSwPresenter32bppGDI::FreeResources()` · F033:1457–1541 ↔ F034:111–112 · [B02](#q17-presenter-lifetime)：依次释放转换器/输入、独立 render DC/位图或自有 render 存储、恢复后 DC 的原选择后释放位图/调色板/DC，并清相应状态。render/device 共用时不重复释放像素；删除可复用锁对象。清理内 Win32 结果不向外返回；不把条件字段清理写成无条件重置全部状态。

无方法内条件编译。候选 `Direct3D9SoftwareGdiPresenter.cs:132–198` 已证前 DC 的 finally 归还、GDI 分配及失败清理入口，但独立托管像素数组不等同原别名关系。Q17-NE01 对照普通重设尺寸、失败后状态、同/异缓冲及调色板分支；后缓冲创建及 Lock/Unlock 见 B03。

<a id="q17-buffers"></a>
## B03 · 后缓冲建立及像素访问

以下均为 `CSwPresenter32bppGDI` 成员，[本批证据](#q17-buffers)。

- [x] `HRESULT CreateBackBuffers(__in_ecount(1) HDC hdcFront, UINT nWidth, UINT nHeight)` · F033:1306–1444 ↔ F034:124 起：建立兼容 DC，按 BITMAPINFO 建 DIB；应用管理的层窗口在显示深度大于 8 且渲染格式含 alpha 时强制设备缓冲为 32 位。设备及渲染均为 32 位兼容格式则共享位数据，其他走转换器。选择位图后成功；失败 FreeResources，格式细分留下一片。
- [x] `HRESULT Lock(__in_ecount(1) const WICRect *prcLock, DWORD flags, __deref_out_ecount(1) IWGXBitmapLock **ppILock)` · F033:179–250 ↔ F034:68–72：要求未锁，默认取全缓冲，否则求交；原代码在两维均非正时返回 WRONGSTATE。正常区域按渲染 stride 和格式求址，首次创建可复用锁，交出引用并标已锁。锁 Init 的成功为断言，不描述为先行硬失败守卫。
- [x] `HRESULT Unlock(__in_ecount(1) CWGXBitmapLock *pBitmapLock)` · F033:262–272 ↔ F034:74–76：要求已锁，只清锁标志，返回 S_OK；归零触发见 B01。
- [x] `HRESULT CopyPixels(__in_ecount(1) const WICRect *prc, UINT cbOutputBufferStride, UINT cbOutputBufferSize, __out_ecount(cbOutputBufferSize) BYTE *pbPixels)` · F033:281–352 ↔ F034:78–83：默认整图，否则求交，无交集不复制；按渲染位数据起点，校验目标 stride 及末行字节总量后逐行写。ANALYSIS 只加目标区校验。

候选 `Direct3D9SoftwareGdiPresenter.cs:132–198` 已证独立托管缓冲与 DIB，不把别名或锁实现同形当验收。NE01 对照正常子矩形、尾行 stride、锁取放、同/异格式呈现的实际可读写区和像素；候选锁适配与格式转换仍待证。

<a id="q17-format"></a>
## B04 · 设备位深、调色板与转换

- [x] `HRESULT CSwPresenter32bppGDI::GetCompatibleBITMAPINFO(__in_ecount(1) HDC hdc, UINT nWidth, UINT nHeight, __out_ecount(1) BITMAPINFO *pbmi)` · F033:889–1042 · [B04](#q17-format)：用临时兼容位图探测设备。低位深有系统调色板才保留 Indexed8；16 位只保留 555/565，否则退到 32 位；DBG 禁抖可强制 32 位。输出 top-down DIB 头，结束删除临时位图。
- [x] `HRESULT CSwPresenter32bppGDI::CreateFormatConverter(__in_ecount(1) HDC hdcFront, __in_ecount(1) const BITMAPINFO *pbmi)` · F033:1054–1294 · [B04](#q17-format)：校验 render 字节量，16 位使用独立可滚动的 32 位 DIB/DC，其他转换场景分配 render 存储。非应用管理层将预乘输入按无 alpha 格式解释；8 位以系统色做 WIC 自定义调色板，16 位按 555/565，两者使用误差扩散；32 位按层类型选 PBGRA/BGR 且无抖动。结束算设备 stride、归还临时接口；挂接资源由调用者 FreeResources 清理。

候选 `Direct3D9SoftwareGdiPresenter.cs:132–198` 只证 DIB 和独立位数组路径。Q17-NE01 需匹配普通 8/16/32 位显示、系统色不可取及层窗口的实际格式选择、应用 alpha 与最终颜色；不把下游格式差异当作已证不兼容。

<a id="q17-present"></a>
## B05 · 滚动、呈现与窗口属性

以下均为 `CSwPresenter32bppGDI` 成员，[本批证据](#q17-present)。

- [x] `HRESULT ScrollBlt(__in_ecount(1) CMILSurfaceRect const *prcSource, __in_ecount(1) CMILSurfaceRect const *prcDest, bool fScrollBackBuffer, bool fDeferFrontBufferScroll)` · F033:427–532 ↔ F034:98–103：正常同尺寸、在范围内、非层窗口；按标志滚后缓冲和独立 render DC，前缓冲直接滚或保存一对待执行矩形。失败时若 HWND 已无效则归一错误；直接滚动的 EndRendering 在成功路径，不冒充 finally。
- [x] `HRESULT RemoveForegroundWindowScrollArtifacts(__in_ecount(1) HDC hdcFront)` · F033:547–663：把滚动源转屏幕坐标，用可见区域差集定位被遮挡源，平移到目的并以其包围矩形回补后缓冲；退出删除临时 region，无窗口或空差集时不回补。
- [x] `HRESULT Present(__in_ecount(1) CMILSurfaceRect const *prcSource, __in_ecount(1) CMILSurfaceRect const *prcDest, __in RGNDATA *pDirtyRegion)` · F033:676–875 ↔ F034:105–109：正常源/目的相同，按需取前 DC、选择调色板及用转换器更新设备缓冲；执行延迟滚动并回补后才清待滚标志。应用管理层用 UpdateLayeredWindowEx，通用失败且实际窗口尺寸不同可降为成功；其他窗口有脏区则逐矩形 BitBlt，否则提交请求矩形。退出恢复旧调色板及归还前 DC；无效 HWND 归一错误。媒体诊断着色不当作常规输出。
- [x] `void SetPosition(POINT ptOrigin)` · F033:1553–1557 ↔ F034:114：转 MILDC 保存原点。
- [x] `void UpdatePresentProperties(MilTransparency::Flags transparencyFlags, BYTE constantAlpha, COLORREF colorKey)` · F033:1570–1578 ↔ F034:116–120：传透明标志、常量 alpha、颜色键和理想显示给 MILDC。

Q17-NE01 以普通脏区/全图、滚动有无遮挡、层窗口属性及尺寸变化为判据；候选目前已证资源但未证同样的延迟滚动、分支与失败语义。局部宏与支持见 B06。

<a id="q17-closeout"></a>
## B06 · 清零分配宏与局部组末

`CSwPresenter32bppGDI` 在 F034:66 调用 `DECLARE_METERHEAP_CLEAR`，共享体 `MemUtils.h:229–235`（见 Q13）；[本批证据](#q17-closeout)。

- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · 展开 230：本类 tag 的进程堆清零分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · 展开 231：同堆清零数组分配。
- [x] `inline void __cdecl operator delete(void *pv)` · 展开 232：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)` · 展开 233：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · 展开 234：清调用者存储并返回，不另分配。
- [x] `inline void __cdecl operator delete(void *pv, void *)` · 展开 235：对应 placement 释放重载。

F033:23–28 使用 PCH、定义计量及 DBG tag；`sw.vcxproj:71` 列源，PCH :75 直接引 F034。F033:92–119 的 GDI 检查包装、DBG 禁抖、ANALYSIS 断言与计量分支只作条件支持；不重复计算宏体、调用点或下游 GDI 定义。F034 含两个类型声明与状态，不新增布局类；宣告与 F033 配对。局部 **25 个定义（F033 手写19、F034 展开6）、2 个方法类、2 个支持片**。Q17-NE01 的正常格式、锁、滚动与层窗口呈现仍待候选绑定；正式验收不勾，不阻塞 Q18。
