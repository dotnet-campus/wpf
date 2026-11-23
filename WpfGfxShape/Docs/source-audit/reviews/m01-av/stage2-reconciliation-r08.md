# R08 有限既有文档对账汇总：F09–F13

按[队列 F09–F13](../../plans/m01-av/queue-f.md#L16-L20)及[对账计划](../../plans/m01-av/stage2-reconciliation.md)，串行归并五份已落盘并回读的短账。定义键只计既有库存、专属报告和真实 Reviewed 框正反对应的物理 owner。

| 组 / 短账 | 唯一物理 fileId | 既有定义键 | 证据与去重 |
|---|---|---:|---|
| [F09](reconciliation-r08-f09.md) | F064、F065 | 6 | F065 六宏实例，两报告六专属段/六框；F064 支持、F065 七配对声明、M11 模板不重计 |
| [F10](reconciliation-r08-f10.md) | F066 | 7 | 七模板定义、七独立报告/框；配对声明、共享宏与具体实例不重计 |
| [F11](reconciliation-r08-f11.md) | F069、F070 | 9 | 五自由函数、四类内成员，九独立报告/框；F070 九声明不重计 |
| [F12](reconciliation-r08-f12.md) | F071 | 4 | 三 inline、一模板，四独立报告/框；四配对声明和包含点不重计 |
| [F13](reconciliation-r08-f13.md) | F052 | 不适用 | 一个既有 S01 支持分类；内容/嵌入仍 Opaque / NeedsEvidence，不填写方法 0 |

**5/5 有限组、7 个互异物理 fileId、26 个既有定义键（6＋7＋9＋4）、新增组外片 0。** 只增有限组账覆盖，新增 known/Reviewed/Confirmed/NotImplemented 均为 0。M01 交付快照：50/51 组的 913 键＋B07 十二组外片的 113 键＝1026 键，Reviewed1026/known1026 不变；唯一剩余有限组账为 B07，不能宣布 51 组/85 物理文件全部对账。完整分母 Unknown / MethodInventoryIncomplete；当前统计仅见[权威索引](index.md)。

只完成 R08 有限文档汇总。各组、R08、R03、M01 与全 13 模块正式父门不动；支持/声明/生成/配置、消费者及候选双向闭包分别待证，F13 的独立 Opaque 门不动；E012/S002 正式支持闭包、I017 和 Balance/Rate 不开放。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

[下一唯一有限任务：R03/B07 整组既有文档汇总](index.md#b07-summary-next)，范围仅 F080/F081 十二个交付片；在 R08 之外，仅备入口，未领取、未汇总或归并入组。本轮仅文档，无源码读取或修改、终端脚本、再次委派、构建、测试、运行或 artifacts 操作。
