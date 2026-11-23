# M01 B07 010：头宏生成定义待审框

逐项签名/body/owner证据见[inventory 010](../../inventory/m01-av/methods-b07-010.md)。每项双框为source/candidate静态Reviewed，不是方法验收。首批M001–M005报告已全文写后读，见[报告1](../../reviews/m01-av/M01-B07-F081-M001-M005.md)；第二批M006–M010五独立段已全文写后读，见[报告2](../../reviews/m01-av/M01-B07-F081-M006-M010.md)，仅在实际静态范围内勾Reviewed；最后M011–M015五独立shortreport段已全文写后读，见[报告3](../../reviews/m01-av/M01-B07-F081-M011-M015.md)，现仅勾其source/candidate静态Reviewed，非方法验收。

| 稳定ID | 符号（参数类型详见inventory） | source | candidate |
|---|---|---|---|
| M01-F081-M001 | CWmpStateEngine::operator new(size_t) | [x] | [x] |
| M01-F081-M002 | CWmpStateEngine::operator new[](size_t) | [x] | [x] |
| M01-F081-M003 | CWmpStateEngine::operator delete(void*) | [x] | [x] |
| M01-F081-M004 | CWmpStateEngine::operator delete[](void*) | [x] | [x] |
| M01-F081-M005 | CWmpStateEngine::operator new(size_t,void*) | [x] | [x] |
| M01-F081-M006 | CWmpStateEngine::operator delete(void*,void*) | [x] | [x] |
| M01-F081-M007 | CWmpStateEngine::AddRef(void) | [x] | [x] |
| M01-F081-M008 | CWmpStateEngine::Release(void) | [x] | [x] |
| M01-F081-M009 | CWmpStateEngine::QueryInterface(REFIID,void**) | [x] | [x] |
| M01-F081-M010 | SubArcMethodItem::operator new(size_t) | [x] | [x] |
| M01-F081-M011 | SubArcMethodItem::operator new[](size_t) | [x] | [x] |
| M01-F081-M012 | SubArcMethodItem::operator delete(void*) | [x] | [x] |
| M01-F081-M013 | SubArcMethodItem::operator delete[](void*) | [x] | [x] |
| M01-F081-M014 | SubArcMethodItem::operator new(size_t,void*) | [x] | [x] |
| M01-F081-M015 | SubArcMethodItem::operator delete(void*,void*) | [x] | [x] |

- [ ] B07 Stage2父组（完整支持/候选闭包Unknown）
- [ ] M01 Stage2（完整分母Unknown）

M01 known515 / Reviewed515；B07 known113 / Reviewed113 / 已知NotReviewed0；010页Reviewed15/15。F081-M011–M015本批只加五项静态Reviewed，known不增；已知清单未审0不表示完整方法分母已知。下一仅队列名：B07支持闭包补证 / B08。精确mapping Unknown，mapping/finding=NeedsEvidence；x86/x64/托管NotRun。方法验收、头仅声明4项、配置/支持/候选闭包及完整方法分母Unknown，父框不勾。Stage3GlobalLocked；全部13模块二阶段完成且另获授权前禁止修复。
