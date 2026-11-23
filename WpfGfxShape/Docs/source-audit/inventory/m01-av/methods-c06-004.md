# C06 方法库存 004：private段19完整定义

当前：本批仅M051–M053。M051/M052已重新实读原完整定义、真实头声明及candidate直接媒体类型/renderer引用资源必要局部，两份独立报告已分别写入并全文回读，现实际勾选；M053见库存005。CandidateOnly / NeedsEvidence，Confirmed0。下段旧批说明为历史，不作当前调度。

F023=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp`；F024=同目录`EvrPresenter.h`。承接[003](methods-c06-003.md)，历史登记说明（非当前状态或调度）：本次仅既有[M040/N40报告](../../reviews/m01-av/M01-C06-M040.md)登记收尾；报告已全文读取，并按真实完整签名核对库存及签名框。M034–M039历史保留，M040登记有限静态Reviewed，M041–M052仍NotReviewed。source=SourceLocated，source-review/candidate-review=Reviewed（有限静态），mapping=CandidateOnly / NeedsEvidence，finding=NeedsEvidence，Confirmed0；不新增行为结论，不扩范围。签名单行合并空白、去除参数间注释；保留返回类型、SAL及void。

## 完整签名（与签名框同键）

- [x] M01-F023-M034 `HRESULT EvrPresenter::ProcessInvalidateMediaType(void)`；Reviewed；[N34](../../reviews/m01-av/M01-C06-M034.md) NeedsEvidence。
- [x] M01-F023-M035 `HRESULT EvrPresenter::Flush(void)`；Reviewed；[N35](../../reviews/m01-av/M01-C06-M035.md) NeedsEvidence。
- [x] M01-F023-M036 `HRESULT EvrPresenter::ProcessInputNotify(void)`；Reviewed；[N36](../../reviews/m01-av/M01-C06-M036.md) NeedsEvidence。
- [x] M01-F023-M037 `HRESULT EvrPresenter::InvalidateMediaType(void)`；Reviewed；[N37](../../reviews/m01-av/M01-C06-M037.md) NeedsEvidence。
- [x] M01-F023-M038 `HRESULT EvrPresenter::GetBestMediaType(__out IMFMediaType **ppIBestMediaType)`；Reviewed；[N38](../../reviews/m01-av/M01-C06-M038.md) NeedsEvidence。
- [x] M01-F023-M039 `HRESULT EvrPresenter::ProcessOneSample(__in LONGLONG currentTime)`；Reviewed；[N39](../../reviews/m01-av/M01-C06-M039.md) NeedsEvidence。
- [x] M01-F023-M040 `HRESULT EvrPresenter::ProcessSamples(__inout ProcessSamplesData *pProcessSamplesData, __in LONGLONG currentTime)`；Reviewed；[N40](../../reviews/m01-av/M01-C06-M040.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M041 `void EvrPresenter::ProcessSampleDataOutsideOfLock(__in const ProcessSamplesData &processSamplesData)`；Reviewed；[N41](../../reviews/m01-av/M01-C06-M041.md) NeedsEvidence。
- [x] M01-F023-M042 `HRESULT EvrPresenter::BeginStreaming(void)`；Reviewed；[N42](../../reviews/m01-av/M01-C06-M042.md) NeedsEvidence。
- [x] M01-F023-M043 `HRESULT EvrPresenter::EndStreaming(void)`；Reviewed；[N43](../../reviews/m01-av/M01-C06-M043.md) NeedsEvidence。
- [x] M01-F023-M044 `HRESULT EvrPresenter::EndOfStream(void)`；Reviewed；[N44](../../reviews/m01-av/M01-C06-M044.md) NeedsEvidence。
- [x] M01-F023-M045 `HRESULT EvrPresenter::Step(__in DWORD stepCount)`；Reviewed；[N45](../../reviews/m01-av/M01-C06-M045.md) NeedsEvidence。
- [x] M01-F023-M046 `HRESULT EvrPresenter::CancelStep(void)`；Reviewed；[N46](../../reviews/m01-av/M01-C06-M046.md) NeedsEvidence。
- [x] M01-F023-M047 `HRESULT EvrPresenter::ValidateMixerHasCorrectType(__in IMFTransform *pIMixer)`；Reviewed；[N47](../../reviews/m01-av/M01-C06-M047.md) NeedsEvidence。
- [x] M01-F023-M048 `void EvrPresenter::MediaFinished()`；Reviewed；[N48](../../reviews/m01-av/M01-C06-M048.md) NeedsEvidence。
- [x] M01-F023-M049 `HRESULT EvrPresenter::NotifyEvent(long EventCode, __in_opt LONG_PTR EventParam1, __in_opt LONG_PTR EventParam2)`；Reviewed；[N49](../../reviews/m01-av/M01-C06-M049.md) NeedsEvidence。
- [x] M01-F023-M050 `HRESULT EvrPresenter::NotifyStateEngineOfState(RenderState::Enum state)`；Reviewed；[N50](../../reviews/m01-av/M01-C06-M050.md) NeedsEvidence。
- [x] M01-F023-M051 `HRESULT EvrPresenter::FlushSamples(void)`；Reviewed；[N51](../../reviews/m01-av/M01-C06-M051.md) NeedsEvidence。
- [x] M01-F023-M052 `HRESULT EvrPresenter::SetMediaType(__in_opt IMFMediaType *pIMediaType)`；Reviewed；[N52](../../reviews/m01-av/M01-C06-M052.md) NeedsEvidence。

## 边界及头声明去重（含端点）

| methodId尾号 | F023签名 | F023完整定义 | 花括号体 | F024同键声明 |
|---|---|---|---|---|
| M034 | 1588–1592 | 1588–1606 | 1593–1606 | 580–583 |
| M035 | 1622–1626 | 1622–1652 | 1627–1652 | 575–578 |
| M036 | 1666–1670 | 1666–1703 | 1671–1703 | 595–598 |
| M037 | 1716–1720 | 1716–1757 | 1721–1757 | 600–603 |
| M038 | 1769–1773 | 1769–1861 | 1774–1861 | 585–588 |
| M039 | 1874–1878 | 1874–2005 | 1879–2005 | 605–608 |
| M040 | 2017–2023 | 2017–2095 | 2024–2095 | 610–614 |
| M041 | 2106–2110 | 2106–2151 | 2111–2151 | 616–619 |
| M042 | 2162–2166 | 2162–2176 | 2167–2176 | 621–624 |
| M043 | 2187–2191 | 2187–2202 | 2192–2202 | 626–629 |
| M044 | 2215–2219 | 2215–2276 | 2220–2276 | 631–634 |
| M045 | 2288–2293 | 2288–2311 | 2294–2311 | 636–639 |
| M046 | 2322–2326 | 2322–2338 | 2327–2338 | 641–644 |
| M047 | 2351–2356 | 2351–2384 | 2357–2384 | 646–649 |
| M048 | 2396–2398 | 2396–2411 | 2399–2411 | 651–654 |
| M049 | 2422–2428 | 2422–2466 | 2429–2466 | 656–661 |
| M050 | 2477–2481 | 2477–2510 | 2482–2510 | 663–666 |
| M051 | 2521–2525 | 2521–2545 | 2526–2545 | 282–285 |
| M052 | 2557–2562 | 2557–2593 | 2563–2593 | 590–593 |

cpp1588–2593连续分窗实读，截断由相邻窗口补齐；2596–2598 AVSurfaceRenderer implementation为自然边界。头h570–677及282–285核读。限定类型名+参数类型去重，19头声明不另计known；M040头默认值`currentTime = gc_invalidTimerTime`仅声明支持；M048实现空参数与头void同键；M043按实际EndStreaming而非Member注释登记。

本页known19 / Reviewed19 / NotReviewed0；M051/M052报告已逐份写后全文回读，真实签名与边界核对后登记。以下为历史批次说明（不作当前状态）：M046–M050完整签名、原体、头声明及candidate采样/格式/消息/错误资源状态必要局部已实读，五份独立短报告逐份实际写入并立即全文回读后登记Reviewed（有限静态），报告链接见上；M034–M050已审，M051–M052仍NotReviewed。以下旧批说明仅为历史：全局动态计数仅见[唯一索引](../../reviews/m01-av/index.md)，不复制。M034真实签名与既有独立报告核对后登记；见[真实签名框004](../../checklists/m01-av/methods-c06-004.md)。M035–M040已附报告并勾选；M041–M052仅目录，未审不勾；历史方法不重审、不重计，known不增加。

历史枚举续页M01-F023-M053（不作当前调度）：`EvrPresenter::AVSurfaceRenderer::AVSurfaceRenderer(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine)`；cpp签名2610–2614（至参数右括号），初始化列表2614–2630，体2631–2635，完整定义2610–2635；h341–344。cpp2594–2640只用于边界/续接，不计M053；下一页从2610重读。

## 支持与未展开余段

- [ ] F025 EvrPresenter.inl仅归C07，8个inline头声明不在C06重复计数；4禁拷贝仅声明独列[types](types-c06.md)。
- [ ] DECLARE_METERHEAP_CLEAR、5个NOTIMPL_METHOD、STDMETHOD、precomp.hpp/EvrPresenter.tmh包含链、生成实体及实际配置：Unknown，不混入19定义。
- [ ] N34–N52候选映射及问题验收：CandidateOnly / NeedsEvidence，Confirmed0；证据及后续取证见独立报告，非等价、非缺实现、不修复。
- [x] 本页全部19方法有限静态交付：M034–M052 Reviewed；不代表支持或父验收。
- [ ] 完整C06及M01方法分母、声明/宏/实际配置支持闭包：Unknown / MethodInventoryIncomplete；历史续页不作为未展开或当前调度依据。
- [ ] 支持/候选验收及C06/M01/全13模块第二阶段父验收：Unknown，未完成。
- [ ] 第三阶段GlobalStage3Locked（台账Stage3GlobalLocked），全13模块第二阶段全部结束且另获授权前不解锁、不修复。

本批唯一串行止于M053（见005及N53）；下一M054仅目录、不启动；queue不改。支持/父Unknown未勾，Stage3GlobalLocked保持。无委派、终端脚本、运行、源码修改或artifacts整理。

历史收尾说明（非当前状态或调度）：[唯一队列](../../plans/m01-av/c06-expansion-queue.md)；[唯一索引](../../reviews/m01-av/index.md)。本批止于M040；下一真实未勾M01-F023-M041 `void EvrPresenter::ProcessSampleDataOutsideOfLock(__in const ProcessSamplesData &processSamplesData)`，签名2106–2110、定义2106–2151、体2111–2151、h616–619，仅清单，不启动审查。queue不改。x86/x64/托管NotRun；本次仅M040已审报告登记收尾，报告不修改。仅同步本库存、types、唯一索引及真实签名框004四文档，各文件写后立即回读，签名框最后写入并回读确认。不读新源码、不新审M041、不新增结论；历史不重审、不重计，known不增加，支持读取不另计Reviewed。支持及父验收仍Unknown未勾，N40仍CandidateOnly / NeedsEvidence，Confirmed0，非等价、非缺实现；Stage3GlobalLocked保持全部13模块第二阶段全部结束且另获授权前不解锁、不修复。无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。
