# R07/F07 有限既有文档对账：F003 av.h

[队列](../../plans/m01-av/queue-f.md#L15)、[物理库存](../../inventory/m01-av/files-001.md#L14)、[支持库存](../../inventory/m01-av/support-f07.md)、[独立报告](M01-F07-support.md)、[真实分类框](../../checklists/m01-av/support-f07.md)、[组父框](../../checklists/m01-av/checklist-003.md#L30)。唯一物理 owner M01-F003，既有全文证据 1–45。F048/F049 属 F08；聚合说明不改变物理归属。

| 支持 ID | 库存、报告与真实 [x] 框对应 |
|---|---|
| F07-S01、S02 | 28–31 四尖括号外部包含、33–37 五引号待解析包含；同一外部包含分类框，不凭拼写确定路径、SDK 或 owner |
| F07-S03 | 39 `internal.h` → F06/F033；十纯虚、四自由声明只转引 |
| F07-S04 | 40 `util.h` → F11/F070；相关 F12 inline 仍归原 owner |
| F07-S05 | 41 `milav.h` → A05/F043；相关 A06/F044 inline 不重计 |
| F07-S06 | 42 `eventproxy.h` → D02/F020；宏 inline 与 WPP 仍沿原 owner |
| F07-S07 | 16–19、24 的导出聚合说明和 `precomp.hpp` 指向；是说明，不是实际 PCH 或消费者证据 |

S03–S06 共用一个仓库头归属框。反查六个真实 [x]：九外部包含、四仓库头与聚合说明三框覆盖七个支持 ID；另三框为实读/范围、本地文本零分类、候选处置/回读。直接包含合计 13（4 尖括号＋9 引号）。本地声明、显式体、inline/模板体、类型/数据定义、宏定义与条件分支皆 0；无本地 guard 或 `#pragma once`，不推外部实体为 0、不判缺陷。定义库存、专属方法报告和 Reviewed 框均无 F003 本地键；正反差集为空仅限上述文档和分类。组 +1、物理 fileId +1、既有定义键 +0，known/Reviewed/Confirmed/NotImplemented 不变。

原→候选仅 Core/Av 目录粗入口（CandidateOnly / NeedsEvidence），候选→原无逐项反查。实际搜索路径及 SDK/ABI、传递宏、重复包含、PCH、编译链接及消费者仍 Unknown / NeedsEvidence；下一最小正式证据为一组实际配置下的直接包含解析/owner 与消费者记录，再逐项核双向映射。正式父门不动；四格 NotRun，Stage3GlobalLocked。有限下一 F08/F048–F049。
