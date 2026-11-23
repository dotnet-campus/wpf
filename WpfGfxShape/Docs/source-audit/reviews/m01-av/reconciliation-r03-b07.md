# R03/B07 有限整组既有文档对账汇总

本轮单独领取 B07，只核十二份既有片账。按[物理库存](../../inventory/m01-av/files-002.md#L44-L46)、[队列 B](../../plans/m01-av/queue-b.md#L16-L17)及[展开队列](../../plans/m01-av/b07-expansion-queue.md#已交付目录)，仅计 F080 `wmpstateengine.cpp` 与 F081 `WmpStateEngine.h` 两个物理 owner；F082 归 B08。下表位置转记既有文档，不是新源码取证。

## 片账、键范围与反查

方法 ID 带对应 `M01-F080-` 或 `M01-F081-` 前缀。完整签名、限定类型、条件及定义边界见各短账逐键表。D 为唯一库存定义键，R 为短账所列报告专属段对应键，C 为真实 Reviewed 框对应键（不含验收框）。共享报告按专属段回查，不按报告文件重计。

| 片账 | owner 与既有定位 | 定义键 | 数量 | 库存 / 真实框 |
|---|---|---|---:|---|
| [E001](reconciliation-r03-b07-e001.md) | F080 cpp:46–518 | M001–M012 | 12 | [001](../../inventory/m01-av/methods-b07-001.md) / [001](../../checklists/m01-av/methods-b07-001.md) |
| [E002](reconciliation-r03-b07-e002.md) | F080 cpp:520–1150 | M013–M032 | 20 | [002](../../inventory/m01-av/methods-b07-002.md) / [002](../../checklists/m01-av/methods-b07-002.md) |
| [E003](reconciliation-r03-b07-e003.md) | F080 cpp:1164–1249 | M033–M035 | 3 | [003](../../inventory/m01-av/methods-b07-003.md) / [003](../../checklists/m01-av/methods-b07-003.md) |
| [E004](reconciliation-r03-b07-e004.md) | F080 cpp:1255–1290 | M036–M037 | 2 | [004](../../inventory/m01-av/methods-b07-004.md) / [004](../../checklists/m01-av/methods-b07-004.md) |
| [E005-01](reconciliation-r03-b07-e005-01.md) | F080 cpp:1295–2125 | M038–M047 | 10 | [005](../../inventory/m01-av/methods-b07-005.md) / [005](../../checklists/m01-av/methods-b07-005.md) |
| [E005-02](reconciliation-r03-b07-e005-02.md) | F080 cpp:2138–2819 | M048–M058 | 11 | [006](../../inventory/m01-av/methods-b07-006.md) / [006](../../checklists/m01-av/methods-b07-006.md) |
| [E005-03](reconciliation-r03-b07-e005-03.md) | F080 cpp:2830–3418 | M059–M071 | 13 | [007](../../inventory/m01-av/methods-b07-007.md) / [007](../../checklists/m01-av/methods-b07-007.md) |
| [E005-04](reconciliation-r03-b07-e005-04.md) | F080 cpp:3431–4117 | M072–M081 | 10 | [008](../../inventory/m01-av/methods-b07-008.md) / [008](../../checklists/m01-av/methods-b07-008.md) |
| [E005-05/E009–E011](reconciliation-r03-b07-e005-05.md) | F080 cpp:4129–4648，EOF 4650 | M082–M098 | 17 | [009](../../inventory/m01-av/methods-b07-009.md) / [009](../../checklists/m01-av/methods-b07-009.md) |
| [S001](reconciliation-r03-b07-s001.md) | F081 h:49、52、746 | M001–M015 | 15 | [010](../../inventory/m01-av/methods-b07-010.md) / [010](../../checklists/m01-av/methods-b07-010.md) |
| [E006–E008/E012](reconciliation-r03-b07-e006-e008-e012.md) | F081 h:1–817 | 声明配对，不立键 | 0 | [声明分类](../../inventory/m01-av/b07-header-closure.md) |
| [S002](reconciliation-r03-b07-s002.md) | F080/F081 | 诊断、生成与配置分类，不立键 | 0 | [支持记录](../../inventory/m01-av/methods-b07-009.md#L90) / [支持框](../../checklists/m01-av/methods-b07-009.md#L68) |

九片 F080 的键范围首尾相接、互不重叠，合为 M001–M098（主类 90、嵌套节点 1、栈 7）。F081 的 15 个键是主类 CLEAR 六项、主类 COM 三项及嵌套节点 CLEAR 六项；两个 owner 的同序号不合并。按片账正查库存→专属报告段→真实框，反查报告/框→同一物理 owner 和键，归并后 D=R=C={F080:M001–M098, F081:M001–M015}。六向差集 D−R、R−D、D−C、C−D、R−C、C−R 均为空，无重复或悬空键；仅限既有片账所核文档，不表示重新审查报告或证明完整分母。

## 去重及正式待证项

- F081 的 98 条配对声明回连 F080；D001–D004 四项仅声明单列，不推断无实现；四项 F082 inline 转引及 h:816 包含不计入 B07。共享模板、底层支持、声明拼写/默认实参及 DBG 方法体内条件不另立键。物理库存 `NE/P/待建` 与展开队列旧 `NotReviewed` 不覆盖逐键 Reviewed 登记，本轮不改历史材料。
- E012/S002 正式支持闭包未验收。声明的定义/使用及消费者、CLEAR/COM/继承/模板、SDK/PCH/ABI、DBG/WPP/tmh、实际编译链接/配置和生成实体仍 Pending / Unknown / NeedsEvidence，不填零。
- 原→候选仍缺逐项合同的生产、发布及消费证据（含状态/线程、失败、所有权与 COM/ABI）；候选→原仍缺独有行为、代际过滤及异步清理等反向归属。后续正式补证应分别按两向合同及真实配置取证；[I017](../../issues/m01-av/M01-AV-I017.md)仍 NeedsEvidence，不判 Equivalent、Passed 或 NotImplemented。

## 归并与续接

只完成 B07 有限文档汇总：F080 九片 98 键 + F081 S001 十五键 + 两份零新增分类片 = 十二片 113 键。B07 有限组 +1，组内键 +113，组外片 −12、组外键 −113；覆盖键净增 0，known/Reviewed/Confirmed/NotImplemented 新增均为 0。M01 从 50/51 组（913 键）加组外 113 键，变为 **51/51 有限组（1026 键），组外 0**。B07 Reviewed113/known113、M01 Reviewed1026/known1026 不变；完整分母 Unknown / MethodInventoryIncomplete。有限组账不代替 85 物理文件的逐项正式覆盖验收。

只勾 [B07 有限文档汇总](../../plans/m01-av/stage2-reconciliation.md#b07-summary-prepared)。B07、R03、M01 及全 13 模块正式父门、方法验收与 E012/S002 正式支持闭包不动；不开放 Balance/Rate。

B07 交付时的后续已由独立分派完成，见 [R03/B01–B08 有限批级汇总](stage2-reconciliation-r03.md)。本 B07 短账保留原授权边界，不作为当前调度入口；当前续接只见[动态索引](index.md)。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked。未读改源码，未用终端或脚本、未再委派、未构建/测试/执行、未处理 artifacts。
