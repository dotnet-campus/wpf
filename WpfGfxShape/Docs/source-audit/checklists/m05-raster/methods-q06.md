# M05 Q06：缓冲身份 → 更新 → 释放

[组门](checklist-001.md#L32) · [类进度](class-progress.md)。F011=`core/sw/swlib/doublebufferedbitmap.cpp`，F012=`core/sw/doublebufferedbitmap.h`。仅静态正常兼容性，四格 NotRun，Stage3GlobalLocked。

<a id="q06-lifetime"></a>
## B01 · `CSwDoubleBufferedBitmap` 缓冲身份与寿命

- [x] `CSwDoubleBufferedBitmap::CSwDoubleBufferedBitmap()` · F011:31–42 · [B01](#q06-lifetime)：格式 DontCare、尺寸/脏矩形数为零，接口及矩形存储置空；不当作已初始化。
- [x] `CSwDoubleBufferedBitmap::~CSwDoubleBufferedBitmap()` · F011:48–60 · [B01](#q06-lifetime)：各接口分别释放，自有脏矩形存储归还进程堆。
- [x] `HRESULT CSwDoubleBufferedBitmap::HrInit(UINT width, UINT height, double dpiX, double dpiY, MilPixelFormat::Enum pixelFormat, __in_opt IWICPalette *pPalette)` · F011:74–208 · [B01](#q06-lifetime)：限制尺寸至 INT_MAX；后缓冲由写保护位图及对外包装组成；前缓冲另建并清空，有 alpha 选择 PBGRA32，否则 BGR32。格式不同时缓存 WIC 转换源，复制方向为后到前；统一释放临时接口，失败并清已建立成员。未把脏矩形存储分配行判为有本地空值检查。
- [x] `HRESULT CSwDoubleBufferedBitmap::Create(UINT width, UINT height, double dpiX, double dpiY, __in MilPixelFormat::Enum pixelFormat, __in_opt IWICPalette *pIPalette, __deref_out CSwDoubleBufferedBitmap **ppSwDoubleBufferedBitmap)` · F011:221–256 · [B01](#q06-lifetime)：分配与暂持引用，初始化成功才交出额外引用；清理归还暂持引用。
- [x] `void CSwDoubleBufferedBitmap::GetBackBuffer(__deref_out IWICBitmap **ppBackBuffer, __out_opt UINT *pBackBufferSize) const` · F011:268–280 · [B01](#q06-lifetime)：交出对外后缓冲包装接口，并按需写入字节数。
- [x] `void CSwDoubleBufferedBitmap::GetPossiblyFormatConvertedBackBuffer(__deref_out IWGXBitmapSource **ppPossiblyFormatConvertedBackBuffer) const` · F011:292–305 · [B01](#q06-lifetime)：有转换器则返回转换源，否则用写保护后缓冲本体。
- [x] `void CSwDoubleBufferedBitmap::GetFrontBuffer(__deref_out IWGXBitmap **ppFrontBuffer) const` · F011:318–324 · [B01](#q06-lifetime)：交出独立前缓冲接口，不互换身份。

无本地预处理；此片不推断写锁或发布时序。Q06-NE01：候选入口线索为原 C5 `Abi/DoubleBufferedBitmapExports.cs`，尚待核读其绑定；后续按前/后身份、同/异格式、索引色与引用释放逐项对照。本批只交原侧寿命、状态与接口，候选及更新见 B02，宏另片。

<a id="q06-publish"></a>
## B02 · 脏矩形、复制发布与写保护

- [x] `HRESULT CSwDoubleBufferedBitmap::AddDirtyRect(__in const CMilRectU *prcDirty)` · F011:342–403 ↔ F012:63–65 · [B02](#q06-publish)：空矩形不变；非空必须全在位图内。整图替换列表、已被包含则跳过，满五项再加时缩成一个包围矩形。C5 `Abi/DoubleBufferedBitmapExports.cs:86–118` 采用同一五项规则；其入口另有有符号尺寸检查，不把原内部无符号参数与导出校验混为一谈。
- [x] `HRESULT CSwDoubleBufferedBitmap::CopyForwardDirtyRects()` · F011:415–482 ↔ F012:67 · [B02](#q06-publish)：倒序先取出一项，锁前缓冲对应区域，取 stride 和目标指针，经转换器或原后缓冲 CopyPixels，逐项释放源和锁。失败时已取出的项不重新入队，余项仍在；前后身份不交换。候选同文件 :133–152 同样先减计数、锁前缓冲并按格式选源，锁经 finally 释放。
- [x] `HRESULT CSwDoubleBufferedBitmap::ProtectBackBuffer()` · F011:498–507 ↔ F012:69 · [B02](#q06-publish)：调用本体 ProtectBitmap 并传播 HRESULT；不替换前后缓冲。候选导出 :83–84 转 `Abi/SoftwareBitmap.cs:129–134`，对后缓冲像素页设只读；此处不证明已持有的写锁合同相同。

C5 `DoubleBufferedBitmapExports.cs:33–81,120–130` 区分独立前后位图、可选转换源、借用与额外取引用的入口。`Core/GeneratedDoubleBufferedBitmapResource.cs:55–82` 接收对象更新和 UseBackBuffer，copy 命令在非后缓冲模式下调用 CopyForward，成功才 NotifyChanged，事件在 finally 完成；这不是原 Q06 本体的事件行为。NE01 保留前/后取用与引用合同、同/异格式含索引色、连续重叠脏区及保护后读用的验收；普通显示比较实际前缓冲结果和通知边界，不要求两端包装身份相同。无独立条件编译；候选不计原分母。

<a id="q06-closeout"></a>
## B03 · 查询、宏与局部组末

下列定义均归 `CSwDoubleBufferedBitmap`，[本批证据](#q06-closeout)。

- [x] `STDMETHODIMP HrFindInterface(__in REFIID riid, __deref_out void **ppvObject)` · F011:521–528 ↔ F012:74：辅助查找总返回 E_NOINTERFACE，不自行写出接口。
- [x] `STDMETHOD_(ULONG, AddRef)(void)` · F012:39 / `common/shared/milcom.h:54`：转基类引用递增。
- [x] `STDMETHOD_(ULONG, Release)(void)` · F012:39 / `milcom.h:55`：转基类释放。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` · F012:39 / `milcom.h:56–57`：转 `InternalQueryInterface`，不将查找辅助直接当外部 QI。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · F012:41 / `MemUtils.h:222`：本类 tag 在进程堆分配。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · F012:41 / 展开 223：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)` · F012:41 / 展开 224：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)` · F012:41 / 展开 225：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · F012:41 / 展开 226：返回给定地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)` · F012:41 / 展开 227：对应 placement 释放重载。

候选 `DoubleBufferedBitmapExports.cs:24–30,157–179` 绑定 IUnknown 三槽，QI 只认 IUnknown，最终释放前/后及转换源；原宏的基类与跨 ABI 调用仍须匹配，NE01 未关闭。

支持：F011:16–18 由 `swlib/sw.vcxproj:64` 列入，PCH :64 引 `sw.h`，其 :82 引 F012；计量声明/分配调用点按 Q04 既有共享宏口径，不重复归属。F012:111 的五项限制被 B02 消费，声明不重计实体。F011 11 个手写定义、F012 9 个宏定义，共 **20 个定义、1 类、2 物理支持片**，无新增布局或自由函数。只闭合局部对账；实际配置、转换/写保护合同与通知绑定仍待证，不阻塞 Q07。
