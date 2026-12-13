# M11 foundation 第二阶段复选框入口

[总入口](../index.md) · [执行规则](../rules.md) · [原计划](../../plans/m11-foundation/index.md) · [原queue](../../plans/m11-foundation/queue-001.md) · [映射](../../plans/m11-foundation/mapping.md)

本轮C11仅创建清单：229物理文件/229独立单文件组，排除0；每个M11-S2-Gnnn唯一对应原M11-Gnnn及M11-Fnnn。queue的九行是分区而不是九个组；下列范围仅导航，229个独立父框及687个未勾子门均在组页。
全部 PendingExpansion / NotReviewed；方法 Unknown / MethodInventoryIncomplete，未展开签名、未开展源码审查、未创建方法页或空review。x86/x64/托管 NotRun，Stage3=GlobalLocked。

## 子域审查父项（不是创建交付框）

- [ ] A core/common：103组/103文件，含exts；[inventory001](../../inventory/m11-foundation/files-001.md)。queue A1=11、A2=19、A3=5、A4=15、A5=53，各组分区在正文标明。G014仅A1，G047/G077仍属M11。
- [ ] B core/regkeys：9组/9文件；[inventory002](../../inventory/m11-foundation/files-002.md)；注册表与cmd仅登记，禁止导入或执行。
- [ ] C common/DynamicCall：4组/4文件；同inventory002。
- [ ] D common/shared：53组/53文件；同inventory002。
- [ ] E shared：60组/60文件；[inventory003](../../inventory/m11-foundation/files-003.md)；Debug/Util不自动排除。

## 完整分页导航

| 页 | 独立组 / 同号fileId | 组/文件 |
|---|---|---|
| [001](checklist-001.md) | G001–G023 / F001–F023 | 23/23 |
| [002](checklist-002.md) | G024–G046 / F024–F046 | 23/23 |
| [003](checklist-003.md) | G047–G069 / F047–F069 | 23/23 |
| [004](checklist-004.md) | G070–G092 / F070–F092 | 23/23 |
| [005](checklist-005.md) | G093–G115 / F093–F115 | 23/23 |
| [006](checklist-006.md) | G116–G138 / F116–F138 | 23/23 |
| [007](checklist-007.md) | G139–G161 / F139–F161 | 23/23 |
| [008](checklist-008.md) | G162–G184 / F162–F184 | 23/23 |
| [009](checklist-009.md) | G185–G207 / F185–F207 | 23/23 |
| [010](checklist-010.md) | G208–G229 / F208–F229 | 22/22 |

九页各23组加末页22组=229；inventory三页103+66+60=229；物理域103+9+4+53+60=229。每个文件仅出现于一个组，不合并h/cpp伴随文件，不改原owner或重复造方法分母。

## 三个子门的完整约定

每组三个缩进子框均是未来交付门，本轮全未勾，不因清单创建而完成：
1. 完整方法/支持盘点并拆有限批：核该组全部物理内容，记录类型、完整签名、定义行、条件分支、原methodId；含自由函数、构析、运算符、嵌套/匿名体、模板、可执行内联和宏。声明/定义/包含者交叉去重，CandidateOnly单列。
2. 逐签名只读审查及支持/映射处置：全部纳入方法先各有独立签名框，再每批1–5方法，复杂方法独占，不整类打钩；核正常/边界/失败、错误/ABI、所有权、锁/回调/设备寿命与候选链。逐文件核可执行内容；无方法者须读取位置、零方法证据、配置/数据/生成合同、producer/consumer、适用分支与处置。二进制或不可解析内容保持NeedsEvidence，不机械填零。Unmapped/疑似NotImplemented须记录搜索范围、原/候选调用边、反证边界和下一动作；不以无同名判缺实现，不以无映射跳审。
3. 方法、review、问题/待证、组与模块父项及唯一续接同步并实际回读；小批交付立即据证勾方法，未审不勾。

## 候选与待证边界

G015/G016→C2；G021/G022→C3；G055–G062→C1；G096/G097→C4，共14组。C1–C4仅既有文件入口样本，未核签名/调用链，全部NeedsEvidence而非CandidateMapped。
其余215组全部NE0=NeedsEvidence，**没有已确认候选入口**；各页默认规则明确应用于每个未标C1–C4组。缺真实路径、类型、调用者、原定义与失败/所有权合同；未来限定单文件合同搜索候选Core/Abi，未知仍保留NeedsEvidence，不推NotImplemented。本轮不补搜、不升级映射。

## 模块验收门（全部未完成）

- [ ] 全229组实际展开，所有文件有方法/支持审查路径，未展开为零。
- [ ] 全部纳入方法逐签名Reviewed并有review，条件分支/共享定义/CandidateOnly完成去重。
- [ ] 全部非方法支持/生成/构建/数据/调试项有证据与处置，不可核内容逐项验收决定。
- [ ] 映射缺口/疑似缺实现完成静态排查，问题/待证有唯一owner、影响、下一动作与证据。
- [ ] NeedsEvidence逐项完成规则要求的验收；仅登记不算补证，未决验收待证保持空框。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向对账，父项按子项重算并回读。

## 当前续接

**修订收口：** [原列 C1–C4、NE0 具名验证](revised-stage3-handoff.md)已落盘并全文回读，结转为阶段三待授权取证。NE0 通用占位保留原状态，不另立批。修订范围完成状态见[统一移交表](../../stage3-revised-handoff.md)，不代表 M11 正式模块门完成。下方为历史指针，非修订调度。

唯一清单创建后继：C12 / m12-generation，待另行串行分派；本轮不创建C12。M11原计划的阶段一后继是历史，不作为当前任务。
唯一另派审查续接仍为M01-B004 / M01-F012-M004 RegisterResource，本轮不执行、不与创建并行。旧C07/C08尾注中的C09未交付/未启动是历史，不是当前状态；当前创建调度以总入口为准。
