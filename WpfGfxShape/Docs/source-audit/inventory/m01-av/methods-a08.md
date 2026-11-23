# M01 A08 方法 inventory 1/2：cpp显式定义

[类型/去重](types-a08.md) · [宏体续页](methods-a08-002.md) · [签名框](../../checklists/m01-av/methods-a08.md)。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/；cpp=Wmp11ClientSite.cpp，h=Wmp11ClientSite.h。owner F072；branch=default（实际配置Unknown）。source=SourceLocated；本页初建全部NotReviewed；mapping/finding=NeedsEvidence，execution=NotRun。

| methodId | 完整签名 | cpp / h | review |
|---|---|---|---|
| M01-F072-M001 | Wmp11ClientSite::Wmp11ClientSite(__in UINT uiID) | 20–26 / 80–82 | Reviewed：[报告](../../reviews/m01-av/M01-A08-M001.md) |
| M01-F072-M002 | virtual Wmp11ClientSite::~Wmp11ClientSite() | 35–38 / 84 | Reviewed：[报告](../../reviews/m01-av/M01-A08-M002.md) |
| M01-F072-M003 | static HRESULT Wmp11ClientSite::Create(__in UINT uiID, __deref_out Wmp11ClientSite **ppSetup) | 47–70 / 39–44 | Reviewed：[前序核读证据报告](../../reviews/m01-av/M01-A08-M003.md) |
| M01-F072-M004 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::QueryService(REFGUID guidService, REFIID riid, void **ppv) | 80–84 / 52 | Reviewed：[报告](../../reviews/m01-av/M01-A08-M004.md) |
| M01-F072-M005 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject) | 94–152 / 76（参数名ppv） | Reviewed：[报告](../../reviews/m01-av/M01-A08-M005.md) |
| M01-F072-M006 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetServiceType(__out BSTR *pType) | 154–168 / 60 | Reviewed：[报告](../../reviews/m01-av/M01-A08-M006.md) |
| M01-F072-M007 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetScriptableObject(__out BSTR *pName, __deref_out IDispatch **ppDispatch) | 170–178 / 59 | Reviewed：[报告](../../reviews/m01-av/M01-A08-M007.md) |
| M01-F072-M008 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetContainer(LPOLECONTAINER FAR* ppContainer) | 189–197 / 65 | Reviewed：[报告](../../reviews/m01-av/M01-A08-M008.md) |
| M01-F072-M009 | HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetMoniker(DWORD dwAssign, DWORD dwWhichMoniker, IMoniker **ppmk) | 204–213 / 66 | Reviewed：[M009独立证据段](../../reviews/m01-av/M01-A08-M009-M013.md) |

候选有边界搜索：WpfGfxShape/Code/WpfGfxShape全文检索Wmp11ClientSite无同名命中；Core/Av/IndependentMediaIdentity.cs:132–145构造/Create只作媒体身份分配候选，不证明OLE/WMP client-site合同替代。M002、M003已有独立报告；M003仅落地前序执行子智能体核读证据，本轮无新源码调查。候选必要链MediaExports.cs:11–23→SystemMediaSource.cs:12–29→IndependentMediaIdentity.cs:132–145不证明三宿主接口承接；M004/M005既有报告已回读；M006–M008本轮已实际核读完整原体及候选Core/Av定向搜索、SystemMediaSource.cs:1–29、IndependentMediaIdentity.cs:1–25、899–948、1219–1247，独立报告逐项写后回读再登记。媒体24槽ABI未证明WMP/OLE服务类型、脚本对象或容器合同替代，保持NeedsEvidence而非NotImplemented；M009本轮已核读完整原体及候选必要证据，独立段写后全文回读再登记；候选方法不加入原分母。

当前M019–M024两批3+3六独立段均写后全文回读，再勾续页F073-M010–M015/登记inventory并回读；批后index/I011均同步写后读。Reviewed270 / known270，A08已知24/24，本页9/9、续页15/15。仅静态方法交付，mapping/finding NeedsEvidence，Confirmed0、NotImplemented0；支持/配置/候选闭包/验收Unknown，父门不勾。下一仅名称A09 — F015 DummyPlayer.cpp；F016 DummyPlayer.h，不展开。NotRun；GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。

历史前批：A08已知24（本页9+续页15）；前序Reviewed259 / known270、A08 13/24。本轮仅续页F073-M005–M009，[M014–M018五独立段](../../reviews/m01-av/M01-A08-M014-M018.md)写后全文回读再勾真实框/登记，新增5不重复计数。当前Reviewed264 / known270、A08 18/24，本页9/9，续页9/15，余六分配宏NotReviewed。五项完整NOTIMPL体先RIP再RRETURN(E_NOTIMPL)，不写BSTR输出，不推no-op；局部宿主安装/释放与候选媒体Query/24槽表不证明合同替代。I011及review索引同步；完整模块方法分母仍Unknown。下一唯一M019 / M01-F073-M010 `__allocator inline __bcount(cb) void * __cdecl Wmp11ClientSite::operator new(size_t cb)`，h:37 / shared/util/UtilLib/MemUtils.h:230，未审不勾、仅登记入口。关联I011仍NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented。配置、支持、双向映射未知阻止父门；不修复、不等价假定，运行NotRun，GlobalStage3Locked直到全部13模块阶段二完成并另获修复授权。
