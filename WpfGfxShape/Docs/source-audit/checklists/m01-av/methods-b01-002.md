# B01 完整签名框2/2

[前页](methods-b01.md) · [inventory](../../inventory/m01-av/methods-b01-002.md)
M007及M008–M012均有限静态Reviewed；五独立段[批页](../../reviews/m01-av/M01-B01-M008-M012.md)已实际写入并全文回读后才勾，不以读完文件替代方法审查。

- [x] M01-F045-M007 `void PlayerState::Clear(void)` — [review](../../reviews/m01-av/M01-B01-M007.md)已实际写入并全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M008 `HRESULT PlayerState::Copy(__out PlayerState *dst) const` — [独立段](../../reviews/m01-av/M01-B01-M008-M012.md)已写入全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M009 `void PlayerState::DumpPlayerState(__in UINT uiID, __in char *description) const` — [独立段](../../reviews/m01-av/M01-B01-M008-M012.md)已写入全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M010 `bool operator==(__in PlayerState &ps1, __in PlayerState &ps2)` — [独立段](../../reviews/m01-av/M01-B01-M008-M012.md)已写入全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M011 `bool operator!=(__in PlayerState &ps1, __in PlayerState &ps2)` — [独立段](../../reviews/m01-av/M01-B01-M008-M012.md)已写入全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M012 `bool AreStringsEqual(__in_opt const wchar_t *s1, __in_opt const wchar_t *s2)` — [独立段](../../reviews/m01-av/M01-B01-M008-M012.md)已写入全文回读；Reviewed / RelatedCandidate / NeedsEvidence

两页恰12定义签名框，B01 12/12；非Equivalent/Passed。父支持/配置/完整分母及验收Unknown，父项不勾，执行NotRun。全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked），不修复。
