# M01 文件级队列 D：线程/事件/通知

[总队列与统一前置门](queue.md) · [当前唯一进度](../../reviews/m01-av/index.md)。5组、10文件；D01→D05。候选路径相对WpfGfxShape/Code/WpfGfxShape/。
第一阶段Stage2Queued/GateClosed为历史规划，不再作当前领取入口；当前按第二阶段独立方法框串行执行。全部完整组父门仍未完成。

| 组 | 唯一fileId及core/av/相对路径 | 文件级候选入口 | 当前静态边界 |
|---|---|---|---|
| D01 | F012 CompositionNotifier.cpp；F013 CompositionNotifier.h | Core/Av/CompositionNotifier.cs、VideoSlave.cs | 已知8定义Reviewed，宏/声明/包含闭包及I001待证；见methods-d01 |
| D02 | F019 eventproxy.cpp；F020 eventproxy.h | Core/Av/EventProxy.cs、Abi/EventProxyExports.cs | 已知18实体Reviewed，沿用既有ID/B009–B024；配置/WPP及I002待证；见methods-d02 |
| D03 | F060 StateThread.cpp；F061 StateThread.h | Core/Av/StateThread.cs | 已知36定义Reviewed，5仅声明支持处置已勾；D03-S001–S005及I003验收待证；不关闭完整父门 |
| D04 | F037 mediaeventproxy.cpp；F038 mediaeventproxy.h | Core/Av/MediaEventProxy.cs、MediaInstance.cs、StateThread.cs | 21 个既有定义及 4 项仅声明分类见[短账](../../reviews/m01-av/reconciliation-r05-d04.md)；S001–S005 及完整父门未勾 |
| D05 | F076 WmpEventHandler.cpp；F077 WmpEventHandler.h | Core/Av/MediaEventProxy.cs、IndependentMediaIdentity.cs | 64 个既有定义已完成[有限文档对账](../../reviews/m01-av/reconciliation-r05-d05.md)；I005、事件顺序/HRESULT、配置与支持仍待证，整组未验收 |

D03支持文档本次已实际读取：d03-declaration-support全文1–43、methods-d03全文1–63、methods-003全文1–74（截断段另补）、types-003全文1–32、I003全文1–107、d03-macro-evidence全文1–29、review索引全文分段及checklist-002的D03/D04段。核得62/known62、五声明框已勾、S001–S005及父门未勾；不追认此前“已回读queue-d”说法。此页现纠正旧B006及D04未来不启动的陈旧续接，写后还须实际回读。
D03支持待证独立留门，不无穷回读阻塞D04未审文件。known不是全模块分母，完整M01方法/未审分母Unknown / MethodInventoryIncomplete。
[R05 有限汇总](../../reviews/m01-av/stage2-reconciliation-r05.md)覆盖 D01–D05；正式支持/配置待证单列，无新 D 组源码任务。下一有限组仅见[唯一动态索引](../../reviews/m01-av/index.md)。
x86/x64/托管=NotRun；不子委派、终端、脚本、运行、构建、测试、发布，不改源码/expected或整理artifacts。第三阶段GlobalLocked直到13模块全部完成阶段二全局门，且不自动授权修复。
