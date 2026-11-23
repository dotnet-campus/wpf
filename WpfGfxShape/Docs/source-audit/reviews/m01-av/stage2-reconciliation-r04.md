# R04/C01–C07 有限批级既有文档对账汇总

本次单独领取 R04 批级文档汇总，只归并七份已交付组账。用[队列 C](../../plans/m01-av/queue-c.md)、物理库存 [001](../../inventory/m01-av/files-001.md)/[002](../../inventory/m01-av/files-002.md)及[阶段二对账计划](../../plans/m01-av/stage2-reconciliation.md#r04-limited-summary)正反核 fileId、路径和唯一归组。定义键沿用组账的物理 owner、既有 methodId、限定签名及文本条件；报告序号、别名、配对声明和转引不另立键。

| 组与短账 | 唯一物理文件（均属 M01） | 既有定义键 | 键数 | 归属与去重 |
|---|---|---|---:|---|
| [C01](reconciliation-r04-c01.md) | F010 `ClockWrapper.cpp`；F011 `ClockWrapper.h` | F010:M001–M028 | 28 | F011 的 28 配对声明、基类纯虚、D001–D004 与 `EvrPresenter` 前置声明不立键 |
| [C02](reconciliation-r04-c02.md) | F021 `EvrFilterWrapper.cpp`；F022 `EvrFilterWrapper.h` | F021:M001–M025；F022:M001–M006 | 31 | F022 的 25 配对声明回连 F021；H001–H006 与报告 M026–M031 回连 F022:28 的六个实例，不另计 |
| [C03](reconciliation-r04-c03.md) | F026 `fakepp.cpp`；F027 `fakepp.h` | F026:M001–M043；F027:M001–M014 | 57 | F027 的 43 配对声明不计；F027 十四键为 5 手写 inline＋3 COM 宏＋6 分配宏实例，报告 M044–M057 回连该十四键 |
| [C04](reconciliation-r04-c04.md) | F050 `PresenterWrapper.cpp`；F051 `PresenterWrapper.h` | F050:M001–M013 | 13 | F051 的 13 配对声明回连 F050；呈现器、调度、队列和设备依赖仅转引，不迁入定义 |
| [C05](reconciliation-r04-c05.md) | F056 `samplescheduler.cpp`；F057 `SampleScheduler.h` | F056:M001–M023 | 23 | F057 的 23 配对声明回连 F056；F057 M024/M025 仅声明，SampleQueue 留原 owner |
| [C06](reconciliation-r04-c06.md) | F023 `evrpresenter.cpp`；F024 `EvrPresenter.h` | F023:M001–M083；F024:M001–M011 | 94 | F024 的 83 配对声明回连 F023；2 项普通仅声明、4 项禁复制、8 项 F025 转引不立键。F024 的 5 个 NOTIMPL 宏体和 6 个分配宏实例各计一次，不作 NotImplemented 判定 |
| [C07](reconciliation-r04-c07.md) | F025 `EvrPresenter.inl` | F025:M001–M008 | 8 | F024 的八条配对声明及包含不重计；`ProcessSamplesData` 虽为 inline，仍归 F023:M077/C06 |

**7/7 有限组、13 个互异物理 fileId、254 个既有定义键**（28＋31＋57＋13＋23＋94＋8）。队列 C 与两页物理库存对应 C 域的 fileId 集合均为 `{F010–F011, F021–F027, F050–F051, F056–F057}`，无漏项或重复归组；F050/F051 虽未沿用“呈现C”标签，库存的 C04 登记与队列及短账相符。H/P/待建和 NE/P/待建等粗粒度旧登记不覆盖详细键账；F050/F051 的来源分类也仍待证，不改物理库存。

C02、C03、C06 的宏体按各类物理调用点分开计，跨组共享模板不计为额外定义。剔除 C06/C07 的头声明与包含重复引用，以及其他声明、消费者与支持转引后，七组计入集合两两不交。归并各组已经核对的库存定义（D）、报告专属证据单元（R）、真实 Reviewed 框（C），得 **D＝R＝C**，六向差集为空；仅限七份组账所核文档集合，不是本轮重审逐方法证据、完整配置或候选覆盖结论。

本轮有限组、覆盖键、组外片及 known/Reviewed/Confirmed/NotImplemented 净增均为 0。M01 仍为 **51/51 有限组（1026 个既有键），组外 0 片/0 键，Reviewed1026/known1026**；完整分母 Unknown / MethodInventoryIncomplete，不宣称 85 个物理文件正式覆盖。只勾 R04 有限批级文档门；C01–C07、R04、M01、全 13 模块正式父门不动。声明/消费者、生成与实际编译链接配置（含 SDK/PCH/ABI）、原→候选与候选→原闭包仍 Pending / Unknown / NeedsEvidence。E012/S002 正式支持闭包、Balance/Rate 不开放；不判 Equivalent、Passed 或 NotImplemented。Stage3GlobalLocked。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

[当前续接与卡点](index.md#stage2-evidence-blocker)：现有入口无已分派的下一有限文档任务；R05 有限汇总已交付，不重领。R04 正式验收的一个具体卡点为 [C07 M006-N06](M01-C07-M006.md)：现有候选记录只有负 HRESULT 传播或重建设备标记，仍缺错误分类命中后直达软件设备选择的调用点、实际配置和返回 HRESULT 的处理责任。正式补证须另行明确授权，本轮未启动。本轮未读改源码、未使用终端或脚本、未再次委派、未构建/测试/执行、未处理 artifacts。
