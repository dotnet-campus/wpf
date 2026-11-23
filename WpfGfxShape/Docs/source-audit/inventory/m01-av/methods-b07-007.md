# M01 B07 方法目录 007：pause/play出发arc及scrub

## 当前唯一有效状态：M068–M072既有报告登记闭环

[五方法报告](../../reviews/m01-av/M01-B07-M068-M072.md)本次已分段全文读取，与本页及008目录逐项核对五个真实签名、cpp完整定义/签名/体起及h声明；不新审源码。下表四项source=SourceLocated、source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence；M072归008。此前M059–M067 Reviewed保留。

| methodId | 完整真实签名；cpp完整定义（签名；体起）；h声明 | source-review / candidate-review；有限结论 |
|---|---|---|
| M01-F080-M068 | `HRESULT CWmpStateEngine::PlayToRealPauseArc_Pause(void)`；3259–3289（3259–3263；3264）；423–426 | Reviewed / Reviewed；pause、EVR clock/Buffer/Ended等待及命令/栈错误对应NeedsEvidence |
| M01-F080-M069 | `HRESULT CWmpStateEngine::PlayToRealPauseArc_Done(void)`；3291–3319（3291–3295；3296）；428–431 | Reviewed / Reviewed；暂停位置缓存、时间线、先缓存后完成及COM/续接失败对应NeedsEvidence |
| M01-F080-M070 | `HRESULT CWmpStateEngine::PlayToFakePauseArc_Done(void)`；3332–3370（3332–3336；3337）；433–436 | Reviewed / Reviewed；静音mask、scrub互斥、actual/current分离、冻结及部分提交错误对应NeedsEvidence |
| M01-F080-M071 | `HRESULT CWmpStateEngine::Arc_ActionStateComplete(void)`；3383–3418（3383–3387；3388）；484–487 | Reviewed / Reviewed；逻辑Play/Ended、先状态后续接、代次/Task及PopAndCall失败对应NeedsEvidence |

直接候选、完整路径和范围以报告为据：IndependentMediaIdentity的Rate/BeginPlay、ObserveAudioControl/ObserveControl/ObserveSeek、Position、OnEnded/OnFailed、SetAudioTarget/Scrub；IndependentVideoPlaybackOwner的SetPlayingAsync/Enqueue/位置clock/Pump；IndependentAudioPlaybackOwner的PauseAsync/Enqueue。这里只同步既有有限结论，不新增审查。

当前M01 Reviewed474/known515、B07 Reviewed72/known113，已知未审均41；007页Reviewed13/known13、未审0，008页1/10、未审9。本批跨页仅Reviewed+5一次，known不增，支持不重计，Confirmed/NotImplemented新增0。007四个Reviewed子框已回读为[x]、008 M072已补勾并回读；验收主框均未勾。

- [ ] 五方法验收/错误gate NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented。
- [ ] 完整分母、宏/继承/ABI/WPP/配置/生成/隐式成员及CandidateOnly双向闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 必要支持下层Unknown；支持、B07/M01及全局父门未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

下一M073仅既有008目录签名，未领取。x86/x64/托管NotRun；无子委派、终端脚本、运行、源码修改或artifacts整理。同步checklist 007/008、inventory 008、I017及review索引；下方旧状态/计数仅历史，不覆盖本节。

## 前序状态：M063–M067有限静态交付（历史）

[本批五独立段报告](../../reviews/m01-av/M01-B07-M063-M067.md)已写入并分段全文回读。S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`，cpp=S/wmpstateengine.cpp，h=S/WmpStateEngine.h；C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`，V=同目录IndependentVideoPlaybackOwner.cs。

| methodId | 完整真实签名；cpp完整定义（签名；体起）；h声明 | 直接候选及有限结论 |
|---|---|---|
| M01-F080-M063 | `HRESULT CWmpStateEngine::BeginScrubArc(void)`；3000–3073（3000–3004；3005）；469–472 | C BeginPlay:491–557、BeginSeek:761–817、SetAudioTarget:988–1007、Scrub/Position:1008–1043、OnFrame:583–597；V SeekAsync/Pump:197–292；缓存阈值、保存位置、静音临时play、freeze及帧完成对应NeedsEvidence |
| M01-F080-M064 | `HRESULT CWmpStateEngine::ScrubArc_Pause(void)`；3075–3135（3075–3079；3080）；474–477 | C OnFrame:583–597、OnEnded/OnFailed/ObserveControl/Seek:613–695、BeginPlay:491–557；V SetPlayingAsync:187–195、Pump:221–292；Ended优先、样本/Buffer等待、CanPause及pause后seek对应NeedsEvidence |
| M01-F080-M065 | `HRESULT CWmpStateEngine::ScrubArc_Seek(void)`；3137–3176（3137–3141；3142）；479–482 | C BeginSeek:761–817、ObserveSeek:663–695、Position:1022–1043；V SeekAsync/Pump:197–292；非递归恢复位置、不可seek续接及位置事件/flush完成对应NeedsEvidence |
| M01-F080-M066 | `HRESULT CWmpStateEngine::BeginPlayToStopArc(void)`；3188–3219（3188–3192；3193）；402–405 | C Stop:971–976、BeginSeek:761–817、ObserveSeek:663–695、OnFailed:624–637；V SeekAsync/Pump:197–292；WMP stop/clock/Buffer等待与归零seek/flush及错误部分提交对应NeedsEvidence |
| M01-F080-M067 | `HRESULT CWmpStateEngine::BeginPlayToPauseArc(void)`；3233–3247（3233–3237；3238）；407–410 | C Rate:977–982、BeginPlay:491–557、ObserveAudioControl:467–489、ObserveControl:638–662；V SetPlayingAsync:187–195；CanPause真实/假暂停、actual/current、静音mask/冻结及callee错误对应NeedsEvidence |

五项source=SourceLocated、source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence；M059–M062既有Reviewed保留，M068–M071仍NotReviewed/NotReviewed、精确映射Unknown。本批仅Reviewed+5：M01 464→469/known515、B07 62→67/known113，已知未审均46；007页4→9/13、未审4，006页11/11不变。known不增，支持不重计，Confirmed/NotImplemented新增0；非Equivalent/Passed。

- [ ] 五方法验收/错误gate NeedsEvidence；支持及完整分母Unknown，MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 宏/继承/ABI/WPP/配置/生成/隐式成员、CandidateOnly双向闭包Unknown；支持、B07/M01及全局父门未勾。
- [ ] 全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

同步[007子框](../../checklists/m01-av/methods-b07-007.md)、[I017](../../issues/m01-av/M01-AV-I017.md)、[索引](../../reviews/m01-av/index.md)。原ScrubSampleComposited、等待/完成arc、暂停callee、DoVolumeArc、BeginSeekToArc及util.inl仅必要支持，不领取M068/M070/M071。x86/x64/托管NotRun；唯一串行，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。下一M068仅既有目录，不自动领取。下方旧状态/计数均历史，不覆盖本节。

## 前序状态：M059–M062有限静态交付（历史）

[本批M058–M062五独立段报告](../../reviews/m01-av/M01-B07-M058-M062.md)已写入并全文回读；本页新增四项，M058归006页。C=IndependentMediaIdentity.cs、V=IndependentVideoPlaybackOwner.cs，完整路径/签名/证据边界见报告。

| methodId | 完整真实签名；cpp完整定义；h声明 | 直接候选及有限结论 |
|---|---|---|
| M01-F080-M059 | `HRESULT CWmpStateEngine::BeginPauseToStopArc(void)`；2830–2866；392–395 | C Stop:971–976、BeginSeek:761–817、ObserveSeek:663–695、OnFailed:624–637；V SeekAsync/Pump:197–292；暂停到Stop、归零及WMP等待/flush完成对应NeedsEvidence |
| M01-F080-M060 | `HRESULT CWmpStateEngine::BeginPauseToPlayArc(void)`；2879–2899；397–400 | C BeginPlay:491–557、ObserveAudioControl:467–489、ObserveControl/Seek:638–695；V SetPlayingAsync:187–195；能力分流、scrub缓存失效及deferred对应NeedsEvidence |
| M01-F080-M061 | `HRESULT CWmpStateEngine::RealPauseToPlayArc_Play(void)`；2911–2948；439–442 | C BeginPlay:491–557、ObserveAudioControl:467–489、ObserveControl:638–662、OnEnded/OnFailed:613–637；V Enqueue:90–106、SetPlayingAsync:187–195、Pump:221–292；scrub/freeze释放、play/clock/Buffer及失败对应NeedsEvidence |
| M01-F080-M062 | `HRESULT CWmpStateEngine::FakePauseToPlayArc_Done(void)`；2961–2998；444–447 | C BeginPlay:491–557、ObserveAudioControl:467–489、ObserveControl:638–662、Volume/SetAudioTarget:983–1008；V SetPlayingAsync:187–195；音量mask恢复、actual Play及freeze/flush对应NeedsEvidence |

上述四项source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed；mapping/finding=NeedsEvidence。M063–M071仍NotReviewed/NotReviewed，精确映射Unknown，不自动领取。本批仅Reviewed+5：M01 459→464/known515、B07 57→62/known113，已知未审均51；006页11/11、本页4/13、未审9。known不增，支持不重计，Confirmed/NotImplemented新增0；非Equivalent/Passed。

- [ ] 验收/错误gate NeedsEvidence；完整分母/支持闭包、宏/继承/ABI/WPP/配置/生成/隐式成员及CandidateOnly双向闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 支持、B07/M01及全局父门未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

同步[007子框](../../checklists/m01-av/methods-b07-007.md)、[I017](../../issues/m01-av/M01-AV-I017.md)、[索引](../../reviews/m01-av/index.md)。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。唯一下一M063 BeginScrubArc仅既有目录3000–3073、h:469–472，未审。下方全部旧状态及计数仅历史，不覆盖本节。

## 签名展开记录（历史）

E005-03仅签名展开；按cpp实际顺序登记13个连续完整定义M059–M071，cpp:2830–3418，止于Arc_ActionStateComplete，不跨入能力查询子区。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F080=`wmpstateengine.cpp`，F081=`WmpStateEngine.h`；F082=`WmpStateEngine.inl`归B08。
逐项source=SourceLocated；source-review/candidate-review=NotReviewed/NotReviewed；candidate精确入口/签名/位置Unknown；mapping/finding=NeedsEvidence；x86/x64/托管NotRun。

| methodId | 完整定义签名 | F080完整定义范围（签名范围；体起） | F081声明 |
|---|---|---|---|
| M01-F080-M059 | HRESULT CWmpStateEngine::BeginPauseToStopArc(void) | 2830–2866（2830–2834；2835） | 392–395 |
| M01-F080-M060 | HRESULT CWmpStateEngine::BeginPauseToPlayArc(void) | 2879–2899（2879–2883；2884） | 397–400 |
| M01-F080-M061 | HRESULT CWmpStateEngine::RealPauseToPlayArc_Play(void) | 2911–2948（2911–2915；2916） | 439–442 |
| M01-F080-M062 | HRESULT CWmpStateEngine::FakePauseToPlayArc_Done(void) | 2961–2998（2961–2965；2966） | 444–447 |
| M01-F080-M063 | HRESULT CWmpStateEngine::BeginScrubArc(void) | 3000–3073（3000–3004；3005） | 469–472 |
| M01-F080-M064 | HRESULT CWmpStateEngine::ScrubArc_Pause(void) | 3075–3135（3075–3079；3080） | 474–477 |
| M01-F080-M065 | HRESULT CWmpStateEngine::ScrubArc_Seek(void) | 3137–3176（3137–3141；3142） | 479–482 |
| M01-F080-M066 | HRESULT CWmpStateEngine::BeginPlayToStopArc(void) | 3188–3219（3188–3192；3193） | 402–405 |
| M01-F080-M067 | HRESULT CWmpStateEngine::BeginPlayToPauseArc(void) | 3233–3247（3233–3237；3238） | 407–410 |
| M01-F080-M068 | HRESULT CWmpStateEngine::PlayToRealPauseArc_Pause(void) | 3259–3289（3259–3263；3264） | 423–426 |
| M01-F080-M069 | HRESULT CWmpStateEngine::PlayToRealPauseArc_Done(void) | 3291–3319（3291–3295；3296） | 428–431 |
| M01-F080-M070 | HRESULT CWmpStateEngine::PlayToFakePauseArc_Done(void) | 3332–3370（3332–3336；3337） | 433–436 |
| M01-F080-M071 | HRESULT CWmpStateEngine::Arc_ActionStateComplete(void) | 3383–3418（3383–3387；3388） | 484–487 |

逐定义核实返回类型至闭括号的完整边界；h声明按owner F080 + 类型 + 方法名/参数类型/限定合并。本页均HRESULT、显式void、非static、无const方法限定、无默认参数及SAL参数差异；h顺序不替代cpp顺序，调用不新增定义。
已回读F082完整1–98：仅IsStatePartOfSet、EvrStateToIsEvrClockRunning、SecondsToTicks、AddItem四inline，均与本页13键不同，仍归B08、不重复计数。
配置未知单列：本段未见显式#if定义变体；TRACEF/IFC/RRETURN等宏、继承/ABI/WPP/配置/生成/实例闭包仍Unknown / PendingExpansion，不凭本段无条件分支宣称全配置闭包；自由函数/局部类型/闭包全集仍Unknown。
候选仅queue-b粗入口：`WpfGfxShape/Code/WpfGfxShape/Core/Av/`下IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs；精确映射及CandidateOnly反向闭包NeedsEvidence，未审候选，缺证不是NotImplemented。

本页known+13 / Reviewed+0 / NotReviewed13；B07 known58→71 / Reviewed0 / NotReviewed71；M01 known460→473，Reviewed402不变。完整B07/M01及未枚举全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。Confirmed新增0、NotImplemented新增0。
唯一下一E005-04 / M01-F080-M072：`HRESULT CWmpStateEngine::UpdateCanPause(void)`；cpp签名3431–3435、体起3436；h:498–501；完整结束行待下一页核实，不计known。3419–3430为间隔/引导注释。下一页按实际顺序10–20完整定义，最多20，完整逻辑子区优先。
[同号checklist](../../checklists/m01-av/methods-b07-007.md)；[展开队列](../../plans/m01-av/b07-expansion-queue.md)。所有方法及父框未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked。无行为审查、修复、委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。
