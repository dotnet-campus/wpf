# C03 方法清单004：M044–M057，头文件14体

F027=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/fakepp.h`；配置键DBG!=0。接[003](methods-c03-003.md)，总目录[types-c03](types-c03.md)。五个手写inline、三个COM宏体及六个allocation宏体均已逐体有限静态审查；全项SourceLocated，枚举不是行为审查。

| C03键 / 唯一methodId | 完整限定签名 | 完整体位置 / 宏调用点 | review / report |
|---|---|---|---|
| M044 / M01-F027-M001 | `BOOL STDMETHODCALLTYPE CFakePP::CanUseBackBuffer()` | h82，类内inline | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M044.md) |
| M045 / M01-F027-M002 | `void CFakePP::SetFrameDuration(DWORD dwFrameDuration)` | h189，类内inline | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M045.md) |
| M046 / M01-F027-M003 | `void CFakePP::SetFrames(UINT uiFrames)` | h190，类内inline | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M046.md) |
| M047 / M01-F027-M004 | `void CFakePP::SetVideoWidth(UINT uiVideoWidth)` | h191，类内inline | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M047.md) |
| M048 / M01-F027-M005 | `void CFakePP::SetVideoHeight(UINT uiVideoHeight)` | h192，类内inline | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M048.md) |
| M049 / M01-F027-M006 | `ULONG STDMETHODCALLTYPE CFakePP::AddRef(void)` | milcom.h54 / h49 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M049.md) |
| M050 / M01-F027-M007 | `ULONG STDMETHODCALLTYPE CFakePP::Release(void)` | milcom.h55 / h49 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M050.md) |
| M051 / M01-F027-M008 | `HRESULT STDMETHODCALLTYPE CFakePP::QueryInterface(REFIID riid, void **ppvObject)` | milcom.h56–57 / h49 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M051.md) |
| M052 / M01-F027-M009 | `__allocator inline __bcount(cb) void * __cdecl CFakePP::operator new(size_t cb)` | MemUtils.h230 / h37 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M052.md) |
| M053 / M01-F027-M010 | `__allocator inline __bcount(cb) void * __cdecl CFakePP::operator new[](size_t cb)` | MemUtils.h231 / h37 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M053.md) |
| M054 / M01-F027-M011 | `inline void __cdecl CFakePP::operator delete(void *pv)` | MemUtils.h232 / h37 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M054.md) |
| M055 / M01-F027-M012 | `inline void __cdecl CFakePP::operator delete[](void *pv)` | MemUtils.h233 / h37 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M055.md) |
| M056 / M01-F027-M013 | `inline __bcount(cb) void * __cdecl CFakePP::operator new(size_t cb, __bcount(cb) void *pv)` | MemUtils.h234 / h37 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M056.md) |
| M057 / M01-F027-M014 | `inline void __cdecl CFakePP::operator delete(void *pv, void *)` | MemUtils.h235 / h37 | Reviewed（有限静态） / [报告](../../reviews/m01-av/M01-C03-M057.md) |

真实宏定义（COM三体已有限静态审查；allocation六体均已有限静态审查）：`src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/milcom.h`:53–57的DECLARE_COM_BASE三体；`src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.h`:229–235的DECLARE_METERHEAP_CLEAR六体，实参ProcessHeap、Mt(CFakePP)。分配操作符隐式static；类内定义隐式inline，不新增重载。宏共享定义只作支持，按本调用点归属F027，不另增分母。

候选粗入口A=`WpfGfxShape/Code/WpfGfxShape/Core/Av/VideoComposition.cs`，B=同目录`IndependentVideoPlaybackOwner.cs`。全14项CandidateOnly / NeedsEvidence；五inline必要局部比较见各报告，不证明逐方法映射闭包。M049–M051三份独立短报告实际写入并各全文回读后登记，含COM基类实现及candidate有限证据。M052–M054独立短报告亦各实际写入并全文回读后登记。M055–M057三份独立短报告亦已各实际写入并立即全文回读后登记及勾真实方法框；delete[]释放、CLEAR placement new清零、placement delete释放的实例语义与candidate有限局部见各报告。本页Reviewed14/known14、NotReviewed0；C03 Reviewed57/known57，M01 Reviewed860/known860，known不变，支持读取不增计。真实方法框见[004](../../checklists/m01-av/methods-c03-004.md)。

- [ ] 宏展开配置、实际包含链及必要支持闭包：Unknown / NeedsEvidence。
- [ ] 仅声明支持、候选映射及C03/M01/全部13模块第二阶段父验收：Unknown。

C03本地57体有限静态登记收尾，非支持/映射闭包或父验收通过；下一真实queue组仅读组名，不领取、不展开。

完整M01分母Unknown / MethodInventoryIncomplete；known不是覆盖率。x86/x64/托管NotRun；revision/hash Unknown。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权；不修复、不推Equivalent/NotImplemented，不修改源码或整理artifacts。
