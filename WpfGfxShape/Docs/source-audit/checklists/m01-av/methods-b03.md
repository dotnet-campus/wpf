# B03 精确方法框

[完整文件/类型](../../inventory/m01-av/types-b03.md) · [清单1](../../inventory/m01-av/methods-b03.md) · [清单2](../../inventory/m01-av/methods-b03-002.md)
框仅表示独立review落盘并全文回读，不表示Equivalent/Passed。source均SourceLocated；候选C0入口见types，每项精确方法映射NeedsEvidence，未审NotReviewed。

- [x] M01-F058-M001 `SharedState::SharedState(void)` — [独立review已写入全文回读](../../reviews/m01-av/M01-B03-M001.md)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M002 `HRESULT SharedState::Init(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M002-M006.md#m002--hresult-sharedstateinitvoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M003 `UINT SharedState::GetNaturalWidth(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M002-M006.md#m003--uint-sharedstategetnaturalwidthvoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M004 `void SharedState::SetNaturalWidth(__in UINT width)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M002-M006.md#m004--void-sharedstatesetnaturalwidth__in-uint-width)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M005 `UINT SharedState::GetNaturalHeight(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M002-M006.md#m005--uint-sharedstategetnaturalheightvoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M006 `void SharedState::SetNaturalHeight(__in UINT height)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M002-M006.md#m006--void-sharedstatesetnaturalheight__in-uint-height)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M007 `bool SharedState::GetIsBuffering(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M007-M011.md#m007--bool-sharedstategetisbufferingvoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M008 `void SharedState::SetIsBuffering(__in bool isBuffering)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M007-M011.md#m008--void-sharedstatesetisbuffering__in-bool-isbuffering)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M009 `bool SharedState::GetCanPause(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M007-M011.md#m009--bool-sharedstategetcanpausevoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M010 `void SharedState::SetCanPause(__in bool canPause)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M007-M011.md#m010--void-sharedstatesetcanpause__in-bool-canpause)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M011 `bool SharedState::GetHasVideo(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M007-M011.md#m011--bool-sharedstategethasvideovoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M012 `void SharedState::SetHasVideo(__in bool hasVideo)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M012-M016.md#m012--void-sharedstatesethasvideo__in-bool-hasvideo)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M013 `bool SharedState::GetHasAudio(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M012-M016.md#m013--bool-sharedstategethasaudiovoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M014 `void SharedState::SetHasAudio(__in bool hasAudio)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M012-M016.md#m014--void-sharedstatesethasaudio__in-bool-hasaudio)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M015 `LONGLONG SharedState::GetLength(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M012-M016.md#m015--longlong-sharedstategetlengthvoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M016 `void SharedState::SetLength(__in LONGLONG length)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M012-M016.md#m016--void-sharedstatesetlength__in-longlong-length)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M017 `double SharedState::GetDownloadProgress(void)` — [独立报告已全文回读](../../reviews/m01-av/M01-B03-M017.md)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M018 `void SharedState::SetDownloadProgress(__in double downloadProgress)` — [独立报告已全文回读](../../reviews/m01-av/M01-B03-M018.md)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M019 `double SharedState::GetBufferingProgress(void)` — [独立报告已全文回读](../../reviews/m01-av/M01-B03-M019.md)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M020 `void SharedState::SetBufferingProgress(__in double bufferingProgress)` — [独立报告已全文回读](../../reviews/m01-av/M01-B03-M020.md)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M021 `LONGLONG SharedState::GetPosition(void)` — [独立报告已全文回读](../../reviews/m01-av/M01-B03-M021.md)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M022 `void SharedState::SetPosition(__in LONGLONG position)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M022-M026.md#m022--void-sharedstatesetposition__in-longlong-position)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M023 `LONGLONG SharedState::GetTimedOutPosition(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M022-M026.md#m023--longlong-sharedstategettimedoutpositionvoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M024 `void SharedState::SetTimedOutPosition(__in LONGLONG position)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M022-M026.md#m024--void-sharedstatesettimedoutposition__in-longlong-position)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M025 `double SharedState::GetTimedOutDownloadProgress(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M022-M026.md#m025--double-sharedstategettimedoutdownloadprogressvoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M026 `void SharedState::SetTimedOutDownloadProgress(__in double downloadProgress)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M022-M026.md#m026--void-sharedstatesettimedoutdownloadprogress__in-double-downloadprogress)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M027 `double SharedState::GetTimedOutBufferingProgress(void)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M027-M028.md#m027--double-sharedstategettimedoutbufferingprogressvoid)，RelatedCandidate / NeedsEvidence
- [x] M01-F058-M028 `void SharedState::SetTimedOutBufferingProgress(__in double bufferingProgress)` — [独立段已全文回读](../../reviews/m01-av/M01-B03-M027-M028.md#m028--void-sharedstatesettimedoutbufferingprogress__in-double-bufferingprogress)，RelatedCandidate / NeedsEvidence

B03 28/28，累计Reviewed377 / known377，本组余0项NotReviewed；M027–M028两独立段已全文回读后勾真实两框，关联[I013](../../issues/m01-av/M01-AV-I013.md)。真实签名为一getter一setter。known377不是完整M01分母；支持不重计，非Equivalent/Passed，Confirmed0、NotImplemented0。配置/支持/实例/CandidateOnly/候选闭包/父验收Unknown，父项不勾；全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked，NotRun，不修复。下一仅计划名：B04，不展开。
