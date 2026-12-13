# M13 support 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m13-support/index.md) · [原队列](../../plans/m13-support/queue-001.md) · [物理清单](../../inventory/m13-support/files-001.md)

C13仅创建：45单文件组/45文件，G001–G045与同号F逐个对应；稳定任务ID为M13-S2-G编号。方法Unknown / MethodInventoryIncomplete；全部PendingExpansion / NotReviewed / NeedsEvidence，x86/x64/托管NotRun，Stage3=GlobalLocked。

## 子域与分页

- [ ] Q01 构建与导出：G004/G026/G040/G041/G042/G043/G044/G045，8组8文件。
- [ ] Q02 调试辅助库：G001/G002/G003/G005–G017，16组16文件。
- [ ] Q03 调试扩展及命令元数据：G018–G025/G027–G039，21组21文件。

| 页 | 真实组/同号fileId | 组/文件 |
|---|---|---|
| [001](checklist-001.md) | G001–G023 / F001–F023 | 23/23 |
| [002](checklist-002.md) | G024–G045 / F024–F045 | 22/22 |

原queue的Q是子域，不是组；不得把45单文件组合并为头源对。Debug36/Build8/Generated1均保留审查路径。G021生成合同、G023/G030/G031/G039未列Compile适用性、G013来源均待证，不能自动免审、不能机械置零。common直属零文件不伪建组；core/common/**归M11，不与本模块exts混同。

## 模块验收（全部满足才勾父项）

- [ ] 全部45组核物理文件，完整签名/条件/定义去重，有限方法批及支持处置展开，PendingExpansion归零。
- [ ] 所有纳入方法独立签名框静态Reviewed；支持/生成/构建项有读取证据、producer/consumer、适用分支及处置；不可解析保持NeedsEvidence。
- [ ] 映射缺口逐项排查，问题/待证及验收决定完整；未闭环不勾模块父。
- [ ] inventory ↔ queue ↔ checklist ↔ method/support ↔ review/issues双向覆盖且父状态实际回读。

<a id="stage2-revised-local-handoff"></a>

**修订收口：** [G021、G023/G030/G031/G039、G013 原列待证](revised-stage3-handoff.md)已落盘并全文回读，结转为阶段三待授权取证。未找到 M13 审查余批指针；下句为历史清单创建状态，不作修订调度。

本次无方法审查、无空review。清单创建不代表Reviewed/Equivalent/Passed或全局门完成；当前续接仅按总入口C14。
