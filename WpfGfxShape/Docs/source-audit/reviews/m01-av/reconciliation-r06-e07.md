# R06/E07：F053/F054 25 键有限既有文档对账

[物理库存](../../inventory/m01-av/files-002.md#L18) · [类型/声明](../../inventory/m01-av/types-e07.md) · [I001](../../issues/m01-av/M01-E07-I001.md)。`SampleQueue` 的可执行定义只归 F053 `samplequeue.cpp`，F054 `SampleQueue.h` 单列支持；完整签名、行域和条件沿库存逐键核对。

| F053 唯一库存 | 对应专属报告单元（按键顺序） | 真实 Reviewed[x] |
|---|---|---|
| [M001–M010](../../inventory/m01-av/methods-e07-001.md#L8)，cpp38–741 | [构造](M01-E07-M001.md)、[析构](M01-E07-M002.md)、[Init](M01-E07-M003.md)、[M004–M008 五段](M01-E07-M004-M008.md#L5)、[M009–M010 两段](M01-E07-M009-M013.md#L5)；媒体/设备切换、混合取还、时间与 flush。 | [10 框](../../checklists/m01-av/methods-e07.md#L6) |
| [M011–M017](../../inventory/m01-av/methods-e07-002.md#L8)，cpp757–1354 | [M011–M013 三段](M01-E07-M009-M013.md#L17)、[M014](M01-E07-M014.md)、[M015](M01-E07-M015.md)、[M016](M01-E07-M016.md)、[M017](M01-E07-M017.md)；合成取还、暂停、视图与 CAS。 | [7 框](../../checklists/m01-av/methods-e07-002.md#L6) |
| [M018–M025](../../inventory/m01-av/methods-e07-003.md#L8)，cpp1366–1782 | [M018](M01-E07-M018.md)、[M019–M021 三段](M01-E07-M019-M021.md#L5)、[M022](M01-E07-M022.md)、[M023](M01-E07-M023.md)、[M024](M01-E07-M024.md)、[M025](M01-E07-M025.md)；分配/释放、时间计算、诊断与选帧。 | [8 框](../../checklists/m01-av/methods-e07-003.md#L6) |

三页库存 25 键对应 15 份报告的 25 个专属单元及三页 25 个真实框，六向差集仅限既有文档为空。F054 的 25 配对声明、两禁复制声明、枚举/结构/常量不增定义；六 inline 声明/包含只回连 E08/F055（M025 等转引不计）；M011 体内 DBG 与日志宏不拆键。物理 NE/P/待建、组清单旧 1/25 与方法页历史聚合框不替代真实子框。

I001、支持/实际配置及正式父门仍未勾；`SampleQueue.tmh`、PCH、SDK/ABI、DBG/WPP 与 C 调度集成配置待证。原→候选缺三槽视图/CAS、跨线程选取归还、连续性及 COM/EVR 释放闭包；候选→原缺单 pending、Frame 快照、命令/seek flush 与诊断消费者回指。最小正式补证为同一取样→提交/失配→归还/唤醒链两侧落点及其引用、哨兵与配置。有限组 +1、键 +25，组外片及 known/Reviewed/Confirmed/NotImplemented +0；四格 NotRun，Stage3GlobalLocked。下一 E08。
