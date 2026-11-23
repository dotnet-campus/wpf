# R06 有限既有文档对账汇总：E01–E08

依据 [E 队列](../../plans/m01-av/queue-e.md) 与[阶段二对账计划](../../plans/m01-av/stage2-reconciliation.md)，仅归并已交付的有限短账；不将组覆盖账当正式验收。

| 组 | 唯一物理 fileId | 已对账的既有定义键 | 短账 |
|---|---|---:|---|
| E01 | F014 | 128 | [八显式、114 NOTIMPL、六分配宏](reconciliation-r06-e01.md) |
| E02 | F017、F018 | 21 | [十二显式、九宏](reconciliation-r06-e02.md) |
| E03 | F034、F035 | 16 | [十三显式、三 COM 宏](reconciliation-r06-e03.md) |
| E04 | F036 | 1 | [连续性 inline](reconciliation-r06-e04.md) |
| E05 | F031、F032 | 15 | [九显式、六 CLEAR 宏](reconciliation-r06-e05.md) |
| E06 | F062、F063 | 13 | [七显式、六 CLEAR 宏](reconciliation-r06-e06.md) |
| E07 | F053、F054 | 25 | [二十五定义；F054 声明去重](reconciliation-r06-e07.md) |
| E08 | F055 | 6 | [六 inline；F054 声明回连](reconciliation-r06-e08.md) |

八组十三个唯一物理 fileId，与 E 队列正反一致。R06 合计 225 个既有键，其中本轮 E04–E08 为五组八文件、60 键。定义键对唯一库存、专属报告单元及真实 Reviewed 框；F036 不算入 E03，F055 不算入 E07，跨组声明/包含、宏模板与支持不重计。未新增组外片或 known/Reviewed/Confirmed/NotImplemented。全模块累计只见[唯一动态索引](index.md)，完整分母仍 Unknown / MethodInventoryIncomplete。

仅有限文档汇总完成。I001、声明/支持、生成/PCH/SDK/实际配置、候选双向闭包仍分列 Pending / Unknown / NeedsEvidence；E01–E08、R06、M01 和全 13 模块正式父门不动，E012/支持闭包与 Balance/Rate 不开放。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

[下一可执行入口：R07/F01（F004）](index.md#r07-next)，仅备入口，未领取、未核对或登记 R07。本轮只读写文档，不读改源码，不委派、不用终端或脚本，不构建、测试、执行或处理 artifacts。
