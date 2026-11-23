# C04 方法库存 002

源前缀/候选A、B见[types](types-c04.md)。methodId=M01-F050-Mnnn；source=SourceLocated；全部CandidateOnly / NeedsEvidence。

| ID | 完整签名 | cpp完整体 / h声明 | 候选入口或待证 | review |
|---|---|---|---|---|
| M008 | void PresenterWrapper::BeginStopToPauseFreeze(void) | 134–156 / 47–50 | A/B停止转暂停映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M008.md) |
| M009 | void PresenterWrapper::EndStopToPauseFreeze(bool doFlush) | 158–180 / 52–55 | A/B解冻及flush映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M009.md) |
| M010 | HRESULT PresenterWrapper::GetSurfaceRenderer(__deref_out_opt IAVSurfaceRenderer **ppISurfaceRenderer) | 182–208 / 60–63 | B IVideoSurfaceRendererProvider.GetSurfaceRenderer声明14；实际provider映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M010.md) |
| M011 | DWORD PresenterWrapper::DisplayWidth(void) | 210–233 / 68–71 | A/B尺寸入口NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M011.md) |
| M012 | DWORD PresenterWrapper::DisplayHeight(void) | 235–258 / 73–76 | IndependentVideoPlaybackOwner.CaptureMetadata294–303；尺寸入口映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M012.md) |
| M013 | void PresenterWrapper::SetPresenter(__in EvrPresenterObj *pEvrPresenter) | 260–306 / 78–81 | B ProcessUpdate51–114及OnFinalRelease212–232；presenter替换映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M013.md) |

本页known6、Reviewed6（M008–M013）、NotReviewed0；[真实框](../../checklists/m01-av/methods-c04-002.md)。候选仅定位不是已审；枚举不作行为结论。父支持/配置/映射Unknown未勾；NotRun；Stage3GlobalLocked。
