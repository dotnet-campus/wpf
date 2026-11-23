# M01 A08 完整签名框 2/2：宏实例

[首页/支持门](methods-a08.md) · [inventory](../../inventory/m01-av/methods-a08-002.md)。F073-M001–M015全部已静态Reviewed（仅已知方法交付，不代表验收），分支default/配置Unknown；定位h=Wmp11ClientSite.h，宏完整定义与去重见inventory。共享体/A07已审不推本类已审。

- [x] M01-F073-M001 `ULONG STDMETHODCALLTYPE Wmp11ClientSite::AddRef(void)` — h:47 / milcom.h:54；[M010独立证据段已全文回读](../../reviews/m01-av/M01-A08-M009-M013.md)。
- [x] M01-F073-M002 `ULONG STDMETHODCALLTYPE Wmp11ClientSite::Release(void)` — h:47 / milcom.h:55；[M011独立证据段已全文回读](../../reviews/m01-av/M01-A08-M009-M013.md)。
- [x] M01-F073-M003 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::QueryInterface(REFIID riid, void **ppvObject)` — h:47 / milcom.h:56–57；[M012独立证据段已全文回读](../../reviews/m01-av/M01-A08-M009-M013.md)。
- [x] M01-F073-M004 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetApplicationName(BSTR *pName)` — h:57 / precomp.hpp:65；[M013独立证据段已全文回读](../../reviews/m01-av/M01-A08-M009-M013.md)。
- [x] M01-F073-M005 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetCustomUIMode(BSTR *pFile)` — h:58 / precomp.hpp:65；[M014独立段已全文回读](../../reviews/m01-av/M01-A08-M014-M018.md)。
- [x] M01-F073-M006 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::OnShowWindow(BOOL fShow)` — h:67 / precomp.hpp:65；[M015独立段已全文回读](../../reviews/m01-av/M01-A08-M014-M018.md)。
- [x] M01-F073-M007 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::RequestNewObjectLayout()` — h:68 / precomp.hpp:65；[M016独立段已全文回读](../../reviews/m01-av/M01-A08-M014-M018.md)。
- [x] M01-F073-M008 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::SaveObject()` — h:69 / precomp.hpp:65；[M017独立段已全文回读](../../reviews/m01-av/M01-A08-M014-M018.md)。
- [x] M01-F073-M009 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::ShowObject()` — h:70 / precomp.hpp:65；[M018独立段已全文回读](../../reviews/m01-av/M01-A08-M014-M018.md)。
- [x] M01-F073-M010 `__allocator inline __bcount(cb) void * __cdecl Wmp11ClientSite::operator new(size_t cb)` — h:37 / MemUtils.h:230。
- [x] M01-F073-M011 `__allocator inline __bcount(cb) void * __cdecl Wmp11ClientSite::operator new[](size_t cb)` — h:37 / MemUtils.h:231。
- [x] M01-F073-M012 `inline void __cdecl Wmp11ClientSite::operator delete(void *pv)` — h:37 / MemUtils.h:232。
- [x] M01-F073-M013 `inline void __cdecl Wmp11ClientSite::operator delete[](void *pv)` — h:37 / MemUtils.h:233。
- [x] M01-F073-M014 `inline __bcount(cb) void * __cdecl Wmp11ClientSite::operator new(size_t cb, __bcount(cb) void *pv)` — h:37 / MemUtils.h:234。
- [x] M01-F073-M015 `inline void __cdecl Wmp11ClientSite::operator delete(void *pv, void *)` — h:37 / MemUtils.h:235。

当前第二批M022–M024：[三独立段已全文回读](../../reviews/m01-av/M01-A08-M022-M024.md)，F073-M013–M015已勾；本页15/15、A08已知24/24、Reviewed270 / known270。placement new真实memset，placement delete真实WPFFree，非no-op；mapping/finding NeedsEvidence。支持/配置/候选闭包/验收Unknown，父项不勾，GlobalStage3Locked直到全部13模块阶段二完成且另获修复授权。

历史第一批M019–M021：[三独立段已全文回读](../../reviews/m01-av/M01-A08-M019-M021.md)，F073-M010–M012已勾；本页12/15、A08 21/24、Reviewed267 / known270，余3未审。支持/配置/候选闭包/验收Unknown，父项不勾，GlobalStage3Locked。

历史前批：本轮仅F073-M005–M009五项新静态排查；M014–M018五独立段写后全文回读，再勾真实框/登记。当前本页9/15、A08 18/24、累计Reviewed264 / known270；余六分配宏未审不勾。宏先RIP再RRETURN(E_NOTIMPL)，不称no-op；候选mapping/finding NeedsEvidence I011，运行NotRun；父组与支持门未勾，GlobalStage3Locked，不修复。下一唯一M019 / F073-M010 operator new(size_t cb)，h:37 / MemUtils.h:230，未审，仅登记入口。
