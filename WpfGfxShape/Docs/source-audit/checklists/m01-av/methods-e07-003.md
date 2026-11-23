# M01 E07 完整签名框003：M018–M025

[001/父门](methods-e07.md) · [002](methods-e07-002.md) · [inventory003](../../inventory/m01-av/methods-e07-003.md)
Owner M01-F053=core/av/samplequeue.cpp；方法状态逐项见下，当前进度仅见[唯一review index](../../reviews/m01-av/index.md)。static是声明修饰，不新增体；F055六inline归E08。

- [x] M01-F053-M018 `HRESULT SampleQueue::AllocateSample(__out IMFSample **ppISample)` — cpp1366–1416；[独立报告](../../reviews/m01-av/M01-E07-M018.md)1–24全文写后回读；Reviewed；格式/设备surface、sample与EVR引用及失败释放有限对照，I001/M018-N01 CandidateOnly/NeedsEvidence；M019仅Cleanup必要局部，不计审查。
- [x] M01-F053-M019 `void SampleQueue::ReleaseSample(__deref_inout IMFSample **ppISample)`（static）— cpp1427–1441；[报告M019段](../../reviews/m01-av/M01-E07-M019-M021.md)全文写后回读；Reviewed；COM/EVR计数及候选Close有限局部，I001/M019-N01 CandidateOnly/NeedsEvidence。
- [x] M01-F053-M020 `void SampleQueue::CalculateNextTime(__in SampleQueue::StateViewLogicalSample sampleView, __in LONGLONG currentTime, __out LONGLONG *pLastTime, __out LONGLONG *pNextTime) const` — cpp1457–1497；[报告M020段](../../reviews/m01-av/M01-E07-M019-M021.md)全文写后回读；Reviewed；严格next/等时last、哨兵及单pending局部，I001/M020-N01 CandidateOnly/NeedsEvidence。
- [x] M01-F053-M021 `HRESULT SampleQueue::ValidateAndGetMixSample(__in BYTE sampleToUse, __out IMFSample **ppISample)` — cpp1511–1600；复杂单方法独立核读；[报告M021段](../../reviews/m01-av/M01-E07-M019-M021.md)全文写后回读；Reviewed；continuity替换/复用、引用与失败输出局部，I001/M021-N01 CandidateOnly/NeedsEvidence。
- [x] M01-F053-M022 `void SampleQueue::DumpState(__in PCSTR method, __in const SampleQueue::StateView &startStateView, __in const SampleQueue::StateView &endStateView, __in LONGLONG currentTime)` — cpp1611–1622；[独立报告](../../reviews/m01-av/M01-E07-M022.md)全文写后回读；Reviewed；诊断调用顺序及候选队列/计数局部，I001/M022-N01 CandidateOnly/NeedsEvidence。
- [x] M01-F053-M023 `void SampleQueue::DumpSamples(__in const SampleQueue::StateView &startStateView, __in const SampleQueue::StateView &endStateView)` — cpp1633–1659；[独立报告](../../reviews/m01-av/M01-E07-M023.md)全文写后回读；Reviewed；双视图日志与候选复位/快照局部，I001/M023-N01 CandidateOnly/NeedsEvidence。
- [x] M01-F053-M024 `void SampleQueue::DumpTime(__in PCSTR method, __in LONGLONG currentTime)` — cpp1670–1683；[独立报告](../../reviews/m01-av/M01-E07-M024.md)全文写后回读；Reviewed；原样时间日志及候选时钟/锁局部，I001/M024-N01 CandidateOnly/NeedsEvidence。
- [x] M01-F053-M025 `BYTE SampleQueue::ChooseCompositionSample(__in bool rechooseSample, __in bool allowForwardSamples, __in LONGLONG currentTime, __in const SampleQueue::StateView &stateView)` — cpp1694–1782；[独立报告](../../reviews/m01-av/M01-E07-M025.md)全文写后回读；Reviewed；复杂单方法；过去/未来/保留/暂停选帧及候选单pending/复位/计数/锁局部，I001/M025-N01 CandidateOnly/NeedsEvidence。

三页唯一方法ID M001–M025共25；未审不勾。无本地#if，诊断定义保留。CandidateOnly/NeedsEvidence，不推等价或缺实现。支持/配置/父门Unknown未勾，NotRun；Stage3GlobalLocked至全13模块二阶段完成且另获授权。
