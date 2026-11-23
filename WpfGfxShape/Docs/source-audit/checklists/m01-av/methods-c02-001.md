# C02 完整签名框001

[完整inventory与逐行定义/声明](../../inventory/m01-av/methods-c02-001.md)；[下一页](methods-c02-002.md)。default；候选A=SystemMediaSource.cs，B=VideoComposition.cs；五方法直接COM候选及实际读取范围见[报告](../../reviews/m01-av/M01-C02-M002-M006.md)。均CandidateOnly / NeedsEvidence。框只表示有限静态Reviewed，不表示等价或验收。

- [x] M01-F021-M001 `static HRESULT CEvrFilterWrapper::Create(__in UINT id, __deref_out CEvrFilterWrapper **ppCEvrFilterWrapper)`；cpp35–65/h30–35；A / Reviewed（有限静态）；[报告及N01–N03待证](../../reviews/m01-av/M01-C02-M001.md)。
- [x] M01-F021-M002 `void CEvrFilterWrapper::SwitchToInnerIMediaSeeking(void)`；cpp68–76/h37–40；Reviewed（有限静态）；[独立段及N002](../../reviews/m01-av/M01-C02-M002-M006.md#m002--switchtoinnerimediaseeking)。
- [x] M01-F021-M003 `ULONG STDMETHODCALLTYPE CEvrFilterWrapper::AddRef(void)`；cpp83–90/h45；Reviewed（有限静态）；[独立段及N003](../../reviews/m01-av/M01-C02-M002-M006.md#m003--addref)。
- [x] M01-F021-M004 `ULONG STDMETHODCALLTYPE CEvrFilterWrapper::Release(void)`；cpp92–111/h46；Reviewed（有限静态）；[独立段及N004](../../reviews/m01-av/M01-C02-M002-M006.md#m004--release)。
- [x] M01-F021-M005 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::QueryInterface(__in REFIID riid, __deref_out void **ppvObject)`；cpp113–143/h47；Reviewed（有限静态）；[独立段及N005](../../reviews/m01-av/M01-C02-M002-M006.md#m005--queryinterface)。
- [x] M01-F021-M006 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetCapabilities(__out DWORD *pCapabilities)`；cpp149–175/h52–54；Reviewed（有限静态）；[独立段及N006](../../reviews/m01-av/M01-C02-M002-M006.md#m006--getcapabilities)。
- [x] M01-F021-M007 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::CheckCapabilities(__in DWORD *pCapabilities)`；cpp177–188/h56–58；Reviewed（有限静态）；[独立段及N007](../../reviews/m01-av/M01-C02-M007-M011.md#m007--checkcapabilities)。
- [x] M01-F021-M008 `HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::SetTimeFormat(__in const GUID *pFormat)`；cpp190–201/h60–62；Reviewed（有限静态）；[独立段及N008](../../reviews/m01-av/M01-C02-M007-M011.md#m008--settimeformat)。

前轮五段报告1–64及本轮M007–M011报告1–69均分段全文回读后登记；本页M001–M008已审。待证项在对应报告内，Confirmed0；当前全组/模块计数仅见[唯一index](../../reviews/m01-av/index.md)。

- [ ] 支持/配置/映射证据闭包及报告内待证项：Unknown / NeedsEvidence。
- [ ] C02/M01/全部13模块二阶段父验收：Unknown；完整分母Unknown，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。
