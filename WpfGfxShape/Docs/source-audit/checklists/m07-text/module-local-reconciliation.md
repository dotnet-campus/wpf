# M07：本地覆盖与正式门差集

<a id="m07-local-reconciliation"></a>

[物理账](../../inventory/m07-text/files-001.md) ↔ [原队列](../../plans/m07-text/queue-001.md) ↔ [组清单](checklist-001.md) ↔ [模块权威账](index.md)。按原组回链已交付的定义、支持、候选与待证，不重新分派或登记。

| 原组 | 唯一物理范围 | 本地覆盖与已交付证据 | 正式门剩余 |
|---|---|---|---|
| A-build | F007 | 0，[项目选择及消费](a-build-reference-reconciliation.md#a-build-reconciliation) | 有效导入/配置、链接、C0 |
| A-pch | F012/F013 | 0，[创建及消费](a-pch-consumer-reconciliation.md#a-pch-reconciliation) | 有效解析、传递宏、实际 PCH、C0 |
| A-export | F006 | 0，[聚合转发](a-export-forwarding-reconciliation.md#a-export-reconciliation) | E1/E2，ABI、候选实际消费 |
| S-storage | F008/F009 | 2+9，[组覆盖](s-storage-group-reconciliation.md#s-storage-reconciliation) | L1–L3，字体、命令、声明闭包 |
| S-base | F003 | 16，[组覆盖](s-base-group-reconciliation.md#s-base-reconciliation) | B1–B3，借用、状态、布局 |
| T-painter | F001/F002 | 4+9，[组覆盖](t-painter-group-reconciliation.md#t-painter-reconciliation) | T1/T2，预合成、状态和 alpha |
| D-bitmap | F004/F005 | 14+22，[组覆盖](d-bitmap-group-reconciliation.md#d-bitmap-reconciliation) | D1–D3，有效宏、格式和资源寿命 |
| D-perf | F010/F011 | 2+10，[组覆盖](d-perf-group-reconciliation.md#d-perf-reconciliation) | P1–P3，有效宏、次序/输出和计数 |

八组互斥，F001–F013 全部出现一次；5 个方法组/9 文件的定义小计为 88，3 个支持组/4 文件本体为零定义。有界源码范围内，未展开原组、物理文件、显式定义及非方法支持职责均为零；无新增定义或 Reviewed。T-painter 两条与 S-storage 一条仅声明不是漏登定义；D-perf 导出互斥体按定义体计，D-bitmap 配对声明不重计。候选窗口未完成实际映射，不凭同名搜索或零差集判等价、缺实现或无问题。

**正式阶段二差集不是零。** 所列配置/支持、候选与正式处置均留原 owner；静态对账不是有效目标的编译、链接、布局或运行证据。完整验收分母仍 `Unknown / MethodInventoryIncomplete`；M07 的组、子域/模块和全局正式门未勾，四格 `NotRun`，`Stage3GlobalLocked`。恢复顺序先核 A-build 可用的有效配置/链接既有证据，再按依赖回填；若没有有效目标资料，只登记真实缺件，不重复源码覆盖批或开启运行。
