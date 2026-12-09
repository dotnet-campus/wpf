# M05 Q41：写保护位图生命周期

[组门](checklist-002.md#L92) · [类进度](class-progress.md)。F069/F070=`common/scanop/writeprotectedbitmap.cpp/.h`；签名略 SAL。仅正常静态兼容性；四格 NotRun，Stage3GlobalLocked。

<a id="q41-closeout"></a>
## B01 · CWriteProtectedBitmap

| 定义 | 状态／错误边界 |
|---|---|
| `CWriteProtectedBitmap()` · F069:24；`~CWriteProtectedBitmap()` · 33 | 起始 protected、字节数零，DBG 计数零；析构 VirtualFree 并清指针，防基析构走错误释放器；DBG 检查释放。 |
| `HRESULT Create(UINT width, UINT height, double dpiX, double dpiY, MilPixelFormat::Enum pixelFormat, IWICPalette *pPalette, CWriteProtectedBitmap **ppWriteProtectedBitmap)` · 61 | new 后临时引用、Init 成功才发布并加交付引用，无论成败释放临时引用。 |
| `HRESULT Lock(const WICRect *prcLock, DWORD dwFlags, IWGXBitmapLock **ppILock)` · 104 | DBG 下受保护时仅写锁先取消保护，再交基锁；若失败且已解保护，尝试恢复，源码其余情况走计数自增（不能概括为只在成功递增）。非 DBG 无这一段。 |
| `HRESULT Unlock(CWGXBitmapLock *pBitmapLock)` · 154 | 先交基类，DBG 断言计数正，然后以计数零且未保护作为恢复条件；本组未见自减，恢复 Protect 的返回也未传给 hr。保留片内状态差异，不能 claim 最后一锁必恢复。 |
| `HRESULT Init(UINT width, UINT height, double dpiX, double dpiY, MilPixelFormat::Enum pixelFormat, IWICPalette *pPalette)` · 193 | 拒绝 DontCare、按位深/行宽算布局，indexed 要 palette、非 indexed 不接受；分配按系统页宽对齐并带额外只读守卫页，失败释放。非 DBG 初始化时将像素页改可写；两种配置均不改守卫页。 |
| `HRESULT ProtectBitmap()` · 294；`HRESULT UnprotectBitmap()` · 322 | 分别请求像素页只读/可读写；状态只在 OS 成功后更新，OS 失败传 HRESULT。 |
| `UINT GetBufferSize() const` · F070:66 | 返回逻辑像素字节，不含页填充和守卫页。 |

F070:39 的堆宏按 Q40 六个同构 `new/new[]/delete/delete[]/placement new/placement delete` 签名只计本地实例；COM 继承不重计。**F069 8 定义、F070 7 定义（1 内联+6 宏），合计 15 定义、1 方法类、2 支持片（PCH/标签；声明/宏及 DBG 字段）。**

**Q41-NE01：** `Abi/SoftwareBitmap.cs:307–334` 的写锁调用 VirtualProtect 并有非对齐缓冲候选；未证守卫页、DBG/非 DBG 正常分支、失败恢复、最后一次释放、外部 ABI 一致。静态锁计数差异留待后续验证，不改源码与正式门。
