# B03 方法1/2：构造与基础状态

[类型/配置/完整文件清单](types-b03.md) · [下页](methods-b03-002.md) · [签名框](../../checklists/m01-av/methods-b03.md)
S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/；定义SharedState.cpp，声明SharedState.h；全部owner F058，F059声明去重。C0候选入口见types；每行source=SourceLocated，精确candidate映射=NeedsEvidence；M001–M028已注明Reviewed，本组无剩余NotReviewed，执行NotRun。

| methodId | 完整签名 | cpp定义 / h声明 | review |
|---|---|---|---|
| M01-F058-M001 | SharedState::SharedState(void) | 9–23 / 16–18 | Reviewed / RelatedCandidate / NeedsEvidence；[独立review](../../reviews/m01-av/M01-B03-M001.md)已全文回读 |
| M01-F058-M002 | HRESULT SharedState::Init(void) | 25–32 / 20–23 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M002-M006.md#m002--hresult-sharedstateinitvoid)已全文回读 |
| M01-F058-M003 | UINT SharedState::GetNaturalWidth(void) | 34–43 / 25–28 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M002-M006.md#m003--uint-sharedstategetnaturalwidthvoid)已全文回读 |
| M01-F058-M004 | void SharedState::SetNaturalWidth(__in UINT width) | 45–54 / 30–33 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M002-M006.md#m004--void-sharedstatesetnaturalwidth__in-uint-width)已全文回读 |
| M01-F058-M005 | UINT SharedState::GetNaturalHeight(void) | 56–65 / 35–38 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M002-M006.md#m005--uint-sharedstategetnaturalheightvoid)已全文回读 |
| M01-F058-M006 | void SharedState::SetNaturalHeight(__in UINT height) | 67–76 / 40–43 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M002-M006.md#m006--void-sharedstatesetnaturalheight__in-uint-height)已全文回读 |
| M01-F058-M007 | bool SharedState::GetIsBuffering(void) | 78–87 / 45–48 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M007-M011.md#m007--bool-sharedstategetisbufferingvoid)已全文回读 |
| M01-F058-M008 | void SharedState::SetIsBuffering(__in bool isBuffering) | 89–98 / 50–53 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M007-M011.md#m008--void-sharedstatesetisbuffering__in-bool-isbuffering)已全文回读 |
| M01-F058-M009 | bool SharedState::GetCanPause(void) | 100–109 / 55–58 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M007-M011.md#m009--bool-sharedstategetcanpausevoid)已全文回读 |
| M01-F058-M010 | void SharedState::SetCanPause(__in bool canPause) | 111–120 / 60–63 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M007-M011.md#m010--void-sharedstatesetcanpause__in-bool-canpause)已全文回读 |
| M01-F058-M011 | bool SharedState::GetHasVideo(void) | 122–131 / 65–68 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B03-M007-M011.md#m011--bool-sharedstategethasvideovoid)已全文回读 |
| M01-F058-M012 | void SharedState::SetHasVideo(__in bool hasVideo) | 133–142 / 70–73 | Reviewed / RelatedCandidate / NeedsEvidence；[M012独立段](../../reviews/m01-av/M01-B03-M012-M016.md#m012--void-sharedstatesethasvideo__in-bool-hasvideo)已全文回读 |
| M01-F058-M013 | bool SharedState::GetHasAudio(void) | 144–153 / 75–78 | Reviewed / RelatedCandidate / NeedsEvidence；[M013独立段](../../reviews/m01-av/M01-B03-M012-M016.md#m013--bool-sharedstategethasaudiovoid)已全文回读 |
| M01-F058-M014 | void SharedState::SetHasAudio(__in bool hasAudio) | 155–164 / 80–83 | Reviewed / RelatedCandidate / NeedsEvidence；[M014独立段](../../reviews/m01-av/M01-B03-M012-M016.md#m014--void-sharedstatesethasaudio__in-bool-hasaudio)已全文回读 |

两页28/28定义已展开；B03 Reviewed28/28，累计Reviewed377 / known377，本组余0项NotReviewed。[M027–M028报告](../../reviews/m01-av/M01-B03-M027-M028.md)两独立段已全文回读，真实两框及下页两行已核对登记，关联[I013](../../issues/m01-av/M01-AV-I013.md)；仅落盘已核结论，不新增源码调查或支持计数。两项SourceLocated / Reviewed / RelatedCandidate / mapping及finding NeedsEvidence，非Equivalent/Passed，Confirmed0、NotImplemented0。known377不是完整M01分母；父支持/实例/配置/CandidateOnly/候选闭包/验收Unknown，父框不勾；执行NotRun，不修复，全部13模块第二阶段全完成且另获授权前Stage3GlobalLocked。下一仅计划名：B04，不展开。
