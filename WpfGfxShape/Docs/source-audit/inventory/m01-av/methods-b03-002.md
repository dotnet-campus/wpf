# B03 方法2/2：长度、进度与超时状态

[上页](methods-b03.md) · [类型/配置](types-b03.md) · [签名框](../../checklists/m01-av/methods-b03.md)
路径/owner/候选C0同上页；各行source=SourceLocated，精确candidate映射=NeedsEvidence；未审均NotReviewed，不以清单阅读冒充review。定义SharedState.cpp / 声明SharedState.h。

| methodId | 完整签名 | cpp定义 / h声明 | review |
|---|---|---|---|
| M01-F058-M015 | LONGLONG SharedState::GetLength(void) | 166–175 / 85–88 | Reviewed / RelatedCandidate / NeedsEvidence；[M015独立段](../../reviews/m01-av/M01-B03-M012-M016.md#m015--longlong-sharedstategetlengthvoid)已全文回读 |
| M01-F058-M016 | void SharedState::SetLength(__in LONGLONG length) | 177–186 / 90–93 | Reviewed / RelatedCandidate / NeedsEvidence；[M016独立段](../../reviews/m01-av/M01-B03-M012-M016.md#m016--void-sharedstatesetlength__in-longlong-length)已全文回读 |
| M01-F058-M017 | double SharedState::GetDownloadProgress(void) | 188–197 / 95–98 | Reviewed / RelatedCandidate / NeedsEvidence；[独立报告](../../reviews/m01-av/M01-B03-M017.md)已全文回读 |
| M01-F058-M018 | void SharedState::SetDownloadProgress(__in double downloadProgress) | 199–210 / 100–103 | Reviewed / RelatedCandidate / NeedsEvidence；[独立报告](../../reviews/m01-av/M01-B03-M018.md)已全文回读 |
| M01-F058-M019 | double SharedState::GetBufferingProgress(void) | 212–221 / 105–108 | Reviewed / RelatedCandidate / NeedsEvidence；[独立报告](../../reviews/m01-av/M01-B03-M019.md)已全文回读 |
| M01-F058-M020 | void SharedState::SetBufferingProgress(__in double bufferingProgress) | 223–234 / 110–113 | Reviewed / RelatedCandidate / NeedsEvidence；[独立报告](../../reviews/m01-av/M01-B03-M020.md)已全文回读 |
| M01-F058-M021 | LONGLONG SharedState::GetPosition(void) | 236–245 / 115–118 | Reviewed / RelatedCandidate / NeedsEvidence；[独立报告](../../reviews/m01-av/M01-B03-M021.md)已全文回读 |
| M01-F058-M022 | void SharedState::SetPosition(__in LONGLONG position) | 247–258 / 120–123 | Reviewed / RelatedCandidate / NeedsEvidence；[M022独立段](../../reviews/m01-av/M01-B03-M022-M026.md#m022--void-sharedstatesetposition__in-longlong-position)已全文回读 |
| M01-F058-M023 | LONGLONG SharedState::GetTimedOutPosition(void) | 260–276 / 125–128 | Reviewed / RelatedCandidate / NeedsEvidence；[M023独立段](../../reviews/m01-av/M01-B03-M022-M026.md#m023--longlong-sharedstategettimedoutpositionvoid)已全文回读 |
| M01-F058-M024 | void SharedState::SetTimedOutPosition(__in LONGLONG position) | 278–287 / 130–133 | Reviewed / RelatedCandidate / NeedsEvidence；[M024独立段](../../reviews/m01-av/M01-B03-M022-M026.md#m024--void-sharedstatesettimedoutposition__in-longlong-position)已全文回读 |
| M01-F058-M025 | double SharedState::GetTimedOutDownloadProgress(void) | 289–305 / 135–138 | Reviewed / RelatedCandidate / NeedsEvidence；[M025独立段](../../reviews/m01-av/M01-B03-M022-M026.md#m025--double-sharedstategettimedoutdownloadprogressvoid)已全文回读 |
| M01-F058-M026 | void SharedState::SetTimedOutDownloadProgress(__in double downloadProgress) | 307–316 / 140–143 | Reviewed / RelatedCandidate / NeedsEvidence；[M026独立段](../../reviews/m01-av/M01-B03-M022-M026.md#m026--void-sharedstatesettimedoutdownloadprogress__in-double-downloadprogress)已全文回读 |
| M01-F058-M027 | double SharedState::GetTimedOutBufferingProgress(void) | 318–334 / 145–148 | Reviewed / RelatedCandidate / NeedsEvidence；[M027独立段](../../reviews/m01-av/M01-B03-M027-M028.md#m027--double-sharedstategettimedoutbufferingprogressvoid)已全文回读 |
| M01-F058-M028 | void SharedState::SetTimedOutBufferingProgress(__in double bufferingProgress) | 336–345 / 150–153 | Reviewed / RelatedCandidate / NeedsEvidence；[M028独立段](../../reviews/m01-av/M01-B03-M027-M028.md#m028--void-sharedstatesettimedoutbufferingprogress__in-double-bufferingprogress)已全文回读 |

B03 Reviewed28/28（M001–M028已独立交付，本组余0项NotReviewed）；累计Reviewed377 / known377，known377不是完整M01分母。M027–M028报告两独立段已全文回读后登记真实两框及本页两行，关联[I013](../../issues/m01-av/M01-AV-I013.md)；仅落盘已核结论，不新增源码调查或支持计数。两项均SourceLocated / Reviewed / RelatedCandidate / mapping及finding NeedsEvidence，非Equivalent/Passed，Confirmed0、NotImplemented0。超时缓冲覆盖读写与候选状态0/1查询的精确责任及发布/失败可见值待证。父支持/实例/配置/CandidateOnly/候选双向闭包/验收Unknown，父框不勾；执行NotRun，不修复，全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked。下一仅计划名：B04，不展开。
