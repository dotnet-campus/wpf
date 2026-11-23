# M01 E07 方法001：生命周期至flush

[类型/去重/父门](types-e07.md) · [002](methods-e07-002.md) · [003](methods-e07-003.md) · [签名框](../../checklists/m01-av/methods-e07.md)
Owner F053=core/av/samplequeue.cpp，根路径见types；下列行从定义起到完整体结束。候选路径相对WpfGfxShape/Code/WpfGfxShape/Core/Av；所有入口CandidateOnly/NeedsEvidence，不证明等价。

| ID（前缀M01-F053-） | 完整限定签名 | 定义行 | 状态/候选入口 |
|---|---|---|---|
| M001 | `SampleQueue::SampleQueue(__in UINT uiID)` | 38–77 | Reviewed；[独立报告](../../reviews/m01-av/M01-E07-M001.md)已全文回读；IndependentVideoFrameOwner字段/锁/空帧直接消费者有限核读，CandidateOnly；[I001/M001-N01](../../issues/m01-av/M01-E07-I001.md) NeedsEvidence |
| M002 | `SampleQueue::~SampleQueue(void)` | 79–94 | Reviewed；[独立报告](../../reviews/m01-av/M01-E07-M002.md)1–24已全文回读；IndependentVideoFrameOwner.Dispose及直接关闭/取帧局部证据，CandidateOnly；[I001/M002-N01](../../issues/m01-av/M01-E07-I001.md) NeedsEvidence |
| M003 | `HRESULT SampleQueue::Init(void)` | 105–122 | Reviewed；[独立报告](../../reviews/m01-av/M01-E07-M003.md)1–23已全文写后回读；原mediaLock两阶段Init及候选frame锁、playback queue/event初始化和失败清理局部证据，CandidateOnly；[I001/M003-N01](../../issues/m01-av/M01-E07-I001.md) NeedsEvidence；本轮新增Reviewed1、known0，E07 3/25、M01 716/known738，完整分母Unknown |
| M004 | `HRESULT SampleQueue::ChangeMediaType(__in_opt IMFVideoMediaType *pIVideoMediaType)` | 134–167 | Reviewed；[五段报告](../../reviews/m01-av/M01-E07-M004-M008.md)1–37全文写后回读；mediaLock内替换/continuity、锁外释放，对照Frame快照；CandidateOnly，I001/M004-N01 NeedsEvidence |
| M005 | `HRESULT SampleQueue::InvalidateDevice(__in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice, __in D3DDEVTYPE deviceType)` | 180–222 | Reviewed；同报告M005；双设备锁内替换/锁外释放，对照Acquire临时bitmap退役；CandidateOnly，I001/M005-N01 NeedsEvidence |
| M006 | `HRESULT SampleQueue::GetMixSample(__in LONGLONG currentTime, __deref_out IMFSample **ppISample)` | 235–419 | Reviewed；同报告M006；选槽/保留/重试/无样本错误，对照Acquire输出及失败清理；CandidateOnly，I001/M006-N01 NeedsEvidence，不证明全队列 |
| M007 | `HRESULT SampleQueue::ReturnMixSample(__in LONGLONG currentTime, __in IMFSample *pISample)` | 434–515 | Reviewed；同报告M007；身份断言/归还/时间哨兵，对照Publish及Tick直接发布；CandidateOnly，I001/M007-N01 NeedsEvidence |
| M008 | `HRESULT SampleQueue::GetNextSampleTime(__in LONGLONG currentTime, __out LONGLONG *pLastTime, __out LONGLONG *pNextTime)` | 529–581 | Reviewed；同报告M008；双时间输出/提交重试，对照Tick单pending等待；CandidateOnly，I001/M008-N01 NeedsEvidence；h中pPrevTime去重 |
| M009 | `HRESULT SampleQueue::GetSmallestSampleTime(__out LONGLONG *pSmallestTime)` | 594–653 | Reviewed；[报告M009段](../../reviews/m01-av/M01-E07-M009-M013.md)1–35全文写后回读；逐槽最小值/负哨兵/跨重试累积，对照Playback单pending及Frame快照时间；CandidateOnly，I001/M009-N01 NeedsEvidence |
| M010 | `void SampleQueue::SignalFlush(__in LONGLONG currentTime)` | 666–741 | Reviewed；同报告M010段；保留composition槽并无效化其余时间、void失败诊断，对照SeekAsync BeginFlush/清pending及保留已发布快照局部；CandidateOnly，I001/M010-N01 NeedsEvidence |

当前登记见[唯一review index](../../reviews/m01-av/index.md)及[本批报告](../../reviews/m01-av/M01-E07-M009-M013.md)，报告已全文写后回读并勾真实框；旧M003计数仅历史。I001 NeedsEvidence、Confirmed0，支持/配置/映射及父验收Unknown未勾。NotRun，不等价、不推缺实现、不修复；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。

无本页本地#if；DBG_CODE/诊断宏不是新方法。清单建立时10体全未审为历史，不凭体内调用拓展本批。下一页继续M011。
