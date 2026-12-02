# M05 Q14：软件窗口目标与 presenter

[组门](checklist-001.md#L71) · [类进度](class-progress.md)。F027=`core/sw/swlib/swhwndrt.cpp`，F028=`core/sw/swhwndrt.h`。正常兼容性静态审查，四格 NotRun，Stage3GlobalLocked。

<a id="q14-presenter-base"></a>
## B01 · `CSwPresenterBase` 的位图身份和能力

- [x] `CSwPresenterBase::CSwPresenterBase(MilPixelFormat::Enum fmt)` · F027:38–47 ↔ F028:50–52 · [B01](#q14-presenter-base)：锁指针为空、未锁，尺寸为零，保存固定渲染格式；不建立窗口资源。
- [x] `virtual CSwPresenterBase::~CSwPresenterBase()` · F028:54–56 · [B01](#q14-presenter-base)：空体；不代替派生 presenter 的设备资源清理。
- [x] `HRESULT CSwPresenterBase::GetSize(__out_ecount(1) UINT *puiWidth, __out_ecount(1) UINT *puiHeight)` · F027:56–65 ↔ F028:62–65 · [B01](#q14-presenter-base)：交出保存的宽高，返回成功。
- [x] `HRESULT CSwPresenterBase::GetPixelFormat(__out_ecount(1) MilPixelFormat::Enum *pPixelFormat)` · F027:75–82 ↔ F028:67–69 · [B01](#q14-presenter-base)：交出构造时格式。
- [x] `HRESULT CSwPresenterBase::GetResolution(__out_ecount(1) double *pDpiX, __out_ecount(1) double *pDpiY)` · F027:91–102 ↔ F028:71–74 · [B01](#q14-presenter-base)：读取主显示 `DpiScaleX/Y` 原值，不从窗口或成员取，不在此乘 96。
- [x] `HRESULT CSwPresenterBase::CopyPalette(__inout_ecount(1) IWICPalette *pIPalette)` · F027:111–116 ↔ F028:76–78 · [B01](#q14-presenter-base)：E_FAIL，不写调色板。
- [x] `HRESULT CSwPresenterBase::CopyPixels(__in_ecount_opt(1) const MILRect *prc, UINT cbStride, UINT cbBufferSize, __out_ecount(cbBufferSize) BYTE *pvPixels)` · F027:125–133 ↔ F028:80–85 · [B01](#q14-presenter-base)：E_FAIL，不复制像素。
- [x] `HRESULT CSwPresenterBase::AddDirtyRect(__in_ecount(1) const RECT *prcDirtyRect)` · F027:142–147 ↔ F028:98–100 · [B01](#q14-presenter-base)：E_FAIL，不加脏区。
- [x] `HRESULT CSwPresenterBase::SetPalette(__in_ecount(1) IWICPalette *pIPalette)` · F027:156–161 ↔ F028:89–91 · [B01](#q14-presenter-base)：E_FAIL，不换调色板。
- [x] `HRESULT CSwPresenterBase::SetResolution(double dpiX, double dpiY)` · F027:170–176 ↔ F028:93–96 · [B01](#q14-presenter-base)：E_FAIL，不改分辨率。

基类本地 10 个定义，无本类堆宏、方法内条件编译或创建/释放设备资源；派生 GDI presenter 前置声明不计本组类。**Q14-NE01**：候选 `Direct3D9SoftwareGdiPresenter.cs:35–85` 可见窗口、资源字段与宽高/stride/创建路径，不证明同一 IWGXBitmap 身份、主显示缩放值或不支持接口。比较正常创建/调整尺寸后元数据、实际位图消费与释放；E_FAIL 是原能力边界，不当作候选缺实现。窗口目标见 B02。

<a id="q14-window-lifetime"></a>
## B02 · `CSwRenderTargetHWND` 构造与 presenter 绑定

- [x] `STDMETHODIMP CSwRenderTargetHWND::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · F027:187–196 ↔ F028:196 · [B02](#q14-window-lifetime)：诊断并返回 E_NOINTERFACE；这是查找辅助，不代表外部 QI 的全部合同。
- [x] `CSwRenderTargetHWND::CSwRenderTargetHWND(DisplayId associatedDisplay)` · F027:207–226 ↔ F028:124 · [B02](#q14-window-lifetime)：把显示标识交基类，HWND 及 presenter 置空；媒体控制存在才增软件目标计数；步进调试分支以自身为无引用的显示父对象。
- [x] `CSwRenderTargetHWND::~CSwRenderTargetHWND()` · F027:237–250 ↔ F028:125 · [B02](#q14-window-lifetime)：释放持有的 presenter，媒体控制存在才减对应计数；不推断释放借用 HWND。
- [x] `HRESULT CSwRenderTargetHWND::Create(__in_opt HWND hwnd, MilWindowLayerType::Enum eWindowLayerType, __in_ecount(1) CDisplay const *pIdealDisplay, DisplayId associatedDisplay, UINT uWidth, UINT uHeight, MilRTInitialization::Flags nFlags, __deref_out_ecount(1) CSwRenderTargetHWND **ppRT)` · F027:262–301 ↔ F028:128–137 · [B02](#q14-window-lifetime)：分配并持引用，先 Init 后 Resize；失败释放输出。有效 HWND 为断言前提，不把它写成运行时 HRESULT 校验。
- [x] `HRESULT CSwRenderTargetHWND::Init(__in_opt HWND hwnd, MilWindowLayerType::Enum eWindowLayerType, __in_ecount(1) CDisplay const *pIdealDisplay, MilRTInitialization::Flags nFlags)` · F027:310–347 ↔ F028:210–215 · [B02](#q14-window-lifetime)：按 NeedDestinationAlpha 选 PBGRA/BGR，分配并持有 GDI presenter，转交窗口、层与标志；缓存 HWND 和脏区开关，步进调试分支记清除策略。下游 presenter 归原物理组。

候选 `Direct3D9SoftwareGdiPresenter.cs:35–85` 可见独立 presenter 创建、拒绝零 HWND 及 Resize 失败清理，但不等同原窗口目标的引用合同。Q14-NE01 按正常 HWND、显示绑定、有无目的 alpha 与创建后首次 Resize 的状态和资源归属对照；接口包装及呈现见 B03–B04。

<a id="q14-window-present"></a>
## B03 · 窗口尺寸、呈现与调试步进

以下均为 `CSwRenderTargetHWND` 成员，[本批证据](#q14-window-present)。

- [x] `STDMETHODIMP Resize(UINT uWidth, UINT uHeight)` · F027:512–536 ↔ F028:184–187：任一轴为零时释放 presenter 资源；否则 Resize 成功后将其绑定至基类表面。失败透传，不假定基类表面已重绑。
- [x] `STDMETHODIMP Present(__in_ecount(1) const RECT *pRect)` · F027:358–434 ↔ F028:161–163：禁脏区优化时标记全呈现，ShouldPresent 决定是否以同一矩形与脏区呈现；成功或失败均清失效区，清理状态不覆盖原 HRESULT。步进调试可交替清色，不能视为正式像素语义。
- [x] `STDMETHODIMP ScrollBlt(__in_ecount(1) const RECT *prcSource, __in_ecount(1) const RECT *prcDest)` · F027:436–452 ↔ F028:165–169：转换两矩形并以两个 true 标志转 presenter，传播 HRESULT。
- [x] `void SetPosition(POINT ptOrigin)` · F027:465–471 ↔ F028:153：转发呈现原点。
- [x] `void UpdatePresentProperties(MilTransparency::Flags transparencyFlags, BYTE constantAlpha, COLORREF colorKey)` · F027:484–498 ↔ F028:155–159：转发透明标志、常量 alpha、颜色键。
- [x] `STDMETHOD(InvalidateRect)(__in_ecount(1) CMILSurfaceRect const *prc)` · F028:171–176：直接转基类失效管理。
- [x] `STDMETHOD(ClearInvalidatedRects)()` · F028:178–182：转基类并透传 HRESULT。
- [x] `STDMETHODIMP WaitForVBlank()` · F027:637 附近 ↔ F028:189：返回 WGXERR_NO_HARDWARE_DEVICE，不等待；以实际代码为准，不用注释所列 D3D 错误。
- [x] `STDMETHODIMP_(VOID) AdvanceFrame(UINT uFrameNumber)` · F027:649–653 ↔ F028:191–193：空体，软件不记帧号。
- [x] `void ShowSteppedRendering(__in LPCTSTR pszRenderDesc, __in_ecount(1) const ISteppedRenderingSurfaceRT *pRT)` · F027:552–623 ↔ F028:198–206：仅 `DBG_STEP_RENDERING`。启用判定区分 DBG tag 与非 DBG 开关（源码读 `g_fStepHWRendering`）；只对同一内部表面呈现，暂存并恢复调试清除标志。失败记录诊断，断点由调试 tag 控制，不当成常规 Present。

此片只记录窗口目标到下游的调用与借用，不扩审 GDI 实现。Q14-NE01 以候选 `Direct3D9SoftwareGdiPresenter.cs:35–85` 已读创建/resize 入口为边界，待匹配零尺寸、恢复尺寸、局部与整图呈现、失败后脏区和透明属性；调试步进与正常像素分离。

<a id="q14-closeout"></a>
## B04 · COM／堆宏与局部组末

以下归 `CSwRenderTargetHWND`，[共同证据](#q14-closeout)。F028:143 的 COM 宏源是 `common/shared/milcom.h:53–57`；F028:139 的堆宏源见 Q03 B02。

- [x] `STDMETHOD_(ULONG, AddRef)(void)` · COM 展开 54：转 `InternalAddRef`。
- [x] `STDMETHOD_(ULONG, Release)(void)` · COM 展开 55：转 `InternalRelease`。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` · COM 展开 56–57：转 `InternalQueryInterface`，不直接等同 B02 查找辅助。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · 堆展开 222：以本类 tag 进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · 展开 223：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)` · 展开 224：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)` · 展开 225：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226：返回给定地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)` · 展开 227：对应 placement 释放重载。

F027:23–29 的 PCH、两计量与脏区日志 tag 只计支持，`sw.vcxproj:69` 列 F027，`precomp.hpp:64` → `sw.h:66` → F028。`core/common/common.h:16–18` 条件加步进接口；F028:198–206 与 F027:538 起的步进体同一物理归属，非 DBG 开关及 tag 不计新方法。局部共 **34 个定义（F027 22、F028 12）、2 类、2 支持片**；无新布局类型，派生 presenter 归 Q17。Q14-NE01 继续保留实际窗口分派、元数据、锁及呈现结果验收；局部对账不勾正式门，不阻塞 Q15。
