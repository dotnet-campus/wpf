# C05 方法库存 002

源/候选根A见[types](types-c05.md)；ID=M01-F056-Mnnn。SourceLocated；全部CandidateOnly / NeedsEvidence，支持读取不算审查。

| ID | 完整签名 | cpp完整体 / h声明 | 候选入口（A下）或待证 | review |
|---|---|---|---|---|
| M009 | HRESULT SampleScheduler::ReturnMixSample(__in LONGLONG currentTime) | 332–427 / 77–80 | IndependentVideoPlaybackOwner采样循环/IndependentVideoFrameOwner发布；NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M009.md)全文写后回读 |
| M010 | void SampleScheduler::Flush(__in LONGLONG currentTime) | 438–476 / 82–85 | IndependentVideoPlaybackOwner.SeekAsync；队列/时间清空NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M010.md)全文写后回读 |
| M011 | LONGLONG SampleScheduler::CalculateNextCallbackTime(__in LONGLONG currentTime) | 489–534 / 87–90 | IndependentVideoPlaybackOwner PTS等待；NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M011.md)全文写后回读 |
| M012 | void SampleScheduler::NotifyCompositionIfNecessary(__in LONGLONG currentTime) | 546–577 / 92–95 | IndependentVideoPlaybackOwner调度通知；NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M012.md)全文回读1–13 |
| M013 | HRESULT SampleScheduler::InvalidateDevice(__in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice, __in D3DDEVTYPE deviceType) | 588–626 / 97–102 | IndependentVideoFrameOwner资源失效入口NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M013.md)全文回读1–12 |
| M014 | HRESULT SampleScheduler::ChangeMediaType(__in_opt IMFVideoMediaType *pIMediaType) | 639–709 / 104–107 | IndependentVideoPlaybackOwner格式/帧间隔入口NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M014.md)全文回读1–12 |
| M015 | void SampleScheduler::BeginScrub(void) | 725–750 / 113–116 | IndependentVideoPlaybackOwner.SeekAsync；等待新帧NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M015.md)全文回读1–12 |
| M016 | void SampleScheduler::EndScrub(void) | 762–782 / 118–121 | IndependentVideoPlaybackOwner.SeekAsync/SetPlayingAsync及Pump完成/错误清理；NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M016.md)实际写入后全文回读1–12 |

known8、Reviewed8、NotReviewed0；C05 Reviewed16/known23、NotReviewed7，声明支持2未勾；M01 Reviewed889/known896。先全文核读M012–M015四份既有报告并登记至888/known896、C05 15/23，再实际写入并全文回读M016报告后登记[真实框](../../checklists/m01-av/methods-c05-002.md)至889/known896、C05 16/23；本批新增Reviewed5、known0，各方法仅计一次；支持不另计。N01 CandidateOnly / NeedsEvidence、Confirmed0，不推不等价、缺实现、NotImplemented、Equivalent或Passed，不修复。支持/实际配置及C05/M01/全部13模块第二阶段父验收Unknown未勾；完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。下一M017 `void SampleScheduler::BeginFakePause(void)`仅清单，未审未勾不计。
