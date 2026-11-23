# C05 方法库存 001

前缀、候选根A及配置边界见[types](types-c05.md)。ID=M01-F056-Mnnn；SourceLocated；全部CandidateOnly / NeedsEvidence；声明去重不另计。

| ID | 完整签名 | cpp完整体 / h声明 | 候选入口（A下）或待证 | review |
|---|---|---|---|---|
| M001 | SampleScheduler::SampleScheduler(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine) | 12–43 / 28–31 | IndependentVideoPlaybackOwner字段及构造9–49/81–88、IndependentVideoFrameOwner字段5–11；初始队列/时间/引用映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M001.md)全文写后回读 |
| M002 | SampleScheduler::~SampleScheduler(void) | 45–53 / 33–35 | IndependentVideoPlaybackOwner.CloseAsync305–325/清理367–386、IndependentVideoFrameOwner.Dispose84–89；释放/线程映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M002.md)全文写后回读 |
| M003 | HRESULT SampleScheduler::Init(void) | 64–81 / 37–40 | IndependentVideoPlaybackOwner构造81–88、MediaFoundationSample.Create34–67；错误映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M003.md)全文写后回读 |
| M004 | HRESULT SampleScheduler::GetCompositionSample(__in LONGLONG currentTime, __inout LONGLONG *pLastCompositionSampleTime, __deref_out CMFMediaBuffer **ppCMFMediaBuffer, __out BOOL *pIsNewFrame) | 83–153 / 58–64 | IndependentVideoFrameOwner.Acquire35–82；每资源时间/VideoSlave调用责任仍待证，未宣称核读该链 | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M004.md)全文写后回读 |
| M005 | HRESULT SampleScheduler::ReturnCompositionSample(__out bool *pShouldSignalMixer) | 156–181 / 66–69 | IndependentVideoFrameOwner35–44/71–89；实际逐次帧归还/冻结/唤醒入口NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M005.md)全文写后回读 |
| M006 | HRESULT SampleScheduler::ClockPaused(__in LONGLONG currentTime) | 192–225 / 51–54 | IndependentVideoPlaybackOwner.SetPlayingAsync187–195/Enqueue90–105；冻结/时间/通知NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M006.md)全文写后回读 |
| M007 | HRESULT SampleScheduler::ClockStarted(void) | 236–271 / 46–49 | IndependentVideoPlaybackOwner.SetPlayingAsync；解冻NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M007.md)全文写后回读 |
| M008 | HRESULT SampleScheduler::GetMixSample(__in LONGLONG currentTime, __out IMFSample **ppIMFSample) | 286–320 / 71–75 | MediaFoundationSample.Create、IndependentVideoPlaybackOwner采样循环；NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C05-M008.md)全文写后回读 |

known8、Reviewed8、NotReviewed0；C05 Reviewed16/known23、NotReviewed7，声明支持2未勾；M01 Reviewed889/known896（当前M012–M016登记见库存002；本页无新增方法计数）；M007–M011五报告各1–11已逐份全文回读、真实框已勾，本次仅同步既有登记，不新增审查、不重复计数、known新增0；[真实框](../../checklists/m01-av/methods-c05-001.md)。五N01 CandidateOnly / NeedsEvidence、Confirmed0，不推不等价、缺实现或NotImplemented，不修复。支持/实际配置及C05/M01/全部13模块第二阶段父验收Unknown未勾；完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。
