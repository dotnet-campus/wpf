# M10 ABI 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m10-abi/index.md) · [原queue](../../plans/m10-abi/queue-001.md) · [物理清单001](../../inventory/m10-abi/files-001.md) / [002](../../inventory/m10-abi/files-002.md)

清单创建覆盖51组/70物理文件，全部 PendingExpansion，不代表方法审查完成。方法分母 Unknown / MethodInventoryIncomplete；mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）；x86/x64/托管 NotRun，Stage3=GlobalLocked。
范围仅 core/api、core/dll、core/control、include直属；include/Generated及include/processed归M12，其16文件不在本模块重列或重计。include/gencode.pl和两份.w按物理路径仍归M10，只保留支持/生成合同，不执行生成器。跨语言cs/h配对不证明定义一致或方法去重。

## 模块与互斥物理域父项

- [ ] M10 模块审查/验收完成：四域和全部验收门完成才可勾。
  - [ ] A core/api：16组28文件；A01–A16。
  - [ ] D core/dll：7组8文件；D01–D07。
  - [ ] C core/control：11组13文件；C01–C11。
  - [ ] I include直属：17组21文件；I01–I17。

## 分页与创建覆盖对账

| 页 | 原组集合 | 组/文件 | 物理清单 |
|---|---|---:|---|
| [001](checklist-001.md) | A01–A16、D01 | 17/29 | files-001 |
| [002](checklist-002.md) | D02–D07、C01–C11 | 17/20 | files-001/002 |
| [003](checklist-003.md) | I01–I17 | 17/21 | files-002 |

17+17+17=51组，29+20+21=70文件；四域组数16+7+11+17=51，文件数28+8+13+21=70；19双文件组+32单文件组=70。保留每个确切fileId及a/b后缀，各原文件仅出现一次；每组稳定任务ID、原queue链接和三个缩进未勾子门齐全。M12排除项不生成M10任务。
上述仅创建层对账，不从物理分母推导方法数，不预造空方法页或review。完整签名、定义行、条件分支、模板/宏/内联、共享定义及包含者去重待实际展开；零方法须证据，无法解析保持NeedsEvidence；Unmapped不跳审，不凭无同名命中判缺实现。

## 模块验收门

- [ ] 所有组完整展开；每个文件回连到方法或支持处置，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义和CandidateOnly去重并说明边界。
- [ ] 非方法支持/生成/构建/资源/schema文件有读取证据、producer/consumer、适用分支和处置；不可核实内容逐项验收。
- [ ] 映射缺口/疑似缺实现逐项有搜索范围、原/候选边、反证边界、唯一owner、影响及下一取证动作。
- [ ] NeedsEvidence逐项验收；未闭环保持待证，只有明确静态交付处置决定才可勾对应处置项，不伪造已证或运行通过。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向核对无遗漏/重复，父项按子项重算并实际回读。

## 调度边界

本轮仅C09–C10清单创建，不领取方法或改变审查勾选；两项写后回读交付后的唯一创建后继为C11 M11，未启动。审查唯一续接仍为M01-B004，另派串行；全部模块阶段二达门前第三阶段全局锁定，达门后仍须独立授权。
不子委派，不终端/脚本/运行/构建/测试/发布，不源码审查修改，不整理artifacts；只写清单文档并实际回读。
