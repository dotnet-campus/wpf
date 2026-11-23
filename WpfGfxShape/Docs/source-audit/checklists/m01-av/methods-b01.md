# B01 完整签名框1/2

[inventory](../../inventory/m01-av/methods-b01.md) · [类型及支持分类](../../inventory/m01-av/types-b01.md) · [下页](methods-b01-002.md)
先写回读全清单，独立review实际写入全文回读后才勾。勾框仅有限静态Reviewed，非等价/通过/支持验收；mapping/finding NeedsEvidence。

- [x] M01-F045-M001 `OptionalString::OptionalString(void)` — [独立review](../../reviews/m01-av/M01-B01-M001.md)已全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M002 `OptionalString::~OptionalString()` — [独立review](../../reviews/m01-av/M01-B01-M002.md)已全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M003 `bool OptionalString::DoesMatch(PCWSTR value) const` — [review](../../reviews/m01-av/M01-B01-M003.md)已全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M004 `HRESULT OptionalString::ApplyAsMask(__in PCWSTR uri, __deref_out PWSTR *pRet) const` — [review](../../reviews/m01-av/M01-B01-M004.md)已全文回读；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M005 `PlayerState::PlayerState(void)` — [review](../../reviews/m01-av/M01-B01-M005.md)已全文回读并核证原体及候选必要上下文；Reviewed / RelatedCandidate / NeedsEvidence
- [x] M01-F045-M006 `PlayerState::~PlayerState(void)` — [review](../../reviews/m01-av/M01-B01-M006.md)已实际写入并全文回读；Reviewed / RelatedCandidate / NeedsEvidence

- [ ] B01父支持/配置/候选双向映射及验收闭包（Unknown，不随子方法勾）

跨组七inline、两private仅声明不在这12框重复计。完整M01分母Unknown，执行NotRun；全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked），禁止修复。
