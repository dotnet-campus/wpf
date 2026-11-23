# B01 方法1/2：OptionalString与PlayerState初值

[类型/去重](types-b01.md) · [下页](methods-b01-002.md) · [真实签名框](../../checklists/m01-av/methods-b01.md)
原根src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/；owner=M01-F045，default；source=SourceLocated。状态以下表为准；mapping/finding NeedsEvidence，候选IndependentMediaIdentity.cs仅RelatedCandidate，不以字段名等同。执行NotRun。

| methodId | 完整签名 | 定义 / 声明 | 状态 |
|---|---|---|---|
| M01-F045-M001 | OptionalString::OptionalString(void) | playerstate.cpp:42–47 / h:81 | Reviewed / RelatedCandidate / NeedsEvidence；[review](../../reviews/m01-av/M01-B01-M001.md) |
| M01-F045-M002 | OptionalString::~OptionalString() | cpp:59–64 / h:83 | Reviewed / RelatedCandidate / NeedsEvidence；[review](../../reviews/m01-av/M01-B01-M002.md) |
| M01-F045-M003 | bool OptionalString::DoesMatch(PCWSTR value) const | cpp:77–85 / h:85–88 | Reviewed / RelatedCandidate / NeedsEvidence；[review](../../reviews/m01-av/M01-B01-M003.md) |
| M01-F045-M004 | HRESULT OptionalString::ApplyAsMask(__in PCWSTR uri, __deref_out PWSTR *pRet) const | cpp:98–119 / h:90–94 | Reviewed / RelatedCandidate / NeedsEvidence；[review](../../reviews/m01-av/M01-B01-M004.md) |
| M01-F045-M005 | PlayerState::PlayerState(void) | cpp:135–141 / h:125 | Reviewed / RelatedCandidate / NeedsEvidence；[review](../../reviews/m01-av/M01-B01-M005.md) |
| M01-F045-M006 | PlayerState::~PlayerState(void) | cpp:152–159 / h:126 | Reviewed / RelatedCandidate / NeedsEvidence；[review](../../reviews/m01-av/M01-B01-M006.md) |

两页共12定义，M008–M012五独立段已实际写入全文回读，真实框及下页inventory已同步回读；当前Reviewed342 / known342，B01 12/12。完整M01分母Unknown；不是Equivalent或父验收完成。下一真实queue仅已读组名B02 — F047 playerstate.inl，不展开、不审查、不计数。跨组七inline及两个private仅声明见类型页，不重复计。支持/配置/映射/父验收Unknown，父项不勾；全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked），不修复。
