# C01 方法003：M019–M028 PresenterInvoker

[前页](methods-c01-002.md) · [类型/去重](types-c01.md)。ID前缀M01-F010-；定义F010 ClockWrapper.cpp，声明F011 ClockWrapper.h；default，无显式#if分体。每行source=SourceLocated、mapping=NeedsEvidence、x86/x64/托管=NotRun。M019–M028 review=Reviewed（有限静态）、finding=NeedsEvidence；M024–M028既有报告及真实签名框已全文核对，仅完成登记，不新增源码审查。STDMETHODIMP=HRESULT，STDMETHODIMP_(ULONG)=ULONG，宏拼写不重复计数。

候选路径相对WpfGfxShape/Code/WpfGfxShape/Core/Av/：MediaFoundationReaderCallback.cs:9–81、84–175、204–212、250–255与IndependentVideoPlaybackOwner.cs:81–115、305–386、389–431已作必要局部对照，详见报告实际读取范围。CandidateOnly，架构不同；不推同名等价或缺实现。

| methodId | 完整限定签名 | 定义；声明行 | review/证据 |
|---|---|---|---|
| M019 | TimerWrapper::PresenterInvoker::PresenterInvoker(void) | cpp:818–825；h:123–125 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M019-M023.md#m019presenterinvoker构造)已全文回读；I001 M019-N01 |
| M020 | TimerWrapper::PresenterInvoker::~PresenterInvoker(void) | cpp:827–837；h:127–129 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M019-M023.md#m020presenterinvoker析构)已全文回读；I001 M020-N01 |
| M021 | HRESULT TimerWrapper::PresenterInvoker::Init(__in UINT uiID, __in EvrPresenter *pPresenter, __in TimerWrapper *pTimerWrapper, __in InvokeMethod method) | cpp:848–870；h:131–137 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M019-M023.md#m021init)已全文回读；I001 M021-N01 |
| M022 | HRESULT TimerWrapper::PresenterInvoker::QueryInterface(__in REFIID riid, __deref_out void **ppvObject) | cpp:875–912；h:142–145 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M019-M023.md#m022queryinterface)已全文回读；I001 M022-N01 |
| M023 | ULONG TimerWrapper::PresenterInvoker::AddRef(void) | cpp:914–921；h:147–149 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M019-M023.md#m023addref)已全文回读；I001 M023-N01 |
| M024 | ULONG TimerWrapper::PresenterInvoker::Release(void) | cpp:923–930；h:151–153 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M024-M028.md#m024release)已全文回读；I001 M024-N01 |
| M025 | void TimerWrapper::PresenterInvoker::Run(void) | cpp:932–952；h:169–173 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M024-M028.md#m025run)已全文回读；I001 M025-N01 |
| M026 | bool TimerWrapper::PresenterInvoker::IsAnOwner(__in IUnknown *pIUnknown) | cpp:954–962；h:175–179 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M024-M028.md#m026isanowner)已全文回读；I001 M026-N01 |
| M027 | HRESULT TimerWrapper::PresenterInvoker::GetParameters(__out_ecount(1) DWORD *pdwFlags, __out_ecount(1) DWORD *pdwQueue) | cpp:967–975；h:158–161 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M024-M028.md#m027getparameters)已全文回读；I001 M027-N01 |
| M028 | HRESULT TimerWrapper::PresenterInvoker::Invoke(__in IMFAsyncResult *pResult) | cpp:977–997；h:163–165 | Reviewed；mapping/finding=NeedsEvidence；[独立段](../../reviews/m01-av/M01-C01-M024-M028.md#m028invoke)已全文回读；I001 M028-N01 |

[真实框003](../../checklists/m01-av/methods-c01-003.md)五框已勾并全文回读；本页Reviewed10/known10，全组Reviewed28/known28，M01 Reviewed772/known772（本批仅登记既有M024–M028贡献Reviewed+5、known+0，不重复新审），完整M01分母Unknown / MethodInventoryIncomplete。唯一当前汇总及下一项以[review index](../../reviews/m01-av/index.md)为准。

[I001](../../issues/m01-av/M01-C01-I001.md)五项验收待证，Confirmed0；全组28仅唯一显式体，不包括纯声明及继承方法，CandidateOnly不计原分母。支持/配置/映射、C01/M01及全部13模块第二阶段父验收Unknown未勾，不据28体推全媒体clock已审。不推Equivalent/NotImplemented、不推缺实现、不修复；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。本文写后全文回读；无委派、终端脚本、源码修改、运行或artifacts整理。
