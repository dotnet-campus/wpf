# M01 B07 方法目录 006：action入口及stop出发arc

## 当前唯一有效状态：M058有限静态交付（本批M058–M062跨页）

[五方法报告](../../reviews/m01-av/M01-B07-M058-M062.md)已写入并分段全文回读。本页新增仅M058；M048–M057保留Reviewed不重计。source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence。

| methodId | 完整真实签名；cpp完整定义；h声明 | 直接候选及有限结论 |
|---|---|---|
| M01-F080-M058 | `HRESULT CWmpStateEngine::StopToPlayArc_Done(void)`；2789–2819；417–420 | IndependentMediaIdentity.cs BeginPlay:491–557、ObserveReplay/Play:559–581、OnEnded/OnFailed:613–637、ObserveControl/Seek:638–695；IndependentVideoPlaybackOwner.cs SetPlayingAsync:187–195、SeekAsync/Pump:197–292；Reviewed/Reviewed，逻辑Play/Ended、preroll能力/事件及失败对应NeedsEvidence |

本批M058–M062仅Reviewed+5：M01 459→464/known515、B07 57→62/known113，已知未审均51；本页Reviewed11/known11，007页4/13。本页贡献+1，007贡献+4；支持不计数，known不增，Confirmed/NotImplemented新增0。完整证据及每项gate见报告；同步[006子框](../../checklists/m01-av/methods-b07-006.md)、[007 inventory](methods-b07-007.md)、[I017](../../issues/m01-av/M01-AV-I017.md)、[索引](../../reviews/m01-av/index.md)。

- [ ] 验收/错误gate NeedsEvidence；完整分母/支持闭包及CandidateOnly双向闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 支持、B07/M01及全局父门未勾；非Equivalent/Passed/Confirmed/NotImplemented。全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。下一仅M063，未审、不自动领取。下方旧状态及计数均仅历史，不覆盖本节。

## 前序状态：M053–M057有限静态交付（历史）

[五方法报告](../../reviews/m01-av/M01-B07-M053-M057.md)已实际写入并分三段全文回读，真实签名、完整原体及头声明逐项核对；source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence。C=IndependentMediaIdentity.cs，V=IndependentVideoPlaybackOwner.cs，路径及支持边界详见报告。

| methodId | 完整真实签名；cpp定义；h声明 | 已读候选及结论 |
|---|---|---|
| M01-F080-M053 | `HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Pause(void)`；2492–2556；459–462 | C BeginPlay:491–557、ObserveAudioControl:467–489、ObserveControl:638–662、OnEnded/OnFailed:613–637；V SetPlayingAsync:187–195、Enqueue:90–106；Reviewed/Reviewed，Ended/不可pause/错误对应NeedsEvidence |
| M01-F080-M054 | `HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Seek(void)`；2566–2601；464–467 | C BeginSeek:761–817、ObserveSeek:663–695、BeginPlay:491–557、Stop:971–976；V SeekAsync:197–219、Pump:221–292；Reviewed/Reviewed，暂停续接seek与普通seek不自动映射，NeedsEvidence |
| M01-F080-M055 | `HRESULT CWmpStateEngine::ContinueStopToPauseArc(void)`；2613–2634；449–452 | C BeginPlay:491–557、ObserveControl:638–662、ObserveSeek:663–695；V SetPlayingAsync:187–195；Reviewed/Reviewed，scrub后Stop分流与deferred续接NeedsEvidence |
| M01-F080-M056 | `HRESULT CWmpStateEngine::StopToPauseArc_Done(void)`；2645–2722；412–415 | C ObserveAudioControl:467–489、ObserveControl:638–662、OnEnded/OnFailed:613–637；V SetPlayingAsync:187–195、Pump:221–292；Reviewed/Reviewed，fake pause/静音/freeze/preroll能力及事件对应NeedsEvidence |
| M01-F080-M057 | `HRESULT CWmpStateEngine::BeginStopToPlayArc(void)`；2734–2777；387–390 | C Stop/Rate:971–982、BeginSeek:761–817、BeginPlay:491–557、ObservePlay/Replay:559–581、ObserveControl/Seek:638–695；V SetPlayingAsync:187–195、SeekAsync/Pump:197–292；Reviewed/Reviewed，Stop后play/首帧/clock/错误对应NeedsEvidence |

本次仅Reviewed+5：M01 454→459/known515、B07 52→57/known113，已知未审均56；006页10/11、未审1。M048–M052保留Reviewed不重计；M058仍NotReviewed/NotReviewed、精确映射Unknown。原错误支持util.inl:24–40及完成支持cpp:4621–4649仅局部证据，不新增known/Reviewed。同步[006 Reviewed子框](../../checklists/m01-av/methods-b07-006.md)、[I017](../../issues/m01-av/M01-AV-I017.md)、[索引](../../reviews/m01-av/index.md)。known不增，Confirmed/NotImplemented新增0，非Equivalent/Passed。

- [ ] 五项验收/错误/支持gate仍NeedsEvidence；完整分母/支持闭包、宏/继承/ABI/配置/WPP/生成/隐式成员及CandidateOnly双向闭包Unknown。
- [ ] 支持、B07/M01及全局父门保持未勾；MethodInventoryIncomplete / SupportClosureUnknown；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

x86/x64/托管NotRun；无委派、终端脚本、运行、源码修改或artifacts整理。下一仅M058 `HRESULT CWmpStateEngine::StopToPlayArc_Done(void)`，既有目录2789–2819、h:417–420；未审、不自动领取。下方旧状态/计数全部仅历史，不覆盖本节。

## 前序状态：M048–M052有限静态交付（历史）

[五方法独立段完整报告](../../reviews/m01-av/M01-B07-M048-M052.md)已写并全文回读；以下五行source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence；其余M053–M058仍NotReviewed，候选精确映射Unknown。原签名/范围沿用下表，不新增methodId。

| methodId | 实际候选完整方法/必要局部（C=IndependentMediaIdentity.cs；V=IndependentVideoPlaybackOwner.cs，均Core/Av） | 结论 |
|---|---|---|
| M01-F080-M048 | C BeginPlay:491–557、BeginSeek:761–817、Stop/Rate:971–982、ObserveReplayAsync:559–567、ObserveControlAsync:638–662、OnEnded/OnFailed:613–637；V SetPlayingAsync:187–195 | Reviewed/Reviewed；六转换/Ended目标与重播对应NeedsEvidence |
| M01-F080-M049 | C ObserveControlAsync:638–662、ObserveAudioControlAsync:467–489、OnEnded/OnFailed:613–637；V Enqueue:90–106、SetPlayingAsync:187–195、SeekAsync:197–219、Pump:221–289 | Reviewed/Reviewed；Buffer/EVR clock与Task/State完成对应NeedsEvidence |
| M01-F080-M050 | C BeginSeek:761–817、ObserveSeekAsync:663–695、ObserveReplayAsync:559–567、OnFailed:624–637；V SeekAsync:197–219、Pump:221–289 | Reviewed/Reviewed；目标保留/清理及Ended复位对应NeedsEvidence |
| M01-F080-M051 | C BeginPlay:491–557、ObserveControlAsync:638–662、ObserveAudioControlAsync:467–489、BeginSeek:761–817；V SetPlayingAsync:187–195、SeekAsync/Pump:197–289 | Reviewed/Reviewed；暂停入口scrub与seek scrub不自动等同，NeedsEvidence |
| M01-F080-M052 | C BeginPlay:491–557、ObserveControlAsync:638–662、ObserveAudioControlAsync:467–489、OnFailed:624–637；V SetPlayingAsync:187–195、SeekAsync/Pump:197–289 | Reviewed/Reviewed；静音/冻结/内部play与直接暂停可观察对应NeedsEvidence |

本次仅文档状态收尾：已直接回读上表M048–M052五条有效状态，并与既有报告及下表五个完整签名/定义范围/声明逐项核对一致；不重新读取源码、不重复增加Reviewed。精确签名、正常/失败/状态/资源及下一取证见报告各独立段；支持仅必要局部，不新增known/Reviewed。已同步[006实际框](../../checklists/m01-av/methods-b07-006.md)及[I017](../../issues/m01-av/M01-AV-I017.md)。本批Reviewed+5：M01 449→454/known515，B07 47→52/known113，已知未审均61；本页5/11、未审6。known不增，Confirmed/NotImplemented新增0。
验收gate、支持及B07/M01/全局父门保持未勾，完整分母/支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。Stage3GlobalLocked至全部13模块二阶段全局完成且另获授权；x86/x64/托管NotRun。唯一下一M053 NoScrubStopToPauseArc_Pause（下表原完整签名），未审、不自动扩审。无委派、终端脚本、运行、源码修改、修复或artifacts整理。

## 以下为签名展开时历史（状态/计数由上节覆盖）

E005-02仅签名展开；按cpp实际顺序登记11个连续完整定义M048–M058，cpp:2138–2819，止于stop→play完成，不跨入pause出发子区。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F080=`wmpstateengine.cpp`，F081=`WmpStateEngine.h`；F082=`WmpStateEngine.inl`归B08。
逐项source=SourceLocated；source-review/candidate-review=NotReviewed/NotReviewed；candidate精确入口/签名/位置Unknown；mapping/finding=NeedsEvidence；x86/x64/托管NotRun。

| methodId | 完整定义签名 | F080完整定义范围（签名范围；体起） | F081声明 |
|---|---|---|---|
| M01-F080-M048 | HRESULT CWmpStateEngine::BeginActionStateArc(void) | 2138–2229（2138–2142；2143） | 339–342 |
| M01-F080-M049 | HRESULT CWmpStateEngine::Arc_WaitForActionState(void) | 2240–2329（2240–2244；2245） | 489–492 |
| M01-F080-M050 | HRESULT CWmpStateEngine::PostSeek(void) | 2340–2381（2340–2344；2345） | 359–362 |
| M01-F080-M051 | HRESULT CWmpStateEngine::BeginStopToPauseArc(void) | 2395–2427（2395–2399；2400） | 382–385 |
| M01-F080-M052 | HRESULT CWmpStateEngine::BeginNoScrubStopToPauseArc(void) | 2438–2482（2438–2442；2443） | 454–457 |
| M01-F080-M053 | HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Pause(void) | 2492–2556（2492–2496；2497） | 459–462 |
| M01-F080-M054 | HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Seek(void) | 2566–2601（2566–2570；2571） | 464–467 |
| M01-F080-M055 | HRESULT CWmpStateEngine::ContinueStopToPauseArc(void) | 2613–2634（2613–2617；2618） | 449–452 |
| M01-F080-M056 | HRESULT CWmpStateEngine::StopToPauseArc_Done(void) | 2645–2722（2645–2649；2650） | 412–415 |
| M01-F080-M057 | HRESULT CWmpStateEngine::BeginStopToPlayArc(void) | 2734–2777（2734–2738；2739） | 387–390 |
| M01-F080-M058 | HRESULT CWmpStateEngine::StopToPlayArc_Done(void) | 2789–2819（2789–2793；2794） | 417–420 |

逐定义核实返回类型至闭括号的完整边界，h声明按owner F080 + 类型 + 方法名/参数类型/限定合并；本页均HRESULT、显式void、非static、无const方法限定、无默认参数及SAL参数差异。h顺序不替代cpp顺序；cpp:2607引导注释名称不替代2615实际ContinueStopToPauseArc签名。
已核F082完整1–98：仅IsStatePartOfSet、EvrStateToIsEvrClockRunning、SecondsToTicks、AddItem四inline，与本页11键不同，仍归B08、不重复计数。M048的局部匿名struct/静态表不是额外方法；未据此宣称全类局部类型/闭包为零。
本段未见显式#if定义变体；TRACEF/IFC/RRETURN等宏、继承/ABI/WPP/配置/生成/实例闭包仍Unknown / PendingExpansion，不凭调用或声明加known。
候选仅queue-b粗入口：`WpfGfxShape/Code/WpfGfxShape/Core/Av/`下IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs；精确映射及CandidateOnly反向闭包NeedsEvidence，未审候选，缺证不是NotImplemented。

本页known+11 / Reviewed+0 / NotReviewed11；B07 known47→58 / Reviewed0 / NotReviewed58；M01 known449→460，Reviewed402不变。完整B07/M01及未枚举全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。Confirmed新增0、NotImplemented新增0。
唯一下一E005-03 / M01-F080-M059：`HRESULT CWmpStateEngine::BeginPauseToStopArc(void)`；cpp签名2830–2834、体起2835；h:392–395；完整结束行待下一页核实，不计known。2820–2829为间隔/引导注释。下一页按实际顺序10–20完整定义，最多20，完整逻辑子区优先。
[同号checklist](../../checklists/m01-av/methods-b07-006.md)；[展开队列](../../plans/m01-av/b07-expansion-queue.md)。所有方法及父框未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked。无行为审查、修复、委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。
