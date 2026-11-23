# R07 有限既有文档对账汇总：F01–F08

依 [F 队列](../../plans/m01-av/queue-f.md#L9-L16) 与[阶段二对账计划](../../plans/m01-av/stage2-reconciliation.md)，仅归并已落盘并回读的八组短账。定义键只计既有库存、专属报告与真实 Reviewed 框正反对应的物理 owner。

| 组 | 唯一物理 fileId | 既有定义键 | 证据与去重 |
|---|---|---:|---|
| F01 | F004 | 0 | [六项构建/WPP 支持分类](reconciliation-r07-f01.md)，不计外部执行或生成实体 |
| F02 | F005 | 0 | [六项项目/配置支持分类](reconciliation-r07-f02.md)，项目项不替代物理库存 |
| F03 | F028 | 0 | [四项 WPP 配置分类](reconciliation-r07-f03.md)，生成仍 Unknown |
| F04 | F008、F009 | 2 | [F008 M001/M002 两个 DBG 定义](reconciliation-r07-f04.md)，F009 两条配对声明不重计 |
| F05 | F029、F030 | 0 | [五个数据支持 ID、四个支持框](reconciliation-r07-f05.md)，不计方法 |
| F06 | F033 | 0 | [十纯虚、四自由声明及类型分类](reconciliation-r07-f06.md)，引用定义 owner 不重计 |
| F07 | F003 | 0 | [十三条直接包含、七支持 ID、六分类框](reconciliation-r07-f07.md)，四仓库头沿原 owner |
| F08 | F048、F049 | 0 | [两文件、S01–S09/D01 与六分类框](reconciliation-r07-f08.md)，执行宏模板及跨组实例不重计 |

八组、11 个互异物理 fileId，与 R07 队列范围正反一致；共 2 个既有定义键，均来自 F04。本轮 F07/F08 为两组、三文件、0 键。各短账空差集只适用于已核既有文档，外部、隐式和生成实体不填 0。未新增组外片或 known/Reviewed/Confirmed/NotImplemented；M01 动态累计只见[唯一索引](index.md)，完整分母仍 Unknown / MethodInventoryIncomplete。

仅完成有限文档汇总。声明定义 owner/消费者、SDK/ABI/PCH、宏与生成、实际配置/链接、原→候选及候选→原闭包分别 Pending / Unknown / NeedsEvidence。F01–F08、R07、M01 和全 13 模块正式门不动；E012/支持闭包与 Balance/Rate 不开放。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

[唯一续接入口：R08/F09（F064–F065）](index.md#r08-next)，只备入口，未领取、核对或登记 R08；F13 仍独立 Opaque / NeedsEvidence，不填方法 0。本轮仅读写文档，不读改源码、不再委派、不用终端或脚本，不构建、测试、执行或操作 artifacts。
