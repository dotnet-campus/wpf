# R05 有限既有文档汇总（非正式验收）

[唯一动态索引](index.md) · [阶段二对账门](../../plans/m01-av/stage2-reconciliation.md) · [D 队列](../../plans/m01-av/queue-d.md)。D01–D05 五组短账均已落盘；本页只汇总既有文档覆盖，不重审、不验收实际配置及双向闭包。

| 组 / 短账 | 物理文件 ID | 有限覆盖键 | 正式验收待证（非有限队列前置） |
|---|---|---:|---|
| [D01](reconciliation-r05-d01.md) | F012/F013 | 8 | I001；通知者/注册与排空、声明及 WPP/配置闭包。 |
| [D02](reconciliation-r05-d02.md) | F019/F020 | 18 | I002；WPP/ABI、SEH、合法最终 Release 线程及回调持有。 |
| [D03](reconciliation-r05-d03.md) | F060/F061 | 36 | I003、S001–S005；apartment、owner 筛选/取消、重排队及释放。 |
| [D04](reconciliation-r05-d04.md) | F037/F038 | 21 | I004、S001–S005；COM/分配域、包失败、关闭及完成责任。 |
| [D05](reconciliation-r05-d05.md) | F076/F077 | 64 | I005、S001–S005；事件接口/顺序与 HRESULT、连接点及引用寿命、生成与实际配置。 |
| **R05 有限合计** | **五组、十个独立 fileId** | **147** | 正式父门未勾。 |

五组的定义键按 owner 不重叠。匹配声明、仅声明支持、共享宏体和跨组上下文均不重复计数；宏实例按其物理实例计一次。本次新增有限组 +1、键 +64、组外片 +0；既有 D01–D04 的 83 键不再追加。累计见唯一动态索引；M01 Reviewed1026/known1026 不变，known/Reviewed/Confirmed/NotImplemented 增量均 0。方法完整分母 Unknown / MethodInventoryIncomplete，不推全 85 物理文件已核。

**下一唯一有限任务（仅备入口，未启动）：R06/E01，F014 `d3ddevicewrapper.h`。** 入口包见[动态索引](index.md#r06-e01-next)。只接续 F014 既有定义键、报告与方法框对账，20 条仅声明单列；分配/NOTIMPL 宏按实例归属，M08/M11 支持仅引用。不领取 E02–E08，不因历史「首次审查」快照重启源码任务。D01–D05 的真实缺证独立留在正式门，不阻塞此有限任务；尚未到序的有限任务不是卡点。

仅勾 D05 和 R05 有限子门；D05 整组、R05 完整对账、M01 及全 13 模块阶段二正式父门不勾。E012/支持闭包与 Balance/Rate 不开放。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun；Stage3GlobalLocked。未做 R06，未读改源码、未构建测试或执行、未用终端脚本、未再委派、未处理 artifacts。
