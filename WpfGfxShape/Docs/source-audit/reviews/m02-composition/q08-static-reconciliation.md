# M02-S2-Q08：静态账本对账与支持边界

[Inventory](../../inventory/m02-composition/files-001.md#l25) · [原队列](../../plans/m02-composition/queue-001.md#l19) · [组清单](../../checklists/m02-composition/checklist-001.md#q08) · [方法及待证](../../checklists/m02-composition/methods-q08.md#pending-evidence) · [续接](../m01-av/index.md#stage2-evidence-blocker)

唯一 owner：M02 / B / Q08。本批只核 Q08 文档状态和现有支持边界，不增审方法或展开依赖。原队列第 19 行仅 F013/F014，与 inventory 第 25–26 行及组清单两个物理键相符。已修正 inventory 的旧静态计数，不更改 `NE` 或文件归属。

| 原键 | 已登记静态审查 | 正式验收边界 |
| --- | --- | --- |
| [F013](../../checklists/m02-composition/methods-q08-f013.md) | M001–M045，45/45；B01–B41 | 类外实现；不把生成分发片段复制为本文件定义 |
| [F014](../../checklists/m02-composition/methods-q08-f014.md) | M001–M019，19/19；B42–B48；11 类内、8 宏生成 | 配对声明、基类、宏来源和布局支撑不另计 |
| Q08 | 64/64，仅方法静态完成 | 支持、映射、待证及正式组门仍开着 |

比对签名页、组汇总及逐批报告入口；两签名页未见未勾方法行或缺少证据链接的已勾方法行。此为已登记文档对账，不验证全部链接目标的内容，不宣称独立重枚举源码或全模块覆盖。M02 已展开 6/51 组，149/149 是已登记定义，完整分母 Unknown / MethodInventoryIncomplete。

| 支持/映射范围 | 已有静态边界 | 下一项取证与处置 |
| --- | --- | --- |
| 构建、PCH、诊断、宏及 ABI | 方法页保留 uce.vcxproj/PCH、DBG/DEBUG/PRERELEASE、计量与基类来源；原文件与支持项不混计 | Win32/x64 实际求值、PCH/链接归属、诊断、字段与虚槽必须另外补证；不勾最终处置 |
| 生成分发及队列依赖 | F013:M005 消费生成片段；F027/Q15 是物主，Q36/Q37 只依赖 | 生成物和协议实际绑定仍待证；不转移定义、不开依赖批 |
| 原生/候选映射 | 各已审签名保留近邻/搜索界；C2/C5 与生命周期、呈现、设备、通知边未正式验收 | 原 owner M02/B/Q08 继续保留字段/所有权、错误传播、重入和时序待证；未作静态穷尽或运行处置决定 |

本次只交付局部对账和下一组准备，不勾支持、映射、待证及组/域/模块/全局门。定义、Reviewed、Confirmed、NotImplemented 净增 0。四格 NotRun，Stage3GlobalLocked。
