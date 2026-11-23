# C06 方法库存006：M066–M083，至EOF

F023=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp`；F024=同目录`EvrPresenter.h`。承接[005](methods-c06-005.md)。本次仅落实M080–M083四份有限静态报告，四报告已逐份落盘并全文读回、核对methodId及完整签名后登记Reviewed并关联独立报告；source精确回读3674–3741，candidate必要局部承接前序智能体已核证据，非用户确认、不扩查；M066–M079既有Reviewed保留。签名合并空白并去参数间注释，保留实现返回形式/SAL/void。

## 完整签名（限定类型及参数类型为去重键）

- [x] M01-F023-M066 `HRESULT EvrPresenter::AVSurfaceRenderer::ChangeMediaType(__in_opt IMFVideoMediaType *pIVideoMediaType)`；Reviewed；[N66独立报告](../../reviews/m01-av/M01-C06-M066.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M067 `void EvrPresenter::AVSurfaceRenderer::Shutdown(void)`；Reviewed；[N67独立报告](../../reviews/m01-av/M01-C06-M067.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M068 `void EvrPresenter::AVSurfaceRenderer::SignalFallbackFailure(__in HRESULT hr)`；Reviewed；[N68独立报告](../../reviews/m01-av/M01-C06-M068.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M069 `HRESULT EvrPresenter::AVSurfaceRenderer::GetSWDevice(__deref_out CD3DDeviceLevel1 **ppD3DDevice)`；Reviewed；[N69独立报告](../../reviews/m01-av/M01-C06-M069.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M070 `HRESULT EvrPresenter::AVSurfaceRenderer::GetHWDevice(__in UINT adapter, __in bool forceMultithreaded, __deref_out CD3DDeviceLevel1 **ppD3DDevice)`；Reviewed；[N70独立报告](../../reviews/m01-av/M01-C06-M070.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M071 `HRESULT EvrPresenter::AVSurfaceRenderer::NewRenderDevice(__in CD3DDeviceLevel1 *pNewRenderDevice)`；Reviewed；[N71独立报告](../../reviews/m01-av/M01-C06-M071.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M072 `HRESULT EvrPresenter::AVSurfaceRenderer::FallbackToSoftware(void)`；Reviewed；[N72独立报告](../../reviews/m01-av/M01-C06-M072.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M073 `HRESULT EvrPresenter::AVSurfaceRenderer::SignalMixer(void)`；Reviewed；[N73独立报告](../../reviews/m01-av/M01-C06-M073.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M074 `HRESULT EvrPresenter::AVSurfaceRenderer::AddCompositingResource(__in CMilSlaveVideo *pCMilSlaveVideo)`；Reviewed；[N74独立报告](../../reviews/m01-av/M01-C06-M074.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M075 `void EvrPresenter::AVSurfaceRenderer::RemoveCompositingResource(__in CMilSlaveVideo *pCMilSlaveVideo)`；Reviewed；[N75独立报告](../../reviews/m01-av/M01-C06-M075.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M076 `void EvrPresenter::AVSurfaceRenderer::DumpResourceList(void)`；Reviewed；[N76独立报告](../../reviews/m01-av/M01-C06-M076.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M077 `inline EvrPresenter::ProcessSamplesData::ProcessSamplesData(void)`；Reviewed；[N77独立报告](../../reviews/m01-av/M01-C06-M077.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M078 `HRESULT EvrPresenter::SetVideoWindow(__in HWND hwndVideo)`；Reviewed；[N78独立报告](../../reviews/m01-av/M01-C06-M078.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M079 `HRESULT EvrPresenter::GetVideoWindow(__deref_out HWND *phwndVideo)`；Reviewed；[N79独立报告](../../reviews/m01-av/M01-C06-M079.md) CandidateOnly / NeedsEvidence，Confirmed0。
- [x] M01-F023-M080 `HRESULT EvrPresenter::SetVideoPosition(__inout_opt const MFVideoNormalizedRect *pnrcSource, __inout_opt const LPRECT prcDest)`；Reviewed；[N80独立报告](../../reviews/m01-av/M01-C06-M080.md)／[N80 补证](../../reviews/m01-av/reconciliation-r04-c06-m080-n80.md)，CandidateOnly / NeedsEvidence，Confirmed0，不重计。
- [x] M01-F023-M081 `HRESULT EvrPresenter::GetVideoPosition(__inout_opt MFVideoNormalizedRect *pnrcSource, __out LPRECT prcDest)`；Reviewed；[N81独立报告](../../reviews/m01-av/M01-C06-M081.md)／[N81 补证](../../reviews/m01-av/reconciliation-r04-c06-m081-n81.md)，CandidateOnly / NeedsEvidence，Confirmed0，不重计。
- [x] M01-F023-M082 `HRESULT EvrPresenter::SetRenderingPrefs(__in DWORD dwRenderFlags)`；Reviewed；[N82独立报告](../../reviews/m01-av/M01-C06-M082.md)／[N82 补证](../../reviews/m01-av/reconciliation-r04-c06-m082-n82.md)，CandidateOnly / NeedsEvidence，Confirmed0，不重计。
- [x] M01-F023-M083 `HRESULT EvrPresenter::GetRenderingPrefs(__out DWORD *pdwRenderFlags)`；Reviewed；[N83独立报告](../../reviews/m01-av/M01-C06-M083.md)／[N83 补证](../../reviews/m01-av/reconciliation-r04-c06-m083-n83.md)，CandidateOnly / NeedsEvidence，Confirmed0，不重计。

## 边界及头声明去重（含端点）

| 尾号 | cpp签名 | 完整定义 | 花括号体 | h同键声明 |
|---|---|---|---|---|
| M066 | 3217–3222 | 3217–3261 | 3223–3261 | 403–406 |
| M067 | 3274–3278 | 3274–3298 | 3279–3298 | 408–411 |
| M068 | 3310–3314 | 3310–3325 | 3315–3325 | 413–416 |
| M069 | 3340–3345 | 3340–3364 | 3346–3364 | 445–448 |
| M070 | 3375–3381 | 3375–3443 | 3382–3443 | 450–455 |
| M071 | 3455–3460 | 3455–3489 | 3461–3489 | 457–460 |
| M072 | 3501–3505 | 3501–3540 | 3506–3540 | 468–471 |
| M073 | 3552–3556 | 3552–3578 | 3557–3578 | 473–476 |
| M074 | 3580–3584 | 3580–3595 | 3585–3595 | 484–487 |
| M075 | 3597–3601 | 3597–3606 | 3602–3606 | 489–492 |
| M076 | 3608–3612 | 3608–3633 | 3613–3633 | 494–497 |
| M077 | 3638–3642 | 3638–3646 | 3646–3646 | 548–550 |
| M078 | 3648–3652 | 3648–3659 | 3653–3659 | 194–196 |
| M079 | 3661–3665 | 3661–3672 | 3666–3672 | 198–200 |
| M080 | 3674–3679 | 3674–3702 | 3680–3702 | 176–179 |
| M081 | 3704–3709 | 3704–3721 | 3710–3721 | 181–184 |
| M082 | 3723–3727 | 3723–3731 | 3728–3731 | 220–222 |
| M083 | 3733–3737 | 3733–3741 | 3738–3741 | 224–226 |

cpp3217–3743连续分窗实读，首窗截断以3350起补齐，3742–3743空行至EOF。3327–3329是嵌套private分区；3635–3637转ProcessSamplesData；3648起回外层，EOF为本片自然终界，18定义不拆失尾部。M066–M076 owner=EvrPresenter::AVSurfaceRenderer；M077 owner=EvrPresenter::ProcessSamplesData（F023/C06 inline，不是F025）；M078–M083 owner=EvrPresenter。M077签名右括号与初始化冒号同在3642，初始化列表3642–3645，空体3646。h150–240、403–505、546–568核读；18同键头声明不另计，外层STDMETHOD与实现HRESULT只作同键配对，实际ABI配置Unknown，不作行为结论。

本页known18 / Reviewed18 / NotReviewed0；全局动态汇总仅见[唯一索引](../../reviews/m01-av/index.md)，known不增加、历史不重计、支持读取不另计Reviewed。见[真实签名框006](../../checklists/m01-av/methods-c06-006.md)、[队列](../../plans/m01-av/c06-expansion-queue.md)、[types](types-c06.md)。本文件写后立即回读全部改段。

本次止于M083，与[真实签名框006](../../checklists/m01-av/methods-c06-006.md)四框及报告同键核对；不启动下一方法或其他范围。旧声明/宏/头闭包枚举续接不作为当前调度；EOF读取不等于完整分母已闭合。

- [ ] F025仅归C07，8 inline头声明不重计；4禁拷贝仅声明单列types。
- [ ] DECLARE_METERHEAP_CLEAR、5 NOTIMPL_METHOD点、生成/包含链/实际配置Unknown；完整分母Unknown / MethodInventoryIncomplete。
- [ ] 候选设备选择/bitmap/资源引用/失败必要局部已有限实读，跨层映射及支持闭包CandidateOnly / NeedsEvidence，不要求全GPU闭合。
- [ ] 支持/候选及C06/M01/全部13模块第二阶段父验收Unknown，均未完成。
- [ ] Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本次仅落实N80–N83四份有限静态报告及登记；N66–N79既有报告不重审重计。source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；N80–N83 finding=NeedsEvidence，Confirmed0。未知不推不等价或缺实现。Reviewed非Equivalent、非NotImplemented、非验收通过；问题验收保持NeedsEvidence，支持及全部父门Unknown未勾，GlobalStage3Locked保持。无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理；x86/x64/托管NotRun。
