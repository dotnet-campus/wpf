# M01 E06 方法清单001：cpp七定义

[类型与去重](types-e06.md) · [宏六体](methods-e06-002.md) · [独立签名框](../../checklists/m01-av/methods-e06.md)
Owner M01-F062=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/swmediabuffer.cpp`。SAL及override按原声明/定义保留；无本地条件分支，外部配置Unknown。

| 稳定ID | 完整限定签名 | 定义行 | 状态 |
|---|---|---|---|
| M01-F062-M001 | `CSWMFMediaBuffer::CSWMFMediaBuffer(__in UINT uiID, __in LONG continuity, __in UINT uiWidth, __in UINT uiHeight, __in D3DFORMAT format, __in CD3DDeviceLevel1 *pRenderDevice)` | 27–45 | Reviewed；[独立报告](../../reviews/m01-av/M01-E06-M001.md)全文已回读 |
| M01-F062-M002 | `CSWMFMediaBuffer::~CSWMFMediaBuffer(void)`（__override） | 47–61 | Reviewed；[独立报告](../../reviews/m01-av/M01-E06-M002.md)全文已回读 |
| M01-F062-M003 | `HRESULT CSWMFMediaBuffer::GetBitmapSource(__in bool syncChannel, __in_opt CD3DDeviceLevel1 *pDisplayDevice, __deref_out IWGXBitmapSource **ppIBitmapSource)`（__override） | 75–124 | Reviewed；[独立报告](../../reviews/m01-av/M01-E06-M003.md)全文已回读 |
| M01-F062-M004 | `HRESULT CSWMFMediaBuffer::DoneWithBitmap(void)`（__override） | 136–159 | Reviewed；[独立报告](../../reviews/m01-av/M01-E06-M004.md)1–14全文已回读 |
| M01-F062-M005 | `HRESULT CSWMFMediaBuffer::Init(void)`（__override） | 174–209 | Reviewed；[独立报告](../../reviews/m01-av/M01-E06-M005.md)1–14全文已回读 |
| M01-F062-M006 | `HRESULT CSWMFMediaBuffer::CreateCompositionObjects(void)` | 226–270 | Reviewed；[独立报告](../../reviews/m01-av/M01-E06-M006.md)1–14全文已回读 |
| M01-F062-M007 | `HRESULT CSWMFMediaBuffer::AliasBitmap(__in CClientMemoryBitmap *pClientBitmap, __in bool initializing)` | 281–347 | Reviewed；[独立报告](../../reviews/m01-av/M01-E06-M007.md)1–15全文已回读 |

当前E06 known13/Reviewed7，余6；M01 known713/Reviewed707。本批新增Reviewed4、known0；完整M01分母Unknown，非覆盖率。M004–M007四份独立报告实际写入并分别全文回读后登记；七个N01归[I001](../../issues/m01-av/M01-E06-I001.md) NeedsEvidence、Confirmed0。声明、继承与配置去重见types；候选映射/支持及父验收Unknown或NeedsEvidence未勾，x86/x64/托管NotRun，不推Equivalent/NotImplemented、不修复。Stage3GlobalLocked至全部13模块第二阶段全审完成且另获授权。下一仅[宏六体真实签名清单](methods-e06-002.md)，首项M01-F063-M001 `__allocator inline __bcount(cb) void * __cdecl CSWMFMediaBuffer::operator new(size_t cb)`；未领取、不审不勾。当前调度以[review索引](../../reviews/m01-av/index.md)为准。
