# M07 text 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m07-text/index.md) · [queue](../../plans/m07-text/queue-001.md) · [inventory](../../inventory/m07-text/files-001.md)

清单创建覆盖8组/13物理文件；不是方法审查完成。全部组 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）。x86/x64/托管 NotRun；Stage3=GlobalLocked。

## 模块与子域父项

- [ ] M07 模块审查/验收完成：下列子域及全部模块验收门均完成才可勾。
  - [ ] A 配置/PCH/公开聚合：3组4文件，A-build/A-pch/A-export。
  - [ ] S 存储/基础run：2组3文件，S-storage/S-base。
  - [ ] T 基础glyph绘制：1组2文件，T-painter。
  - [ ] D 位图辅助/计量：2组4文件，D-bitmap/D-perf。

## 分页与覆盖

- [组页001](checklist-001.md)：8组13文件，queue-001全部真实组，F001–F013各一次。A3+S2+T1+D2=8组；4+3+2+4=13文件。
- fileId为原M07局部ID；物理路径由inventory回连，不新造methodId或空review。仅实际展开时建立签名页，每批1–5方法，复杂方法独占。

## 模块验收门

- [ ] 所有组完整展开；每个文件均能回连到方法或支持处置，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义和CandidateOnly已去重并说明边界。
- [ ] 非方法支持/生成/构建/数据/调试文件均有读取证据、producer/consumer、适用分支和处置；不可核实内容逐项验收。
- [ ] 映射缺口/疑似缺实现逐项有搜索范围、原/候选边、反证边界、唯一owner、影响和下一取证动作。
- [ ] NeedsEvidence逐项验收；未闭环保持待证，只有明确静态交付处置决定才可勾对应处置项，不伪造已证或运行通过。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向核对无遗漏/重复，父项按子项重算并实际回读。

## 调度边界

本模块仅创建清单，不领取方法。审查唯一续接仍为M01-B004，另派串行；创建后继为C08。全部13模块阶段二达门前第三阶段全局锁定；达门后仍须独立授权。历史计划中的阶段一后继和整类批措辞不作为当前授权。
