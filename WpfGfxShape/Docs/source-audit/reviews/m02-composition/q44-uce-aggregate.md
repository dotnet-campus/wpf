# M02-S2-Q44：UCE 聚合头证据账

[支持清单](../../checklists/m02-composition/methods-q44.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/F/Q44。

<a id="q44-s01"></a>
## S01 · 日志及通道/分区聚合（独占）

F081:1–55：23 定义 ENABLE_PARTITION_MANAGER_LOG=1，先于 SDK 跟踪/AVRT 及通道、资源、分区和合成头；`precomp.hpp:87` 消费聚合。F081 不含事件发射体，Q26 的状态写、Q27 的环形日志、Q39 的同步提交消费开关，定义不回灌。候选 `PartitionScheduler.cs:45–59` 为命令失败/异常诊断，不证此开关或同一 ABI。待核生效 PCH/SDK、日志配置和载荷对应。

<a id="q44-s02"></a>
## S02 · 绘制与缓存聚合（独占）

F081:57–95 从 clip/类型、图遍历/边界至 3D/绘制、三类目标、资源 API 和 VisualCache 头，只有包含；例如 72→Q34、76→Q30、80–81→Q31/Q33、87→Q36、89→Q38。外部 brushcontext 等按所属物理文件计。候选 `GeneratedVisualRenderer.cs:16–31` 是绘制入口，不是这套包含或定义去重的映射。待核实际解析顺序、大小写和 ABI；不据静态聚合推导各平台已编译。

<a id="q44-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L44) ↔ [队列](../../plans/m02-composition/queue-002.md#L28) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q44-expansion-next) ↔ [支持](../../checklists/m02-composition/methods-q44.md) ↔ 本账：一个物理文件、两支持片、零本地定义；56 为空行，包含体归原文件，一个对象宏不加方法键。本组无遗漏、重复、未分派。M02/F/Q44 保留生效包含、ABI/配置和候选映射待证；父门未勾、四格 NotRun、Stage3GlobalLocked。
