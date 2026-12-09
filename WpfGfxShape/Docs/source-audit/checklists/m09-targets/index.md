# M09 targets 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m09-targets/index.md) · [原queue](../../plans/m09-targets/queue-001.md) · [物理清单](../../inventory/m09-targets/files-001.md)

清单创建覆盖21组/33物理文件，全部 `PendingExpansion`。完整方法分母 `Unknown / MethodInventoryIncomplete`；局部审查见下方权威账，未审仍 `NotReviewed`。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="t01-local"></a>

## T01 有限静态权威账

[组内签名框](checklist-001.md#t01-task) ↔ [基础状态、创建与引用](t01-base-state-creation-reference.md)及其[未闭环项](t01-base-state-creation-reference.md#t01-needs-evidence) ↔ [失效、裁剪和 alpha](checklist-001.md#t01-region-clip-alpha) ↔ [本批呈现决策与类内尾项](t01-present-tail.md)。本批一次结转 **+2 已定位显式定义 / +2 有限静态 Reviewed**（T01a:363、455，后者为 `#if DBG`）；旧 12 键回链未重审。T01 局部累计 **14 已定位显式定义 / 14 有限静态 Reviewed**（T01a 12、T01b 2），覆盖该类本地显式定义，不等于完整配置或模块分母。配对声明、包含与宏支持不计方法，物理分母不变，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；`Confirmed`／`NotImplemented` 净增 0。

[呈现、诊断和支持验收](t01-present-tail.md#t01-present-tail-needs-evidence)仍 `NeedsEvidence`，实际生产映射未闭环；T01 仍 `PendingExpansion`，三个子门、B、M09 和全局正式门保持未勾。M08 未审内容和正式待证保持原状。后继仅由[唯一动态索引](../../reviews/m01-av/index.md#m09-t02-surface-state-next)调度。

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

C09–C10 清单创建及 M01-B004 为历史，不作为本页当前调度。唯一续接见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)，后继仅登记；全部模块阶段二达门前第三阶段全局锁定，达门后仍须独立授权。
只读指定源码范围，只修改审计文档并实际回读；不子委派，不使用终端，不执行脚本或启动程序／沙盒，不构建／测试／发布，不修改源码、配置或 artifacts。
