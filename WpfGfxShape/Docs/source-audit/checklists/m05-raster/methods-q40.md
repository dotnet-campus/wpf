# M05 Q40：系统位图、外借位图和占位源

[组门](checklist-002.md#L87) · [类进度](class-progress.md)。F067/F068=`common/scanop/systembitmap.cpp/.h`。静态兼容性；签名略 SAL，接口方法按 HRESULT 记。四格 NotRun，Stage3GlobalLocked。

<a id="q40-closeout"></a>
## B01 · 三类存储与生命周期

| 类型 / F067 定义锚 | 正常合同 |
|---|---|
| `CSystemMemoryBitmap::Create(UINT width, UINT height, MilPixelFormat::Enum pixelFormat, BOOL fClear, BOOL fIsDynamic, CSystemMemoryBitmap **ppSystemMemoryBitmap)` · 33 | 分配并持临时引用，只有 Init 成功才移交；失败释放，不假定输出先置空。 |
| `CSystemMemoryBitmap()` · 67；`~CSystemMemoryBitmap()` · 81 | 步幅/像素与动态标志置零；析构释放自己持有的非空像素。 |
| `HrFindInterface(REFIID riid, void **ppvObject)` · 98；`IsDynamicResource(bool *pfIsDynamic)` · 280 | 空输出的接口查询失败；直接暴露 IMILDynamicResource，其余交基；动态查询回所存标志，不分配纹理。 |
| `Lock(const WICRect *prcLock, DWORD dwFlags, IWGXBitmapLock **ppILock)` · 137 | 矩形检查、左起始位和行步幅确定起点；字节对齐直接交底层锁，1/2/4 bpp 非对齐走 Q24 临时锁及 Q27 搬运；不把临时缓冲视为原位。 |
| `UnsafeUpdateFromSource(IWGXBitmapSource *pISource, MilRectU &rcSrc, UINT uDstLeft, UINT uDstTop)` · 224 | 正常仅整字节像素；按目标坐标、步幅借写，用精确末行尺寸调用来源 CopyPixels；边界主要是调用方前置与 DBG 断言，不是 Lock。 |
| `Init(UINT nWidth, UINT nHeight, MilPixelFormat::Enum pxlFormat, BOOL fClear, BOOL fIsDynamic)` · 295 | 先算 DWORD 步幅，再申请 stride×height，成功提交布局；按 fClear 清整块；动态标志来自入参。 |
| `Init(IWGXBitmapSource *pISource)` · 341 | 源 metadata、步幅、分配、整图复制按成功链；空源 invalid，失败释放并清像素指针；动态归 false。 |
| `Init(IWGXBitmapSource *pISource, WICRect *srcRect, BOOL fCopySource)` · 396 | 裁负坐标与超出右下边，拒绝空交集；分配后按标志从裁剪区或默认全图复制，跳过复制不等于清零；失败释放，动态归 false。 |
| `CClientMemoryBitmap::~CClientMemoryBitmap()` · 517；`HrInit(UINT nWidth, UINT nHeight, MilPixelFormat::Enum pxlFormat, UINT cbBufferSize, void *pvPixels, UINT cbStride)` · 531 | 借用调用方像素，检查非零、步幅乘积界和容量，成功才发布布局；析构先清指针使基类不释放外借存储。 |
| `CDummySource(UINT nWidth, UINT nHeight, MilPixelFormat::Enum pxlFormat)` · 592；`~CDummySource()` · 611 | 仅记元数据；析构空，不占有像素。 |
| `CDummySource::HrFindInterface(REFIID riid, void **ppvObject)` · 622 | 提供 IWGXBitmapSource，否则相应 invalid/no-interface。 |
| `CDummySource::CopyPixels(const MILRect *prc, UINT cbStride, UINT cbBufferSize, BYTE *pvPixels)` · 652 | 要显式区域及目的；校验不出界和容量，按 DWORD 对齐行宽清零，按调用方步幅推进；真实无源存储，不推断和一般复制的尾字节一致。 |
| `CDummySource::GetSize(UINT *pnWidth, UINT *pnHeight)` · 715；`GetPixelFormat(MilPixelFormat::Enum *pPixelFormat)` · 739 | 返回元数据，尺寸检查双输出，格式直接赋值。 |
| `CDummySource::CopyPalette(IWICPalette *pIPalette)` · 755；`GetResolution(double *pDpiX, double *pDpiY)` · 773 | palette 不修改仍成功，调用者须初始化；DPI 两输出有效时写 0.0（未知）。 |

F068:24,135 的两处 `DECLARE_COM_BASE` 各记 `AddRef(void)`、`Release(void)`、`QueryInterface(REFIID,void**)` 三个转发成员；36,103,131 的堆宏各记 `operator new(size_t)`、`operator new[](size_t)`、`operator delete(void*)`、`operator delete[](void*)`、placement `operator new(size_t,void*)` 与对应 `operator delete(void*,void*)`。依 Q25 已核共享宏体，只按本地实例计；无派生隐式构析补计。**F067 显式 20（10+2+8），F068 宏 24（6 COM+18 堆），合计 44 定义、3 方法类、2 支持片（PCH/标签；声明/宏源），0 布局/标记。**

**Q40-NE01：** `Abi/SoftwareBitmap.cs:284–334` 的 CopyPixels/Lock 有矩形校验、读锁和非对齐临时存储候选，但不能从共享入口推导 owned/borrowed 析构差异、占位源成功但不填 palette、DWORD 对齐清零或动态接口复用。实际派发、布局和 ABI 待证；正式门不动。
