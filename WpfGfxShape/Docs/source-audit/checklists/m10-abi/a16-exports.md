# A16 API 导出源有限证据账

Owner `M10-S2-A16` · [队列](../../plans/m10-abi/queue-001.md#L27) · [物理键](../../inventory/m10-abi/files-001.md#L40) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local)。A16=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/exports.cpp`；签名键取函数名物理行。

<a id="p01"></a>
## P01 API 导出源首窗：仅盘点

[领取](a15-rendercontext.md#p07-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p01-next)。实读 A16:1–80。:12 为 A12 PCH 支持边。闭合四个定义键：`:16` `MILAddRef(IUnknown*)`（:15–21）、`:24` `MILRelease(IUnknown*)`（:23–29）、`:32` `MILQueryInterface(IUnknown*, REFIID, void**)`（:31–51）、`:54` `MILFactoryCreateBitmapRenderTarget(IMILCoreFactory*, UINT, UINT, MilPixelFormat::Enum, FLOAT, FLOAT, MilRTInitialization::Flags, IMILRenderTargetBitmap** const)`（:53–74）。`:77` `MILFactoryCreateMediaPlayer` 参数跨窗，待体闭合再入账。本窗不做转发、失败、调用者或 DLL 出口绑定审查。+4／+0，A16 **4／0**、M10 **300／296**。

<a id="p01-next"></a>
唯一后继 A16-P02：盘点 `exports.cpp:81–160`（遇 EOF 即止），衔接 :77 并登记闭合定义与下一跨窗起点；不提前勾审。

<a id="p02"></a>
## P02 API 导出源第二窗：仅盘点

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p02-next)。实读 A16:81–160。四个闭合定义：`:77` `MILFactoryCreateMediaPlayer(IMILCoreFactory*, IUnknown*, bool, IMILMedia** const)`（:76–89，跨窗仅计一次）；`:94` `MILFactoryCreateSWRenderTargetForBitmap(IMILCoreFactory*, IWICBitmap*, IMILRenderTargetBitmap** const)`（:93–102）；`:112` `MILLoadResource(LPCWSTR, LPBYTE*, long*)`（:111–133）；`:140` `MILRenderTargetBitmapGetBitmap(IMILRenderTargetBitmap*, IWICBitmap** const)`（:139–159）。:104–110 资源注释不另计，:160 空白，无新跨窗起点。不勾逐签名审查，不推定 DLL 出口绑定。+4／+0，A16 **8／0**、M10 **304／296**。

<a id="p02-next"></a>
唯一后继 A16-P03：仅盘点 `exports.cpp:161–240`（遇 EOF 即止），登记闭合定义和跨窗起点，不提前勾审。

<a id="p03-blocked"></a>
<a id="p03-resume"></a>
<a id="p03"></a>
## P03 API 导出源第三窗：仅盘点

[领取](#p02-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p03-next)。实读 A16:161–240，原只读范围误解造成的阻塞解除；旧锚仅为兼容回链。五条闭合定义（均返回 `HRESULT`）：

- `:166` `MILRenderTargetBitmapClear(IMILRenderTargetBitmap*)`（:165–195）。
- `:201` `MILMediaOpen(IMILMedia*, LPOLESTR)`（:200–208）。
- `:212` `MILMediaStop(IMILMedia*)`（:211–218）。
- `:221` `MILMediaClose(IMILMedia*)`（:220–227）。
- `:230` `MILMediaGetPosition(IMILMedia*, LONGLONG*)`（:229–237）。

`:161–164,197–199` 为分组注释或空行；`:240` 仅见下一定义的返回类型，函数名和体待下一窗，不入账。+5／+0，A16 **13／0**、M10 **309／296**。不勾逐签名审查；DLL 出口绑定及实际 ABI 仍待证。

<a id="p03-next"></a>
唯一后继 A16-P04：盘点 `exports.cpp:241–320`，衔接 :240，登记闭合定义及下一跨窗起点。

<a id="p04"></a>
## P04 API 导出源第四窗：仅盘点

[领取](#p03-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p04-next)。实读 A16:241–320，衔接 :240。七条闭合定义（均返回 `HRESULT`）：

- `:241` `MILMediaSetPosition(IMILMedia*, LONGLONG)`（:240–248，跨窗只计一次）。
- `:252` `MILMediaSetRate(IMILMedia*, double)`（:251–259）。
- `:263` `MILMediaSetVolume(IMILMedia*, double)`（:262–270）。
- `:274` `MILMediaSetBalance(IMILMedia*, double)`（:273–281）。
- `:284` `MILMediaSetIsScrubbingEnabled(IMILMedia*, bool)`（:283–291）。
- `:295` `MILMediaIsBuffering(IMILMedia*, bool*)`（:294–302）。
- `:306` `MILMediaCanPause(IMILMedia*, bool*)`（:305–313）。

`:317` `MILMediaGetDownloadProgress(IMILMedia*, double*)` 自 :316 起，:320 签名闭合但体跨窗，暂不计。不勾逐签名审查或认定出口绑定。+7／+0，A16 **20／0**、M10 **316／296**。

<a id="p04-next"></a>
唯一后继 A16-P05：盘点 `exports.cpp:321–400`，衔接 :317。

<a id="p05"></a>
## P05 API 导出源第五窗：仅盘点

[领取](#p04-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p05-next)。实读 A16:321–400，八条闭合定义（均返回 `HRESULT`）：

- `:317` `MILMediaGetDownloadProgress(IMILMedia*, double*)`（:316–324，跨窗只计一次）。
- `:328` `MILMediaGetBufferingProgress(IMILMedia*, double*)`（:327–335）。
- `:339` `MILMediaHasVideo(IMILMedia*, bool*)`（:338–346）。
- `:350` `MILMediaHasAudio(IMILMedia*, bool*)`（:349–357）。
- `:361` `MILMediaGetNaturalHeight(IMILMedia*, UINT*)`（:360–368）。
- `:372` `MILMediaGetNaturalWidth(IMILMedia*, UINT*)`（:371–379）。
- `:383` `MILMediaGetMediaLength(IMILMedia*, LONGLONG*)`（:382–390）。
- `:393` `MILMediaNeedUIFrameUpdate(IMILMedia*)`（:392–399）。

`:400` 空行，无新跨窗起点；不勾逐签名审查。+8／+0，A16 **28／0**、M10 **324／296**。

<a id="p05-next"></a>
唯一后继 A16-P06：盘点 `exports.cpp:401–480`。

<a id="p06"></a>
## P06 API 导出源第六窗：仅盘点

[领取](#p05-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p06-next)。实读 A16:401–480，四条闭合定义（均返回 `HRESULT`）：

- `:403` `MILMediaShutdown(IMILMedia*)`（:402–409）。
- `:412` `MILMediaProcessExitHandler(IMILMedia*)`（:411–418）。
- `:425` `MILSwDoubleBufferedBitmapCreate(UINT, UINT, double, double, REFWICPixelFormatGUID, IWICPalette*, CSwDoubleBufferedBitmap** const)`（:424–455）。
- `:458` `MILSwDoubleBufferedBitmapGetBackBuffer(CSwDoubleBufferedBitmap const*, IWICBitmap**, UINT*)`（:457–474）。

`:420–422` 为分组注释。`:477` `MILSwDoubleBufferedBitmapAddDirtyRect(CSwDoubleBufferedBitmap*, const MILRect*)` 自 :476 起，:480 签名闭合但体跨窗，暂不计。+4／+0，A16 **32／0**、M10 **328／296**；不勾逐签名审查。

<a id="p06-next"></a>
唯一后继 A16-P07：盘点 `exports.cpp:481–560`，衔接 :477。

<a id="p07"></a>
## P07 API 导出源第七窗：仅盘点

[领取](#p06-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p07-next)。实读 A16:481–560，闭合两条 `HRESULT` 定义：`:477` `MILSwDoubleBufferedBitmapAddDirtyRect(CSwDoubleBufferedBitmap*, const MILRect*)`（:476–506，跨窗只计一次）；`:510` `MILSwDoubleBufferedBitmapProtectBackBuffer(CSwDoubleBufferedBitmap*)`（:509–523）。

`:531` 起 `CStreamDescriptor` 类型跨窗；`:534,538,545,552` 为 `__stdcall` 回调指针字段，`:558` 的 `pfnWrite` 字段声明跨窗。字段不计为可执行定义；类型和支持合同留后窗。+2／+0，A16 **34／0**、M10 **330／296**。

<a id="p07-next"></a>
唯一后继 A16-P08：盘点 `exports.cpp:561–640`，衔接 `CStreamDescriptor` 和 `pfnWrite`。

<a id="p08"></a>
## P08 API 导出源第八窗：仅盘点

[领取](#p07-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p08-next)。实读 A16:561–640。`:558–563` 的 `pfnWrite` 字段闭合，`:565–614` 另有九个 `__stdcall` 回调指针字段（CopyTo、SetSize、Commit、Revert、LockRegion、UnlockRegion、Clone、CanWrite、CanSeek）；`:616` 是 `DWORD_PTR m_handle`。`CStreamDescriptor`（:531–617）全体为字段声明，不计方法。

`:621` 计量宏留支持核查；`:623` `CManagedStreamWrapper`（`CMILCOMBase`、`IManagedStream` 两基类）类型跨窗，`:628–629` 宏不未经展开计方法；`:631–635` 构析仅声明，`:637` `STDMETHOD(Read)` 声明跨窗。无闭合可执行定义，+0／+0，A16 **34／0**、M10 **330／296**；支持和 ABI 不验收。

<a id="p08-next"></a>
唯一后继 A16-P09：盘点 `exports.cpp:641–720`，衔接 `CManagedStreamWrapper` 的 `Read` 声明，去重声明与体。

<a id="p09"></a>
## P09 API 导出源第九窗：仅盘点

[领取](#p08-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p09-next)。实读 A16:641–720。`:641` 闭合 `Read` 声明；`:643–699` 为另外 12 条 `STDMETHOD` 声明，`:702` 是描述符成员，类型 `:623–703` 闭合。声明和字段不计方法。

- `:705` `CManagedStreamWrapper::CManagedStreamWrapper(const CStreamDescriptor&)`（:705–709；与 :631 声明去重）。
- `:711` `CManagedStreamWrapper::~CManagedStreamWrapper()`（:711–714；与 :635 声明去重）。

`:717` `CManagedStreamWrapper::HrFindInterface(REFIID, void** const)` 自 :716 起，体跨窗，暂不计。+2／+0，A16 **36／0**、M10 **332／296**；宏展开和 ABI 待证。

<a id="p09-next"></a>
唯一后继 A16-P10：盘点 `exports.cpp:721–800`，衔接 :717。

<a id="p10"></a>
## P10 API 导出源第十窗：仅盘点

[领取](#p09-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p10-next)。实读 A16:721–800。以下五个 `STDMETHODIMP` 定义均属 `CManagedStreamWrapper`：

- `:717` `HrFindInterface(REFIID, void** const)`（:716–743，跨窗只计一次）。
- `:746` `Read(VOID*, ULONG, ULONG*)`（:745–753；回连声明 :637）。
- `:756` `Seek(LARGE_INTEGER, DWORD, ULARGE_INTEGER*)`（:755–765；声明 :643）。
- `:768` `Stat(STATSTG*, DWORD)`（:767–774；声明 :649）。
- `:777` `Write(const VOID*, ULONG, ULONG*)`（:776–786；声明 :654）。

`:789` `CopyTo(IStream*, ULARGE_INTEGER, ULARGE_INTEGER*, ULARGE_INTEGER*)` 自 :788 起（声明 :660），:800 尚未闭合，暂不计。+5／+0，A16 **41／0**、M10 **337／296**；不勾审查。

<a id="p10-next"></a>
唯一后继 A16-P11：盘点 `exports.cpp:801–880`，衔接 :789。

<a id="p11"></a>
## P11 API 导出源第十一窗：仅盘点

[领取](#p10-next) · [动态](../../reviews/m01-av/index.md#m10-a16-p11-next)。实读 A16:801–880。以下九个 `STDMETHODIMP` 定义均属 `CManagedStreamWrapper`：

- `:789` `CopyTo(IStream*, ULARGE_INTEGER, ULARGE_INTEGER*, ULARGE_INTEGER*)`（:788–801；声明 :660，跨窗只计一次）。
- `:804` `SetSize(ULARGE_INTEGER)`（:803–809；声明 :667）。
- `:812` `Commit(DWORD)`（:811–817；声明 :671）。
- `:820` `Revert()`（:819–823；声明 :675）。
- `:826` `LockRegion(ULARGE_INTEGER, ULARGE_INTEGER, DWORD)`（:825–833；声明 :677）。
- `:836` `UnlockRegion(ULARGE_INTEGER, ULARGE_INTEGER, DWORD)`（:835–843；声明 :683）。
- `:846` `Clone(IStream** const)`（:845–851；声明 :689，顶层 `const` 不另计）。
- `:854` `CanWrite(BOOL*)`（:853–859；声明 :693）。
- `:862` `CanSeek(BOOL*)`（:861–867；声明 :697）。

`:873` `HRESULT MILCreateStreamFromStreamDescriptor(CStreamDescriptor*, IStream** const)` 自 :872 起，体跨窗未计。+9／+0，A16 **50／0**、M10 **346／296**；不勾审查。

<a id="p11-next"></a>
唯一后继 A16-P12：盘点 `exports.cpp:881–960`，衔接 :873；证据从[A16 续页](a16-exports-tail.md#p12)落盘。
