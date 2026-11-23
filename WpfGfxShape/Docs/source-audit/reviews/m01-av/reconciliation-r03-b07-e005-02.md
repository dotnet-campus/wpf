# R03/B07 E005-02：F080 第六片有限既有文档定义对账

## 所属与逐键核对

仅 [B07](../../plans/m01-av/queue-b.md) / [E005-02](../../plans/m01-av/b07-expansion-queue.md) 的 F080 `wmpstateengine.cpp` cpp:2138–2819，止于 Stop→Play 完成。[物理库存](../../inventory/m01-av/files-002.md#L44-L45)及分组队列定位 F080/B07 为下列定义唯一 owner；F081 `WmpStateEngine.h` 的匹配声明只作支持，不核 F081 定义/宏或 B08。

D=[库存006](../../inventory/m01-av/methods-b07-006.md#L54) 的定义行及该页有效状态；R=既有报告专属段；C=[复选页006](../../checklists/m01-av/methods-b07-006.md#L6) 的真实 Reviewed[x]（不是验收框）。键均带 `M01-F080-` 前缀。

| 键 / 完整定义签名 | F080 定义（签名）／F081 配对声明 | D / R / C |
|---|---|---|
| M048 `HRESULT CWmpStateEngine::BeginActionStateArc(void)` | cpp:2138–2229（2138–2142）／h:339–342 | 60 / [M048](M01-B07-M048-M052.md#L20) 20–27 / 7 |
| M049 `HRESULT CWmpStateEngine::Arc_WaitForActionState(void)` | cpp:2240–2329（2240–2244）／h:489–492 | 61 / [M049](M01-B07-M048-M052.md#L29) 29–36 / 9 |
| M050 `HRESULT CWmpStateEngine::PostSeek(void)` | cpp:2340–2381（2340–2344）／h:359–362 | 62 / [M050](M01-B07-M048-M052.md#L38) 38–45 / 11 |
| M051 `HRESULT CWmpStateEngine::BeginStopToPauseArc(void)` | cpp:2395–2427（2395–2399）／h:382–385 | 63 / [M051](M01-B07-M048-M052.md#L47) 47–54 / 13 |
| M052 `HRESULT CWmpStateEngine::BeginNoScrubStopToPauseArc(void)` | cpp:2438–2482（2438–2442）／h:454–457 | 64 / [M052](M01-B07-M048-M052.md#L56) 56–63 / 15 |
| M053 `HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Pause(void)` | cpp:2492–2556（2492–2496）／h:459–462 | 65 / [M053](M01-B07-M053-M057.md#L22) 22–29 / 17 |
| M054 `HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Seek(void)` | cpp:2566–2601（2566–2570）／h:464–467 | 66 / [M054](M01-B07-M053-M057.md#L31) 31–38 / 19 |
| M055 `HRESULT CWmpStateEngine::ContinueStopToPauseArc(void)` | cpp:2613–2634（2613–2617）／h:449–452 | 67 / [M055](M01-B07-M053-M057.md#L40) 40–47 / 21 |
| M056 `HRESULT CWmpStateEngine::StopToPauseArc_Done(void)` | cpp:2645–2722（2645–2649）／h:412–415 | 68 / [M056](M01-B07-M053-M057.md#L49) 49–56 / 23 |
| M057 `HRESULT CWmpStateEngine::BeginStopToPlayArc(void)` | cpp:2734–2777（2734–2738）／h:387–390 | 69 / [M057](M01-B07-M053-M057.md#L58) 58–65 / 25 |
| M058 `HRESULT CWmpStateEngine::StopToPlayArc_Done(void)` | cpp:2789–2819（2789–2793）／h:417–420 | 70 / [M058](M01-B07-M058-M062.md#L21) 21–28 / 27 |

反查三份报告的十一专属段和十一真实勾框均回到同一库存签名、范围及 owner；最后一份只计 M058，M059–M062 不在本片。D=R=C={M048–M058}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限已读文档。十一键为 SourceLocated / Reviewed / Reviewed，仅限报告证据范围。签名均为显式 `void`、非 `static`，无方法 `const`、默认参数或 SAL 参数差异；M055 以实际签名而非 cpp:2607 引导注释定位。库存未列显式 `#if` 定义变体；不据此判实际配置或生成闭包完成。

## 局部证据与双向缺口

只转记既有报告。C=IndependentMediaIdentity.cs，V=IndependentVideoPlaybackOwner.cs，未读候选正文。[I017 的 M048–M052](../../issues/m01-av/M01-AV-I017.md#L191)、[M053–M057](../../issues/m01-av/M01-AV-I017.md#L174) 和 [M058](../../issues/m01-av/M01-AV-I017.md#L163) 对得上报告，十一配对验收框仍未勾。

| 键 | 原行为与候选局部定位 | 原→候选待证 | 候选→原待证 |
|---|---|---|---|
| M048 | 六条有向转换，Ended 只改逻辑状态；C:491–557/559–568/638–695/761–817/971–982，V:187–195 | 转换分派、无表项和 arc HRESULT、Ended 何时需 seek | replay、deferred 与异步完成回连原目标提交及重启边界 |
| M049 | actual/last/wait、EVR 时钟、Buffer 或 Ended 决定重等/续接；C:613–662，V:90–106/187–195/197–289 | 重压栈与 PopAndCall、意外状态和可见完成时点 | 队列 Task、代次过滤及独立 seek 完成分别回连原等待条件 |
| M050 | 保留更新后的目标，清 seek valid，必要时从 Ended 复位；C:559–568/624–637/663–695/761–817，V:197–289 | 无实际 seek 时的处理、复位及原本体 S_OK 边界 | pending 排空、flush/帧发布失败及 after 提交回连原清理层次 |
| M051 | 暂停入口按 scrub 分流；C:467–557/638–662/761–817，V:187–195/197–289 | 有无 scrub 的首帧、时钟及续接完成 | seek 的 scrub 发布能否回连原暂停入口，而不把两种入口混同 |
| M052 | 临时 Play 前置 seek/volume 为零并冻结；C:467–557/624–662，V:187–195/197–289 | 静音/冻结、controls 释放及失败时副作用 | 直接 Pause、非 scrub seek 和 Task 错误回连原内部 Play 及恢复职责 |
| M053 | Ended 或不可 pause 直达 Done，否则 pause 后压栈等待；C:467–557/613–662，V:90–106/187–195 | 能力分支、WMP 特殊成功码、controls 及 wait/Push 失败 | 直接暂停及代次过滤回连原逻辑到达与实际暂停的完成区别 |
| M054 | 可 seek 则非 scrub 续接，否则直达 Done；C:491–557/663–695/761–817/971–976，V:197–292 | canSeek 绕过、位置与帧观察、BeginSeekToArc 失败 | 普通 seek/stop、flush 与发布错误回连暂停续接而非独立 seek |
| M055 | scrub 后按 current 是否 Stop 转入不同 callee；C:491–557/638–695，V:187–195 | current 分支、重复暂停及 callee HRESULT | deferredRate 消费及异常观察回连原 scrub 完成交接 |
| M056 | fake pause 可保留 actual Play，随后提交逻辑 Pause 和 preroll；C:467–489/613–662，V:187–195/221–292 | 静音 mask、冻结 flush、能力更新/事件及失败后的部分提交 | Paused、Task 或帧完成回连原一次性通知，不以完成代验收 |
| M057 | 失效 scrub 缓存、解冻、play 后等待；C:491–581/638–695/761–817/971–982，V:187–195/197–292 | 缓存、冻结、首帧/时钟及 play/Push 失败 | Stopped 后的队列完成与 Opened/Ended 路径分别回连原完成时点 |
| M058 | 正常或立即 Ended 都可逻辑 Play，先提交后发 preroll；C:491–581/613–695，V:187–195/197–292 | 能力/事件顺序、立即 Ended 及通知失败后的部分提交 | replay、Task/State/首帧与 OnFailed 回连原通知和失败观察点 |

仅声明支持为上列十一条 F081 配对声明；M048 局部匿名结构和静态表不计方法。`util.inl`:24–40、cpp:4621–4649，以及报告转引的 M049、M071 等仅作支持；M049 只由本身专属段计一次，其他片和 F082/B08 转引不计。物理库存 `NE/P/待建`、006 展开表 NotReviewed 和各批累计为旧登记/历史，不覆盖该页 11/11。宏/生成、实际配置/SDK/PCH/ABI、继承/COM/栈/presenter、音频设备和事件接收者支持闭包均 Unknown；候选全量双向闭包及 CandidateOnly 为 Pending / NeedsEvidence，不填零。最小后续补证是定向核对 Ended、暂停/seek 续接、preroll 与错误的直接完成观察；另获授权前不补证。I017 仍 NeedsEvidence；不判 Equivalent、Passed、Confirmed 或 NotImplemented。

## 交付与唯一续接

独立片 +1、组 +0、known +0 / Reviewed +0；Confirmed、NotImplemented 均新增 0。B07 E001–E005-02 六片 58 键（12+20+3+2+10+11），与已交付 16/51 组的 255 键合计 313 键；余 35 组含 B07，未宣称 85 物理文件全核。M01 局部 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。仅同步 E005-02 有限子门；方法验收、B07 整组、R03、M01 及全 13 模块阶段二父门不勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked，严格合同不变。未读改源码、未用终端或脚本、未委派、未构建测试或执行、未处理 artifacts。

唯一下一待监督者单独分派：**R03/B07 E005-03，F080 cpp:2830–3418、M01-F080-M059–M071**，仅做[计划](../../plans/m01-av/stage2-reconciliation.md)与[展开队列](../../plans/m01-av/b07-expansion-queue.md)限定的既有文档定义对账。本次不领取，不做整组汇总；后续片、F081 定义/宏、B08 及 Balance/Rate 不自动开放。
