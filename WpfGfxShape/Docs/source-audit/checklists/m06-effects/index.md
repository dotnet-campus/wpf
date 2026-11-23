# M06 effects 第二阶段检查清单

[总入口](../index.md) · [规则/父完成定义](../rules.md) · [原计划](../../plans/m06-effects/index.md)
范围common/effects/**及core/fxjit/**，owner=M06；86唯一组/136物理文件。仅清单创建，不代表方法展开、审查或验收完成。全部PendingExpansion / NotReviewed，mapping=NeedsEvidence；方法Unknown / MethodInventoryIncomplete，新增方法审查0。x86/x64/托管NotRun，Stage3=GlobalLocked；不预造空方法页/review。
fileId沿用原inventory的Fnnn（模块上下文M06），不另造编号；稳定任务ID=M06-S2-原组键。每组父框及三个缩进子框均未勾。

## 五个互斥子域

- [ ] E 效果列表及本地支持：E-build/E-pch/E-list，3组/5文件，见[001](checklist-001.md)。
- [ ] J 收集器/值/指针与JIT公共支持：48组/78文件，见[001](checklist-001.md)19组29文件、[002](checklist-002.md)22组41文件、[003](checklist-003.md)7组8文件。
- [ ] C IR/编译/调度/编码：19组/29文件，见[003](checklist-003.md)13组20文件、[004](checklist-004.md)6组9文件。
- [ ] P 参数/像素程序与翻译支持：13组/19文件，见[003](checklist-003.md)P-params/P-public共2组2文件、[004](checklist-004.md)11组17文件。
- [ ] L 平台支持：L-build/L-pch/L-platform，3组/5文件，见[004](checklist-004.md)。

## 分页与真实queue/inventory对账

- [checklist-001](checklist-001.md)：E-build至J-C_f32x4，22组/34文件，12对+10单；原queue-001前22组。
- [checklist-002](checklist-002.md)：J-C_s16x8至J-P_u32，22组/41文件，19对+3单；原queue-001随后22组。
- [checklist-003](checklist-003.md)：J-P_u32x2至C-Mapper，22组/30文件，8对+14单；原queue-001末9组10文件与queue-002前13组20文件。
- [checklist-004](checklist-004.md)：C-FlushMemory至L-platform，20组/31文件，11对+9单；原queue-002末20组。

[queue-001](../../plans/m06-effects/queue-001.md)53组85文件（F001–F086除F062）；[queue-002](../../plans/m06-effects/queue-002.md)33组51文件（F062及F087–F136）。物理路径回连[files-001](../../inventory/m06-effects/files-001.md)38文件、[files-002](../../inventory/m06-effects/files-002.md)48文件、[files-003](../../inventory/m06-effects/files-003.md)50文件。
逐行转录真实86组及确切fileId集合，F001–F136各一次，50对+36单=136文件；22+22+22+20=86组，34+41+30+31=136文件。五域3+48+19+13+3=86组，5+78+29+19+5=136文件，无遗漏/重复/孤立文件。
P-shader独占F062/F124；跨Collector/Public配对不合并物理文件，不重计方法。PVOID物理大小写沿inventory；PCH、构建、SDK样式头、宏、内联和Dump诊断不默认零方法或排除。来源分类NE125/B11保留待证，不凭文件名作来源或行为判断。
原queue候选、风险、前置及拆分方向保留为线索，不是当前调度或已证调用边；历史GateClosed/阶段一后继不覆盖当前总入口。四页各94/94/94/86行，均在约150行内。C14全局双向核对仍未执行。

## 执行约束与模块验收门

每组先完整方法展开，保留原methodId、完整签名、定义行、条件分支；纳入自由函数、构析、运算符、模板、宏、可执行内联、嵌套/匿名体，声明/定义/包含者及CandidateOnly去重。先建立独立签名框，再每批1–5方法、复杂独占，禁止整类/整文件打钩。审查覆盖正常/边界/失败、错误/ABI、布局/位宽、所有权、锁/回调/设备寿命与候选调用链；不因清单创建升级Reviewed。

- [ ] 全部86组完整展开，每文件有方法或支持处置路径，方法分母核实，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义与CandidateOnly去重完整。
- [ ] 所有非方法/生成/配置/数据/调试/包含支持逐项核实可执行内容；记录读取位置/来源、零方法证据（若适用）、合同、producer/consumer、适用分支及处置；二进制或不可解析内容保持NeedsEvidence，不机械填零。
- [ ] Unmapped/疑似缺实现逐项记录实际搜索范围、原/候选调用边、反证边界及下一取证动作；问题/待证唯一owner、影响与证据完整，无同名命中不等于缺实现。
- [ ] NeedsEvidence逐项补证或按rules明确阶段二静态交付处置；未闭环且无明确决定继续验收待证，不冒充Equivalent/Passed或运行通过。
- [ ] inventory ↔ queue ↔ 86任务 ↔ 方法/支持 ↔ review/issues双向对账，无遗漏/重复/未分派审查路径；父状态依子项重算并实际回读。

全部子域及验收门达成才可勾M06模块父；C06仅为清单创建交付。唯一清单后继C07（M07），本轮不启动；M01-B004仍待串行另派，本轮不执行。未子委派、终端、脚本、运行、构建、测试、源码审查/修改、发布或artifacts整理；第三阶段始终GlobalLocked。
