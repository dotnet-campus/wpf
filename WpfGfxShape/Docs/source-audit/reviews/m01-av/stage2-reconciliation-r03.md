# R03/B01–B08 有限批级既有文档对账汇总

单独领取 R03 批级文档汇总，只归并八份已交付的有限组账。以[队列 B](../../plans/m01-av/queue-b.md)、[物理库存](../../inventory/m01-av/files-002.md#L9-L49)和[阶段二对账计划](../../plans/m01-av/stage2-reconciliation.md#r03-limited-summary)双向核物理 fileId、文件名和唯一归组；定义键沿各短账的物理 owner、既有 methodId、限定签名及记载的条件边界归一，不按报告批号或包含点计数。

| 组与短账 | 唯一物理文件 | 既有定义键（省略 M01 前缀） | 键数 | 归属与去重 |
|---|---|---|---:|---|
| [B01](reconciliation-r03-b01.md) | F045 `playerstate.cpp`；F046 `playerstate.h` | F045:M001–M012 | 12 | F046 的 12 配对声明、2 项仅声明和包含不立键；F047 模板归 B02 |
| [B02](reconciliation-r03-b02.md) | F047 `playerstate.inl` | F047:M001–M007 | 7 | M001 两个互斥配置体归同一键，7 键/8 物理体；F046 转引不重计 |
| [B03](reconciliation-r03-b03.md) | F058 `SharedState.cpp`；F059 `SharedState.h` | F058:M001–M028 | 28 | F059 的 28 配对声明不立键；Optional 调用及实例不迁入 B03 |
| [B04](reconciliation-r03-b04.md) | F067 `UpdateState.cpp`；F068 `UpdateState.h` | F067:M001–M016 | 16 | F068 的 16 配对声明不立键；Optional 仍归 F047/B02，宏生成待证 |
| [B05](reconciliation-r03-b05.md) | F083 `WmpStateEngineProxy.cpp`；F084 `WmpStateEngineProxy.h` | 不计入本组：F085 九键转引 | 0 | F083 支持、F084 七成员及两自由模板声明；0 仅指本组计入数，不是全配置方法数 |
| [B06](reconciliation-r03-b06.md) | F085 `WmpStateEngineProxy.inl` | F085:M001–M009 | 9 | B05/B06 共享的库存、报告段及真实框只按 F085/B06 计一次；D 线程仅支持转引 |
| [B07](reconciliation-r03-b07.md) | F080 `wmpstateengine.cpp`；F081 `WmpStateEngine.h` | F080:M001–M098；F081:M001–M015 | 113 | F080 九片 98 键、F081 S001 15 键；另两片配对声明/支持分类不立键。F081 的 98 配对声明、4 项仅声明和向 F082 的 4 项转引不重计 |
| [B08](reconciliation-r03-b08.md) | F082 `WmpStateEngine.inl` | F082:M001–M004 | 4 | 四个 inline 归 F082/B08；F081 的声明及包含不重计，WMPPlayState 重载仍为 B07 仅声明 |

**8/8 有限组，13 个互异物理 fileId，189 个既有定义键**（12＋7＋28＋16＋0＋9＋113＋4）。队列 B 的 13 个 fileId 与库存状态 B 的 13 行正反相同，无漏项或重复归组。以短账已核的库存定义（D）、专属报告段（R）、真实 Reviewed 框（C）键集归并：剔除 B05 对 F085 的重复转引、F046 对 F047 的转引和 F081 对 F082 的转引后，八组计入集合两两不交，D＝R＝C，六向差集为空。此结论仅限八组短账已核的键，不是本次重审逐方法报告，也不证明完整定义、实际配置或候选覆盖。物理库存中的 NE/P/待建标签不覆盖既有详细键账，本次不改来源分类。

本次只完成批级归并：有限组、覆盖键及组外片净增均为 0，known/Reviewed/Confirmed/NotImplemented 新增均为 0。M01 仍为 **51/51 有限组（1026 个既有键），组外 0 片/0 键；Reviewed1026/known1026**。完整分母 Unknown / MethodInventoryIncomplete；不宣称 85 个物理文件正式覆盖。

只勾 R03 有限批级文档门。B01–B08、R03、M01 及全 13 模块正式父门均不动：声明/消费者支持、模板实例与实际编译链接配置/生成、SDK/PCH/ABI、原→候选与候选→原闭包仍 Pending / Unknown / NeedsEvidence。E012/S002 正式支持闭包和 I017 不开放，I013–I016 亦不关闭；不判 Equivalent、Passed 或 NotImplemented，不开放 Balance/Rate。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

R03 交付时登记的后继已由独立分派完成，见 [R04/C01–C07 有限批级文档汇总](stage2-reconciliation-r04.md)，不再调度。本轮未读改源码、未使用终端或脚本、未再委派、未构建/测试/执行、未处理 artifacts。
