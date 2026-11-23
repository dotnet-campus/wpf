# M01 A07 完整方法 inventory 1/2

[类型/支持](types-a07.md) · [续页](methods-a07-002.md) · [签名框](../../checklists/m01-av/methods-a07.md)。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/。以下13行为WmpClientSite.cpp全部定义，声明来自WmpClientSite.h；h中的重复声明不计。所有branch=default、source=SourceLocated、mapping=NeedsEvidence、finding=NeedsEvidence、execution=NotRun。Reviewed仅在独立报告写后完整回读才置位，不是Equivalent。

| methodId | 完整签名 | cpp定义 / h声明 | review |
|---|---|---|---|
| M01-F074-M001 | CWmpClientSite::CWmpClientSite(__in UINT uiID, __in CWmpStateEngine *pPlayerState) | 21–34 / 79–82 | Reviewed |
| M01-F074-M002 | virtual CWmpClientSite::~CWmpClientSite() | 43–53 / 84 | Reviewed |
| M01-F074-M003 | static HRESULT CWmpClientSite::Create(__in UINT uiID, __deref_out CWmpClientSite **ppSetup, __in CWmpStateEngine *pPlayerState) | 62–85 / 38–44 | Reviewed |
| M01-F074-M004 | HRESULT STDMETHODCALLTYPE CWmpClientSite::QueryService(REFGUID guidService, REFIID riid, void **ppv) | 95–99 / 52 | Reviewed |
| M01-F074-M005 | HRESULT STDMETHODCALLTYPE CWmpClientSite::GetGraphCreationFlags(DWORD *pdwFlags) | 109–114 / 57 | Reviewed |
| M01-F074-M006 | HRESULT STDMETHODCALLTYPE CWmpClientSite::GraphCreationPostRender(IUnknown *pShouldBeAFilterGraph) | 123–177 / 58 | Reviewed |
| M01-F074-M007 | HRESULT STDMETHODCALLTYPE CWmpClientSite::GraphCreationPreRender(IUnknown *pShouldBeAFilterGraph, IUnknown *pReserved) | 187–231 / 59 | Reviewed |
| M01-F074-M008 | HRESULT CWmpClientSite::HasMedia(IFilterGraph *pGraph, bool *pfAudio, bool *pfVideo) | 233–272 / 86 | Reviewed |
| M01-F074-M009 | HRESULT CWmpClientSite::FilterHasMedia(IBaseFilter *pFilter, bool *pfAudio, bool *pfVideo) | 274–322 / 87 | Reviewed |
| M01-F074-M010 | HRESULT CWmpClientSite::PinHasMedia(IPin *pPin, bool *pfAudio, bool *pfVideo) | 324–368 / 88 | Reviewed |
| M01-F074-M011 | HRESULT STDMETHODCALLTYPE CWmpClientSite::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject) | 379–441 / 75 | Reviewed |
| M01-F074-M012 | HRESULT STDMETHODCALLTYPE CWmpClientSite::GetContainer(LPOLECONTAINER FAR *ppContainer) | 452–460 / 64 | Reviewed |
| M01-F074-M013 | HRESULT STDMETHODCALLTYPE CWmpClientSite::GetMoniker(DWORD dwAssign, DWORD dwWhichMoniker, IMoniker **ppmk) | 467–476 / 65 | Reviewed |

h:58–59的参数名pFilterGraph与定义pShouldBeAFilterGraph、h:75 ppv与定义ppvObject按类型/位置去重，不新增重载。完整签名的static/virtual由声明补足；STDMETHODIMP按HRESULT STDMETHODCALLTYPE记，实际SDK ABI仍待证。新增known26（本页13+续页13），模块known246，完整模块分母Unknown。未审方法不因完整文件读取而变Reviewed。

当前收尾：[续页](methods-a07-002.md)最后M009–013的[五独立证据段](../../reviews/m01-av/M01-A07-F075-009-013.md)实际写后分段完整回读，再勾真实签名框及登记inventory，并全文回读两页。当前Reviewed246 / known246，A07 26/26；本次新增5，不重复计外部支持。mapping/finding NeedsEvidence(I010)，非Equivalent/Passed/Confirmed/NotImplemented，不修复。父支持/配置/包含/候选双向映射/CandidateOnly/验收仍Unknown未勾，完整M01分母Unknown。下一仅queue-a组名A08 — F072 Wmp11ClientSite.cpp；F073 Wmp11ClientSite.h，不展开。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。

以下F074历史收尾不覆盖当前累计：M004–005及M006既有报告已完整回读并先补登记Reviewed226；[M007–008两个独立段](../../reviews/m01-av/M01-A07-M007-008.md)已写后完整回读，再置本页两行Reviewed及勾真实方法框。M009–011既有报告已完整回读，三真实框及三行Reviewed已核对，索引旧228补登记至231；M012报告已完整回读，实际框已补勾并回读，本页M012 Reviewed已核对。随后仅新审M013 GetMoniker，独立段写后完整回读才勾实际框并置本行Reviewed。当前Reviewed233 / known246，A07 13/26，其余13宏体未审；mapping/finding NeedsEvidence I010，非Equivalent。下一仅从续页清单取真实签名：M01-F075-M001 `ULONG STDMETHODCALLTYPE CWmpClientSite::AddRef(void)`，h:47 / common/shared/milcom.h:54，default；NotReviewed，本批不展开；支持读取不等于已审。不勾父门，Stage3 GlobalLocked直到全部13模块第二阶段结束且另获修复授权。
