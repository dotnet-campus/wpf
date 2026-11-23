# C05 方法库存 003

源/候选根A见[types](types-c05.md)。M017–M023 ID=M01-F056-Mnnn；M024/M025 ID=M01-F057-M024/M025，仅声明。SourceLocated；全部CandidateOnly / NeedsEvidence。

| ID | 完整签名 | cpp完整体 / h声明 | 候选入口（A下）或待证 | review |
|---|---|---|---|---|
| M017 | void SampleScheduler::BeginFakePause(void) | 794–824 / 123–126 | IndependentVideoPlaybackOwner.SetPlayingAsync；冻结NeedsEvidence | Reviewed；[报告/N01](../../reviews/m01-av/M01-C05-M017.md) |
| M018 | void SampleScheduler::EndFakePause(void) | 836–873 / 128–131 | IndependentVideoPlaybackOwner.SetPlayingAsync；解冻NeedsEvidence | Reviewed；[报告/N01](../../reviews/m01-av/M01-C05-M018.md) |
| M019 | void SampleScheduler::BeginStopToPauseFreeze(void) | 885–926 / 133–136 | IndependentVideoPlaybackOwner.SetPlayingAsync；停止转暂停NeedsEvidence | Reviewed；[报告/N01](../../reviews/m01-av/M01-C05-M019.md) |
| M020 | void SampleScheduler::EndStopToPauseFreeze(bool doFlush) | 938–973 / 138–141 | IndependentVideoPlaybackOwner.SeekAsync/SetPlayingAsync；NeedsEvidence | Reviewed；[报告/N01](../../reviews/m01-av/M01-C05-M020.md) |
| M021 | HRESULT SampleScheduler::GetCompositionSampleFromQueue(__in LONGLONG currentTime, __deref_out IMFSample **ppIMFSample) | 992–1013 / 161–165 | IndependentVideoFrameOwner.Acquire；队列选择NeedsEvidence | Reviewed；[报告/N01](../../reviews/m01-av/M01-C05-M021.md) |
| M022 | LONGLONG SampleScheduler::CalculateNextCompositionNotificationTime(void) | 1025–1064 / 167–170 | IndependentVideoPlaybackOwner.Tick389–420；通知水位/PTS等待NeedsEvidence | Reviewed；[报告/N01](../../reviews/m01-av/M01-C05-M022.md) |
| M023 | void SampleScheduler::AvalonShutdown(void) | 1079–1088 / 143–146 | IndependentVideoPlaybackOwner.CloseAsync305–319、WaitForExitAsync321–325、Run327–387；局部/整体关闭NeedsEvidence，非已证Dispose映射 | Reviewed；[报告/N01](../../reviews/m01-av/M01-C05-M023.md) |
| M024 | SampleScheduler::SampleScheduler(__in const SampleScheduler &) | 无本地体 / 152–154 | private禁拷贝声明；候选复制约束NeedsEvidence | DeclarationSupport / Unknown（不计known或Reviewed） |
| M025 | SampleScheduler & SampleScheduler::operator=(__in const SampleScheduler &) | 无本地体 / 156–159 | private禁赋值声明；候选复制约束NeedsEvidence | DeclarationSupport / Unknown（不计known或Reviewed） |

可执行known7、Reviewed7、NotReviewed0；声明支持2另列未勾，不计可执行分母。先将M017–M021既有报告各全文1–12核读并核对已勾签名，补登记不重审，累计M01 Reviewed894/known896、C05 Reviewed21/known23；随后只新审M022/M023，两份独立短报告实际写入并各全文1–12回读后勾[真实框](../../checklists/m01-av/methods-c05-003.md)，累计M01 Reviewed896/known896、C05 Reviewed23/known23、NotReviewed0。known新增0、七方法各计一次，新审仅2；支持读取不另计。各N01仍NeedsEvidence、Confirmed0；仅声明不判缺实现，不推Equivalent/Passed/不等价；配置/支持/C05/M01/全部13模块第二阶段父验收Unknown未勾；完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅文档，不修复。
