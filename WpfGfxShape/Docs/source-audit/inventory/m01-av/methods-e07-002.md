# M01 E07 方法002：composition及状态视图

[类型/去重/父门](types-e07.md) · [001](methods-e07-001.md) · [003](methods-e07-003.md) · [签名框](../../checklists/m01-av/methods-e07.md)
Owner M01-F053=core/av/samplequeue.cpp；行号为定义起始。候选均CandidateOnly/NeedsEvidence，不能凭命名替代合同。

| ID（前缀M01-F053-） | 完整限定签名 | 定义起始 | 状态/候选入口 |
|---|---|---|---|
| M011 | `HRESULT SampleQueue::GetCompositionSample(__in bool rechooseSample, __in LONGLONG currentTime, __deref_out IMFSample **ppISample)` | 757–863 | Reviewed；[报告M011段](../../reviews/m01-av/M01-E07-M009-M013.md)1–35全文写后回读；选槽/占用/提交后AddRef/无帧错误，对照FrameOwner.Acquire快照及SystemVideoSample.Close释放局部；825–848 DBG诊断；CandidateOnly，I001/M011-N01 NeedsEvidence |
| M012 | `HRESULT SampleQueue::RechooseCompositionSampleFromMixerThread(__in LONGLONG currentTime)` | 868–931 | Reviewed；同报告M012段；mixer重选及无效选槽不改旧值，对照Tick/Publish直接发布；CandidateOnly，I001/M012-N01 NeedsEvidence |
| M013 | `void SampleQueue::PauseCompositionSample(__in LONGLONG currentTime, __in bool allowForwardSamples)` | 945–1013 | Reviewed；同报告M013段；暂停保留/未来帧参数/kNoPauseSample，对照SetPlayingAsync及快照局部；CandidateOnly，I001/M013-N01 NeedsEvidence |
| M014 | `void SampleQueue::UnpauseCompositionSample(void)` | 1025–1083 | Reviewed；[独立报告](../../reviews/m01-av/M01-E07-M014.md)1–24全文写后回读、真实框已勾；仅kNoPauseSample改invalid/其余保留/提交重试，对照SetPlayingAsync命令队列、锁及Frame时间局部；CandidateOnly，I001/M014-N01 NeedsEvidence |
| M015 | `HRESULT SampleQueue::ReturnCompositionSample(__out bool *pSignalMixer)` | 1098–1173 | Reviewed；[独立报告](../../reviews/m01-av/M01-E07-M015.md)1–25全文写后回读，真实框已勾；归还占用/提交后输出信号，对照SystemVideoSample.Close、FrameOwner快照及Playback队列/事件必要局部；CandidateOnly，I001/M015-N01 NeedsEvidence，不以Dispose当同义 |
| M016 | `HRESULT SampleQueue::GetStateView(__in SampleThreads::Enum thread, __out SampleQueue::StateViewLogicalSample *pStateView)` | 1193–1279 | Reviewed；[独立报告](../../reviews/m01-av/M01-E07-M016.md)全文写后回读，真实框已勾；三视图预留/CAS及失败输出，对照Frame锁内快照和Playback线程/单pending/命令错误局部；I001/M016-N01 CandidateOnly/NeedsEvidence |
| M017 | `bool SampleQueue::ApplyStateView(__in SampleThreads::Enum thread, __in SampleQueue::StateViewLogicalSample basedOnStateView)` | 1296–1354 | Reviewed；[独立报告](../../reviews/m01-av/M01-E07-M017.md)全文回读，真实框已勾；continuity失配仍释放占用并推进连续号、CAS重算，对照Frame发布及Playback单pending/锁/异常局部；I001/M017-N01 CandidateOnly/NeedsEvidence |

本地#if仅M011；DBG_CODE为体内诊断；嵌套类型限定不新增重载。当前进度及续接仅见[唯一review index](../../reviews/m01-av/index.md)，本页不复制可变计数或调度。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。支持/配置/映射及父验收Unknown未勾；NotRun，不等价、不推缺实现、不修复，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。
