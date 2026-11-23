# M09 targets 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m09-targets/index.md) · [原queue](../../plans/m09-targets/queue-001.md) · [物理清单](../../inventory/m09-targets/files-001.md)

清单创建覆盖21组/33物理文件，全部 PendingExpansion，不代表方法审查完成。方法分母 Unknown / MethodInventoryIncomplete；mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）；x86/x64/托管 NotRun，Stage3=GlobalLocked。
物理范围仅 core/targets 与 core/meta；T/M是原组键前缀，不是其他模块owner。同名PCH按完整路径区分，RTLayer.inl及五个metaadjust头均保留，不按扩展名推零方法。

## 模块与互斥子域父项

- [ ] M09 模块审查/验收完成：六子域和全部验收门完成才可勾。
  - [ ] A 配置/聚合：6组8文件；T03/T06/T07/M04/M05/M14。
  - [ ] B 基础目标：2组4文件；T01/T02。
  - [ ] L 层：1组2文件；T04。
  - [ ] G 裁剪/调整：6组7文件；T05/M06/M07/M08/M09/M10。
  - [ ] D 桌面目标：2组4文件；M01/M02。
  - [ ] I 聚合/位图/迭代：4组8文件；M03/M11/M12/M13。

## 分页与创建覆盖对账

| 页 | 原组集合 | 组/文件 | 来源 |
|---|---|---:|---|
| [001](checklist-001.md) | T01–T07、M01–M14 | 21/33 | queue-001、files-001 |

targets为7组12文件，meta为14组21文件；12双文件组+9单文件组=33文件。六域组数6+2+1+6+2+4=21，文件数8+4+2+7+4+8=33。组页保留各确切fileId集合，每个原文件仅出现一次；每组稳定任务ID、原queue链接和三个缩进未勾子门齐全。
上述仅创建层对账，不从物理分母推导方法数，不预造空方法页或review。完整签名、定义行、条件分支、模板/宏/内联、共享定义及包含者去重待实际展开；零方法须证据，无法解析保持NeedsEvidence；Unmapped不跳审，不凭无同名命中判缺实现。

## 模块验收门

- [ ] 所有组完整展开；每个文件回连到方法或支持处置，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义和CandidateOnly去重并说明边界。
- [ ] 非方法支持/生成/构建/数据文件有读取证据、producer/consumer、适用分支和处置；不可核实内容逐项验收。
- [ ] 映射缺口/疑似缺实现逐项有搜索范围、原/候选边、反证边界、唯一owner、影响及下一取证动作。
- [ ] NeedsEvidence逐项验收；未闭环保持待证，只有明确静态交付处置决定才可勾对应处置项，不伪造已证或运行通过。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向核对无遗漏/重复，父项按子项重算并实际回读。

## 调度边界

本轮仅C09–C10清单创建，M09不领取方法或改变审查勾选。C09写后回读再完成C10；两项交付后的唯一创建后继为C11 M11，未启动。审查唯一续接仍为M01-B004，另派串行；全部模块阶段二达门前第三阶段全局锁定，达门后仍须独立授权。
不子委派，不终端/脚本/运行/构建/测试/发布，不源码审查修改，不整理artifacts；只写清单文档并实际回读。
