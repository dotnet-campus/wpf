# C02 完整签名框002

[inventory位置/候选](../../inventory/m01-av/methods-c02-002.md)；[前](methods-c02-001.md)/[后](methods-c02-003.md)。default；候选SystemMediaSource.cs / VideoComposition.cs / IndependentMediaIdentity.cs，CandidateOnly / NeedsEvidence；实际必要局部见报告。前批M009–M011登记沿用，不重复源审；M012–M016报告1–68已分段全文回读后登记。框仅有限静态Reviewed，不是验收。

- [x] M01-F021-M009 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetTimeFormat(__out GUID *pFormat)`；cpp203–214/h64–66；Reviewed（有限静态）；[独立段及N009](../../reviews/m01-av/M01-C02-M007-M011.md#m009--gettimeformat)。
- [x] M01-F021-M010 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::IsUsingTimeFormat(__in const GUID *pFormat)`；cpp216–227/h68–70；Reviewed（有限静态）；[独立段及N010](../../reviews/m01-av/M01-C02-M007-M011.md#m010--isusingtimeformat)。
- [x] M01-F021-M011 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::IsFormatSupported(__in const GUID *pFormat)`；cpp229–258/h72–74；Reviewed（有限静态）；[独立段及N011](../../reviews/m01-av/M01-C02-M007-M011.md#m011--isformatsupported)。
- [x] M01-F021-M012 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::QueryPreferredFormat(__out GUID *pFormat)`；cpp260–271/h76–78；Reviewed（有限静态）；[独立段及N012](../../reviews/m01-av/M01-C02-M012-M016.md#m012--querypreferredformat)。
- [x] M01-F021-M013 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::ConvertTimeFormat(__out LONGLONG *pTarget, __in_opt const GUID *pTargetFormat, __in LONGLONG Source, __in_opt const GUID *pSourceFormat)`；cpp273–288/h80–85；Reviewed（有限静态）；[独立段及N013](../../reviews/m01-av/M01-C02-M012-M016.md#m013--converttimeformat)。
- [x] M01-F021-M014 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::SetPositions(__in_opt LONGLONG *pCurrent, __in DWORD CurrentFlags, __in_opt LONGLONG *pStop, __in DWORD StopFlags)`；cpp290–305/h87–92；Reviewed（有限静态）；[独立段及N014](../../reviews/m01-av/M01-C02-M012-M016.md#m014--setpositions)。
- [x] M01-F021-M015 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetPositions(__out_opt LONGLONG *pCurrent, __out_opt LONGLONG *pStop)`；cpp308–321/h94–97；Reviewed（有限静态）；[独立段及N015](../../reviews/m01-av/M01-C02-M012-M016.md#m015--getpositions)。
- [x] M01-F021-M016 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetCurrentPosition(__out LONGLONG *pCurrent)`；cpp323–335/h99–101；Reviewed（有限静态）；[独立段及N016](../../reviews/m01-av/M01-C02-M012-M016.md#m016--getcurrentposition)。

- [ ] N012–N016及既有待证项、支持/配置/映射验收：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块第二阶段父验收：Unknown；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。
