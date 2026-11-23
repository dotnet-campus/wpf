# C06 签名框007：宏生成11体

owner=EvrPresenter；F024=EvrPresenter.h。[库存及来源](../../inventory/m01-av/methods-c06-007.md)、[头对账](../../inventory/m01-av/c06-header-closure.md)、[唯一索引](../../reviews/m01-av/index.md)。限定签名为登记形式，非实际ABI预处理输出。

- [x] M01-F024-M001 `STDMETHOD(EvrPresenter::GetIdealVideoSize)(__inout_opt SIZE *pszMin, __inout_opt SIZE *pszMax)`；h171–174，precomp.hpp65体；Reviewed：[批1 M001](../../reviews/m01-av/M01-C06-F024-batch1.md#m01-f024-m001-getidealvideosize)。
- [x] M01-F024-M002 `STDMETHOD(EvrPresenter::RepaintVideo)()`；h202–203，precomp.hpp65体；Reviewed：[批1 M002](../../reviews/m01-av/M01-C06-F024-batch1.md#m01-f024-m002-repaintvideo)。
- [x] M01-F024-M003 `STDMETHOD(EvrPresenter::GetCurrentImage)(__inout BITMAPINFOHEADER *pBih, __deref_out BYTE **pDib, __out DWORD *pcbDib, __inout_opt LONGLONG *pTimeStamp)`；h205–210，precomp.hpp65体；Reviewed：[批1 M003](../../reviews/m01-av/M01-C06-F024-batch1.md#m01-f024-m003-getcurrentimage)。
- [x] M01-F024-M004 `STDMETHOD(EvrPresenter::SetBorderColor)(__in COLORREF Clr)`；h212–214，precomp.hpp65体；Reviewed：[批1 M004](../../reviews/m01-av/M01-C06-F024-batch1.md#m01-f024-m004-setbordercolor)。
- [x] M01-F024-M005 `STDMETHOD(EvrPresenter::GetBorderColor)(__out COLORREF *pClr)`；h216–218，precomp.hpp65体；Reviewed：[批2 M005](../../reviews/m01-av/M01-C06-F024-batch2.md#m01-f024-m005-getbordercolor)。
- [x] M01-F024-M006 `__allocator inline __bcount(cb) void * __cdecl EvrPresenter::operator new(size_t cb)`；h61，MemUtils.h230体；Reviewed：[批2 M006](../../reviews/m01-av/M01-C06-F024-batch2.md#m01-f024-m006-普通-operator-new)。
- [x] M01-F024-M007 `__allocator inline __bcount(cb) void * __cdecl EvrPresenter::operator new[](size_t cb)`；h61，MemUtils.h231体；Reviewed：[批2 M007](../../reviews/m01-av/M01-C06-F024-batch2.md#m01-f024-m007-数组-operator-new)。
- [x] M01-F024-M008 `inline void __cdecl EvrPresenter::operator delete(void *pv)`；h61，MemUtils.h232体；Reviewed：[批2 M008](../../reviews/m01-av/M01-C06-F024-batch2.md#m01-f024-m008-普通-operator-delete)。
- [x] M01-F024-M009 `inline void __cdecl EvrPresenter::operator delete[](void *pv)`；h61，MemUtils.h233体；Reviewed：[批3 M009](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m009-数组-operator-delete)。
- [x] M01-F024-M010 `inline __bcount(cb) void * __cdecl EvrPresenter::operator new(size_t cb, __bcount(cb) void *pv)`；h61，MemUtils.h234体；Reviewed：[批3 M010](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m010-placement-operator-new)。
- [x] M01-F024-M011 `inline void __cdecl EvrPresenter::operator delete(void *pv, void*)`；h61，MemUtils.h235体；Reviewed：[批3 M011](../../reviews/m01-av/M01-C06-F024-batch3.md#m01-f024-m011-双参数-operator-delete)。

本页known11 / Reviewed11 / NotReviewed0；全局动态汇总仅见唯一索引。支持读取不另计Reviewed；完整M01分母Unknown / MethodInventoryIncomplete。
- [ ] 支持/配置/COM/宏闭包：Unknown。
- [ ] 候选逐方法映射及问题验收：CandidateOnly / NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked，全部13模块第二阶段全完且另获授权前不解锁、不修复。

x86/x64/托管NotRun；仅串行静态文档，无委派、终端脚本、运行、源码修改或artifacts整理。
