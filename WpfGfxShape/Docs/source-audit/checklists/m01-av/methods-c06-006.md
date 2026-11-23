# C06 签名框006：M066–M083（M066–M083有限静态Reviewed）

[规则](../rules.md)；[库存006](../../inventory/m01-av/methods-c06-006.md)；[types](../../inventory/m01-av/types-c06.md)；[队列](../../plans/m01-av/c06-expansion-queue.md)；[唯一索引](../../reviews/m01-av/index.md)。F023=core/av/evrpresenter.cpp；F024=同目录EvrPresenter.h，完整路径见库存。本次仅落实M080–M083四份有限静态报告；四报告已逐份落盘并全文读回，methodId及完整签名与本页及库存006同键核对后勾选并关联独立报告。source仅精确回读3674–3741；candidate必要局部承接前序智能体已核证据，非用户确认、不扩大调查。M066–M079既有Reviewed保留；头声明同键去重。

- [x] M01-F023-M066 `HRESULT EvrPresenter::AVSurfaceRenderer::ChangeMediaType(__in_opt IMFVideoMediaType *pIVideoMediaType)`；Reviewed；[独立报告/N66](../../reviews/m01-av/M01-C06-M066.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3217–3222；完整定义3217–3261；体3223–3261；h403–406。
- [x] M01-F023-M067 `void EvrPresenter::AVSurfaceRenderer::Shutdown(void)`；Reviewed；[独立报告/N67](../../reviews/m01-av/M01-C06-M067.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3274–3278；完整定义3274–3298；体3279–3298；h408–411。
- [x] M01-F023-M068 `void EvrPresenter::AVSurfaceRenderer::SignalFallbackFailure(__in HRESULT hr)`；Reviewed；[独立报告/N68](../../reviews/m01-av/M01-C06-M068.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3310–3314；完整定义3310–3325；体3315–3325；h413–416。
- [x] M01-F023-M069 `HRESULT EvrPresenter::AVSurfaceRenderer::GetSWDevice(__deref_out CD3DDeviceLevel1 **ppD3DDevice)`；Reviewed；[独立报告/N69](../../reviews/m01-av/M01-C06-M069.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3340–3345；完整定义3340–3364；体3346–3364；h445–448。
- [x] M01-F023-M070 `HRESULT EvrPresenter::AVSurfaceRenderer::GetHWDevice(__in UINT adapter, __in bool forceMultithreaded, __deref_out CD3DDeviceLevel1 **ppD3DDevice)`；Reviewed；[独立报告/N70](../../reviews/m01-av/M01-C06-M070.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3375–3381；完整定义3375–3443；体3382–3443；h450–455。
- [x] M01-F023-M071 `HRESULT EvrPresenter::AVSurfaceRenderer::NewRenderDevice(__in CD3DDeviceLevel1 *pNewRenderDevice)`；Reviewed；[独立报告/N71](../../reviews/m01-av/M01-C06-M071.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3455–3460；完整定义3455–3489；体3461–3489；h457–460。
- [x] M01-F023-M072 `HRESULT EvrPresenter::AVSurfaceRenderer::FallbackToSoftware(void)`；Reviewed；[独立报告/N72](../../reviews/m01-av/M01-C06-M072.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3501–3505；完整定义3501–3540；体3506–3540；h468–471。
- [x] M01-F023-M073 `HRESULT EvrPresenter::AVSurfaceRenderer::SignalMixer(void)`；Reviewed；[独立报告/N73](../../reviews/m01-av/M01-C06-M073.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3552–3556；完整定义3552–3578；体3557–3578；h473–476。
- [x] M01-F023-M074 `HRESULT EvrPresenter::AVSurfaceRenderer::AddCompositingResource(__in CMilSlaveVideo *pCMilSlaveVideo)`；Reviewed；[独立报告/N74](../../reviews/m01-av/M01-C06-M074.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3580–3584；完整定义3580–3595；体3585–3595；h484–487。
- [x] M01-F023-M075 `void EvrPresenter::AVSurfaceRenderer::RemoveCompositingResource(__in CMilSlaveVideo *pCMilSlaveVideo)`；Reviewed；[独立报告/N75](../../reviews/m01-av/M01-C06-M075.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3597–3601；完整定义3597–3606；体3602–3606；h489–492。
- [x] M01-F023-M076 `void EvrPresenter::AVSurfaceRenderer::DumpResourceList(void)`；Reviewed；[独立报告/N76](../../reviews/m01-av/M01-C06-M076.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3608–3612；完整定义3608–3633；体3613–3633；h494–497。
- [x] M01-F023-M077 `inline EvrPresenter::ProcessSamplesData::ProcessSamplesData(void)`；Reviewed；[独立报告/N77](../../reviews/m01-av/M01-C06-M077.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3638–3642；初始化列表3642–3645；完整定义3638–3646；空体3646；h548–550。
- [x] M01-F023-M078 `HRESULT EvrPresenter::SetVideoWindow(__in HWND hwndVideo)`；Reviewed；[独立报告/N78](../../reviews/m01-av/M01-C06-M078.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3648–3652；完整定义3648–3659；体3653–3659；h194–196。
- [x] M01-F023-M079 `HRESULT EvrPresenter::GetVideoWindow(__deref_out HWND *phwndVideo)`；Reviewed；[独立报告/N79](../../reviews/m01-av/M01-C06-M079.md) CandidateOnly / NeedsEvidence，Confirmed0。
  - cpp签名3661–3665；完整定义3661–3672；体3666–3672；h198–200。
- [x] M01-F023-M080 `HRESULT EvrPresenter::SetVideoPosition(__inout_opt const MFVideoNormalizedRect *pnrcSource, __inout_opt const LPRECT prcDest)`；Reviewed；[独立报告/N80](../../reviews/m01-av/M01-C06-M080.md)／[N80 补证](../../reviews/m01-av/reconciliation-r04-c06-m080-n80.md)，CandidateOnly / NeedsEvidence，Confirmed0，不重计。
  - cpp签名3674–3679；完整定义3674–3702；体3680–3702；h176–179。
- [x] M01-F023-M081 `HRESULT EvrPresenter::GetVideoPosition(__inout_opt MFVideoNormalizedRect *pnrcSource, __out LPRECT prcDest)`；Reviewed；[独立报告/N81](../../reviews/m01-av/M01-C06-M081.md)／[N81 补证](../../reviews/m01-av/reconciliation-r04-c06-m081-n81.md)，CandidateOnly / NeedsEvidence，Confirmed0，不重计。
  - cpp签名3704–3709；完整定义3704–3721；体3710–3721；h181–184。
- [x] M01-F023-M082 `HRESULT EvrPresenter::SetRenderingPrefs(__in DWORD dwRenderFlags)`；Reviewed；[独立报告/N82](../../reviews/m01-av/M01-C06-M082.md)／[N82 补证](../../reviews/m01-av/reconciliation-r04-c06-m082-n82.md)，CandidateOnly / NeedsEvidence，Confirmed0，不重计。
  - cpp签名3723–3727；完整定义3723–3731；体3728–3731；h220–222。
- [x] M01-F023-M083 `HRESULT EvrPresenter::GetRenderingPrefs(__out DWORD *pdwRenderFlags)`；Reviewed；[独立报告/N83](../../reviews/m01-av/M01-C06-M083.md)／[N83 补证](../../reviews/m01-av/reconciliation-r04-c06-m083-n83.md)，CandidateOnly / NeedsEvidence，Confirmed0，不重计。
  - cpp签名3733–3737；完整定义3733–3741；体3738–3741；h224–226。

cpp3217–3743连续分窗实读，截断从3350补齐；h150–240、403–505、546–568核读。M066–M076属嵌套AVSurfaceRenderer，M077属ProcessSamplesData（F023/C06），M078–M083属外层EvrPresenter。3635–3637分区转接、3648回外层、3742–3743空行EOF为自然边界；18头声明同键不重计，STDMETHOD/HRESULT实际ABI配置Unknown。

本页known18 / Reviewed18 / NotReviewed0；全局动态汇总仅见[唯一索引](../../reviews/m01-av/index.md)，known不增加、历史不重计、支持不另计Reviewed。M066–M083框已勾并各附独立报告；Reviewed仅有限静态交付，非等价、非验收通过。本文件写后立即回读全部改段。

本次止于M083，不启动下一方法或其他范围；旧声明/宏/头闭包续接非当前调度。

- [ ] F025仅归C07；8 inline头声明不重计；4禁拷贝仅声明单列types。
- [ ] DECLARE_METERHEAP_CLEAR、5 NOTIMPL_METHOD点、生成/包含链/实际配置Unknown；完整分母Unknown / MethodInventoryIncomplete。
- [ ] 候选设备选择/bitmap/资源引用/失败必要局部已有限实读，跨层映射及支持闭包CandidateOnly / NeedsEvidence，不要求全GPU闭合。
- [ ] N66–N83候选映射及问题验收：CandidateOnly / NeedsEvidence，Confirmed0，未闭环。
- [ ] 支持/候选及C06/M01/全部13模块第二阶段父验收Unknown，未完成。
- [ ] Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本次仅落实N80–N83四份有限静态报告及登记，历史不重审重计；source=SourceLocated；source-review/candidate-review=Reviewed（有限静态）；mapping=CandidateOnly / NeedsEvidence；finding=NeedsEvidence，Confirmed0。未知不推不等价或缺实现，不升级Equivalent、NotImplemented或验收通过，不修复。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码/expected修改或artifacts整理。
