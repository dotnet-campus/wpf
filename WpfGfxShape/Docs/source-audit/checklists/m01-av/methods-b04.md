# B04 完整签名框与支持台账

[原queue-b](../../plans/m01-av/queue-b.md) · [类型](../../inventory/m01-av/types-b04.md) · [方法1/2](../../inventory/m01-av/methods-b04.md) · [方法2/2](../../inventory/m01-av/methods-b04-002.md)
以下M001–M016均为M01-F067-前缀，F068声明去重；勾只代表静态交付，不代表等价。

- [x] M001 `static HRESULT UpdateState::Create(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine, __in UpdateState **ppUpdateState)`
- [x] M002 `void UpdateState::OpenHelper(__in LPCWSTR pwszURL)`
- [x] M003 `void UpdateState::SetRateHelper(__in double dRate)`
- [x] M004 `void UpdateState::SetTargetActionState(__in ActionState::Enum targetActionState)`
- [x] M005 `void UpdateState::SetTargetVolume(__in long targetVolume)`
- [x] M006 `void UpdateState::SetTargetBalance(__in long targetBalance)`
- [x] M007 `void UpdateState::SetTargetSeekTo(__in double targetSeekTo)`
- [x] M008 `void UpdateState::SetTargetIsScrubbingEnabled(__in bool isScrubbingEnabled)`
- [x] M009 `void UpdateState::UpdateTransients(void)`
- [x] M010 `void UpdateState::Close(void)`
- [x] M011 `HRESULT UpdateState::UpdateTransientsSync(__in DWORD timeOutInMilliseconds, __out bool *pDidTimeOut)`
- [x] M012 `STDMETHODIMP UpdateState::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`（h为STDMETHOD声明）
- [x] M013 `__override void UpdateState::Run(void)`
- [x] M014 `HRESULT UpdateState::Init(void)`
- [x] M015 `UpdateState::UpdateState(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine)`
- [x] M016 `UpdateState::~UpdateState(void)`

当前[M014–M016三方法独立段报告](../../reviews/m01-av/M01-B04-M014-M016.md)已实际写入并全文回读后勾上述三框：Reviewed393 / known393，B04 16/16（显式方法已知，不代表父组完成）；mapping/finding=NeedsEvidence，I015补证，非Equivalent/Passed。父支持/闭包Unknown均不勾，NotRun；全部13模块第二阶段完成且另获授权前Stage3GlobalLocked，不修复。下列旧进度为历史快照。

## 父支持门（均不随方法勾选）

- [ ] M01-S2-B04 全组完成：全部16方法review及以下支持/验收闭包。
- [ ] DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR及基类/COM/heap宏可执行成员展开去重；MtExtern/Mt处置。
- [ ] precomp.hpp/UpdateState.tmh/WPP、SDK ABI、实际配置、实例可达性与支持定义核实；当前Unknown。
- [ ] C0精确映射和CandidateOnly双向闭包；当前NeedsEvidence。
- [ ] 问题/待证验收及inventory/queue/review双向对账；当前未完成。

当前[M013独立报告](../../reviews/m01-av/M01-B04-M013.md)已创建并全文回读，真实M013签名框已核对：Reviewed390 / known393，B04 13/16；M014–M016共3项NotReviewed。RelatedCandidate，mapping/finding=NeedsEvidence，I015补证；支持及父门Unknown不勾，NotRun，Stage3GlobalLocked。下一仅仅读真实签名`HRESULT UpdateState::Init(void)`，M014不展开。

历史[M012独立报告](../../reviews/m01-av/M01-B04-M012.md)全文已读并核对真实签名框，Reviewed389 / known393，B04 12/16；M013–M016共4项NotReviewed。NeedsEvidence，父Unknown不勾、NotRun、Stage3GlobalLocked；下一仅M013独立复杂审查。以下历史快照。

既有M001–M010登记保持；[M011独立报告](../../reviews/m01-av/M01-B04-M011.md)实际写入并全文回读、核对真实签名后，仅新增M011一框：Reviewed11/16、累计Reviewed388 / known393；M012–M016共5项NotReviewed。SourceLocated / Reviewed / RelatedCandidate，mapping/finding=NeedsEvidence，见[I015](../../issues/m01-av/M01-AV-I015.md)；非Equivalent/Passed，Confirmed0、NotImplemented0，支持不重计。下一M012签名见上，不开展独立审查；复杂M013留独批。父支持/验收Unknown，父门不勾；x86/x64/托管NotRun。全部13模块阶段二全审完且另获授权前Stage3GlobalLocked；禁止修复/源码/expected变更、委派、终端脚本运行或artifacts整理。
