# M03 第二阶段检查清单

[总入口](../index.md) · [规则/父完成定义](../rules.md) · [原计划](../../plans/m03-resources/index.md)
范围core/resources/**；105组/201物理文件，创建完成不是审查完成。方法分母Unknown / MethodInventoryIncomplete；所有组PendingExpansion / NotReviewed，mapping=NeedsEvidence；新增方法审查0。x86/x64/托管NotRun，Stage3=GlobalLocked；不预造空方法页/review。

## 子域（以逐组页域键为互斥归属）

- [ ] S 生成/值/追踪/构建支持：Q17、Q20、Q33、Q51、Q70、Q77–Q80、Q99；10组/14文件。
- [ ] T 二维/三维变换：Q01、Q03、Q54、Q73、Q81–Q85、Q87、Q93–Q98；16组/32文件。
- [ ] G 几何/笔/guideline/sink：Q16、Q19、Q31、Q34、Q37、Q40、Q43、Q50、Q64–Q66、Q75；12组/24文件。
- [ ] B 画笔/缓存/realizer：Q04–Q05、Q08–Q14、Q21、Q26、Q42、Q44、Q49、Q74、Q88、Q91–Q92、Q103、Q105；20组/39文件。
- [ ] I 图像/字形/媒体资源：Q06、Q18、Q24、Q28、Q41、Q46、Q101；7组/13文件。
- [ ] V 绘制/节点/视觉：Q25、Q27、Q36、Q39、Q45、Q62、Q76、Q100、Q102、Q104；10组/19文件。
- [ ] D 三维场景/遍历：Q02、Q15、Q22–Q23、Q32、Q35、Q38、Q48、Q52–Q53、Q55–Q61、Q63、Q67、Q69、Q71–Q72、Q89–Q90；24组/48文件。
- [ ] E 效果/shader：Q07、Q29–Q30、Q47、Q68、Q86；6组/12文件。

## 分页与原始对账

- [checklist-001](checklist-001.md)：Q01–Q21，21组/40文件。
- [checklist-002](checklist-002.md)：Q22–Q42，21组/41文件。
- [checklist-003](checklist-003.md)：Q43–Q63，21组/40文件。
- [checklist-004](checklist-004.md)：Q64–Q84，21组/38文件。
- [checklist-005](checklist-005.md)：Q85–Q105，21组/42文件。

逐组原queue链接及确切fileId集合在分页，不按文件数猜分组。原[queue-001](../../plans/m03-resources/queue-001.md)37组/71文件 ↔ [files-001](../../inventory/m03-resources/files-001.md)；[queue-002](../../plans/m03-resources/queue-002.md)36组/70文件 ↔ [files-002](../../inventory/m03-resources/files-002.md)；[queue-003](../../plans/m03-resources/queue-003.md)32组/60文件 ↔ [files-003](../../inventory/m03-resources/files-003.md)。
五页21×5=105唯一任务，40+41+40+38+42=201文件；96对+9单，单组Q09/Q20/Q25/Q46/Q51/Q77/Q78/Q79/Q80。M03-F001–M03-F201各恰一次，与实际queue/inventory一致；子域合计105/201，无孤立/重复/遗漏。分页跨原queue边界不改owner或方法分母，候选/风险/合同顺序回连原queue；历史续接不作为当前调度。

## 执行约束及模块验收门

各组展开均须包含自由函数、构析、运算符、模板、宏、内联、嵌套/匿名体，完整签名、定义行、条件分支及原methodId；声明/定义/包含者及CandidateOnly去重。原queue的合同切片只用于有限排程，禁止整类/整文件打钩。每个方法静态证据覆盖正常/边界/失败、错误/ABI、所有权、锁/回调/设备寿命及候选调用链。

- [ ] 全部105组完整展开；每个文件有方法或支持处置路径，方法分母核实，PendingExpansion为零。
- [ ] 所有纳入原方法独立签名框静态Reviewed，每批1–5方法、复杂独占；条件分支、共享定义及CandidateOnly去重完成。
- [ ] 非方法/生成/配置/数据/追踪支持逐项有来源/读取位置、零方法证据（若适用）、producer/consumer、适用分支及处置；不可解析保持NeedsEvidence，不机械填零。
- [ ] Unmapped/疑似缺实现逐项记录实际搜索边界、原/候选调用边、反证与下一取证动作；问题/待证唯一owner、影响及证据完整，不因无同名命中推定缺实现。
- [ ] NeedsEvidence逐项补证或按rules明确静态交付处置；无明确决定者保持验收待证，不能冒充Equivalent/Passed或运行通过。
- [ ] inventory ↔ queue ↔ 105任务 ↔ 方法/支持 ↔ review/issues双向对账，无漏项/重复/未分派审查路径；父项依子项重算并实际回读。

全部子域及验收门达成才可勾总表M03；创建C03不勾模块父。唯一清单后继见总入口C05；本任务不开展任何方法审查。
