# wpfgfx 源码审查入口

## 当前第二阶段唯一入口

仅从[M01 唯一动态索引](reviews/m01-av/index.md)及[阶段二覆盖对账计划](plans/m01-av/stage2-reconciliation.md)恢复。[R04/C01–C07 有限批级汇总](reviews/m01-av/stage2-reconciliation-r04.md)已交付并全文回读。[M01 当前续接与卡点](reviews/m01-av/index.md#stage2-evidence-blocker)统一登记后续状态。正式验收待证单列、父门不动；四格 NotRun，Stage3GlobalLocked。下方旧入口均为历史，不调度。

## 历史第二阶段摘要（B006，不调度）

最新摘要：**全13模块清单创建及覆盖核对完成，976/976组、1356/1356文件，C14已勾；第二阶段继续，尚未完成。** 见[全根覆盖汇总](checklists/coverage-root.md)、[复选框总表](checklists/index.md)与[执行规则](checklists/rules.md)。来源为前序独立核对子智能体完整核读13份coverage与root的结论，不是用户确认或本轮重新调查。13模块审查/验收未勾，B001–B005累计5方法Reviewed，CompositionNotifier局部5/8、余3未审；M004/M005已有勾选及review，本轮新增审查0；revision/hash Unknown。下一唯一 **M01-B006 / M01-F012-M006 NotifyComposition复杂单方法**，见[方法项](checklists/m01-av/methods-d01.md)。每个子智能体仅有限方法，串行交付；交付前勾已审方法项、按证据同步父门并回读。GlobalStage3Locked：全阶段二完成后才可另行授权修复。本轮仅文档落盘回读，不子委派、不运行、不读取或修改源码；下方旧计划仅历史。
第二阶段全部13模块达全局门前，第三阶段GlobalLocked，禁止模块/批次提前修复。每批结束实际勾方法框、同步父条件并回读；未展开PendingExpansion不勾。运行NotRun，不以规划Ready或文件清单当Reviewed。下方第一阶段历史后继不再调度。

## 历史范围（不调度）

**FileInventoryReconciled / Stage1PlansReady / MethodInventoryIncomplete**：[全根对账](inventory/root-reconciliation.md)以Parts 01–04完整递归路径核验及独立R/core/common/include边界闭包证明1356唯一物理文件/976模块限定组；不是只相加13模块。未分派路径0，revision/dirty/hash Unknown，不称冻结快照。方法分母Unknown、未审NotReviewed，x86/x64=NotRun、OverallOpen。
M01 CompositionNotifier的B001–B005（构造、析构、Init、RegisterResource、UnregisterResource）已完成有限静态审查：Reviewed5/局部8，余3 NotReviewed；known list26不是全M01分母，全M01方法分母Unknown / MethodInventoryIncomplete。构造与Init为CandidateMapped，析构Unmapped非NotImplemented；I001 NeedsEvidence 1、Confirmed0。见[review索引](reviews/m01-av/index.md)与[方法行](inventory/m01-av/methods-001.md)。**唯一下一：M01-B006 / M01-F012-M006 `void CompositionNotifier::NotifyComposition(void)`复杂单方法，待串行另行分派，本轮不执行。** x86/x64及托管均NotRun；本次仅文档同步，无新增审查结论。其他GateClosed计划不自动开放，不授权并发或整模块审查。

用户新路线：先逐模块探索并写计划，再逐类逐方法只排查，最后按问题另派修复。
M01已Stage1PlanReady：85物理文件唯一归属51组、六子域文件计划；known list为具名3类型/匿名闭包2/26已知定义（含eventproxy18，不重计）。全模块类型/方法分母Unknown，仍MethodInventoryIncomplete；既有B001–B005静态Reviewed，本次不新增方法审查、不运行验证。
M02已Stage1PlanReady：core/uce完整91物理文件、51唯一组、6子域，含生成/构建/数据支持；[计划](plans/m02-composition/index.md)与[候选入口](plans/m02-composition/mapping.md)。方法分母Unknown / MethodInventoryIncomplete，全部NotReviewed，第二阶段GateClosed。
M03已Stage1PlanReady：core/resources完整201物理文件、0子目录、105唯一组、8子域；生成4/构建1/来源待核196全部保留。[计划](plans/m03-resources/index.md)含全fileId覆盖对账、三页有限队列及候选入口/依赖。方法分母Unknown / MethodInventoryIncomplete，全部NotReviewed / NeedsEvidence，第二阶段GateClosed。
音频 DSP 路线暂停；历史 DecisionBlocked / DeviceBlocked / AudioNonZeroOneDspNotImplemented 保留，不因切换路线解除。
整体仍 OverallOpen；新路线运行验证 x86=NotRun、x64=NotRun。

## 阅读顺序

1. [章程](../specifications/00-migration-charter.md)与[当前恢复](../current/current-recovery.md)。
2. [工作流](workflow/review-rules.md)及[严格对照合同](../current/current-comparison-contract.md)。
3. [源基准](source-baseline.md)。
4. [模块索引](module-index.md)与[唯一归属规则](inventory/ownership.md)。
5. M04Ready / Stage1PlanReady：core/geometry完整60文件、37唯一组、6子域；已回读[index](plans/m04-geometry/index.md)并核对[清单](inventory/m04-geometry/files-001.md)与[队列](plans/m04-geometry/queue-001.md)。方法Unknown / MethodInventoryIncomplete，NotReviewed / GateClosed，x86/x64=NotRun。
6. M05Ready / Stage1PlanReady：已回读最终mapping全文（含C7仅文本定位及C12证据缺口）与计划索引，并核对总module-index/README；74物理文件、1子目录、44唯一组、8子域；core/sw直属20+swlib23=43，common/scanop31。NE72/B2全部保留；[计划索引](plans/m05-raster/index.md)、[清单001](inventory/m05-raster/files-001.md)/[002](inventory/m05-raster/files-002.md)、[队列001](plans/m05-raster/queue-001.md)/[002](plans/m05-raster/queue-002.md)、[候选定位](plans/m05-raster/mapping.md)、[依赖](plans/m05-raster/dependencies.md)。方法Unknown / MethodInventoryIncomplete，NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun。
7. M06Ready / Stage1PlanReady：回读最终queue-002、mapping、dependencies、index，确认136物理文件/86唯一组（001页53组85文件，002页33组51文件）、5子目录/5子域；[计划](plans/m06-effects/index.md)。方法Unknown / MethodInventoryIncomplete，NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun。
8. M07Ready / Stage1PlanReady：已最终全文回读清单、mapping、dependencies、queue-001、index及总module-index/README；13物理文件、0子目录、8唯一组、4子域。[计划](plans/m07-text/index.md)。方法Unknown / MethodInventoryIncomplete，NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun。
9. M08Ready / Stage1PlanReady：8份已落地文档已最终全文回读并核对统计/链接，经[Part 02路径对账](inventory/reconciliation/part-02-m05-m08.md)修订为197物理文件、126唯一组、10子目录、9子域；三页55/31、72/38、70/57，队列133+64=197文件。[计划](plans/m08-device/index.md)含三页清单、mapping、dependencies与两页有限队列入口。方法Unknown / MethodInventoryIncomplete，NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun。
10. M09Ready / Stage1PlanReady：core/targets 12文件/7组、core/meta 21文件/14组，共33物理文件、21唯一组、0子目录、6子域；[计划](plans/m09-targets/index.md)、[清单](inventory/m09-targets/files-001.md)、[候选入口](plans/m09-targets/mapping.md)、[依赖](plans/m09-targets/dependencies.md)、[有限队列](plans/m09-targets/queue-001.md)。方法Unknown / MethodInventoryIncomplete，NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun；交付逐一最终回读核对。
11. M10Ready / Stage1PlanReady：70物理文件/51唯一组，M12排除16文件另记；已有五份文档与补建[索引](plans/m10-abi/index.md)均全文回读。M09补写已回读。方法Unknown / MethodInventoryIncomplete，NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun。
12. M11Ready / Stage1PlanReady：229物理文件/229唯一单文件组/5物理子域/9子目录；五范围103+9+4+53+60，三页103+66+60，分类NE211/B9/Data8/Tool1，0排除。[计划](plans/m11-foundation/index.md)、[清单001](inventory/m11-foundation/files-001.md)/[002](inventory/m11-foundation/files-002.md)/[003](inventory/m11-foundation/files-003.md)、[有限队列](plans/m11-foundation/queue-001.md)、[候选证据](plans/m11-foundation/mapping.md)、[依赖](plans/m11-foundation/dependencies.md)已写后回读核对。方法Unknown / MethodInventoryIncomplete，NeedsEvidence / NotReviewed / GateClosed，x86=NotRun、x64=NotRun。
13. M12Ready / Stage1PlanReady：codegen90+tools16+include/Generated11+processed5=122物理文件/122唯一单文件组/16内部子目录/8逻辑子域；Generated16、Tool49（Generator31+其他18）、Build7、Data12、NeedsEvidence38，M10排除11+5完整接入且processed说明不算生成输出。[计划](plans/m12-generation/index.md)、[清单001](inventory/m12-generation/files-001.md)/[002](inventory/m12-generation/files-002.md)/[003](inventory/m12-generation/files-003.md)、[有限队列](plans/m12-generation/queue-001.md)、[候选入口](plans/m12-generation/mapping.md)、[依赖](plans/m12-generation/dependencies.md)。文件规划完成，方法Unknown / MethodInventoryIncomplete，NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun；不是语义审查完成。
14. M13Ready / Stage1PlanReady：DbgXHelper17+exts24+R直属3+core直属1+common直属0=45物理文件/45组；[计划](plans/m13-support/index.md)、[清单](inventory/m13-support/files-001.md)。[Part 04](inventory/reconciliation/part-04-m12-m13.md)逐路径核验M12/M13并独立检查根范围闭包，全部模块文件清单已对账，方法仍Unknown / NotReviewed。common直属仅指WpfGfx/common，不是core/common。唯一后继见置顶M01-B006 / M01-F012-M006 NotifyComposition复杂单方法；B001–B005已静态审查，不扩审。

## 固定目录与写法

- `plans/<module-id>/index.md`：模块计划入口；过长拆为同目录主题页。
- `inventory/<module-id>/files-001.md`：物理文件清单；`methods-001.md`：原方法分母与映射。
- `reviews/<module-id>/<batch-id>.md`：一任务一份独立小批记录。
- `issues/<module-id>/<issue-id>.md`：一问题一单，不能混入修复实现。
- `fixes/<module-id>/<issue-id>/acceptance.md`：另行分派后的修复验收。
- [模板](templates/module-plan.md)：模块计划、[清单](templates/inventory-page.md)、[小批审查](templates/review-batch.md)、[问题单](templates/issue.md)、[修复验收](templates/fix-acceptance.md)。

以上路径是结构约定，不提前创建空批次、空问题或空模块计划。
新建单文档默认约150行内；索引只保留状态、范围和路径，不装审查正文。
事实源码路径采用仓库根相对路径；页面链接采用当前文档相对路径。

## 分派约束

监督者只读文档，不探索源码；结构与候选映射由唯一串行执行者完成。
一个模块探索结束、交付回读后，监督者才分派下一个，不并发、不调用其他子智能体。
第一阶段完整文件归属/子域/候选入口/有限队列，不要求完整全方法枚举；未知映射NeedsEvidence。全部模块阶段一计划及M13根对账后才进入第二阶段，每小批正式审查前建详细方法分母。模块保留MethodInventoryIncomplete直到真实枚举完成；问题修复留第三阶段。
本工程不把旧验收绿、静态 Reviewed 或同名类型当作 Equivalent / Passed。
