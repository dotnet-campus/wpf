# C02 完整签名框003

[inventory位置/候选](../../inventory/m01-av/methods-c02-003.md)；[前](methods-c02-002.md)/[后](methods-c02-004.md)。default；候选A=SystemMediaSource.cs、B=VideoComposition.cs、C=IndependentMediaIdentity.cs必要局部，CandidateOnly / NeedsEvidence。勾框仅表示有限静态Reviewed，不表示等价或验收。

- [x] M01-F021-M017 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetStopPosition(__out LONGLONG *pStop)`；cpp337–349/h103–105；Reviewed（有限静态）；[独立段/N017](../../reviews/m01-av/M01-C02-M017-M021.md#m017--getstopposition)。
- [x] M01-F021-M018 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::SetRate(__in double dRate)`；cpp351–363/h107–109；Reviewed（有限静态）；[独立段/N018](../../reviews/m01-av/M01-C02-M017-M021.md#m018--setrate)。
- [x] M01-F021-M019 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetRate(__out double *pdRate)`；cpp365–377/h111–113；Reviewed（有限静态）；[独立段/N019](../../reviews/m01-av/M01-C02-M017-M021.md#m019--getrate)。
- [x] M01-F021-M020 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetDuration(__out LONGLONG *pDuration)`；cpp379–391/h115–117；Reviewed（有限静态）；[独立段/N020](../../reviews/m01-av/M01-C02-M017-M021.md#m020--getduration)。
- [x] M01-F021-M021 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetAvailable(__out_opt LONGLONG *pEarliest, __out_opt LONGLONG *pLatest)`；cpp393–406/h119–122；Reviewed（有限静态）；[独立段/N021](../../reviews/m01-av/M01-C02-M017-M021.md#m021--getavailable)。
- [x] M01-F021-M022 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetPreroll(__out LONGLONG *pllPreroll)`；[独立段/N022](../../reviews/m01-av/M01-C02-M022-M026.md#m022--getpreroll)。
- [x] M01-F021-M023 `CEvrFilterWrapper::CEvrFilterWrapper(__in UINT uiID)`；[独立段/N023](../../reviews/m01-av/M01-C02-M022-M026.md#m023--cevrfilterwrapper)。
- [x] M01-F021-M024 `virtual CEvrFilterWrapper::~CEvrFilterWrapper()`；[独立段/N024](../../reviews/m01-av/M01-C02-M022-M026.md#m024--cevrfilterwrapper)。
- [x] M01-F021-M025 `HRESULT CEvrFilterWrapper::Init(void)`；[独立段/N025](../../reviews/m01-av/M01-C02-M022-M026.md#m025--init)。

M022–M026既有报告1–74已全文实读并核对真实签名；本页四框登记Reviewed（有限静态）。本页Reviewed9/known9；必要支持不另计。累计仅见[唯一index](../../reviews/m01-av/index.md)，余宏不自动计审。

- [ ] N017–N021及既有待证项、支持/配置/映射验收：Unknown / NeedsEvidence，Confirmed0。
- [ ] C02/M01/全部13模块二阶段父验收：Unknown；完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。
