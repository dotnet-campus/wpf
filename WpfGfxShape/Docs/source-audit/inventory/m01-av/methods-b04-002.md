# B04 方法2/2：同步、执行与生命期

[上页及状态真源](methods-b04.md) · [类型/宏配置](types-b04.md) · [签名框](../../checklists/m01-av/methods-b04.md)
定义F067 UpdateState.cpp / 声明F068 UpdateState.h。source全部SourceLocated；候选C0同类型页，每项精确映射NeedsEvidence。仅枚举，不以读取清单计Reviewed。

| methodId（M01-F067-） | 完整签名 | cpp定义 / h声明 | review |
|---|---|---|---|
| M009 | void UpdateState::UpdateTransients(void) | 175–186 / 66–69 | [Reviewed](../../reviews/m01-av/M01-B04-M006-M009.md#m009--m01-f067-m009) |
| M010 | void UpdateState::Close(void) | 188–216 / 71–74 | [Reviewed](../../reviews/m01-av/M01-B04-M010.md) |
| M011 | HRESULT UpdateState::UpdateTransientsSync(__in DWORD timeOutInMilliseconds, __out bool *pDidTimeOut) | 218–289 / 76–80 | [Reviewed](../../reviews/m01-av/M01-B04-M011.md) |
| M012 | STDMETHODIMP UpdateState::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject) | 296–304 / 86–89 STDMETHOD(HrFindInterface) | [Reviewed](../../reviews/m01-av/M01-B04-M012.md) |
| M013 | __override void UpdateState::Run(void) | 311–452 / 94–98 | [Reviewed](../../reviews/m01-av/M01-B04-M013.md) |
| M014 | HRESULT UpdateState::Init(void) | 454–480 / 110–113 | [Reviewed](../../reviews/m01-av/M01-B04-M014-M016.md#m014--m01-f067-m014) |
| M015 | UpdateState::UpdateState(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine) | 482–503 / 101–104 | [Reviewed](../../reviews/m01-av/M01-B04-M014-M016.md#m015--m01-f067-m015) |
| M016 | UpdateState::~UpdateState(void) | 505–525 / 106–108 | [Reviewed](../../reviews/m01-av/M01-B04-M014-M016.md#m016--m01-f067-m016) |

当前M014–M016三方法独立段报告已实际写入并全文回读，真实签名框已勾并回读后登记：Reviewed393 / known393，B04 16/16显式方法已知，无剩余NotReviewed显式项；known393不是完整M01分母。SourceLocated / Reviewed / RelatedCandidate，mapping/finding=NeedsEvidence，I015补证；非Equivalent/Passed，Confirmed0、NotImplemented0。父支持/宏/配置/ABI/实例/CandidateOnly双向闭包/验收Unknown，父组不勾。x86/x64/托管NotRun；全部13模块第二阶段完成且另获授权前Stage3GlobalLocked，不修复。下一queue组仅名字读取返回，不展开。

历史M013报告全文及真实已勾签名框已回读并登记：Reviewed390 / known393，B04 13/16；M014–M016共3项NotReviewed。RelatedCandidate，mapping/finding=NeedsEvidence，I015补证；支持及父门Unknown不勾，NotRun，Stage3GlobalLocked。下一M014仅仅读真实签名`HRESULT UpdateState::Init(void)`，不展开原体。

历史M012报告全文及真实签名框已读并登记：Reviewed389 / known393，B04 12/16；M013–M016共4项NotReviewed。NeedsEvidence，父不勾，NotRun，Stage3GlobalLocked；下一仅M013。以下历史快照。

历史M011报告全文及真实框已回读并补登记：[M011](../../reviews/m01-av/M01-B04-M011.md) Reviewed，累计Reviewed388 / known393，B04 11/16；M012–M016共5项NotReviewed。NeedsEvidence，父不勾，NotRun，Stage3GlobalLocked。以下旧摘要为历史快照。

M006–M010既有报告全文实读并核对清单签名后，仅同步五项登记；B04 Reviewed10/16，累计Reviewed387 / known393，状态摘要见上页，待证关联[I015](../../issues/m01-av/M01-AV-I015.md)。M011–M016保持NotReviewed；下一M011完整签名保留于表，不开展审查，M011/M013后续分别独占。构造/Init/析构及Run等必要支持不重计。宏/ABI/支持/CandidateOnly/配置/实例/验收仍Unknown，父不勾；x86/x64/托管NotRun，Stage3GlobalLocked，全部13模块第二阶段完成且另获授权前不修复。
