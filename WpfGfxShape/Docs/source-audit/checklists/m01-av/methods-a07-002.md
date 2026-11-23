# M01 A07 精确签名框 2/2

[首页](methods-a07.md) · [宏体inventory](../../inventory/m01-av/methods-a07-002.md)。每项SourceLocated / mapping NeedsEvidence / finding NeedsEvidence / NotRun，default；已勾项Reviewed，未勾项NotReviewed。不因宏定义读取而勾框；实际实例配置Unknown，父支持门保留。

- [x] M01-F075-M001 `ULONG STDMETHODCALLTYPE CWmpClientSite::AddRef(void)`
- [x] M01-F075-M002 `ULONG STDMETHODCALLTYPE CWmpClientSite::Release(void)`
- [x] M01-F075-M003 `HRESULT STDMETHODCALLTYPE CWmpClientSite::QueryInterface(REFIID riid, void **ppvObject)`
- [x] M01-F075-M004 `HRESULT STDMETHODCALLTYPE CWmpClientSite::OnShowWindow(BOOL fShow)`
- [x] M01-F075-M005 `HRESULT STDMETHODCALLTYPE CWmpClientSite::RequestNewObjectLayout()`
- [x] M01-F075-M006 `HRESULT STDMETHODCALLTYPE CWmpClientSite::SaveObject()`
- [x] M01-F075-M007 `HRESULT STDMETHODCALLTYPE CWmpClientSite::ShowObject()`
- [x] M01-F075-M008 `inline __allocator __bcount(cb) void * __cdecl CWmpClientSite::operator new(size_t cb)`

以上M004–008的[五独立证据段](../../reviews/m01-av/M01-A07-F075-004-008.md)已先写后完整回读，再勾本页；仅静态Reviewed，不勾父门。

- [x] M01-F075-M009 `inline __allocator __bcount(cb) void * __cdecl CWmpClientSite::operator new[](size_t cb)`
- [x] M01-F075-M010 `inline void __cdecl CWmpClientSite::operator delete(void *pv)`
- [x] M01-F075-M011 `inline void __cdecl CWmpClientSite::operator delete[](void *pv)`
- [x] M01-F075-M012 `inline __bcount(cb) void * __cdecl CWmpClientSite::operator new(size_t cb, __bcount(cb) void *pv)`
- [x] M01-F075-M013 `inline void __cdecl CWmpClientSite::operator delete(void *pv, void *)`

M009–013的[五独立证据段](../../reviews/m01-av/M01-A07-F075-009-013.md)已实际写后分段完整回读，再勾以上五框。Reviewed246 / known246，A07 26/26；仅静态Reviewed，mapping/finding NeedsEvidence(I010)，不等价、不Confirmed、不修复。父支持/配置/包含/双向映射/CandidateOnly/验收门未勾；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。下一仅queue-a组名A08 — F072 Wmp11ClientSite.cpp；F073 Wmp11ClientSite.h，不展开。
