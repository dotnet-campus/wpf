# M05 Q25：位图包装、转发与引用

[组门](checklist-002.md#L12) · [类进度](class-progress.md)。F046=`common/scanop/bitmapwrappers.cpp`，F047=`common/scanop/bitmapwrappers.h`。静态兼容性；四格 NotRun，Stage3GlobalLocked。

<a id="q25-wgx-source"></a>
## B01 · WGX 源包装与双向选择

- [x] `HRESULT WrapInClosestBitmapInterface(__in_ecount(1) IWICBitmapSource *pIWICBitmapSource, __deref_out_ecount(1) IWGXBitmapSource **ppIWGXBitmapSource)` · F046:25–61 · [B01](#q25-wgx-source)：QI 成功择位图包装，失败择只读源；成功分支对原源调用 Release 撤销暂取引用，不改写调用者变量。
- [x] `HRESULT WrapInClosestBitmapInterface(__in_ecount(1) IWGXBitmapSource *pIWGXBitmapSource, __deref_out_ecount(1) IWICBitmapSource **ppIWICBitmapSource)` · F046:63–99 · [B01](#q25-wgx-source)：反向择完整位图／源，成功时交包装引用。同样不将 QI 失败视为整个包装失败。

以下均为 `CWGXWrapperBitmapSource`：[共同证据](#q25-wgx-source)。

- [x] `CWGXWrapperBitmapSource(__in_ecount(1) IWGXBitmapSource *pIWGXBitmapSource)` · F046:102–106：持源引用。
- [x] `~CWGXWrapperBitmapSource()` · F046:108–111：释放持有源。
- [x] `HRESULT Create(__in_ecount(1) IWGXBitmapSource *pIBitmap, __deref_out_ecount(1) IWICBitmapSource **ppWrapper)` · F046:114–130：分配成功才交 AddRef 后的包装；失败透传。
- [x] `STDMETHODIMP GetSize(__out_ecount(1) UINT *puWidth, __out_ecount(1) UINT *puHeight)` · F046:132–139：直接转发。
- [x] `STDMETHODIMP GetPixelFormat(__out_ecount(1) WICPixelFormatGUID *pPixelFormat)` · F046:142–156：成功取得 MIL 格式才转 GUID。
- [x] `STDMETHODIMP GetResolution(__out_ecount(1) double *pDpiX, __out_ecount(1) double *pDpiY)` · F046:158–165：直接转发。
- [x] `STDMETHODIMP CopyPalette(__in_ecount(1) IWICPalette *pIPalette)` · F046:167–173：直接转发。
- [x] `STDMETHODIMP CopyPixels(__in_ecount(1) const WICRect *prc, __in_ecount(1) UINT cbStride, __in_ecount(1) UINT cbBufferSize, __out_ecount(cbBufferSize) BYTE *pbPixels)` · F046:175–184：原样转区域、步幅、大小与输出，校验留源。
- [x] `STDMETHODIMP HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · F046:186–207：只认 WIC 位图源，其他 E_NOINTERFACE，空输出 E_INVALIDARG。

F047:30 COM 宏与 :61 附近堆宏（同 Q24），所有者同本类：

- [x] `STDMETHOD_(ULONG, AddRef)(void)`：转 InternalAddRef。
- [x] `STDMETHOD_(ULONG, Release)(void)`：转 InternalRelease。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：转 InternalQueryInterface。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)`：本类计量进程堆。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)`：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)`：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)`：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)`：返回给定地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)`：对应 placement 释放重载。

**Q25-NE01**：候选 `Abi/SoftwareBitmap.cs:290–312` 已见位图的像素访问，不证双向包装与 QI 选择。对照常规只读源与完整位图、格式往返、借用源存活与失败传播；不以同名包装为要求。此片 20 定义（18 成员、2 自由函数）、1 类，物理支持留组末。

<a id="q25-wgx-lock"></a>
## B02 · `CWGXWrapperBitmapLock`

以下为本类签名，[本批证据](#q25-wgx-lock)。

- [x] `CWGXWrapperBitmapLock(__in_ecount(1) IWGXBitmapLock *pIWGXLock)` · F046:217–221：环绕已有锁并 AddRef，不另获取位图锁。
- [x] `~CWGXWrapperBitmapLock()` · F046:232–235：归还内部锁引用，不自行对像素做复制。
- [x] `STDMETHODIMP HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · F046:246–267：认 IWICBitmapLock，空输出 E_INVALIDARG，未知 IID E_NOINTERFACE。
- [x] `HRESULT Create(__in_ecount(1) IWGXBitmapLock *pIWGXLock, __deref_out_ecount(1) IWICBitmapLock **ppWrapperLock)` · F046:277–292：分配包装，成功才交带引用输出；OOM 透传。
- [x] `HRESULT GetSize(__out_ecount(1) UINT *puWidth, __out_ecount(1) UINT *puHeight)` · F046:294–300：直接转内部锁。
- [x] `HRESULT GetStride(__out_ecount(1) UINT *puStride)` · F046:302–307：直接转 stride。
- [x] `HRESULT GetDataPointer(__out_ecount(1) UINT *pcbBufferSize, __deref_out_bcount(*pcbBufferSize) BYTE **ppbData)` · F046:309–315：转借用数据指针及长度，依赖底层锁保持有效。
- [x] `HRESULT GetPixelFormat(__out_ecount(1) WICPixelFormatGUID *pPixelFormat)` · F046:317–329：成功取得 MIL 格式才写 WIC GUID。

F047:160 的三个 COM 成员与 :182 的六个堆签名逐项见下，无本地扩展行为：

- [x] `STDMETHOD_(ULONG, AddRef)(void)`：转 InternalAddRef。
- [x] `STDMETHOD_(ULONG, Release)(void)`：转 InternalRelease。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：转 InternalQueryInterface。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)`：本类 tag 进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)`：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)`：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)`：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)`：placement 返回地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)`：对应 placement 释放重载。

候选 `SoftwareBitmap.cs:353–386` 证内部锁失败清理及归还 owner，未证 WGX→WIC 的额外包装引用。NE01 以正常在持有锁期间查询大小、stride、像素格式及指针存活，并核最后释放后可再次获取。无局部条件编译或设备操作；17 定义、1 类，支持留组末。

<a id="q25-wgx-bitmap"></a>
## B03 · `CWGXWrapperBitmap`

下列签名均归本类，[本批证据](#q25-wgx-bitmap)。

- [x] `CWGXWrapperBitmap(__in_ecount(1) IWGXBitmap *pIWGXBitmap)` · F046:331–335：持有底层位图引用。
- [x] `~CWGXWrapperBitmap()` · F046:337–340：归还位图引用。
- [x] `HRESULT Create(__in_ecount(1) IWGXBitmap *pIBitmap, __deref_out_ecount(1) IWICBitmap **ppWrapper)` · F046:342–358：分配包装并以额外引用交出；失败不发布对象。
- [x] `STDMETHODIMP GetSize(__out_ecount(1) UINT *puWidth, __out_ecount(1) UINT *puHeight)` · F046:360–367：原样转尺寸。
- [x] `STDMETHODIMP GetPixelFormat(__out_ecount(1) WICPixelFormatGUID *pPixelFormat)` · F046:369–383：取 MIL 格式成功才写对应 WIC GUID。
- [x] `STDMETHODIMP GetResolution(__out_ecount(1) double *pDpiX, __out_ecount(1) double *pDpiY)` · F046:385–392：原样转 DPI。
- [x] `STDMETHODIMP CopyPalette(__in_ecount(1) IWICPalette *pIPalette)` · F046:394–400：转底层，不另复制或持引用。
- [x] `STDMETHODIMP CopyPixels(__in_ecount(1) const WICRect *prc, __in_ecount(1) UINT cbStride, __in_ecount(1) UINT cbBufferSize, __out_ecount(cbBufferSize) BYTE *pbPixels)` · F046:402–411：透传区域、stride 和容量。
- [x] `STDMETHODIMP Lock(__in_ecount_opt(1) const WICRect *prcLock, DWORD flags, __deref_out_ecount(1) IWICBitmapLock **ppILock)` · F046:414–443：读写标志数值由编译期断言配对；取得底层锁后建 B02 包装，成功才交出；无论包装是否成功都释放暂持的底层锁引用。
- [x] `STDMETHODIMP SetPalette(__in_ecount(1) IWICPalette *pIPalette)` · F046:445–451：原样转设置。
- [x] `STDMETHODIMP SetResolution(double dpiX, double dpiY)` · F046:453–460：转设置，HRESULT 透传。
- [x] `STDMETHODIMP HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` · F046:463–490：认 WIC 位图/位图源；空输出 E_INVALIDARG，其余 E_NOINTERFACE。

F047 本类 COM 与堆宏沿用 B02 的共同语义，按本类调用点计：

- [x] `STDMETHOD_(ULONG, AddRef)(void)`：转 InternalAddRef。
- [x] `STDMETHOD_(ULONG, Release)(void)`：转 InternalRelease。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：转 InternalQueryInterface。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)`：本类 tag 进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)`：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)`：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)`：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)`：placement 返回地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)`：对应 placement 释放重载。

本地 21 定义、1 类；没有独立设备或锁状态管理。候选读界为 `SoftwareBitmap.cs:290–312,353–386` 的底层类路径，不证明完整包装层身份。NE01 比较正常锁获取后经包装访问并释放，区分包装创建失败与底层锁失败；对照区域、格式 GUID、结果与引用存续，未判等价。

<a id="q25-closeout"></a>
## B04 · WIC→WGX 与物理对账

形参简记：`Size`=`__out_ecount(1) UINT *puWidth, __out_ecount(1) UINT *puHeight`，`Dpi`=`__out_ecount(1) double *pDpiX, __out_ecount(1) double *pDpiY`，`Pixels`=`__in_ecount(1) const MILRect *prc, __in_ecount(1) UINT cbStride, __in_ecount(1) UINT cbBufferSize, __out_ecount(cbBufferSize) BYTE *pvPixels`，`QI`=`__in_ecount(1) REFIID riid, __deref_out void **ppvObject`。[本批证据](#q25-closeout)。

### `CWICWrapperBitmapLock`

- [x] `CWICWrapperBitmapLock(__in_ecount(1) IWICBitmapLock *pIWICLock)` · F046:502–506：持锁引用。
- [x] `~CWICWrapperBitmapLock()` · F046:517–520：释放底层锁引用。
- [x] `STDMETHODIMP HrFindInterface(QI)` · F046:531–552：认 IWGXBitmapLock，空输出 E_INVALIDARG，其他 E_NOINTERFACE。
- [x] `HRESULT Create(__in_ecount(1) IWICBitmapLock *pIWICLock, __deref_out_ecount(1) IWGXBitmapLock **ppWrapperLock)` · F046:563–578：成功才交带引用的包装。
- [x] `HRESULT GetSize(Size)` · F046:580–586：转锁尺寸。
- [x] `HRESULT GetStride(__out_ecount(1) UINT *puStride)` · F046:588–593：转步幅。
- [x] `HRESULT GetDataPointer(__out_ecount(1) UINT *pcbBufferSize, __deref_out_bcount(*pcbBufferSize) BYTE **ppbData)` · F046:595–601：转大小与借用指针。
- [x] `HRESULT GetPixelFormat(__out_ecount(1) MilPixelFormat::Enum *pPixelFormat)` · F046:603–615：取 GUID 后 `WicPfToMil`，任一步失败透传。

### `CWICWrapperBitmapSource`

- [x] `CWICWrapperBitmapSource(__in_ecount(1) IWICBitmapSource *pIWICBitmapSource)` · F046:617–623：持源引用。
- [x] `~CWICWrapperBitmapSource()` · F046:625–628：归还源引用。
- [x] `HRESULT Create(__in_ecount(1) IWICBitmapSource *pIWICBitmapSource, __deref_out_ecount(1) IWGXBitmapSource **ppWrapper)` · F046:630–646：成功才交带引用的包装。
- [x] `STDMETHODIMP GetSize(Size)` · F046:648–655：转尺寸。
- [x] `STDMETHODIMP GetPixelFormat(__out_ecount(1) MilPixelFormat::Enum *pPixelFormat)` · F046:657–670：查 GUID 再转 MIL，失败透传。
- [x] `STDMETHODIMP GetResolution(Dpi)` · F046:672–679：转 DPI。
- [x] `STDMETHODIMP CopyPalette(__in_ecount(1) IWICPalette *pIPalette)` · F046:681–687：转调色板。
- [x] `STDMETHODIMP CopyPixels(Pixels)` · F046:689–698：转区域、步幅和大小。
- [x] `STDMETHODIMP HrFindInterface(QI)` · F046:700–721：只认 IWGXBitmapSource，空输出 E_INVALIDARG，其他 E_NOINTERFACE。

### `CWICWrapperBitmap`

- [x] `CWICWrapperBitmap(__in_ecount(1) IWICBitmap *pIBitmap)` · F046:724–728：持位图引用。
- [x] `~CWICWrapperBitmap()` · F046:730–733：归还位图引用。
- [x] `HRESULT Create(__in_ecount(1) IWICBitmap *pIBitmap, __deref_out_ecount(1) IWGXBitmap **ppWrapper)` · F046:735–751：成功交带引用包装。
- [x] `STDMETHODIMP GetSize(Size)` · F046:753–760：转尺寸。
- [x] `STDMETHODIMP GetPixelFormat(__out_ecount(1) MilPixelFormat::Enum *pPixelFormat)` · F046:762–775：转 GUID 为 MIL，透传失败。
- [x] `STDMETHODIMP GetPixelFormat(__out_ecount(1) WICPixelFormatGUID *pPixelFormat)` · F046:777–783：直接交 WIC GUID，不转换。
- [x] `STDMETHODIMP GetResolution(Dpi)` · F046:785–792：转 DPI。
- [x] `STDMETHODIMP CopyPalette(__in_ecount(1) IWICPalette *pIPalette)` · F046:794–800：转调色板。
- [x] `STDMETHODIMP CopyPixels(Pixels)` · F046:802–811：直接转像素访问。
- [x] `STDMETHODIMP Lock(__in_ecount(1) const MILRect *prcLock, DWORD flags, __deref_out_ecount(1) IWGXBitmapLock **ppILock)` · F046:813–842：读写标志用编译期断言配对，先取底层锁再包装；退出归还暂持锁，成功才写输出。
- [x] `STDMETHODIMP SetPalette(__in_ecount(1) IWICPalette *pIPalette)` · F046:844–854：先更新唯一计数再转设置，失败亦不撤 token。
- [x] `STDMETHODIMP SetResolution(double dpiX, double dpiY)` · F046:856–874：成功读到旧值且有变化才更新 token；Cleanup 仍执行设置并返回其结果，不把前置读取失败写成最终 HRESULT。

三个类的 COM／堆签名按独立调用点计，签名与共同语义逐项见 B03；下列列分别对应 F047:376/398、230/222、297/286：

| 签名（复用 B03 原注解） | Lock | Source | Bitmap |
|---|---|---|---|
| `STDMETHOD_(ULONG, AddRef)(void)` | [x] | [x] | [x] |
| `STDMETHOD_(ULONG, Release)(void)` | [x] | [x] | [x] |
| `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` | [x] | [x] | [x] |
| `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` | [x] | [x] | [x] |
| `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` | [x] | [x] | [x] |
| `inline void __cdecl operator delete(void *pv)` | [x] | [x] | [x] |
| `inline void __cdecl operator delete[](void *pv)` | [x] | [x] | [x] |
| `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` | [x] | [x] | [x] |
| `inline void __cdecl operator delete(void *pv, void *)` | [x] | [x] | [x] |

物理支持：F046:16–23 PCH 与六 tag；F047 声明与 CBaseWGXBitmap 继承不重计，六处 COM 与六处堆宏按调用点展开。`scanop.h` 聚合头消费 F047；编译绑定不从包含推断。两文件局部 **114 定义（F046 60、F047 54）、6 类、2 支持片**。Q25-NE01 仍以既读 SoftwareBitmap 的底层访问为界，需匹配正常 WIC 锁/像素格式及转发、释放和 token 行为；正式验收待证，不阻塞 Q26。
