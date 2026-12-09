# M09 targets 第一阶段文件级计划

## 范围与状态

R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；唯一owner=M09；仅原始`core/targets/**`及`core/meta/**`。
FileInventoryComplete：33物理文件、0子目录、21唯一逻辑组、6互斥子域，无物理排除。
M09Ready / Stage1PlanReady仅指文件规划；类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete。
全部mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）；第二阶段GateClosed。
x86=NotRun、x64=NotRun；ARM64范围NA非Passed；无方法语义/行为审查或修复。

## 完整清单与分页

先分别递归枚举两个原根（maxResults=500、无截断提示），先写完整清单，再写候选、风险、有限队列与本索引。

| 文档 | 文件/组或作用 |
|---|---|
| [files-001](../../inventory/m09-targets/files-001.md) | targets 12/7 + meta 21/14 = 33/21；全部fileId与路径唯一 |
| [mapping](mapping.md) | C0–C7实际文件级入口与未知对应，非完整方法映射 |
| [dependencies](dependencies.md) | A/B/L/G/D/I风险前置、跨模块owner及分类/证据门 |
| [queue-001](queue-001.md) | T01–T07、M01–M14逐行覆盖21组33文件，有限拆分方向 |

两根均只有直属文件；targets NE11/B1，meta NE20/B1，合计NE31/B2。
12双文件组+9单文件组=33；配对只是逻辑组，不是方法去重或可执行定义确认。
RTLayer.inl、五个metaadjust头、项目/PCH/聚合头全部保留，不凭扩展名省略。

## 六个互斥子域

| 域 | 文件/组 | 唯一组 |
|---|---|---|
| A 配置/聚合 | 8/6 | T03/T06/T07/M04/M05/M14 |
| B 基础目标 | 4/2 | T01/T02 |
| L 层 | 2/1 | T04 |
| G 裁剪/调整 | 7/6 | T05/M06/M07/M08/M09/M10 |
| D 桌面目标 | 4/2 | M01/M02 |
| I 聚合/位图/迭代 | 8/4 | M03/M11/M12/M13 |
| 合计 | 33/21 | 与清单及队列同分母 |

正式小批前补完整原签名/定义/条件变体、候选签名/调用者及去重；之后一类或1–5方法、复杂方法单独、大类续拆。
所有模块阶段一及M13根对账之前不开第二阶段；第三阶段修复另行分派。

## 阶段二首批登记（历史；现状见权威账）

[基础状态、创建与引用有限交付及未闭环项](../../checklists/m09-targets/index.md#t01-local)已接替下方历史快照；唯一后继见[动态索引](../../reviews/m01-av/index.md#m09-t01-region-next)，未启动。

<a id="t01-ordinary-next"></a>

承接 [M08 S03／S04 有限结转](../../checklists/m08-device/index.md#s03-s04-effect-resource-local)，下一普通实现组为 **M09／T01（B，基础渲染目标）**。[原队列](queue-001.md#L12)、[物理键 T01a／T01b（`BaseRT.cpp`／`BaseRT.h`）](../../inventory/m09-targets/files-001.md#L14-L15)和[组清单](../../checklists/m09-targets/checklist-001.md#t01-task)一致，尚无本组逐签名审查交付。

获准启动后，仅从 T01 的基础状态及创建／引用边界做首个有限批：先定位签名、定义、条件并去重，再选同职责 1–5 个定义；复杂项独占。输出、失败／释放和跨组实现不随批展开。现仅登记，不领取、不读源码、不改计数或正式门；唯一调度见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

## 实际取证与限制

- 先最终全文回读M08已落地8文档（3清单、mapping、dependencies、2队列、index）；截断处续读到末尾。
- M08核对76/42+72/38+70/57=218文件/137组、H84/S17/X36组、队列154+64文件及已有内部链接目标；先更新并回读module-index与README完成M08收尾。
- 本轮读取workflow/review-rules、inventory/ownership、source-baseline全文；原始两根仅完整物理枚举，未读无关实现或全方法体。
- 在C=`WpfGfxShape/Code/WpfGfxShape/`按RenderTarget、Meta、Desktop、Layer递归定位文件名；无截断；仅实际路径入口，未读候选方法体或追调用链。
- 无Meta/Desktop同名命中不等于缺实现；裁剪、调整、dummy和iterator完整对应仍Unknown / NeedsEvidence。
- NE来源/生成/第三方、宏/内联/模板及条件变体待核；本轮不建立虚假SourceLocated或方法覆盖率。
- revision/hash、候选dirty、官方二进制对应与运行身份Unknown；未冻结、不继承历史绿。

## 交付回读与唯一后继

交付5份新文档：本index、mapping、dependencies、queue-001、清单files-001；更新总README和module-index。
续接M10前已全文回读files-001、mapping、dependencies、queue-001及本index，并补读总module-index与README被截断的尾部；确认33文件/21组、六域及状态一致。
单页均约150行以内；dependencies、queue、index及总入口的最终回读收尾已完成。
M11承接前再次全文回读本模块五份文档，核对33文件/21组及六域一致；M09补写与回读收尾不改变方法Unknown和GateClosed。
不建空方法页/审查页/问题单；本轮禁项均未执行：子委派、终端、脚本、运行、构建、测试、发布、源码修改、artifacts整理。
唯一下一阶段一任务：M10 ABI，原始`core/api/**`、`core/dll/**`、`core/control/**`及`include/**`，排除`include/Generated/**`、`include/processed/**`（两者归M12）；本轮不启动。
