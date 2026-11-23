# M01 A07 完整方法 inventory 2/2：头文件宏体

[首页](methods-a07.md) · [类型/支持](types-a07.md) · [签名框续页](../../checklists/m01-av/methods-a07-002.md)。全部类限定CWmpClientSite，owner=F075；宏定义是共享支持，不给外部文件重复分配本组methodId。branch=default（实际构建配置Unknown），source=SourceLocated、mapping/finding=NeedsEvidence、review以行内Reviewed为准，其余NotReviewed；execution=NotRun。

| methodId | 完整签名 | h调用 / 宏定义 |
|---|---|---|
| M01-F075-M001 | ULONG STDMETHODCALLTYPE CWmpClientSite::AddRef(void) | 47 / common/shared/milcom.h:54；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-001-003.md) |
| M01-F075-M002 | ULONG STDMETHODCALLTYPE CWmpClientSite::Release(void) | 47 / common/shared/milcom.h:55；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-001-003.md) |
| M01-F075-M003 | HRESULT STDMETHODCALLTYPE CWmpClientSite::QueryInterface(REFIID riid, void **ppvObject) | 47 / common/shared/milcom.h:56–57；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-001-003.md) |
| M01-F075-M004 | HRESULT STDMETHODCALLTYPE CWmpClientSite::OnShowWindow(BOOL fShow) | 66 / core/av/precomp.hpp:65；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-004-008.md) |
| M01-F075-M005 | HRESULT STDMETHODCALLTYPE CWmpClientSite::RequestNewObjectLayout() | 67 / core/av/precomp.hpp:65；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-004-008.md) |
| M01-F075-M006 | HRESULT STDMETHODCALLTYPE CWmpClientSite::SaveObject() | 68 / core/av/precomp.hpp:65；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-004-008.md) |
| M01-F075-M007 | HRESULT STDMETHODCALLTYPE CWmpClientSite::ShowObject() | 69 / core/av/precomp.hpp:65；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-004-008.md) |
| M01-F075-M008 | inline __allocator __bcount(cb) void * __cdecl CWmpClientSite::operator new(size_t cb) | 36 / shared/util/UtilLib/MemUtils.h:230；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-004-008.md) |
| M01-F075-M009 | inline __allocator __bcount(cb) void * __cdecl CWmpClientSite::operator new[](size_t cb) | 36 / shared/util/UtilLib/MemUtils.h:231；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-009-013.md) |
| M01-F075-M010 | inline void __cdecl CWmpClientSite::operator delete(void *pv) | 36 / shared/util/UtilLib/MemUtils.h:232；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-009-013.md) |
| M01-F075-M011 | inline void __cdecl CWmpClientSite::operator delete[](void *pv) | 36 / shared/util/UtilLib/MemUtils.h:233；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-009-013.md) |
| M01-F075-M012 | inline __bcount(cb) void * __cdecl CWmpClientSite::operator new(size_t cb, __bcount(cb) void *pv) | 36 / shared/util/UtilLib/MemUtils.h:234；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-009-013.md) |
| M01-F075-M013 | inline void __cdecl CWmpClientSite::operator delete(void *pv, void *) | 36 / shared/util/UtilLib/MemUtils.h:235；Reviewed [证据](../../reviews/m01-av/M01-A07-F075-009-013.md) |

DECLARE_COM_BASE三体调用InternalAddRef/InternalRelease/InternalQueryInterface，不能当仅声明。NOTIMPL_METHOD四体均RIP后返回E_NOTIMPL；不意味着候选缺实现。分配六体分别WPFAllocClear、WPFAllocClear、WPFFree、WPFFree、memset并返回pv、WPFFree；ProcessHeap/Mt实际配置仍待证。h无另写显式inline体，宏inline共9体。计数13+13=26，known增26不把外部基类实现算入A07；配置/包含闭包Unknown不勾父门。M009–013五独立证据段已实际写后分段完整回读，再勾五真实签名框并登记本页；本次仅新增5，当前Reviewed246 / known246，A07 26/26。数组new实际分配后清零；普通/数组/placement delete实际经WPFFree释放ProcessHeap，placement new实际memset已有pv的cb字节；均非臆定no-op。mapping/finding NeedsEvidence(I010)，非Equivalent/Passed/Confirmed/NotImplemented，不修复。父支持/配置/包含/候选双向映射/CandidateOnly/验收仍Unknown未勾，完整M01分母Unknown。下一仅queue-a真实组名A08 — F072 Wmp11ClientSite.cpp；F073 Wmp11ClientSite.h，不展开。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。
