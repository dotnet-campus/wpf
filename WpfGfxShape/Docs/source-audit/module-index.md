# 第一阶段模块分派索引

第二阶段当前调度与计数只见[M01 唯一动态索引](reviews/m01-av/index.md#stage2-evidence-blocker)；[checklists 总表](checklists/index.md)维护复选框和全局完成门，不排程。全 13 模块 976/976 组、1356/1356 文件清单创建及覆盖核对完成，C14 已勾；阶段一 Ready 及清单创建完成不是审查完成。全部 13 模块第二阶段达全局门前，第三阶段 GlobalLocked，禁止模块/批次提前修复。下方范围、计数及 B012 等续接为历史登记，不作当前调度。

所有范围相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx`；目录均递归，按物理路径唯一归属。
状态仅为排程，不是代码审查结论。具体优先级不改变第三阶段修复边界。
**FileInventoryReconciled / Stage1PlansReady / MethodInventoryIncomplete**。[全根对账](inventory/root-reconciliation.md)组合Parts 01–04逐路径递归核验与独立R/core/common/include边界闭包：1356唯一物理文件/976模块限定唯一组，未分派路径0；M08以197/126为准，旧218无效。类型/方法分母Unknown，未审NotReviewed，revision/dirty/hash Unknown，不称冻结快照；x86/x64=NotRun、OverallOpen。M01已有限静态Reviewed11：CompositionNotifier已知8及eventproxy已知3，known list26不是模块分母。Notifier析构Unmapped非NotImplemented；I001/I002共NeedsEvidence2、Confirmed0；托管亦NotRun。见[review索引](reviews/m01-av/index.md)。本轮仅新增B010构造/B011显式析构两个方法；B012 Create为下一未审入口，待串行另派。新改文档最终逐份回读，不开放其他批次或修复。
“规模”是已见混合职责的拆页风险，非文件数。唯一归属见[规则](inventory/ownership.md)。

| 串行任务 | 唯一原始范围 | 规模边界 | 状态 | 交付路径（未建者为约定） |
|---|---|---|---|---|
| M01 m01-av | core/av | 85文件/51组；具名3/闭包2/known定义26；Reviewed11（D01已知8+D02已知3），模块方法Unknown；I001/I002 NeedsEvidence2、Confirmed0；x86/x64及托管NotRun | Stage1PlanReady / MethodInventoryIncomplete；唯一下一B012/M01-F019-M004 Create未审、须另派 | [计划](plans/m01-av/index.md) · [唯一续接](plans/m01-av/queue.md) |
| M02 m02-composition | core/uce | 91文件/51组/6子域；方法Unknown，NotReviewed / GateClosed | Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m02-composition/index.md) · [队列001](plans/m02-composition/queue-001.md) · [002](plans/m02-composition/queue-002.md) |
| M03 m03-resources | core/resources | 201文件/105组/8子域；方法Unknown，NotReviewed / GateClosed | Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m03-resources/index.md) · [队列001](plans/m03-resources/queue-001.md) · [002](plans/m03-resources/queue-002.md) · [003](plans/m03-resources/queue-003.md) |
| M04 m04-geometry | core/geometry | 60文件/37组/6子域；方法Unknown，NotReviewed / GateClosed | M04Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m04-geometry/index.md) · [队列](plans/m04-geometry/queue-001.md) |
| M05 m05-raster | core/sw；common/scanop | 74文件/44组/8子域；sw43含swlib23、scanop31；方法Unknown，NotReviewed / GateClosed | M05Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m05-raster/index.md) · [队列001](plans/m05-raster/queue-001.md) · [002](plans/m05-raster/queue-002.md) |
| M06 m06-effects | common/effects；core/fxjit | 136文件/86组/5子域；方法Unknown，NotReviewed / GateClosed | M06Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m06-effects/index.md) · [队列001](plans/m06-effects/queue-001.md) · [002](plans/m06-effects/queue-002.md) |
| M07 m07-text | core/glyph | 13文件/0子目录/8组/4子域；方法Unknown，NotReviewed / GateClosed | M07Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m07-text/index.md) · [清单](inventory/m07-text/files-001.md) · [队列](plans/m07-text/queue-001.md) |
| M08 m08-device | core/hw；common/DirectXLayer | 197文件/126组/10子目录/9子域；[Part 02](inventory/reconciliation/part-02-m05-m08.md)删除21条悬空行并同步计划；方法Unknown | M08Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m08-device/index.md) · [队列001](plans/m08-device/queue-001.md) · [002](plans/m08-device/queue-002.md) |
| M09 m09-targets | core/targets；core/meta | 33文件/21组/0子目录/6子域；方法Unknown，NeedsEvidence / NotReviewed / GateClosed；x86/x64=NotRun | M09Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m09-targets/index.md) · [清单](inventory/m09-targets/files-001.md) · [队列](plans/m09-targets/queue-001.md) |
| M10 m10-abi | core/api；core/dll；core/control；include排除Generated/**与processed/** | 70文件/51组；六文档全文回读；方法Unknown | M10Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m10-abi/index.md) |
| M11 m11-foundation | core/common（含exts）；core/regkeys；common/DynamicCall；common/shared；shared | 229文件/229单文件组/5子域/9子目录；NE211/B9/Data8/Tool1，0排除；方法Unknown，NotReviewed / GateClosed，x86/x64=NotRun | M11Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m11-foundation/index.md) · [清单001](inventory/m11-foundation/files-001.md)/[002](inventory/m11-foundation/files-002.md)/[003](inventory/m11-foundation/files-003.md) · [有限队列](plans/m11-foundation/queue-001.md) |
| M12 m12-generation | codegen；tools；include/Generated；include/processed | 122文件/122单文件组/16内部子目录/8逻辑子域；Generated16/Tool49（Generator31）/Build7/Data12/NE38；M10排除11+5接齐；方法Unknown | M12Ready / Stage1PlanReady / MethodInventoryIncomplete；NotReviewed / GateClosed；x86/x64=NotRun | [计划](plans/m12-generation/index.md) · [清单001](inventory/m12-generation/files-001.md)/[002](inventory/m12-generation/files-002.md)/[003](inventory/m12-generation/files-003.md) · [队列](plans/m12-generation/queue-001.md) |
| M13 m13-support | DbgXHelper；exts；原根直属文件；core直属文件；common直属文件；未来未归属隔离项 | 45文件/45组；17+24+3+1+0；全根闭包已核；方法Unknown / NotReviewed | M13Ready / Stage1PlanReady / MethodInventoryIncomplete | [计划](plans/m13-support/index.md) · [Part 04](inventory/reconciliation/part-04-m12-m13.md) |

M13的“直属文件”不递归；common直属只指`WpfGfx/common`直属，不是`WpfGfx/core/common`。`core/common/**`含`core/common/exts/**`全部属于M11，不与M13的`WpfGfx/exts/**`或直属规则重复。
M13对未来未归属文件仅作显式隔离登记，必须先补分派规则再审，不能静默吞入通用模块。

## 每个第一阶段任务的统一交付合同

- 仅处理本行物理源范围；候选映射允许跨候选目录，但不审其他原模块的方法。
- 完整枚举并分片写 `inventory/<module-id>/files-NNN.md`，说明截断/排除/条件编译及分母完整性。
- 完整文件划入互斥子域及有限文件/类级组，每文件唯一组；通常1对h/cpp，极大文件按类/少量方法再拆，inl明确去重前置。
- 每组给文件级候选入口、拆分顺序、风险与前置；未知映射NeedsEvidence，不由同名推等价或NotImplemented。
- 详细类型/方法枚举延至第二阶段每个正式小批审查前；既有known list保留不重计。方法分母Unknown、MethodInventoryIncomplete直到真完成，不阻塞余下模块阶段一。
- 写 `plans/<module-id>/index.md` 和必要主题页：依赖、风险、边界、候选映射、第二阶段小批次及证据需求。
- 只列问题线索，不修复；只读源码、写Docs，不运行、不整理artifacts、不调用其他子智能体。
- 交付后回读所有新改文档；报告唯一后继任务，由监督者串行分派。监督者只读文档。

## 物理归属不等于功能切割

效果资源如core/resources/BlurEffect.cpp归M03，M06引用；硬件shader和glyph painter归M08，M06/M07引用。
UCE中的geometry_api.cpp与apifunc.cpp归M02，M04/M10只引用。生成输出留在其物理所属模块，M12关联生成源。
同一原方法只有一个审查owner；共享依赖从owner记录链接，不复制方法分母、不重复关闭问题。
第一阶段全部模块计划完成并完成M13根对账后，才分派第二阶段具体类/方法批次。
