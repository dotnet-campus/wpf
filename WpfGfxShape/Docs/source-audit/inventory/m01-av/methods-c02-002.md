# C02 方法002：M009–M016

[类型/规则](types-c02.md)；[上一页](methods-c02-001.md)；[下一页](methods-c02-003.md)。default；F021 cpp、F022 h。候选A=SystemMediaSource.cs:12–34、B=VideoComposition.cs:9–56，完整路径见001；各行CandidateOnly / NeedsEvidence，不承诺具体替代合同。

| ID（M01-F021-） | 完整签名 | 定义；声明 | candidate / review |
|---|---|---|---|
| M009 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetTimeFormat(__out GUID *pFormat) | cpp203–214；h64–66 | A/B；C Position/槽表局部 / Reviewed（有限静态）；[独立段/N009 NeedsEvidence](../../reviews/m01-av/M01-C02-M007-M011.md#m009--gettimeformat) |
| M010 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::IsUsingTimeFormat(__in const GUID *pFormat) | cpp216–227；h68–70 | A/B；C Position/槽表局部 / Reviewed（有限静态）；[独立段/N010 NeedsEvidence](../../reviews/m01-av/M01-C02-M007-M011.md#m010--isusingtimeformat) |
| M011 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::IsFormatSupported(__in const GUID *pFormat) | cpp229–258；h72–74 | A/B；C Position/槽表局部 / Reviewed（有限静态）；[独立段/N011 NeedsEvidence](../../reviews/m01-av/M01-C02-M007-M011.md#m011--isformatsupported) |
| M012 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::QueryPreferredFormat(__out GUID *pFormat) | cpp260–271；h76–78 | A/B；C槽表局部 / Reviewed（有限静态）；[独立段/N012 NeedsEvidence](../../reviews/m01-av/M01-C02-M012-M016.md#m012--querypreferredformat) |
| M013 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::ConvertTimeFormat(__out LONGLONG *pTarget, __in_opt const GUID *pTargetFormat, __in LONGLONG Source, __in_opt const GUID *pSourceFormat) | cpp273–288；h80–85 | A/B；C Position/ValidateSeek局部 / Reviewed（有限静态）；[独立段/N013 NeedsEvidence](../../reviews/m01-av/M01-C02-M012-M016.md#m013--converttimeformat) |
| M014 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::SetPositions(__in_opt LONGLONG *pCurrent, __in DWORD CurrentFlags, __in_opt LONGLONG *pStop, __in DWORD StopFlags) | cpp290–305；h87–92 | A/B；C Seek/BeginSeek局部 / Reviewed（有限静态）；[独立段/N014 NeedsEvidence](../../reviews/m01-av/M01-C02-M012-M016.md#m014--setpositions) |
| M015 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetPositions(__out_opt LONGLONG *pCurrent, __out_opt LONGLONG *pStop) | cpp308–321；h94–97 | A/B；C Position/槽表局部 / Reviewed（有限静态）；[独立段/N015 NeedsEvidence](../../reviews/m01-av/M01-C02-M012-M016.md#m015--getpositions) |
| M016 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetCurrentPosition(__out LONGLONG *pCurrent) | cpp323–335；h99–101 | A/B；C Position局部 / Reviewed（有限静态）；[独立段/N016 NeedsEvidence](../../reviews/m01-av/M01-C02-M012-M016.md#m016--getcurrentposition) |

known8 / Reviewed8（M009–M016）。C=IndependentMediaIdentity.cs，完整路径见001；前批M009–M011登记沿用、不重复源审。M012–M016报告1–68已分段全文回读，随后实际勾选并全文回读[真实框](../../checklists/m01-av/methods-c02-002.md)1–15；N012–N016均在报告内含证据、缺口、影响及有限后续。支持局部不另计Reviewed；CandidateOnly / NeedsEvidence，Confirmed0。支持/配置/映射及C02/M01/全部13模块父验收Unknown未勾，Stage3GlobalLocked至全部13模块第二阶段结束且另获授权；当前累计仅见[唯一index](../../reviews/m01-av/index.md)。
