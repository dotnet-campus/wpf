# M01 E07 完整签名框002：M011–M017

[001/父门](methods-e07.md) · [003](methods-e07-003.md) · [inventory002](../../inventory/m01-av/methods-e07-002.md)
Owner M01-F053=core/av/samplequeue.cpp；M011–M013按[五段报告](../../reviews/m01-av/M01-E07-M009-M013.md)1–35全文写后回读后勾选；M014–M017各按下列独立报告全文回读后完成，既有Reviewed不重复审查或计数。当前计数仅见[review index](../../reviews/m01-av/index.md)。

- [x] M01-F053-M011 `HRESULT SampleQueue::GetCompositionSample(__in bool rechooseSample, __in LONGLONG currentTime, __deref_out IMFSample **ppISample)` — cpp757–863；Reviewed；报告M011段，825–848本地#if DBG诊断；I001/M011-N01 NeedsEvidence。
- [x] M01-F053-M012 `HRESULT SampleQueue::RechooseCompositionSampleFromMixerThread(__in LONGLONG currentTime)` — cpp868–931；Reviewed；报告M012段，I001/M012-N01 NeedsEvidence。
- [x] M01-F053-M013 `void SampleQueue::PauseCompositionSample(__in LONGLONG currentTime, __in bool allowForwardSamples)` — cpp945–1013；Reviewed；报告M013段，I001/M013-N01 NeedsEvidence。
- [x] M01-F053-M014 `void SampleQueue::UnpauseCompositionSample(void)` — cpp1025–1083；[独立报告](../../reviews/m01-av/M01-E07-M014.md)1–24已全文写后回读；Reviewed，I001/M014-N01 NeedsEvidence；仅解除kNoPauseSample，其他槽保留，MixerThread提交重试。
- [x] M01-F053-M015 `HRESULT SampleQueue::ReturnCompositionSample(__out bool *pSignalMixer)` — cpp1098–1173；[独立报告](../../reviews/m01-av/M01-E07-M015.md)1–25全文写后回读；Reviewed；归还占用/提交重试后输出信号、引用与通知分层；I001/M015-N01 CandidateOnly/NeedsEvidence。
- [x] M01-F053-M016 `HRESULT SampleQueue::GetStateView(__in SampleThreads::Enum thread, __out SampleQueue::StateViewLogicalSample *pStateView)` — cpp1193–1279；[独立报告](../../reviews/m01-av/M01-E07-M016.md)全文写后回读；Reviewed；三视图预留/CAS/失败输出，I001/M016-N01 NeedsEvidence。
- [x] M01-F053-M017 `bool SampleQueue::ApplyStateView(__in SampleThreads::Enum thread, __in SampleQueue::StateViewLogicalSample basedOnStateView)` — cpp1296–1354；[独立报告](../../reviews/m01-av/M01-E07-M017.md)全文写后回读；Reviewed；continuity/CAS拒绝仍释放占用，I001/M017-N01 NeedsEvidence。

候选CandidateOnly/NeedsEvidence见inventory；不据名称推等价或缺实现。支持/配置/映射与父验收Unknown未勾；NotRun，Stage3GlobalLocked至全13模块二阶段完成且另获授权。
