# C06 方法库存007：F024宏生成11体

F024=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/EvrPresenter.h；owner均EvrPresenter。当前M001–M004 Reviewed（有限静态），finding=NeedsEvidence，见[批1逐项报告](../../reviews/m01-av/M01-C06-F024-batch1.md)；M005–M008 Reviewed（有限静态），见[批2逐项报告](../../reviews/m01-av/M01-C06-F024-batch2.md)；M009–M011 Reviewed（有限静态），见[批3三独立段报告](../../reviews/m01-av/M01-C06-F024-batch3.md)。既有F023 M001–M083不改号；新增稳定ID使用F024。签名保留STDMETHOD、SAL及宏原参数，限定名为登记规范形式，不冒充预处理输出。

| methodId | 完整签名（限定owner） | 调用位置 | 生成体证据 |
|---|---|---|---|
| M01-F024-M001 | `STDMETHOD(EvrPresenter::GetIdealVideoSize)(__inout_opt SIZE *pszMin, __inout_opt SIZE *pszMax)` | h171–174 | precomp.hpp65；Reviewed：[批1 M001](../../reviews/m01-av/M01-C06-F024-batch1.md#m01-f024-m001-getidealvideosize) |
| M01-F024-M002 | `STDMETHOD(EvrPresenter::RepaintVideo)()` | h202–203 | precomp.hpp65；Reviewed：[批1 M002](../../reviews/m01-av/M01-C06-F024-batch1.md#m01-f024-m002-repaintvideo) |
| M01-F024-M003 | `STDMETHOD(EvrPresenter::GetCurrentImage)(__inout BITMAPINFOHEADER *pBih, __deref_out BYTE **pDib, __out DWORD *pcbDib, __inout_opt LONGLONG *pTimeStamp)` | h205–210 | precomp.hpp65；Reviewed：[批1 M003](../../reviews/m01-av/M01-C06-F024-batch1.md#m01-f024-m003-getcurrentimage) |
| M01-F024-M004 | `STDMETHOD(EvrPresenter::SetBorderColor)(__in COLORREF Clr)` | h212–214 | precomp.hpp65；Reviewed：[批1 M004](../../reviews/m01-av/M01-C06-F024-batch1.md#m01-f024-m004-setbordercolor) |
| M01-F024-M005 | `STDMETHOD(EvrPresenter::GetBorderColor)(__out COLORREF *pClr)` | h216–218 | precomp.hpp65；Reviewed：[批2 M005](../../reviews/m01-av/M01-C06-F024-batch2.md#m01-f024-m005-getbordercolor) |
| M01-F024-M006 | `__allocator inline __bcount(cb) void * __cdecl EvrPresenter::operator new(size_t cb)` | h61 | MemUtils.h230；Reviewed：[批2 M006](../../reviews/m01-av/M01-C06-F024-batch2.md#m01-f024-m006-普通-operator-new) |
| M01-F024-M007 | `__allocator inline __bcount(cb) void * __cdecl EvrPresenter::operator new[](size_t cb)` | h61 | MemUtils.h231；Reviewed：[批2 M007](../../reviews/m01-av/M01-C06-F024-batch2.md#m01-f024-m007-数组-operator-new) |
| M01-F024-M008 | `inline void __cdecl EvrPresenter::operator delete(void *pv)` | h61 | MemUtils.h232；Reviewed：[批2 M008](../../reviews/m01-av/M01-C06-F024-batch2.md#m01-f024-m008-普通-operator-delete) |
| M01-F024-M009 | `inline void __cdecl EvrPresenter::operator delete[](void *pv)` | h61 | MemUtils.h233；Reviewed：[批3 M009](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m009-数组-operator-delete) |
| M01-F024-M010 | `inline __bcount(cb) void * __cdecl EvrPresenter::operator new(size_t cb, __bcount(cb) void *pv)` | h61 | MemUtils.h234；Reviewed：[批3 M010](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m010-placement-operator-new) |
| M01-F024-M011 | `inline void __cdecl EvrPresenter::operator delete(void *pv, void*)` | h61 | MemUtils.h235；Reviewed：[批3 M011](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m011-双参数-operator-delete) |

支持路径：同目录precomp.hpp65：`#define NOTIMPL_METHOD { RIP("METHOD NOT IMPLEMENTED"); RRETURN(E_NOTIMPL); }`，M001–M005每处生成一个完整花括号体，非纯声明。shared/util/UtilLib/MemUtils.h229–235定义DECLARE_METERHEAP_CLEAR；M006–M011各行含完整签名和单行花括号体，pheap=ProcessHeap、mt=Mt(EvrPresenter)。六体依次为`{ return WPFAllocClear((pheap), mt, cb); }`、同式new[]、`{ WPFFree((pheap), pv); }`、同式delete[]、`{ return memset(pv, 0, cb); }`、`{ WPFFree(pheap, pv); }`。仅登记体边界，不评判行为。宏调用点归F024/C06，支持定义来源不重复算另一owner方法。

本页known11 / Reviewed11 / NotReviewed0；M001–M011的[真实签名框007](../../checklists/m01-av/methods-c06-007.md)已勾。动态全局汇总仅见[唯一索引](../../reviews/m01-av/index.md)。完整分母Unknown / MethodInventoryIncomplete；未实际预处理，ABI/实际包含链及配置变体Unknown，不按配置复制键。仅声明6项与8 C07 inline排除见[头对账](c06-header-closure.md)。

当前仅C06串行有限静态审查；候选CandidateOnly / NeedsEvidence。支持读取不另计Reviewed。
- [ ] 本页完整支持/配置验收：Unknown。
- [ ] 支持配置/候选/父验收：Unknown / NeedsEvidence。
- [ ] Stage3GlobalLocked，全部13模块第二阶段全完且另获授权前不解锁、不修复。

x86/x64/托管NotRun；仅有限静态文档，无委派、终端脚本、运行、源码修改、修复或artifacts整理。
