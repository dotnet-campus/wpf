# M01 A08 方法 inventory 2/2：h宏实例体

[首页](methods-a08.md) · [类型/配置边界](types-a08.md) · [签名框](../../checklists/m01-av/methods-a08-002.md)。全部类限定Wmp11ClientSite，owner F073=Wmp11ClientSite.h；branch=default，实际配置Unknown。source=SourceLocated；以下F073-M001–M015全部已静态Reviewed（仅已知方法交付，不代表验收），mapping/finding=NeedsEvidence，execution=NotRun。共享定义路径相对src/Microsoft.DotNet.Wpf/src/WpfGfx/。

| methodId | 完整签名 | h实例 / 共享定义 |
|---|---|---|
| M01-F073-M001 | ULONG STDMETHODCALLTYPE Wmp11ClientSite::AddRef(void) | 47 / common/shared/milcom.h:54；Reviewed：[M010独立段](../../reviews/m01-av/M01-A08-M009-M013.md) |
| M01-F073-M002 | ULONG STDMETHODCALLTYPE Wmp11ClientSite::Release(void) | 47 / common/shared/milcom.h:55；Reviewed：[M011独立段](../../reviews/m01-av/M01-A08-M009-M013.md) |
| M01-F073-M003 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::QueryInterface(REFIID riid, void **ppvObject) | 47 / common/shared/milcom.h:56–57；Reviewed：[M012独立段](../../reviews/m01-av/M01-A08-M009-M013.md) |
| M01-F073-M004 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetApplicationName(BSTR *pName) | 57 / core/av/precomp.hpp:65；Reviewed：[M013独立段](../../reviews/m01-av/M01-A08-M009-M013.md) |
| M01-F073-M005 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetCustomUIMode(BSTR *pFile) | 58 / core/av/precomp.hpp:65；Reviewed：[M014独立段](../../reviews/m01-av/M01-A08-M014-M018.md) |
| M01-F073-M006 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::OnShowWindow(BOOL fShow) | 67 / core/av/precomp.hpp:65；Reviewed：[M015独立段](../../reviews/m01-av/M01-A08-M014-M018.md) |
| M01-F073-M007 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::RequestNewObjectLayout() | 68 / core/av/precomp.hpp:65；Reviewed：[M016独立段](../../reviews/m01-av/M01-A08-M014-M018.md) |
| M01-F073-M008 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::SaveObject() | 69 / core/av/precomp.hpp:65；Reviewed：[M017独立段](../../reviews/m01-av/M01-A08-M014-M018.md) |
| M01-F073-M009 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::ShowObject() | 70 / core/av/precomp.hpp:65；Reviewed：[M018独立段](../../reviews/m01-av/M01-A08-M014-M018.md) |
| M01-F073-M010 | __allocator inline __bcount(cb) void * __cdecl Wmp11ClientSite::operator new(size_t cb) | 37 / shared/util/UtilLib/MemUtils.h:230；Reviewed：[M019独立段](../../reviews/m01-av/M01-A08-M019-M021.md) |
| M01-F073-M011 | __allocator inline __bcount(cb) void * __cdecl Wmp11ClientSite::operator new[](size_t cb) | 37 / shared/util/UtilLib/MemUtils.h:231；Reviewed：[M020独立段](../../reviews/m01-av/M01-A08-M019-M021.md) |
| M01-F073-M012 | inline void __cdecl Wmp11ClientSite::operator delete(void *pv) | 37 / shared/util/UtilLib/MemUtils.h:232；Reviewed：[M021独立段](../../reviews/m01-av/M01-A08-M019-M021.md) |
| M01-F073-M013 | inline void __cdecl Wmp11ClientSite::operator delete[](void *pv) | 37 / shared/util/UtilLib/MemUtils.h:233；Reviewed：[M022独立段](../../reviews/m01-av/M01-A08-M022-M024.md) |
| M01-F073-M014 | inline __bcount(cb) void * __cdecl Wmp11ClientSite::operator new(size_t cb, __bcount(cb) void *pv) | 37 / shared/util/UtilLib/MemUtils.h:234；Reviewed：[M023独立段](../../reviews/m01-av/M01-A08-M022-M024.md) |
| M01-F073-M015 | inline void __cdecl Wmp11ClientSite::operator delete(void *pv, void *) | 37 / shared/util/UtilLib/MemUtils.h:235；Reviewed：[M024独立段](../../reviews/m01-av/M01-A08-M022-M024.md) |

三COM体转发InternalAddRef/InternalRelease/InternalQueryInterface；六NOTIMPL体执行RIP后RRETURN(E_NOTIMPL)，不是仅声明；六分配体分别WPFAllocClear两体、WPFFree两体、memset返回pv、WPFFree。归属本类的宏实例计15，公共实现不重复造本组methodId。未发现另写inline；STDMETHOD生成签名非额外方法。跨配置/SDK/WPP生成闭包尚Unknown，已知24不是完整模块分母。

当前第二批M022–M024三独立段已全文回读后，F073-M013–M015登记Reviewed。本页15/15，A08已知24/24，Reviewed270 / known270；新增3，无重复。数组delete真实释放，placement new清零给定区，placement delete释放pv，均非假no-op。所有权/失败/候选双向闭包待证，mapping/finding NeedsEvidence。配置/支持/验收Unknown，父门不勾，NotRun；GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。

历史第一批M019–M021三独立段写后全文回读，F073-M010–M012各行已登记Reviewed：本页12/15、A08 21/24、Reviewed267 / known270，余3未审。mapping/finding NeedsEvidence，支持/配置/候选闭包/验收Unknown，父项不勾，GlobalStage3Locked。

历史前批：本轮仅逐项排查F073-M005–M009，五个独立short review段写后全文回读，再勾真实框/登记；先RIP再RRETURN(E_NOTIMPL)，参数不读、BSTR输出不写，不当作no-op。候选Core/Av定向搜索无命中，实际核读SystemMediaSource.cs:1–29、IndependentMediaIdentity.cs:899–912及1219–1247完整Query/24槽表；原wmpstateengine.cpp:1515–1536、1629–1644仅证局部宿主安装/释放，不证明五合同替代。五项mapping/finding均NeedsEvidence I011，不因原NOTIMPL或候选无同名判缺实现。新增5不重复计数：本页9/15、A08 18/24、累计Reviewed264 / known270，余六分配宏NotReviewed；父支持/验收Unknown未勾，运行NotRun，GlobalStage3Locked。下一唯一M019 / F073-M010 operator new(size_t cb)，h:37 / shared/util/UtilLib/MemUtils.h:230，未审不勾，仅登记入口、不扩大范围、不修复。
