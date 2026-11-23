# R03/B07 E005-04：F080 第八片有限既有文档定义对账

## 所属与逐键核对

仅 [B07](../../plans/m01-av/queue-b.md#L16) / [E005-04](../../plans/m01-av/b07-expansion-queue.md#L16) 的 F080 `wmpstateengine.cpp` cpp:3431–4117，止于 `FinishSeekToArc`。[物理库存](../../inventory/m01-av/files-002.md#L44-L45)与分组队列定位 F080/B07 为定义唯一 owner；F081 `WmpStateEngine.h` 配对声明只作支持。

D=[库存008](../../inventory/m01-av/methods-b07-008.md#L66) 定义行及该页有效状态；R=报告专属段；C=[复选页008](../../checklists/m01-av/methods-b07-008.md#L15) 的真实 Reviewed[x] 子框，不是验收框。键统一带 `M01-F080-` 前缀。

| 键 / 完整定义签名 | F080 定义（签名；体起）／F081 配对声明 | D / R / C |
|---|---|---|
| M072 `HRESULT CWmpStateEngine::UpdateCanPause(void)` | cpp:3431–3484（3431–3435；3436）／h:498–501 | 68 / [M072](M01-B07-M068-M072.md#L48) 48–54 / 16 |
| M073 `HRESULT CWmpStateEngine::InternalCanSeek(void)` | cpp:3497–3536（3497–3501；3502）／h:523–526 | 69 / [M073](M01-B07-M073.md) 1–12 / 18 |
| M074 `HRESULT CWmpStateEngine::UpdateHasAudioForWmp11(void)` | cpp:3538–3606（3538–3542；3543）／h:528–531 | 70 / [M074](M01-B07-M074.md) 1–12 / 20 |
| M075 `HRESULT CWmpStateEngine::DoVolumeArc(void)` | cpp:3618–3657（3618–3622；3623）／h:320–323 | 71 / [M075](M01-B07-M075.md) 1–12 / 22 |
| M076 `HRESULT CWmpStateEngine::DoBalanceArc(void)` | cpp:3670–3709（3670–3674；3675）／h:325–328 | 72 / [M076](M01-B07-M076.md) 1–12 / 24 |
| M077 `HRESULT CWmpStateEngine::DoRateArc(void)` | cpp:3721–3761（3721–3725；3726）／h:330–333 | 73 / [M077](M01-B07-M077.md) 1–12 / 26 |
| M078 `HRESULT CWmpStateEngine::BeginUrlArc(void)` | cpp:3775–3859（3775–3779；3780）／h:344–347 | 74 / [M078](M01-B07-M078.md) 1–13 / 28 |
| M079 `HRESULT CWmpStateEngine::ContinueUrlArc(void)` | cpp:3871–3911（3871–3875；3876）／h:349–352 | 75 / [M079](M01-B07-M079.md) 1–13 / 30 |
| M080 `HRESULT CWmpStateEngine::BeginSeekToArc(void)` | cpp:3923–4038（3923–3927；3928）／h:354–357 | 76 / [M080](M01-B07-M080.md) 1–21 / 32 |
| M081 `HRESULT CWmpStateEngine::FinishSeekToArc(void)` | cpp:4049–4117（4049–4053；4054）／h:369–372 | 77 / [M081](M01-B07-M081.md) 1–20 / 34 |

反查 1 个共享报告专属段与 9 份独立报告，以及 10 个真实勾框，均回到同一 owner、完整签名及库存定义范围。M068–M071 不计入；跨报告支持引用不重计。D=R=C={M072–M081}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限本片既有文档。10 键均为 SourceLocated / Reviewed / Reviewed；精确一对一映射 Unknown，mapping/finding=NeedsEvidence。均显式 `void`、非 `static`、无方法 `const`、默认参数和 SAL 参数差异。库存未列显式 `#if` 定义变体，不据此推全配置覆盖。

## 局部证据和双向缺口

只转记报告，不读原或候选正文。以下 C/V/A 指 `WpfGfxShape/Code/WpfGfxShape/Core/Av/` 下 `IndependentMediaIdentity.cs` / `IndependentVideoPlaybackOwner.cs` / `IndependentAudioPlaybackOwner.cs`。I017 对应 [M072](../../issues/m01-av/M01-AV-I017.md#L132)、[M073–M077](../../issues/m01-av/M01-AV-I017.md#L109)、[M078–M081](../../issues/m01-av/M01-AV-I017.md#L92)，十个方法验收主框及 I017 对应框均未勾。

| 键 | 原行为／候选报告范围 | 原→候选待证 | 候选→原待证 |
|---|---|---|---|
| M072 | preroll 缓存或 WMP 可暂停刷新；C:1079–1091/1051–1053/1094，V:108–129 | Play 前提、共享提交、COM/OOM 失败 | bit4、视频可用性、未知返回 false 与关闭/指针错误如何回连能力刷新 |
| M073 | currentPosition 可用性查询，仅成功更新缓存；C:761–817/1055–1057/1079–1091，V:108–128 | 动态查询与失败保留 | bit2、本地路径限制和 seek 准入各自如何对应能力查询，不能借 bit4 替代 |
| M074 | 仅配置启用才枚举音频并发布；C:1145–1178，V:108–128 | 禁用不发布、零流 false 与 COM/VARIANT 失败 | 缓存/状态分支、未知元数据和负结果如何对应共享提交 |
| M075 | pending 先写，put 成功才提交 current/actual；C:983–1007/467–489，A:99–125 | 单位、mask、QI/put 失败后的部分提交 | [0,1]、无音频目标缓存和异步失败如何对应原三态与设备观察点 |
| M076 | balance 三态提交；C:985–1007/467–489，A:106–111/113–125 | 范围转换、失败保留 pending | [-1,1]、目标缓存/异步失败和设备声道增益如何对应 put 与三态 |
| M077 | rate 独立提交，特殊成功码转换；C:977–982/491–557/638–662，V:187–195/173–185 | 值域、action 分离及特殊成功码失败 | 无源缓存、音频 0/1、rate/action、deferred 与 Task/clock 如何对应独立 rate 提交 |
| M078 | URL 写入、重置、清栈后压续接，可部分提交；C:152–219，支持 221–253/255–294 | URL/seek/rate 重置、栈失败及顺序 | owner 代次、metadata 保留及异步开源如何对应原状态线程和重置 |
| M079 | URL 相等才提交，否则压栈；Cleanup 恒 S_OK；C:243–253/255–373 | actual URL 更新/唤醒、部分提交和错误观察 | owner/closing 门、Opened/事件 1、11、8 与 Task 失败如何对应原完成和返回值 |
| M080 | 严格阈值、Ended 三态重置及同步 Finish；C:761–817 | 时间单位、阈值、不支持及 put 失败分流 | 代次、合并、异步受理与音视频 seek 如何回连 PostSeek/续接及同步完成 |
| M081 | 位置偏差不阻断，Stopped 可免等待；C:663–695，V:197–219/221–242（支持核读至 258） | didSeek、PostSeek/续接、部分提交与栈错误 | Task/flush 超时、合并、deferred/状态与帧观察如何对应通知或 Stopped 完成 |

F081 十条配对声明只作支持。SetCanPause、SetHasAudio、PostSeek、栈、`util.inl` 及邻片引用不加定义键；F082/B08 inline 不重计。仅声明的复制构造、复制赋值、另一 `IsStatePartOfSet` 重载和 `SetPauseTimeOnPresenter` 不判无实现。物理库存 `NE/P/待建` 与 008 历史 NotReviewed/旧计数只记差异，不覆盖现有 10/10。M075 库存、复选页、专属报告和 I017 一致为 cpp:3618–3657；邻片支持曾含补读至 3659，不并入定义范围。

宏、生成、实际配置、SDK/PCH/ABI、继承/COM、reader、SharedState、设备/clock/事件接收者及候选全量双向/CandidateOnly 闭包仍 Unknown / Pending / NeedsEvidence，不填零。若另获授权，最小补证为定向核对能力发布及属性三态、URL 提交、seek 完成的原/候选观察点和错误传播；本次不补证，不单开 Balance/Rate 核实或修复。I017 仍 NeedsEvidence，不判 Equivalent、Passed、Confirmed 或 NotImplemented。

## 交付与唯一续接

独立片 +1、组 +0、known +0 / Reviewed +0；Confirmed、NotImplemented 均新增 0。B07 E001–E005-04 八片 81 键（12+20+3+2+10+11+13+10），与已交付 16/51 组的 255 键合计 336 键；余 35 组含 B07，不宣称 85 物理文件全核。M01 局部 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。仅同步 E005-04 有限子门；方法验收、B07 整组、R03、M01 及全 13 模块阶段二父门不勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked，严格合同保持。未读改源码、未用终端或脚本、未委派、未构建测试或执行、未处理 artifacts。

唯一下一待监督者单独分派：**R03/B07 E005-05/E009–E011，F080 cpp:4129–4648（EOF 4650）、M01-F080-M082–M098**。按[计划](../../plans/m01-av/stage2-reconciliation.md)与[展开队列](../../plans/m01-av/b07-expansion-queue.md#L17)仅作 009 页 17 键的有限既有文档定义对账，本次不领取；F081 定义/宏、B08 及 Balance/Rate 不自动开放。
