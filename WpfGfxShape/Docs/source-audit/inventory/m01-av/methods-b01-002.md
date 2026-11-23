# B01 方法2/2：清理、复制、比较与字符串支持

[类型/去重](types-b01.md) · [前页](methods-b01.md) · [真实签名框](../../checklists/m01-av/methods-b01-002.md)
原根src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/；owner=M01-F045，default；source=SourceLocated。本页六项均Reviewed / RelatedCandidate / NeedsEvidence，执行NotRun。候选IndependentMediaIdentity.cs仅RelatedCandidate，未定位等合同方法不推缺实现；M008–M012五独立段已写入全文回读后才勾真实框。

| methodId | 完整签名 | 定义 / 声明 | 状态 |
|---|---|---|---|
| M01-F045-M007 | void PlayerState::Clear(void) | playerstate.cpp:170–185 / h:128–131 | Reviewed / RelatedCandidate / NeedsEvidence；[review](../../reviews/m01-av/M01-B01-M007.md) |
| M01-F045-M008 | HRESULT PlayerState::Copy(__out PlayerState *dst) const | cpp:197–217 / h:133–136（声明无参数名） | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B01-M008-M012.md) |
| M01-F045-M009 | void PlayerState::DumpPlayerState(__in UINT uiID, __in char *description) const | cpp:220–242 / h:138–142 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B01-M008-M012.md) |
| M01-F045-M010 | bool operator==(__in PlayerState &ps1, __in PlayerState &ps2) | cpp:252–264 / h:161–164 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B01-M008-M012.md) |
| M01-F045-M011 | bool operator!=(__in PlayerState &ps1, __in PlayerState &ps2) | cpp:274–280 / h:166–169 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B01-M008-M012.md) |
| M01-F045-M012 | bool AreStringsEqual(__in_opt const wchar_t *s1, __in_opt const wchar_t *s2) | cpp:290–308 / h:171–175 | Reviewed / RelatedCandidate / NeedsEvidence；[独立段](../../reviews/m01-av/M01-B01-M008-M012.md) |

完整签名声明与定义一一去重；自由函数也计入这12定义，不只统计类成员。无本地宏生成方法，跨组inline不并入。累计Reviewed342 / known342，B01 12/12；不是完整M01分母或Equivalent。全M01分母及支持/配置/双向映射/父验收Unknown，父项不勾；全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked），不修复。
