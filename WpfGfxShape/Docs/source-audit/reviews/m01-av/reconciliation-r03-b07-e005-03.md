# R03/B07 E005-03：F080 第七片有限既有文档定义对账

## 所属与逐键核对

仅 [B07](../../plans/m01-av/queue-b.md#L16) / [E005-03](../../plans/m01-av/b07-expansion-queue.md#L15) 的 F080 `wmpstateengine.cpp` cpp:2830–3418，止于 `Arc_ActionStateComplete`。[物理库存](../../inventory/m01-av/files-002.md#L44-L45)与分组队列定位 F080/B07 为下列定义唯一 owner，F081 配对声明只作支持，不核 F081 定义/宏或 B08。

D=[库存007](../../inventory/m01-av/methods-b07-007.md#L68) 的定义行及该页有效状态；R=既有报告专属段；C=[复选页007](../../checklists/m01-av/methods-b07-007.md#L17) 的真实 Reviewed[x]，不是验收框。键统一带 `M01-F080-` 前缀。

| 键 / 完整定义签名 | F080 定义（签名；体起）／F081 配对声明 | D / R / C |
|---|---|---|
| M059 `HRESULT CWmpStateEngine::BeginPauseToStopArc(void)` | cpp:2830–2866（2830–2834；2835）／h:392–395 | 70 / [M059](M01-B07-M058-M062.md#L30) 30–37 / 18 |
| M060 `HRESULT CWmpStateEngine::BeginPauseToPlayArc(void)` | cpp:2879–2899（2879–2883；2884）／h:397–400 | 71 / [M060](M01-B07-M058-M062.md#L39) 39–46 / 20 |
| M061 `HRESULT CWmpStateEngine::RealPauseToPlayArc_Play(void)` | cpp:2911–2948（2911–2915；2916）／h:439–442 | 72 / [M061](M01-B07-M058-M062.md#L48) 48–55 / 22 |
| M062 `HRESULT CWmpStateEngine::FakePauseToPlayArc_Done(void)` | cpp:2961–2998（2961–2965；2966）／h:444–447 | 73 / [M062](M01-B07-M058-M062.md#L57) 57–64 / 24 |
| M063 `HRESULT CWmpStateEngine::BeginScrubArc(void)` | cpp:3000–3073（3000–3004；3005）／h:469–472 | 74 / [M063](M01-B07-M063-M067.md#L21) 21–28 / 26 |
| M064 `HRESULT CWmpStateEngine::ScrubArc_Pause(void)` | cpp:3075–3135（3075–3079；3080）／h:474–477 | 75 / [M064](M01-B07-M063-M067.md#L30) 30–37 / 28 |
| M065 `HRESULT CWmpStateEngine::ScrubArc_Seek(void)` | cpp:3137–3176（3137–3141；3142）／h:479–482 | 76 / [M065](M01-B07-M063-M067.md#L39) 39–46 / 30 |
| M066 `HRESULT CWmpStateEngine::BeginPlayToStopArc(void)` | cpp:3188–3219（3188–3192；3193）／h:402–405 | 77 / [M066](M01-B07-M063-M067.md#L48) 48–55 / 32 |
| M067 `HRESULT CWmpStateEngine::BeginPlayToPauseArc(void)` | cpp:3233–3247（3233–3237；3238）／h:407–410 | 78 / [M067](M01-B07-M063-M067.md#L57) 57–64 / 34 |
| M068 `HRESULT CWmpStateEngine::PlayToRealPauseArc_Pause(void)` | cpp:3259–3289（3259–3263；3264）／h:423–426 | 79 / [M068](M01-B07-M068-M072.md#L16) 16–22 / 36 |
| M069 `HRESULT CWmpStateEngine::PlayToRealPauseArc_Done(void)` | cpp:3291–3319（3291–3295；3296）／h:428–431 | 80 / [M069](M01-B07-M068-M072.md#L24) 24–30 / 38 |
| M070 `HRESULT CWmpStateEngine::PlayToFakePauseArc_Done(void)` | cpp:3332–3370（3332–3336；3337）／h:433–436 | 81 / [M070](M01-B07-M068-M072.md#L32) 32–38 / 40 |
| M071 `HRESULT CWmpStateEngine::Arc_ActionStateComplete(void)` | cpp:3383–3418（3383–3387；3388）／h:484–487 | 82 / [M071](M01-B07-M068-M072.md#L40) 40–46 / 42 |

反查三份报告的 4+5+4 个专属段及 13 个真实勾框均回到同一 owner、完整签名及定义范围；M058 和 M072 是邻片键，不计入。D=R=C={M059–M071}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限本片既有文档。13 键均为 SourceLocated / Reviewed / Reviewed；显式 `void`、非 `static`、无方法 `const`、默认参数及 SAL 参数差异。库存未列显式 `#if` 定义变体，不据此推全配置覆盖。

## 局部证据与双向缺口

只转记报告。C=IndependentMediaIdentity.cs，V=IndependentVideoPlaybackOwner.cs，A=IndependentAudioPlaybackOwner.cs（均在 `WpfGfxShape/Code/WpfGfxShape/Core/Av/`），未读候选正文。[I017 M059–M062](../../issues/m01-av/M01-AV-I017.md#L164)、[M063–M067](../../issues/m01-av/M01-AV-I017.md#L146)、[M068–M071](../../issues/m01-av/M01-AV-I017.md#L128) 与上述专属段对应，13 个方法验收主框和 I017 对应框均未勾。

| 键 | 原行为与候选局部定位 | 原→候选待证 | 候选→原待证 |
|---|---|---|---|
| M059 | 暂停到 Stop，先写 wait 再压栈；C:624–637/663–695/761–817/971–976，V:197–292 | 真实/假暂停、WMP/时钟/Buffer 等待与命令及两次 Push 的部分提交 | 归零、seek/flush 与 Task 失败回连原停止完成及帧/声音观察点 |
| M060 | 先失效缓存，再按 CanPause 分流；C:467–557/638–695，V:187–195 | 缓存先失效及 callee 返回传播 | 普通恢复和 deferred/有效代次分别回连两种恢复路径 |
| M061 | 先解除 scrub/freeze，再发 play 并等待；C:467–557/613–662，V:90–106/187–195/221–292 | 样本释放/flush、时钟/立即 Ended、COM 与 Push 部分提交 | 命令准入、Task、Playing 状态和独立帧发布分别回连原等待及失败观察 |
| M062 | 恢复目标音量、解除 mask 与冻结，actual 保持 Play；C:467–557/638–662/983–1008，V:187–195 | 音量失败后的 mask/target 部分提交、解冻及画面时序 | 用户音量缓存、视频恢复与同步/异步错误回连假暂停退出而非普通恢复 |
| M063 | 缓存阈值可跳过；否则保存位置、静音并临时 play；C:491–557/583–597/663–695/761–817/988–1043，V:197–292 | 阈值、未知视频、合成样本及 target/cache 先写后的失败 | 显式 seek/flush 与发布完成回连原缓存命中、临时 play 和合成帧观察 |
| M064 | Ended 优先，样本或 Buffer 重等，再按 CanPause 续接；C:491–557/583–597/613–695，V:187–195/221–292 | SignalSelf、重压栈、pause 后 seek 和部分提交 | 帧事件、Ended 代次门及无帧失败分别回连等待链与 Ended 旁路 |
| M065 | 能 seek 时非递归恢复位置，否则直接续接；C:663–695/761–817/1022–1043，V:197–292 | Ended 状态、不可 seek 旁路、BeginSeekToArc 及位置事件 | seek 验证、目标位置读数、flush/Task 回连实际恢复而非帧呈现 |
| M066 | WMP stop 后写 wait/压栈，不立即提交 current；C:624–637/663–695/761–817/971–976，V:197–292 | WMP/clock/Buffer/Ended 等待及两次 Push 的部分提交 | 归零 flush、取消/超时、Task 后 State 提交回连原停止完成 |
| M067 | 仅按 CanPause 分流并返回 callee HRESULT；C:467–557/638–662/977–982，V:187–195 | 真实/假暂停、actual/current、静音/冻结及 callee 错误 | 候选 Paused/clock、准入、Task/音频 HResult 分别对应原两支 |
| M068 | 发 pause 后写 wait，压 Done 再等 actual/clock；C:467–557/638–662/977–982，V:47–77/90–106/173–195，A:97–125 | Buffer/Ended 续接、特殊成功码和 COM/Push 失败 | 视频/音频命令 Task、代次提交及 OnFailed 回连真实暂停观察 |
| M069 | 成功读位置后先写缓存再续接；C:613–662/1009–1050，V:47–77 | 单位/时间线、COM 读失败及缓存已写后的续接失败 | seek 目标、Ended 时长、owner 时间线和 Paused 提交回连暂停缓存而非帧确认 |
| M070 | 先静音后冻结，只提交 current Pause；C:467–557/638–662/977–1007/1009–1050，V:173–195/221–292 | mask、scrub 互斥、actual/current 分离及音量部分提交 | 普通暂停、独立音量/Scrub 路径和错误事件回连假暂停及冻结 |
| M071 | Ended 特例为断言，先提交 current 再 PopAndCall；C:467–557/613–695，V:90–106/173–195 | 逻辑 Play/实际 Stop、重入与续接失败后的状态 | owner/closing/代次门、pending/deferred、Task/OnFailed 回连原栈续接 |

上列 13 条 F081 配对声明只作支持，不计定义。转引 M049、DoVolumeArc、BeginSeekToArc、ScrubSampleComposited、`util.inl` 与 PresenterWrapper 等不计；M068/M070/M071 即使出现在其他报告的支持段，也只由各自专属段计一次。物理库存 `NE/P/待建` 和 007 展开表的 NotReviewed/旧计数不覆盖已有 13/13。支持段 DoVolumeArc 边界有 cpp:3618–3659（首份含补读）与 3618–3657（后两份）的文档差异，只登记，不择定新边界，不影响本片定义键。

宏/生成、实际配置/SDK/PCH/ABI、继承/COM/栈、presenter/scheduler、设备和事件接收者闭包仍 Unknown；候选全量双向闭包及 CandidateOnly 为 Pending / NeedsEvidence，不填零。若另获授权，最小补证为定向比对真实/假暂停、scrub/flush、Ended 与续接失败的完成观察点。本轮不补证，I017 仍 NeedsEvidence；不判 Equivalent、Passed、Confirmed 或 NotImplemented。

## 交付与唯一续接

独立片 +1、组 +0、known +0 / Reviewed +0；Confirmed、NotImplemented 均新增 0。B07 E001–E005-03 七片 71 键（12+20+3+2+10+11+13），与已交付 16/51 组的 255 键合计 326 键；余 35 组含 B07，未宣称 85 物理文件全核。M01 局部 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。仅同步 E005-03 有限子门；方法验收、B07 整组、R03、M01 和全 13 模块阶段二父门不勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked，严格合同不变。未读改源码、未用终端或脚本、未委派、未构建测试或执行、未处理 artifacts。

唯一下一待监督者单独分派：**R03/B07 E005-04，F080 cpp:3431–4117、M01-F080-M072–M081**。按[计划](../../plans/m01-av/stage2-reconciliation.md)与[展开队列](../../plans/m01-av/b07-expansion-queue.md)只核 008 库存、复选页、10 键既有报告专属段和 I017 关联。本次不领取；后续片、F081 定义/宏、B08 及 Balance/Rate 不自动开放。
