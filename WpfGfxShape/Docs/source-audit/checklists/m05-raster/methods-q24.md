# M05 Q24 · 位图身份、布局与锁

[组门](checklist-002.md#L7) · [类进度](class-progress.md)。F044=`common/scanop/bitmap.cpp`，F045=`common/scanop/bitmap.h`。正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q24-lock-state"></a>
## B01 · `CWGXBitmapLockState` 读写互斥

- [x] `CWGXBitmapLockState::CWGXBitmapLockState()` · F044:1023–1026 ↔ F045:43 · [B01](#q24-lock-state)：初始化无锁状态。
- [x] `CWGXBitmapLockState::~CWGXBitmapLockState()` · F044:1036–1039 ↔ F045:44 · [B01](#q24-lock-state)：只断言无锁，不强制解锁。
- [x] `HRESULT CWGXBitmapLockState::CheckNoLocks()` · F044:1049–1052 ↔ F045:52 · [B01](#q24-lock-state)：无锁成功，其他 WRONGSTATE。
- [x] `HRESULT CWGXBitmapLockState::LockRead()` · F044:1063–1090 ↔ F045:46 · [B01](#q24-lock-state)：CAS 递增读计数，写占用或读计数达限制不成功，返回 ALREADYLOCKED（源码优先于过时注释）。
- [x] `HRESULT CWGXBitmapLockState::LockWrite()` · F044:1102–1117 ↔ F045:49 · [B01](#q24-lock-state)：仅无锁时原子设写锁；否则 ALREADYLOCKED。
- [x] `VOID CWGXBitmapLockState::UnlockRead()` · F044:1129–1135 ↔ F045:47 · [B01](#q24-lock-state)：要求持读锁，原子递减。
- [x] `VOID CWGXBitmapLockState::UnlockWrite()` · F044:1147–1151 ↔ F045:50 · [B01](#q24-lock-state)：要求写锁，恢复无锁。

F045:35–40 的五个堆操作只是受保护声明，未计定义。无局部预处理或设备调用；此片仅证状态互斥，不证位图对象的缓冲存续。**Q24-NE01**：候选 `Abi/SoftwareBitmap.cs:265–282,290–312` 用 CAS 区分读计数与独占写，调用处返回 ALREADYLOCKED；两端内部状态编码不需要一致。验收核正常多读、读写互斥、最后释放后再获取、失败对计数不变；位图数据/接口寿命另核。本片 1 类、7 定义。

<a id="q24-base"></a>
## B02 · `CBaseWGXBitmap` 身份与脏区历史

以下均为本类成员，[本批证据](#q24-base)。

- [x] `CBaseWGXBitmap()` · F044:26–33 ↔ F045:101：空列表、零历史 token，设置下一次新增前清理。
- [x] `virtual ~CBaseWGXBitmap()` · F044:35–38 ↔ F045:75：归还拥有的脏矩形进程堆存储。
- [x] `STDMETHODIMP HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · F044:40–75 ↔ F045:99：支持资源缓存、位图及位图源；未知 IID 返回 E_NOINTERFACE，空输出返回 E_INVALIDARG，查找辅助不自行 AddRef。
- [x] `STDMETHODIMP AddDirtyRect(__in_ecount(1) const RECT *prcDirtyRect)` · F044:87–198 ↔ F045:81：非空输入须为界内非退化矩形；无缓存不保留列表，空指针或整图令历史为空。校验旧 token 及延迟清空标志，再按首项包含、五项满时合并或追加处理。出口即使失败也更新唯一计数；失败清列表以便下次全图刷新。
- [x] `__success(true) STDMETHODIMP_(bool) GetDirtyRects(__deref_out_ecount(*pcDirtyRects) MilRectU const ** const prgDirtyRects, __deref_out_range(0,5) UINT * const pcDirtyRects, __inout_ecount(1) UINT * const pCachedUniqueness)` · F044:236–297 ↔ F045:83–87：置下一次新增前清空标志并刷新调用者 token。起止 token 匹配且有记录才借出历史；其余给空，只有 token 未变仍返回 true，避免把空历史一律当成无需刷新。
- [x] `STDMETHODIMP_(IWGXBitmap::SourceState::Enum) SourceState() const` · F044:299–303 ↔ F045:89：报告 FullSystemMemory。
- [x] `STDMETHODIMP_(void) GetUniquenessToken(__out_ecount(1) UINT *puToken) const` · F044:305–311 ↔ F045:92–94：写出当前唯一计数。
- [x] `STDMETHOD_(ULONG, AddRef)(void)` · F045:78 / `milcom.h:54`：转 InternalAddRef。
- [x] `STDMETHOD_(ULONG, Release)(void)` · 同宏 / :55：转 InternalRelease。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` · 同宏 / :56–57：转 InternalQueryInterface；不重计基类定义。

入口断言不证明并发调用安全，列表为借用。候选回链 Q06 的 `DoubleBufferedBitmapExports.cs:86–118` 按五项并区，但该发布列表不是本类带 token 的缓存历史。NE01 待核同一 cache 消费者、历史连续/断开、整图回退与接口引用寿命；不因阈值相同判等价。本类 10 定义（7 手写、3 COM 展开）。

<a id="q24-metadata"></a>
## B03 · `CWGXBitmap` 构造与元数据

以下均为本类成员，[证据](#q24-metadata)。

- [x] `CWGXBitmap()` · F044:313–328：尺寸和 DPI 为零、调色板为空、格式 DontCare；零 DPI 表示未设置。
- [x] `virtual ~CWGXBitmap()` · F044:330–335：归还调色板引用，核无活动锁，不强制解锁。
- [x] `HRESULT Init(__in_ecount(1) IWGXBitmapSource *pISource)` · F044:337–342：基类体返回 E_FAIL，不初始化。
- [x] `STDMETHODIMP GetSize(__out_ecount(1) UINT *pnWidth, __out_ecount(1) UINT *pnHeight)` · F044:529–544：两个输出均须非空，交出缓存尺寸。
- [x] `STDMETHODIMP GetPixelFormat(__out_ecount(1) MilPixelFormat::Enum *pPixelFormat)` · F044:546–553：交出缓存格式，不额外转换。
- [x] `STDMETHODIMP CopyPalette(__in_ecount(1) IWICPalette *pIPalette)` · F044:555–570：无存量返回 PALETTEUNAVAILABLE，否则初始化调用者对象。
- [x] `STDMETHODIMP GetResolution(__out_ecount(1) double *pDpiX, __out_ecount(1) double *pDpiY)` · F044:588–606：双输出非空时返回已保存的浮点值转 double，不以注释推定默认显示 DPI。
- [x] `STDMETHODIMP SetPalette(__in_ecount(1) IWICPalette *pIPalette)` · F044:608–636：按需建 WIC 对象，复制成功后更新 token；失败释放成员调色板，工厂统一释放。
- [x] `STDMETHODIMP SetResolution(__in double dblDpiX, __in double dblDpiY)` · F044:656–672：转 float 后有变化才存并更新 token。
- [x] `HRESULT HrInitDataFromBitmapSource(__in_ecount(1) IWGXBitmapSource *pISource, __in_ecount_opt(1) WICRect *srcRect)` · F044:873 起 ↔ F045:239–241：查询尺寸（子矩形前提为断言）、格式、可表示 stride/总量及 DPI；索引色才复制调色板，失败释放调色板，未声明回滚全部元数据。

无本地编译分支或设备操作；普通验收对照尺寸、同值 DPI 与 token、索引与非索引色的接口/引用。候选 `Abi/SoftwareBitmap.cs:129–148` 已见最终释放调色板，不证明复制或失效合同相同，NE01 仍开。本片 10 条，类部分完成。

<a id="q24-pixels"></a>
## B04 · `CWGXBitmap` 像素复制及锁交接

以下均为本类成员，[本批证据](#q24-pixels)。

- [x] `HRESULT CopyPixelsHelper(__in MilPixelFormat::Enum pixelFormat, __in UINT width, __in UINT height, __in UINT cbInputStride, __in UINT cbInputBufferSize, __in_bcount(cbInputBufferSize) BYTE *pbInputBuffer, __in UINT cbOutputStride, __in UINT cbOutputBufferSize, __out_bcount(cbOutputBufferSize) BYTE *pbOutputBuffer)` · F044:344 起 ↔ F045:245 起：验证两缓冲容量、计算字节对齐复制量，逐行按各自 stride 推进；依赖锁提供已对齐位数据，PREfast 为诊断支持。
- [x] `HRESULT CopyPixels(__in_ecount_opt(1) const WICRect *prc, __in UINT cbStride, __in UINT cbBufferSize, __out_ecount(cbBufferSize) BYTE *pbPixels)` · F044:429–527 ↔ F045:144–149：空目标失败，空区域指针取整图；校验矩形并取读锁，再核输出容量、获取锁元数据，按请求宽和锁高度复制，退出归还锁。
- [x] `HRESULT HrCheckPixelRect(__in_ecount_opt(1) const WICRect *prcInput, __out_ecount(1) RECT *prcOutput)` · F044:674–719 ↔ F045:212–214：默认全图；显式区域经受检坐标换算，空或不完全包含即拒绝，不静默裁短。
- [x] `STDMETHODIMP Unlock(__in_ecount(1) CWGXBitmapLock *pBitmapLock)` · F044:638–654 ↔ F045:179–181：读锁对象的 flags，写优先，否则读，路由至 B01 解锁，返回成功。
- [x] `HRESULT HrLock(__in_ecount(1) const RECT &rcLock, __in MilPixelFormat::Enum pxlFormat, __in UINT cbStride, __in UINT cbBufferSize, __in_bcount(cbBufferSize) VOID *pvPixels, __in DWORD dwFlags, __deref_out_ecount(1) IWGXBitmapLock **ppILock, __in BOOL fLockOwnsPixelData)` · F044:721 起 ↔ F045:216–225：取得写/读状态后建立锁并传递拥有位数据标志。Init 成功前由本体回滚状态，成功后由锁体负责。写锁先标脏再交出，失败释放局部锁引用。
- [x] `HRESULT HrLockUnaligned(__in_ecount(1) const RECT &rcLock, MilPixelFormat::Enum pxlFormat, __in_range(1, 7) UINT nBitsStart, UINT nBitsTotal, UINT cbStride, UINT cbBufferSize, __in_bcount(cbBufferSize) VOID *pvPixels, DWORD dwFlags, __deref_out_ecount(1) IWGXBitmapLock **ppILock)` · F044:796–871 ↔ F045:227–237：相同互斥、标脏与失败交接，改建非对齐锁并传起始位及范围。基类纯虚 Lock 不计定义。

候选 `Abi/SoftwareBitmap.cs:290–312,353–386` 已见 Enter/Exit 与部分失败清理；尚未证非字节对齐、标脏与位图引用合同。NE01 对照普通整图/子区域、不同 stride、字节与位对齐格式、写锁归还后再读及失败后可复用状态。6 条新增定义；分配宏见 B05。

<a id="q24-lock-object"></a>
## B05 · 普通锁对象与堆／COM 调用点

`CWGXBitmapLock` 的本地手写定义，[本批证据](#q24-lock-object)：

- [x] `CWGXBitmapLock::CWGXBitmapLock()` · F044:1164 起：初始无效、不拥有位数据、无位图引用。
- [x] `CWGXBitmapLock::~CWGXBitmapLock()` · F044:1180 附近：调用 Unlock。
- [x] `STDMETHODIMP CWGXBitmapLock::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · F044:1193 附近：只匹配 IWGXBitmapLock，否则 E_NOINTERFACE；空输出 E_INVALIDARG。
- [x] `HRESULT CWGXBitmapLock::Init(__in_ecount(1) CWGXBitmap *pIBitmap, __in UINT nWidth, __in UINT nHeight, __in MilPixelFormat::Enum pxlFormat, __in UINT cbStride, __in UINT cbBufferSize, __in_bcount(cbBufferSize) VOID *pvPixels, __in DWORD dwFlags, __in BOOL fOwnsPixelData)` · F044:1216 附近 ↔ F045:334–344：先核容量，成功才发布元数据/有效位、持引用及记录所有权和 flags。
- [x] `HRESULT CWGXBitmapLock::CheckValid()` · F044:1262 附近：无效返回 WRONGSTATE。
- [x] `DWORD CWGXBitmapLock::GetFlags()` · F044:1278 附近：直接返回已存值，不实现注释所称未初始化返零。
- [x] `HRESULT CWGXBitmapLock::GetSize(__out_ecount(1) UINT *puiWidth, __out_ecount(1) UINT *puiHeight)` · F044:1283 附近：核双输出与有效位后交宽高。
- [x] `HRESULT CWGXBitmapLock::GetStride(__out_ecount(1) UINT *puiStride)` · F044:1302 附近：核输出与有效位后交 stride。
- [x] `HRESULT CWGXBitmapLock::GetDataPointer(__out_ecount(1) UINT *pcbBufferSize, __deref_out_bcount(*pcbBufferSize) BYTE **ppvData)` · F044:1318 附近：核输出与有效位后交大小和借用地址。
- [x] `HRESULT CWGXBitmapLock::GetPixelFormat(__out_ecount(1) MilPixelFormat::Enum *pPixelFormat)` · F044:1342 附近：核有效位再写缓存格式。
- [x] `void CWGXBitmapLock::Unlock()` · F044:1354–1375：有位图才归还锁及位图引用，拥有数据时释放像素；忽略下游 Unlock HRESULT，最终清有效位。

`SurfaceData`（F045:292–300）为六字段布局，无显式方法，计一结构。F045:133（`CWGXBitmap`）与 :317（`CWGXBitmapLock`）各自产生下面六个签名，宏体同 Q03 B02，仅所有者与 tag 不同。两列独立勾选，不重计共享宏体：

| 展开签名／合同 | `CWGXBitmap` | `CWGXBitmapLock` |
|---|---|---|
| `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)`：本类 tag、进程堆分配 | [x] | [x] |
| `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)`：同堆数组分配 | [x] | [x] |
| `inline void __cdecl operator delete(void *pv)`：同堆释放 | [x] | [x] |
| `inline void __cdecl operator delete[](void *pv)`：同堆数组释放 | [x] | [x] |
| `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)`：placement 返回原地址 | [x] | [x] |
| `inline void __cdecl operator delete(void *pv, void *)`：对应 placement 释放重载 | [x] | [x] |

F045:320 的 `CWGXBitmapLock` COM 调用点（`milcom.h:53–57`）另计：

- [x] `STDMETHOD_(ULONG, AddRef)(void)`：转 InternalAddRef。
- [x] `STDMETHOD_(ULONG, Release)(void)`：转 InternalRelease。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：转 InternalQueryInterface，不等同 HrFindInterface。

候选 `SoftwareBitmap.cs:353–386` 有失败退出与锁终结时归还 owner，NE01 对照正常锁有效期、取指针后的持有及最终释放、无效对象访问，尚未证原全部 QI/数据所有权合同。局部两类文本已完成（原基类纯虚 Lock 不造定义）；此片 26 定义、1 布局，非对齐与位图创建辅助见 B06。

<a id="q24-closeout"></a>
## B06 · 非对齐锁、位图创建辅助与局部组末

- [x] `CWGXBitmapLockUnaligned::CWGXBitmapLockUnaligned()` · F044:1377–1380 ↔ F045:393 · [B06](#q24-closeout)：临时位指针置空。
- [x] `CWGXBitmapLockUnaligned::~CWGXBitmapLockUnaligned()` · F044:1382–1385 ↔ F045:394 · [B06](#q24-closeout)：先回写/释放临时缓冲，随后基类析构归还锁。
- [x] `HRESULT CWGXBitmapLockUnaligned::HrInit(__in_ecount(1) CWGXBitmap *pIBitmap, UINT nWidth, UINT nHeight, MilPixelFormat::Enum pxlFormat, UINT cbStride, UINT cbBufferSize, __in_bcount(cbBufferSize) VOID *pvPixels, DWORD dwFlags, __in_range(1, 7) UINT nBitsStart, UINT nBitsTotal)` · F044:1399–1495 ↔ F045:397–408 · [B06](#q24-closeout)：保留原位置与范围，按 DWORD 对齐 stride 分配临时存储，读锁才按行取原位数据；成功后以对齐副本初始化基类（不移交临时存储所有权），失败在本体释放临时存储。
- [x] `void CWGXBitmapLockUnaligned::UnlockUnaligned()` · F044:1509–1540 ↔ F045:389 · [B06](#q24-closeout)：临时区存在且含写标志时，按原位偏移和范围逐行回写；随后释放并置空。独立于基类物理锁归还，不重计继承的 COM。
- [x] `HRESULT CreateBitmapFromSourceRect(__in_ecount(1) IWGXBitmapSource *pISource, __in UINT x, __in UINT y, __in UINT width, __in UINT height, __in BOOL fCopySource, __deref_out_ecount(1) IWGXBitmap **ppBitmap)` · F044:974 附近 ↔ F045:259–267 · [B06](#q24-closeout)：新建系统位图并暂持引用，按指定范围和是否复制初始化，成功交额外引用；退出归还暂持引用。定义为自由函数，Q19 是层捕获消费者；系统位图定义留原组。

以下均为 `CWGXBitmapLockUnaligned`，F045:395 的常规堆宏（同 B05），[证据](#q24-closeout)：

- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · 展开 222：本类 tag 进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · 展开 223：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)` · 展开 224：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)` · 展开 225：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226：placement 返回原地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)` · 展开 227：对应 placement 释放重载。

候选仍以 `SoftwareBitmap.cs:290–312,353–386` 所证锁取得/释放为界，不推断原临时对齐缓冲对应。NE01 核正常 1/2/4 位像素的偏移子区域、读写回放前后相邻像素以及创建辅助的复制/不复制和引用寿命。

支持：F044:16–24 为 PCH 与计量，`scanop.vcxproj:56` 列源，`precomp.hpp:15` → `scanop.h:8` → F045。F045 声明/共享宏调用点、嵌套 SurfaceData、受保护未见体的堆操作及纯虚 Lock 按上述口径去重；分析诊断不增定义。局部 **70 个定义（F044 手写46、F045 宏24）、5 类、1 布局、2 支持片**；含 1 个自由函数，不计类。实际候选/配置和所有权验收待证，正式门不勾，不阻塞 Q25。
