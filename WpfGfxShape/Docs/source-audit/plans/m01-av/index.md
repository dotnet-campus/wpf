# M01 AV：阶段一文件级计划

## 当前阶段二收尾与真实余项入口

本页下方阶段一及早期批次均为历史，不再调度旧B006或F06/F08分类。当前交付：[51组/85文件余项](stage2-remaining.md)、[有限分类收尾](stage2-remaining-expansion.md)、[独立待证门](stage2-remaining-evidence.md)、[覆盖对账计划](stage2-reconciliation.md)；动态累计唯一见[review index](../../reviews/m01-av/index.md)。F01–F08已有限分类，F08证据见[支持报告](../../reviews/m01-av/M01-F08-support.md)/[库存](../../inventory/m01-av/support-f08.md)/[真实框](../../checklists/m01-av/support-f08.md)，不新增方法known/Reviewed。

[R04/C01–C07 有限批级汇总](../../reviews/m01-av/stage2-reconciliation-r04.md)已交付并全文回读。**后续状态见 [M01 当前续接与卡点](../../reviews/m01-av/index.md#stage2-evidence-blocker)。**有限分类或静态Reviewed不是问题验收关闭；声明支持、宏/生成/实际配置及候选双向缺口分别Pending，F13图内容/嵌入可执行性独立Opaque / NeedsEvidence。未调查项及所有组/M01父门未勾；完整分母Unknown / MethodInventoryIncomplete。x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全完且另获授权。无新源码读取、委派、终端脚本、运行、源码/二进制修改或artifacts整理。

阶段二当前执行与逐方法勾选入口：[M01 checklists](../../checklists/m01-av/index.md)；全局完成门与第三阶段全局锁见[总表](../../checklists/index.md)。此处Ready只表示第一阶段文件规划。

状态：Stage1PlanReady / FileInventoryComplete / MethodInventoryIncomplete；类型完整分母仍Unknown。
唯一物理owner范围：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/**`，无排除子树；[归属](../../inventory/ownership.md)。
候选根：`WpfGfxShape/Code/WpfGfxShape`；原/候选revision、dirty、hash=Unknown。
Ready只表示文件级规划可交付，不表示完整方法枚举或任何行为结论。

## 清单与数量

| 内容 | 实际状态 | 页面 |
|---|---|---|
| 物理文件 | 85；44+41；唯一owner与组覆盖85/85 | [files-001](../../inventory/m01-av/files-001.md)、[files-002](../../inventory/m01-av/files-002.md) |
| 分类 | H10/Build3/Data1/NeedsEvidence71；无已证生成/第三方排除 | 文件页；新增H2为eventproxy已读组 |
| 类型known list | 具名3、匿名闭包2；模块总数Unknown | [types-001](../../inventory/m01-av/types-001.md)、[types-002](../../inventory/m01-av/types-002.md) |
| 方法known list | CompositionNotifier 8 + eventproxy 18 = 26；非模块分母 | [methods-001](../../inventory/m01-av/methods-001.md)、[methods-002](../../inventory/m01-av/methods-002.md) |
| 方法映射 | CandidateMapped14 / NeedsEvidence3 / Unmapped9 / NotImplemented0 | [mapping-001](mapping-001.md)、[mapping-002](mapping-002.md) |
| 已拟有限批 | B001–B023仅覆盖上述26个已知实体；B001–B005已静态Reviewed，B006唯一下一待分派，其余GateClosed | [batches-001](batches-001.md)、[batches-002](batches-002.md) |
| 静态审查/运行 | Reviewed5/CompositionNotifier既有8，余3 NotReviewed；I001 NeedsEvidence，Confirmed0；x86/x64及托管=NotRun | [review索引](../../reviews/m01-av/index.md)；不推Verified/Equivalent/Passed |

## 六子域文件级计划

[总队列、85文件连续ID对账与统一前置门](queue.md)。51组覆盖85文件，每文件唯一归组。
- [A 媒体入口/宿主](queue-a.md)：10组、18文件。
- [B 状态机/代理](queue-b.md)：8组、13文件。
- [C 呈现/时钟](queue-c.md)：7组、13文件。
- [D 线程/事件/通知](queue-d.md)：5组、10文件；保留两份known list，不重计。
- [E surface/采样](queue-e.md)：8组、13文件。
- [F 辅助/构建/边界](queue-f.md)：13组、18文件，含非方法配置/数据。
每组给出候选入口、拆分顺序、风险/前置；未展开方法明确待第二阶段。未知映射NeedsEvidence，不由同名推等价。
候选Core/Av目录已核实际文件名；除既有映射证据外，入口只作待取证定位，不声称读过完整实现。
[依赖与风险](dependencies.md)：COM/WMP/MF、设备、线程/回调、宏生成与跨模块owner引用。

## 未完成项与阶段门

全模块方法分母Unknown；包含WPP生成/SDK配置分支及候选新增完整清单，均未完成。
F003/F048本地定义0已确认；F012/F013、F019/F020已知清单不证明全模块InventoryComplete。
ClockWrapper与mediaeventproxy头仅部分读取，其他未展开文件不要求本轮全文读取；第二阶段每小批审查前补详细方法清单。
十三模块阶段一计划及M13全根对账完成后才开第二阶段；修复只在第三阶段独立分派。
不再以完整方法枚举阻塞其他12模块；B001–B005已完成有限静态交付；本次仅读取既有B004/B005 review并同步文档，不新增审查或修复；M004/M005已有勾选。

## 下一任务与交付

**唯一下一：M01-B006 / M01-F012-M006，CompositionNotifier::NotifyComposition复杂单方法静态审查，待串行另行分派，当前不执行。**
十三模块Stage1PlansReady及M13全根对账为已满足前置；M02阶段一不再是当前续接。旧M01-P02-R1保留为第二阶段D04计划入口，不自动开放其他批次。
全部新改文档须回读；不生成空review/issue页；生产/测试修改0，不运行、不子委派、不整理artifacts。
历史DecisionBlocked/DeviceBlocked/AudioNonZeroOneDspNotImplemented不解除；OverallOpen。
导航：[模块索引](../../module-index.md) · [入口](../../README.md) · [模板](../../templates/module-plan.md)。
