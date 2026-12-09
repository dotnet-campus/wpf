# M05 raster 第二阶段检查清单

[总入口](../index.md) · [规则/父完成定义](../rules.md) · [原计划](../../plans/m05-raster/index.md)
范围core/sw/**及common/scanop/**；44唯一组/74物理文件，owner=M05。仅清单创建完成，不代表展开、审查或验收完成。方法分母Unknown / MethodInventoryIncomplete；全部PendingExpansion / NotReviewed，mapping=NeedsEvidence；新增方法审查0。x86/x64/托管NotRun，Stage3=GlobalLocked；不预造空方法页/review。

**阶段二有限文档账（非正式验收）：** Q01–Q44 已有局部交付入口；见[分区对账](reconciliation.md#m05-partition-reconciliation)、[阻碍分簇](reconciliation.md#m05-acceptance-blockers)和[局部动态计数](class-progress.md)。上段及页末清单创建状态是历史快照；正式分母仍未知，下列验收门不变。

## 八个互斥子域

- [ ] A 栅格/覆盖/裁剪：Q01、Q02、Q11、Q18；4组/8文件，见[001](checklist-001.md)。
- [ ] B 采样/刷子/缓存：Q03、Q05、Q09、Q10；4组/8文件，见[001](checklist-001.md)。
- [ ] T 目标/双缓冲/呈现：Q04、Q06、Q14、Q16、Q17、Q19；6组/12文件，见[001](checklist-001.md)。
- [ ] G 软件文字：Q12、Q13；2组/4文件，见[001](checklist-001.md)。
- [ ] P 扫描管线/构建：Q07、Q08、Q21、Q28–Q30；6组/11文件，见[001](checklist-001.md)与[002](checklist-002.md)。
- [ ] O 像素/颜色操作：Q26、Q27、Q31–Q39；11组/13文件，见[002](checklist-002.md)。
- [ ] I 位图基础/包装：Q24、Q25、Q40、Q41；4组/8文件，见[002](checklist-002.md)。
- [ ] S 初始化/构建/包含支持：Q15、Q20、Q22、Q23、Q42–Q44；7组/10文件，见[001](checklist-001.md)与[002](checklist-002.md)。

## 分页与真实queue/files对账

- [checklist-001](checklist-001.md)：Q01–Q23，23组/43文件，20对+3单；[原queue-001](../../plans/m05-raster/queue-001.md) ↔ [files-001](../../inventory/m05-raster/files-001.md)。
- [checklist-002](checklist-002.md)：Q24–Q44，21组/31文件，10对+11单；[原queue-002](../../plans/m05-raster/queue-002.md) ↔ [files-002](../../inventory/m05-raster/files-002.md)。

逐行转录真实组及确切fileId集合：44个M05-S2-Qnn任务，每组保留原M05-Qnn及queue链接、三个缩进未勾子框；M05-F001–M05-F074各恰一次，无遗漏/重复/孤立文件。30对+14单=74文件；八域合计44组/74文件。单文件组Q21/Q22/Q23/Q26/Q31/Q32/Q33/Q34/Q35/Q37/Q38/Q39/Q43/Q44；其余30组各两文件。分页均不超过150行。
项目未列的F005仍纳入；F063 sodither.inc不预判数据或零方法；PCH、聚合头及项目F043/F074均保留支持处置路径。候选/风险/前置及合同拆分顺序回连原queue；历史GateClosed/阶段一续接不作为当前调度。清单创建覆盖不等于方法/支持证据已完成，C14全局双向核对仍未执行。

## 执行约束与模块验收门

展开纳入自由函数、构析、运算符、模板、宏、内联、嵌套/匿名体，保留原methodId、完整签名、定义行及条件分支；声明/定义/包含者及CandidateOnly去重。方法证据覆盖正常/边界/失败、错误/ABI、像素/布局、所有权、锁/回调/设备寿命及候选调用链。每批1–5方法、复杂独占；禁止整类/整文件打钩。

- [ ] 全部44组完整展开，每物理文件有方法或支持处置路径，方法分母核实，PendingExpansion为零。
- [ ] 纳入原方法独立签名框均静态Reviewed；条件分支、共享定义及CandidateOnly去重完整。
- [ ] 非方法/生成/配置/数据/包含支持逐项记录来源/读取位置、零方法证据（若适用）、producer/consumer、适用分支及处置；二进制或不可解析内容保持NeedsEvidence，不机械填零。
- [ ] Unmapped/疑似缺实现逐项记录实际搜索范围、原/候选调用边、反证边界和下一取证动作；问题/待证唯一owner、影响及证据完整，无同名命中不等于缺实现。
- [ ] NeedsEvidence逐项补证或按rules明确阶段二静态交付处置；未闭环且无明确决定继续验收待证，不冒充Equivalent/Passed或运行通过。
- [ ] inventory ↔ queue ↔ 44任务 ↔ 方法/支持 ↔ review/issues双向对账，无漏项/重复/未分派审查路径；父项依子项重算并实际回读。

全部子域及验收门达成才可勾总表M05；C05仅代表清单创建交付，不勾模块父。唯一清单后继C06（M06），本轮不启动；M01-B004仍待串行另派，本轮不执行。未做源码审查、修改、运行、构建、测试、发布或artifacts整理。
