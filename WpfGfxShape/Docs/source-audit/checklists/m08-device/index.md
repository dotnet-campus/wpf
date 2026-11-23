# M08 device 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m08-device/index.md) · [queue001](../../plans/m08-device/queue-001.md) · [queue002](../../plans/m08-device/queue-002.md) · [Part 02对账](../../inventory/reconciliation/part-02-m05-m08.md)

清单创建覆盖126组/197物理文件，不是旧137组/218文件，不代表方法审查完成。全部组 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）。x86/x64/托管 NotRun；Stage3=GlobalLocked。
物理路径回连：[inventory001](../../inventory/m08-device/files-001.md) 55文件/31组、[002](../../inventory/m08-device/files-002.md) 72/38、[003](../../inventory/m08-device/files-003.md) 70/57。fileId保留H/S/X前缀及a/b/c/d/e/f后缀；删除H07–H14、H33–H35共11空组不复活，其余ID不重编号。

## 模块与互斥子域父项

- [ ] M08 模块审查/验收完成：九子域及全部模块验收门完成才可勾。
  - [ ] D 设备/资源/状态：13组26文件；H01/H02/H03/H17/H18/H20/H39/H40/H47/H57/H67/H76/H77。
  - [ ] T 硬件文字：2组4文件；H05/H06。
  - [ ] B 画刷/色源/缓存：21组39文件；H27/H28/H29/H30/H31/H32/H36/H37/H38/H41/H48/H49/H50/H53/H54/H55/H64/H65/H66/H71/H72。
  - [ ] P 几何/管线/顶点：10组18文件；H04/H19/H21/H26/H51/H52/H56/H74/H75/H83。
  - [ ] S 根shader实现：8组16文件；H43/H45/H58/H59/H60/H61/H62/H63。
  - [ ] R 硬件目标/回退：9组18文件；H15/H16/H42/H46/H68/H69/H70/H73/H82。
  - [ ] A 配置/诊断/数据：10组12文件；H22/H23/H24/H25/H44/H78/H79/H80/H81/H84。
  - [ ] Q shader源/工具/模板：17组28文件；S01–S17。
  - [ ] X DirectXLayer：36组36文件；X01–X36。

## 分页与创建覆盖对账

| 页 | 真实组集合 | 组/文件 | 原队列 |
|---|---|---:|---|
| [001](checklist-001.md) | H01–H06、H15–H29 | 21/37 | queue001 |
| [002](checklist-002.md) | H30–H32、H36–H53 | 21/38 | queue001 |
| [003](checklist-003.md) | H54–H74 | 21/42 | queue001 |
| [004](checklist-004.md) | H75–H84、S01–S11 | 21/27 | queue001/002 |
| [005](checklist-005.md) | S12–S17、X01–X15 | 21/32 | queue002 |
| [006](checklist-006.md) | X16–X36 | 21/21 | queue002 |

六页各21组、各90行；21×6=126组，37+38+42+27+32+21=197文件。queue001为73组133文件，queue002为53组64文件；H73/133+S17/28+X36/36=126/197。逐组原fileId集合各出现一次，每组稳定任务ID、queue链接及三个缩进未勾子门齐全。上述仅创建层对账，方法/support/review链尚未展开，不勾模块验收门。
不从物理分母推导方法数；S13四变体和S17六文件分别保留。模板、实例化、显式特化、共享定义及包含者交叉去重待实际展开；零方法须证据，无法解析保持NeedsEvidence；Unmapped不得跳审或凭无同名命中判缺实现。不预造空review。

## 模块验收门

- [ ] 所有组完整展开；每个文件回连到方法或支持处置，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义和CandidateOnly去重并说明边界。
- [ ] 非方法支持/生成/构建/数据/调试文件均有读取证据、producer/consumer、适用分支和处置；不可核实内容逐项验收。
- [ ] 映射缺口/疑似缺实现逐项有搜索范围、原/候选边、反证边界、唯一owner、影响和下一取证动作。
- [ ] NeedsEvidence逐项验收；未闭环保持待证，只有明确静态交付处置决定才可勾对应处置项，不伪造已证或运行通过。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向核对无遗漏/重复，父项按子项重算并实际回读。

## 调度边界

本轮唯一C08，仅创建本索引与六份组页并全部写后回读；不读取源码或领取方法，不改其他审查勾选。创建后继为C09 M09，未启动；审查唯一续接仍为M01-B004，另派串行。全部13模块阶段二达门前第三阶段全局锁定，达门后仍须独立授权。未子委派、未终端/脚本/运行/构建/测试/发布、未源码审查修改、未整理artifacts。
