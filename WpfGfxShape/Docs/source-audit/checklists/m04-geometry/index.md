# M04 第二阶段检查清单

[总入口](../index.md) · [规则/父完成定义](../rules.md) · [原计划](../../plans/m04-geometry/index.md) · [原queue](../../plans/m04-geometry/queue-001.md) · [完整inventory](../../inventory/m04-geometry/files-001.md)
范围core/geometry/**；37组/60物理文件，清单创建不代表审查完成。方法分母Unknown / MethodInventoryIncomplete；当前各类、独立方法计数及待证见[权威类进度](class-progress.md)，唯一领取见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)；mapping=NeedsEvidence。x86/x64/托管NotRun，Stage3=GlobalLocked，不预造空方法页/review。

## 子域与分页

- [ ] N 数值/基础工具：5组/8文件；Q04、Q12、Q20–Q21、Q37。
- [ ] P 形状/figure/sink：12/18；Q10、Q13–Q15、Q19、Q22–Q24、Q28–Q31。
- [ ] C 曲线/路径：5/9；Q01、Q05–Q07、Q32。
- [ ] T 拓扑/裁剪/分解：7/14；Q02–Q03、Q09、Q16、Q26、Q34、Q36。
- [ ] W 笔/描边：2/4；Q11、Q35。
- [ ] S 构建/说明支持：6/7；Q08、Q17–Q18、Q25、Q27、Q33。

- [checklist-001](checklist-001.md)：Q01–Q20，20组/34文件。
- [checklist-002](checklist-002.md)：Q21–Q37，17组/26文件（尾页例外，不虚补至20组）。

37组无法分成两页且每页至少20组，故按20组+17组尾页，均约150行内。逐行集合核对原queue/inventory：23对+14单=60；M04-F001–M04-F060恰一次，无孤立/重复/遗漏。Q26只含F042/F044，Q27只含F043；算法说明F014/F043及构建F032/F052均保留独立路径。候选/风险/合同拆分顺序回连原queue；历史阶段一续接不作为当前调度。

Q37 为队列尾项；[有限分区账](reconciliation.md#m04-partition-reconciliation)及[正式验收阻碍分簇](reconciliation.md#m04-acceptance-blockers)已登记。正式待证仍归 M04；后续独立批次只由[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)调度。

## 执行约束与模块验收门

展开须纳入自由函数、构析、运算符、模板、宏、内联、嵌套/匿名体，保留原methodId、完整签名、定义行、条件分支；声明/定义/包含者及CandidateOnly去重。审查证据涵盖正常/边界/失败、数值退化、错误/ABI、所有权、锁/回调/设备寿命及候选调用链。仅按有限批，不授权整类/整文件无限审查。

- [ ] 全部37组完整展开，每物理文件有方法或支持处置路径，方法分母核实，PendingExpansion为零。
- [ ] 纳入原方法独立签名框均静态Reviewed；按类或有限职责片交付，条件/共享定义及CandidateOnly去重完整。
- [ ] 非方法/构建/算法说明支持逐项记录来源/读取位置、零方法证据（若适用）、producer/consumer、适用分支及处置；二进制无法解析保持NeedsEvidence，不机械填零。
- [ ] Unmapped/疑似缺实现逐项完成有边界搜索、原/候选调用边、反证与下一取证动作；问题/待证唯一owner、影响及证据完整，无同名命中不等于缺实现。
- [ ] NeedsEvidence逐项补证或按rules明确阶段二静态交付处置；未闭环且无明确决定继续验收待证，不冒充Equivalent/Passed或运行通过。
- [ ] inventory ↔ queue ↔ 37任务 ↔ 方法/支持 ↔ review/issues双向对账，无漏项/重复/未分派审查路径；父项依子项重算并实际回读。

全部子域及验收门达成才能勾总表M04；创建C04不勾模块父。静态交付不替代正式验收；续接仅见唯一动态索引。
