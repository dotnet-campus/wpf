# C06 签名框 004：M034–M052（全部19方法有限静态Reviewed）

[执行规则](../rules.md)；[库存004及边界](../../inventory/m01-av/methods-c06-004.md)；[类型/支持](../../inventory/m01-av/types-c06.md)；[队列](../../plans/m01-av/c06-expansion-queue.md)；[唯一索引](../../reviews/m01-av/index.md)。当前本批M051–M053：M051/M052已实读完整原体、真实声明及candidate必要局部，两报告逐份写入并全文回读，现实际勾选；M053见005。以下旧批叙述仅历史，不作当前状态或调度。F023=core/av/evrpresenter.cpp，F024=同目录EvrPresenter.h（完整路径见库存）。本次仅兑现既有M046–M050五份有限静态报告的真实方法框；五报告已逐份全文读取，完整签名、真实methodId及定义/头声明范围与本页和库存同键。M034–M045历史已勾及报告链接保留，M046–M050实际勾选Reviewed并链接各自报告；M051–M052仍NotReviewed。本次不读新源码、不新审方法、不新增行为结论。头声明及支持读取不另计known或Reviewed，不扩审。

## 完整签名及源码范围（含端点）

- [x] M01-F023-M034 `HRESULT EvrPresenter::ProcessInvalidateMediaType(void)`；Reviewed；[独立报告/N34](../../reviews/m01-av/M01-C06-M034.md) NeedsEvidence。
  - cpp签名1588–1592；完整定义1588–1606；体1593–1606；h580–583。
- [x] M01-F023-M035 `HRESULT EvrPresenter::Flush(void)`；Reviewed；[独立报告/N35](../../reviews/m01-av/M01-C06-M035.md) NeedsEvidence。
  - cpp签名1622–1626；完整定义1622–1652；体1627–1652；h575–578。
- [x] M01-F023-M036 `HRESULT EvrPresenter::ProcessInputNotify(void)`；Reviewed；[独立报告/N36](../../reviews/m01-av/M01-C06-M036.md) NeedsEvidence。
  - cpp签名1666–1670；完整定义1666–1703；体1671–1703；h595–598。
- [x] M01-F023-M037 `HRESULT EvrPresenter::InvalidateMediaType(void)`；Reviewed；[独立报告/N37](../../reviews/m01-av/M01-C06-M037.md) NeedsEvidence。
  - cpp签名1716–1720；完整定义1716–1757；体1721–1757；h600–603。
- [x] M01-F023-M038 `HRESULT EvrPresenter::GetBestMediaType(__out IMFMediaType **ppIBestMediaType)`；Reviewed；[独立报告/N38](../../reviews/m01-av/M01-C06-M038.md) NeedsEvidence。
  - cpp签名1769–1773；完整定义1769–1861；体1774–1861；h585–588。
- [x] M01-F023-M039 `HRESULT EvrPresenter::ProcessOneSample(__in LONGLONG currentTime)`；Reviewed；[独立报告/N39](../../reviews/m01-av/M01-C06-M039.md) NeedsEvidence。
  - cpp签名1874–1878；完整定义1874–2005；体1879–2005；h605–608。
- [x] M01-F023-M040 `HRESULT EvrPresenter::ProcessSamples(__inout ProcessSamplesData *pProcessSamplesData, __in LONGLONG currentTime)`；Reviewed；[独立报告/N40](../../reviews/m01-av/M01-C06-M040.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2017–2023；完整定义2017–2095；体2024–2095；h610–614，默认值currentTime = gc_invalidTimerTime仅在头声明。
- [x] M01-F023-M041 `void EvrPresenter::ProcessSampleDataOutsideOfLock(__in const ProcessSamplesData &processSamplesData)`；Reviewed；[独立报告/N41](../../reviews/m01-av/M01-C06-M041.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2106–2110；完整定义2106–2151；体2111–2151；h616–619。
- [x] M01-F023-M042 `HRESULT EvrPresenter::BeginStreaming(void)`；Reviewed；[独立报告/N42](../../reviews/m01-av/M01-C06-M042.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2162–2166；完整定义2162–2176；体2167–2176；h621–624。
- [x] M01-F023-M043 `HRESULT EvrPresenter::EndStreaming(void)`；Reviewed；[独立报告/N43](../../reviews/m01-av/M01-C06-M043.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2187–2191；完整定义2187–2202；体2192–2202；h626–629；按实际签名而非Member注释。
- [x] M01-F023-M044 `HRESULT EvrPresenter::EndOfStream(void)`；Reviewed；[独立报告/N44](../../reviews/m01-av/M01-C06-M044.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2215–2219；完整定义2215–2276；体2220–2276；h631–634。
- [x] M01-F023-M045 `HRESULT EvrPresenter::Step(__in DWORD stepCount)`；Reviewed；[独立报告/N45](../../reviews/m01-av/M01-C06-M045.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2288–2293；完整定义2288–2311；体2294–2311；h636–639。
- [x] M01-F023-M046 `HRESULT EvrPresenter::CancelStep(void)`；Reviewed；[独立报告/N46](../../reviews/m01-av/M01-C06-M046.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2322–2326；完整定义2322–2338；体2327–2338；h641–644。
- [x] M01-F023-M047 `HRESULT EvrPresenter::ValidateMixerHasCorrectType(__in IMFTransform *pIMixer)`；Reviewed；[独立报告/N47](../../reviews/m01-av/M01-C06-M047.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2351–2356；完整定义2351–2384；体2357–2384；h646–649。
- [x] M01-F023-M048 `void EvrPresenter::MediaFinished()`；Reviewed；[独立报告/N48](../../reviews/m01-av/M01-C06-M048.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2396–2398；完整定义2396–2411；体2399–2411；h651–654，头void与实现空参数同键。
- [x] M01-F023-M049 `HRESULT EvrPresenter::NotifyEvent(long EventCode, __in_opt LONG_PTR EventParam1, __in_opt LONG_PTR EventParam2)`；Reviewed；[独立报告/N49](../../reviews/m01-av/M01-C06-M049.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2422–2428；完整定义2422–2466；体2429–2466；h656–661。
- [x] M01-F023-M050 `HRESULT EvrPresenter::NotifyStateEngineOfState(RenderState::Enum state)`；Reviewed；[独立报告/N50](../../reviews/m01-av/M01-C06-M050.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名2477–2481；完整定义2477–2510；体2482–2510；h663–666。
- [x] M01-F023-M051 `HRESULT EvrPresenter::FlushSamples(void)`；Reviewed；[独立报告/N51](../../reviews/m01-av/M01-C06-M051.md) NeedsEvidence。
  - cpp签名2521–2525；完整定义2521–2545；体2526–2545；h282–285。
- [x] M01-F023-M052 `HRESULT EvrPresenter::SetMediaType(__in_opt IMFMediaType *pIMediaType)`；Reviewed；[独立报告/N52](../../reviews/m01-av/M01-C06-M052.md) NeedsEvidence。
  - cpp签名2557–2562；完整定义2557–2593；体2563–2593；h590–593。

历史枚举读取范围为cpp1588–2593、头h570–677及282–285，声明/定义同键去重；M040完整原体及必要source/candidate局部为既有报告范围，精确范围见N40；本次仅登记收尾，不重查全EVR。M034完整定义及candidate必要局部的既有证据、合同和未决保持在N34报告，不新增结论。本页known19 / Reviewed19 / NotReviewed0；全局动态计数仅见[唯一索引](../../reviews/m01-av/index.md)，不复制、不重复计数。M034–M052真实方法框均已勾并附独立报告；仅静态交付，不是等价或验收。

## 支持及父门

- [ ] F025仅归C07，8个inline头声明不重计；4个禁拷贝仅声明沿types独列。
- [ ] 宏生成、包含链precomp.hpp/EvrPresenter.tmh、实际配置及支持闭包Unknown。
- [ ] N34–N52候选映射及问题验收：CandidateOnly / NeedsEvidence，Confirmed0；未证等价、未判缺实现、不修复。
- [x] 本页全部19方法有限静态交付：M034–M052 Reviewed；不代表支持或父验收。
- [ ] 声明/宏/实际配置支持闭包及完整C06/M01方法分母：Unknown / MethodInventoryIncomplete；历史续页不作当前调度。
- [ ] 支持/候选验收及C06/M01/全部13模块第二阶段父验收：Unknown，未完成。
- [ ] 第三阶段GlobalStage3Locked（台账Stage3GlobalLocked），全13模块第二阶段全部结束且另获授权前不解锁、不修复。

历史枚举续页M01-F023-M053（不作当前调度）：`EvrPresenter::AVSurfaceRenderer::AVSurfaceRenderer(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine)`；cpp签名2610–2614至参数右括号，初始化列表2614–2630，体2631–2635，完整定义2610–2635；h341–344。cpp2594–2640仅定位不计known，下页从2610重读。

当前批止于M053，下一M054仅未勾目录、不启动；queue不改，运行NotRun，支持及父验收Unknown未勾，Stage3GlobalLocked保持。下述为历史收尾说明（非当前状态）：本次仅补齐M046–M050五个真实Reviewed框及对应N46–N50报告链接，止于M050；下一真实未勾M01-F023-M051 `HRESULT EvrPresenter::FlushSamples(void)`仅为目录、不启动审查，queue不改。五报告及库存004五行已全文核对，库存一致无需重写；types补齐五份报告链接，唯一索引补计五个既有报告，不重复计数。本页写后立即分窗回读核验五框、链接、页内Reviewed17/known19及NotReviewed2。报告不改、不读新源码、不新审M051、不新增结论；x86/x64/托管NotRun。支持读取不另计Reviewed，known不增加；CandidateOnly / NeedsEvidence、Confirmed0，未知不等价、非缺实现，不修复。支持及父验收Unknown未勾，Stage3GlobalLocked保持至全部13模块第二阶段全部结束且另获授权。无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。
