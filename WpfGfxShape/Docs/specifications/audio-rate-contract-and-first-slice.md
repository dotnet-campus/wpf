## 当前 PCM 边界：音调政策 DecisionBlocked

[PCM 首切片 decision-blocker](../history/completed-work/audio-rate-pcm-first-slice.md)记录本轮实际decoder/owner/output与Windows公开DSP调查：Resampler提供PCM/Float采样率转换及MFT排空/flush，不提供WMP保音调保证；SAR为端点sink，不能因支持Rate而当作本链内部PCM处理器。WMP官方允许依环境保音调、变调或无音频，现有源码仅委托IWMPSettings.put_rate，目标PCM声学仍Unknown。

无生产/测试变更，不写死processor，不开放非0/1。若不能先获得原版Opened声学，仅提出报告中的一个具体兼容例外问题：PCM16/8000Hz/单及双声道×0.5及2是否允许内部变调切片，保持1倍逐字节旁路和公开Unsupported；未批准前不猜政策，探测点不是支持范围。既有默认/缓存/零暂停/Close合同不重问。

本轮定向/完整Related222/COM45/Native/MFT执行全部NotRun，无新TRX或exit；设备沿历史端点0/0x80070490 Blocked不重试。**DecisionBlocked / AudioNonZeroOneDspNotImplemented / DeviceBlocked / OverallOpen**。历史结果保留原树归属。

## 历史权威摘要：消费时钟最终新树验证

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

[最终Native报告与读取边界](../history/completed-work/audio-consumption-clock-final-native-validation.md)：双架构Related各222/222 exit0、COM filtered各45/45监督OSexit0；新树Native实际comparison/audit passed=true、firstDiff=-1、totalDiff=0，身份Amd64/I386且全部gate真。来源为前序执行/独立核读子智能体与本轮7份完整process核读，非用户确认；7份均exit0、无超时、reaped/drained=true。六媒体只读头尾及必要操作/生命周期，非长行全文逐字，完整逐字段audit负责。

无Open preflight不证明消费clock或DSP设备：opened=false/effectiveRate=Unknown/dspValidated=false。消费时钟首切片是消费账本，不开放非0/1DSP；DeviceBlocked历史端点0/0x80070490承接不重试，OverallOpen。下一方向另行授权真实音频Rate/DSP，不再将最终Native列NotRun。下方旧当前/未跑/失败保留为历史，合同规则不变；本轮仅收据读取与8文档编辑回读，运行/源码调查/子委派/终端脚本0。

## 以下为历史摘要与合同记录

## 最新权威摘要（覆盖下方历史状态）

**RelatedBothArch194Passed / ComBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

依据监督者转交的前序记录（Related/COM 最终统计来自前序执行子智能体的 TRX/收据核读，Native 结果来自前序独立审计子智能体）：[最终 Native 报告与读取边界](../history/completed-work/rate-target-final-native-validation.md)。Related双架构194/194 exit0、COM双架构45/45监督OS exit0；最终 Native comparison/audit 双架构通过、firstDiff=-1、totalDiff=0，各门及十份退出/回收/排空通过。opened=false、effectiveRate=Unknown、dspValidated=false，仅认证preflight，不认证实际音频非0/1 DSP或设备。下一任务是真实音频Rate实现，不把preflight当DSP。下方旧未完成状态与失败仅作历史，保留不删；本次未重新核证，终端/脚本0。

# Audio Rate：可执行前置合同与首个实施切片

## 最终审计：实施不等于验证完成

**RateTargetUnvalidated / RelatedBothArchFailed / FinalTreeNativeNotRun / DeviceBlocked / OverallOpen**。

Rate目标模型已存在但独立审查未完成。最终B树IndependentMediaIdentity Open完成边界等待自身提交的延迟Rate控制完成；未改Paused断言、未补偿等待。本轮未改源码。缓存/目标/实际率仍须分层，0保留非零目标、Close重置/代次隔离及同源/切源Open安全不能凭局部绿认证。

[完整审计](../history/completed-work/rate-target-independent-closeout.md)：路径修正后、Open边界最新修改前A树 `artifacts/rate-target/repair-x64-related/TestResults/related.trx` 为180通过10失败/190、exit2，x86对应`repair-x86-related`为179通过11失败/190、exit2；x86额外reopen Position0→55。B仅`repair-x64-reopen/TestResults/reopen.trx`局部12/12 exit0。三份完整Counters及全部失败、同目录process-exit.json已核；其他Counters均0。最终B双架构related/COM/Native均NotRun，旧Native绿不移绑，不认证发布/完全替换；未知根因Unknown，不改expected。

Balance百分量化已完成，独立历史`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`各44/44和97/97（含44）四exit0只属于当时量化树，不能被Rate修改冒认证。DeviceBlocked不重试；preflight无Open/effectiveRate Unknown/dspValidated false不认证设备或DSP，audio非0/1及成功非零输出仍未完成。

下一按单失败合同定位与最小修复，完成目标模型/Open边界独立审查，再在同一最终树双架构related→COM→Native及全文audit。先前81→190扩大filter及相对TRX目录错误保留，SandboxTestEntryPoint已修目录，不抹旧红。本轮仅文档，源码及构建/测试/发布/沙箱0。

## 以下为历史失效执行记录（合同规则保留，不认证最终树）

## 当前Rate-target实施后的独立验证边界

[独立有限报告](../history/completed-work/rate-target-independent-closeout.md)覆盖下方旧执行时态；合同规则不变。候选已区分targetRate/targetPlaying/deferredRate：0仅Pause且保留最后非零目标；非有限→0→Open仍验证最后非零目标；Close重置1并清目标，Open同源早返回、切源沿用目标并换代次。无owner闭态目标接纳不是put_rate应用完成；失败态视频有限目标可接纳且保留异步原错误，已有owner非有限过滤及audio非0/1 E_NOTIMPL未放开。closing/完成时序完整证明尚未完成。

依据WmpPlayer.cpp:269–294仅SetRateHelper/AddItem，UpdateState.cpp:89–110非0设Play及rate、0只Pause。上一位失败态Rate2改接纳有据；reopen改Paused虽符合持久暂停意图，但本轮两架构实际Opened，仍Failed，不能追绿。公开缓存/负数夹0/NaN延后提交/Close重置语义不改，不能声称应用率支持。

既有定向双架构各13/13、exit0；正式COM各45/45、监督exit0，完整Counters其余全0。Native既有final-native-{x64,x86}/Results记录Passed、全部gate真、firstDiff=-1；六业务及父/audit十退出均0，无超时回收排空。六业务原件全文独立核读尚未完成。扩大related两架构各180通过10失败/190、进程记录exitCode2，完整TRX未回传，原81最终复跑NotRun；旧69/81、NETSDK1152两次及COM错误参数保留。OverallOpen/IndependentReviewIncomplete。

preflight无Open、opened=false/effectiveRate=Unknown/dspValidated=false，非DSP或设备成功。DeviceBlocked不重试，audio非0/1仍未实现；本轮生产/测试0改、publish3成功/sandbox3、不改输出配置，不扩展DSP。

## 以下为历史规格与执行记录

状态：**RatePreflightImplemented / ManagedBothArchPassed / NativePreflightBothArchFailed / OracleStable / RateNotImplemented（audio非0/1） / DeviceBlocked / OverallOpen**。

## 当前执行与独立闭环（覆盖下方规格交付时态）

前置合同场景已实施，不再是Native NotRun。详见[独立完成报告](../history/completed-work/audio-rate-preflight-independent-closeout.md)。前位新增StrictMediaSource/StrictRatePreflight/StrictRenderGeometry/StrictRenderSupervisor/StrictRatePreflightTests，生产源码0改；本轮仅审阅与文档闭环、追加执行0。下方“场景不存在/尚未实现/下一首个slice/本次执行0”为原规格历史，不表示当前待办；冻结步骤及严格规则仍有效。

- managed双架构各34/34，完整Counters除total/executed/passed外全0，supervision OS退出0，未发生初始化失败/0测试假绿。
- Native双架构严格Failed；oracleStable/metadataGate/moduleGate/parentGate=true；六业务退出0、每架构父/audit1/1，无超时、已回收排空。证据`artifacts/audio-rate-preflight/native-x64/Results/`、`native-x86-final/Results/`；managed为`managed-{x64,x86}-final/TestResults/`下嵌套`TestResults/child.trx`及上层`supervision.json`。
- 首差异sequence45、episode8、Set(+Infinity)：官方/repeat成功，候选NotImplementedException/80004001；输入及三侧公开缓存均7FF0000000000000。MediaPlayerState先缓存后native提交，WmpPlayer.SetRate仅目标排队；候选BeginPlay在状态判断前拒非有限值是已确认根因。缓存一致，不应修为失败回滚；S_OK不是put_rate实际应用。
- 后续NaN setter及paused NaN→Play三侧同步异常80131502一致，缓存仍NaN、Close重置1；没有后续新增真实操作差异。60操作全部继续，六media事件空，opened=false/effectiveRate=Unknown/dspValidated=false，非audioDSP/Opened设备成功。
- 未删除共享非有限过滤或为无Open特判假成功；下一最小生产任务为闭态无owner目标接纳与错误分层，必须先证明Close/后续Open目标代次安全，再补COM边界回归及新树双架构严格验。现有audio非0/1 DSP仍开放，已有owner执行不能随预开接纳一并放开。
- DeviceBlocked端点0/80070490承接未重试；Opened后Rate、DSP、声学及分段消费clock均NotRun。Balance已量化，旧AVI/硬输出/full/AV红不抵销，OverallOpen。
- 前位执行账build1成功/publish10（9成功1失败）/专用test1失败/sandbox7（Native3 managed4）；首次x86未传AotRuntimeIdentifier架构门拒绝parent/audit -532462766，补win-x86未改门；首次managed缺aot.sha256初始化失败后正式包重跑；专用test因.NET10 MTP不支持VSTest失败，不改项目绕过。本轮追加执行0，失败不隐去。

## 历史规格正文（合同规则保留，执行时态以上方为准）

本次交付为合同与明确实施规格，生产/测试源码0改；不是DSP实现或兼容验收通过。目标是完整替换wpfgfx，不重新定义一个媒体产品。规则服从[章程](00-migration-charter.md)及[严格合同](../current/current-comparison-contract.md)。以下路径均相对仓库根；行号是本次读取时位置。事实、推断和待采证分别标识。

## 1. 已查实：必须区分三层Rate

### 1.1 WPF公开SpeedRatio（实际托管调用方）
来源 `src/Microsoft.DotNet.Wpf/src/PresentationCore/System/Windows/Media/MediaPlayerState.cs`：

|事项|源码事实|替换约束|
|---|---|---|
|默认|Init:61–76，`_speedRatio=1.0`、`_paused=false`|不需用户选默认值|
|getter|423–441返回`_speedRatio`，不是native有效速率查询|缓存不证明设备完成或DSP成功|
|负数|436–439将value<0夹为0；包括负无穷；-0不小于0|公开API不能用候选COM负数拒绝推断公开行为|
|缓存时点|910–921先赋`_speedRatio`，再按paused/clock条件提交|native失败或NaN抛出也不自动回滚此缓存；不得自行改为成功才缓存|
|NaN|895–904的PrivateSpeedRatio以ThrowIfEqual(value,double.NaN)拒绝，然后才MILMedia.SetRate|非paused会同步抛；paused且无clock时仅存缓存，后续Play才触发检查。异常后getter仍读缓存|
|正无穷/大或极小有限正数|上述setter无通用上限/有限值检查；PrivateSpeedRatio仅检查NaN|这是提交行为，不是WMP支持全集；不能发明0.5–2通用范围|
|Pause/Play/Stop|665–697：Pause设paused并提交0；不改SpeedRatio缓存；Play清paused并提交缓存；Stop为Pause再Position=0|零是暂停动作，Pause不把公开缓存改为0|
|paused时setter|918–921：无clock不提交native；Play再提交缓存|只看setter无异常不能推断native支持|
|切源|Open:648–658→SetSource:934–942→OpenMedia；不调用Init；Open另提交Position=0|公开缓存保持，不等于新源已按此速率播放|
|Close|706–721：MILMedia.Close成功后SetClock(null,null)、Init|成功Close后公开缓存重置1；Close抛出不能套成功后的重置|
|clock控制|setter先VerifyNotControlledByClock:433–434|保留既有控制限制，不绕过clock|

NaN及无穷的精确运行时异常类型/HRESULT、官方10.0.13二进制与本树源码是否完全一致，仍由下述三侧场景记录，不凭静态阅读宣布Native通过。

### 1.2 上游native目标与实际应用
来源 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`：
- `WmpPlayer.cpp:269–292` SetRate调用UpdateState.SetRateHelper，再AddItem；本方法没有有限值/正数/范围校验。同步返回对应提交/排队失败，不是put_rate完成。
- `UpdateState.cpp:89–108`：非0设Play和targetRate；0只设Pause，不覆盖targetRate（含-0）。不能把暂停实现成put_rate(0)或销毁最后非零速率。
- `UpdateState.cpp:368–395`：Close先执行，再应用Close之后的新target，Rate在URL之前提交。Close:190–213使Close之前pending Rate无效；不能让旧代次完成覆盖新目标。
- `playerstate.cpp:170–185` Clear的rate=1；`wmpstateengine.cpp:564–583` Close清target state。`wmpstateengine.cpp:3818–3824` URL弧中实际/current/pending rate置1；不据此声称target或公开getter也重置。新源目标与实际状态须区分。
- `wmpstateengine.cpp:718–730`设置target并SignalSelf；`3723–3760` DoRateArc在状态线程调用IWMPSettings.put_rate，成功才更新current/actual；pending提前赋值。`util.inl:26–39`仅把NS_S_WMPCORE_COMMAND_NOT_AVAILABLE转WGXERR_AV_UNEXPECTEDWMPFAILURE，其余HRESULT原样。
- `wmpstateengine.cpp:1872–1962` HandleStateChange经BeginNewTransition失败进入ErrorInTransition；不是原SetRate调用栈同步等待put_rate。`UpdateState.cpp:450`亦有AVMediaFailed上报。已能决定“提交与应用错误分层”，不能再把同步/异步作为任意产品选项。`ErrorInTransition:856–898`有明确收束：actual复制到current，再到pending/targetInternal，清arc stack，current复制回targetState，最后RaiseEvent(AVMediaFailed,failureHr)，避免重复同一失败弧；这不回滚WPF的_speedRatio缓存。每种WMP格式/速率的具体失败码、失败后能否继续播放仍需oracle，不臆造固定E_NOTIMPL或替换成另一套状态回滚。
- ABI候选 `Code/WpfGfxShape/Abi/MediaExports.cs:34–47` SetRate为slot8；没有GetRate导出。公开getter在托管层，不给native另造镜像GetRate接口。

### 1.3 候选当前行为（差异，不是目标合同）
`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`：
- 479–507：closing返回ClosedError；非有限或负数E_NOTIMPL。存在audio owner时，非0/1先E_NOTIMPL（在Failed检查之前）；0/1 Opening/Seeking可defer，否则PauseAsync/ResumeAsync异步观察。不存在audio owner且Closed/Opening/Seeking/Failed可接纳有限非负值为_deferredRate。
- 150–200：不同源BeginOpen清_deferredRate；所以“预开SetRate返回0”不能推断跨Open保持或执行；同源快速返回另当别论。不是持久TargetRate属性。
- 278–284：识别audio后，尚存的非0/1 deferred值抛E_NOTIMPL进入异步Open失败；初始audio owner固定initiallyPaused=true。已创建owner后的非0/1则同步拒绝，错误时点依状态不同。
- 455–476：实际audio命令失败设置Failure/Failed并发事件8；成功状态提交受control generation约束，源身份检查隔离旧源。这里不是可直接拿来实现非0/1的DSP。
- 803–829：Close清deferred和owner；公开getter重置由上述托管Init完成。没有可读native持久rate缓存，不能把_deferredRate当公开getter。
- `IndependentAudioPlaybackOwner.cs:31–56,67,93–94`：clock为seek媒体锚点加消费设备clock差（1倍），命令枚举无Rate，仅Pause/Resume/Volume/Balance/Seek。

以上确有上游与候选差异，但仅改setter接纳会制造无DSP的假成功；清deferred涉及原初始化/切源合同，不能脱离严格同业务oracle顺带修。未确认可独立安全落实的小bug，本次不改功能。

## 2. clock：事实与后续设计分离

事实：`PresentationCore/System/Windows/Media/mediaclock.cs:71–80`读player.Position；87–94停止为rate0后seek0；115–141零速时先rate0后Position，非零先Position后rate。候选audio当前`ClockPosition100ns`以UInt128做设备时间换算/时长夹取，CapturePosition单调；`WasapiSharedOutput.cs:192–240`Seek Stop/Reset/reader.Seek/首样本裁剪并重锚；257–277 Pause.Stop/Resume.Start后采clock，暂停等待命令。现有audio不是分段非1倍时钟。

事实：候选video `IndependentVideoPlaybackOwner.cs:55–75,173–194`在改_rate前以旧rate结算当前位置/锚点；这是video实现，不证明audio或WMP内部DSP算法。

后续设计约束（推导，不冒称上游实现）：非0/1输出必须按已消费输出区段对应的媒体进度累加，换速不能把旧区段乘新rate；考虑已提交尚未消费的padding、DSP延迟和段边界。Pause冻结有效媒体进度，Seek/Reset/切源取消旧段及DSP残留，Close排空所有完成。不得只把累计设备时间乘“最新rate”，不得用提交帧数或墙钟冒充消费进度。具体舍入/延迟/声学判据须DSP与oracle明确后定义，不改现有Seek时基、不扩大AV。

## 3. 正式测试与严格harness能力审查

已读：
- `Tests/WpfGfxShape.Tests/IndependentMediaPositiveRateTests.cs:8–49`：direct COM负数/NaN/±∞当前E_NOTIMPL；极小/极大有限正值是video/MF及私有clock检查，且明确预开Rate被Open清除；不是audio支持范围证据。
- `IndependentMediaTargetFailureTests.cs:14–51`：固定失败源目标更新、事件一次；`IndependentMediaControlsTests.cs:14–81`：预开0/1及音视频元数据路径。仅候选managed，不是三侧严格oracle。
- `IndependentMediaPublicAudioTests.cs:40–80`在真实audio owner上检查rate2 E_NOTIMPL，允许Ready失败分支；不能当成功设备Rate/DSP验收。测试还含历史Balance预期，本任务未运行或改expected。
- `Tests/WpfGfxShape.ComAcceptance/Scenes/StrictRenderGeometry.cs:16–24,43–50`已有media-speed-ratio-v1；`StrictMediaSource.cs:281–282,287–333`输入明确includeAudio:false，0.5/2配纯视频帧/Position观察；329明确audio Unknown、无rate-wallclock认证。**存在Rate场景，但不存在所需audio Rate前置合同场景。**
- audio initialize/seek场景 `StrictMediaSource.cs:90–146`含OpenedOrFailed、异常、事件与终态，但Snapshot不含SpeedRatio、没有Rate业务序列。不能重跑该场景冒充Rate证据。
- `Comparison/StrictRenderSupervisor.cs:30–50`注册合同字段、冻结包、original→repeat→candidate串行独立子进程；`Harness/StrictRenderBusiness.cs:18–75`认证后才进WPF、唯一模块检查。沿用该框架；不用旧OfficialRasterModuleTests双加载/不同flush流程。

当前无端点能证明的仅是公开缓存、调用接纳/同步异常及其可观测序列（即使未Open）；不能证明Opened后的unsupported完成事件、速率实际应用、保音调或声学。现有场景不能完整提供前者，所以本次选择**只交付下一正式共同业务场景规格**，不临时造空洞绿、不执行已知无端点初始化。

## 4. 下一首个可实施slice：无设备共同前置合同

名称建议：`media-audio-rate-preflight-v1`，只新增正式ComAcceptance既有strict场景与注册，不新增项目/生产抽象/测试钩子/输出配置；它认证audio Rate的控制前置条件，不宣称音频已打开。无需用户参数决策，0.5/2只是既有harness沿用的探测输入，不成为支持范围。

同一业务方法、每组三侧同冻结exe/private runtime10.0.13/配置，禁止role进入业务逻辑。可在同一个业务进程按下列固定episode顺序创建新MediaPlayer，各episode先Close并解除事件后再继续；进程仍唯一gfx。

1. 记录默认SpeedRatio=1；未Open置0.5并getter；Pause（缓存仍0.5）；paused置2（只缓存）；Play（记录返回/异常及getter，不声称播放）；Close及getter=1。
2. 新player依次置-1、-∞、-0、0、1、double.Epsilon、double.MaxValue、+∞、NaN；**每个值独立新player**，记录setter前、返回或异常后、统一一次ApplicationIdle观察后缓存；Close后1。所有操作即使抛出也继续记录，不能沿用现有Invoke抛出即终止的行为。不得为候选补等待或改值。
3. 新player先Pause，再置NaN，读缓存，再Play捕获异常，读缓存，Close读1；验证“paused延后验证、先缓存后失败”，不把NaN序列化为非法JSON数值。输入/缓存用double位模式十六进制加分类表达；-0也保留符号位。正常有限值可附十进制。
4. 各episode记录MediaFailed等事件序列与同步异常type/HRESULT，统一固定dispatcher barrier不是完成协议。未发生事件不推断未来不会失败。业务不得Open或初始化音频端点，明确opened=false、effectiveRate=Unknown、dspValidated=false。

实施文件：既有`Scenes/StrictMediaSource.cs`中新增独立业务方法，`Scenes/StrictRenderGeometry.cs`注册case/input/IsMedia/IsKnown，`Comparison/StrictRenderSupervisor.cs`独立audit case解析清单（159附近）补同case。按实际ExecuteWpf分派接入，禁止音频case不经意落进旧纯视频case。复用现有身份/排空/出口机制，不修改ContractKeys既有含义；如增字段，监督和audit同一schema严格比较，不能只写不可比较诊断。

验收：原版与repeat逐操作/缓存位/同步异常/事件严格稳定才能比较候选；不同就如实Failed/OracleUnstable，不删字段/归一化/加容差。无像素，pixelComparisonApplicable=false，禁止创建空raw当相等。每组保留各业务/父/audit真实exit、timeout/reaped/drained、唯一gfx和父observer零gfx；Results精简回传，不回整包。

这一步可在无设备环境执行且有独立价值；不要求先选DSP或保音调。若暴露可确认局部控制错误，另按oracle与上游最小修复；不能因预开接纳一致就删除audio非0/1拒绝并宣称完成。

## 5. 后继设备slice与最少待决策

下一步设备业务建议独立case `media-audio-rate-opened-v1`：沿用已冻结RIFF PCM mono8000Hz16bit 4s输入（StrictAudioInput.Bytes:12–22），先OpenedOrFailed；只有真实Opened后才Pause/缓存0.5/Play、Pause/缓存2/Play、恢复1、切源、Close，分别记录提交/异步失败/状态与getter。此PCM仅首个oracle探测fixture，不宣称全部格式支持；silence只能看控制，不能证明保音调。所有分支和等待三侧一致。精确速率/保音调测量另用有频谱标记的固定非静音输入及已冻结判据，不能从silence推导。

有依据可直接决定：默认1、公开负数夹0、零暂停且保留非零目标、getter目标缓存及失败不回滚、paused setter延后提交、成功Close重置、切源公开缓存保持、native错误分层/特定HRESULT映射、代次隔离。**这些均不再向用户提问。**

首个slice需用户决定：**否，问题0个。** 后续DSP先在有端点且官方可Opened环境以同三侧oracle采集既有fixture的0.5/2及失败边界、输出是否静音/变调/保音调；不把采证义务抛给用户。官方[rate说明](https://learn.microsoft.com/en-us/previous-versions/aa391509(v=vs.85))允许依媒体等因素保音调、变调或无音频；0.5–2是示例控件范围，不是通用合同。

仅当目标环境/指定格式的oracle确实不可获得，或同输入官方重复行为不稳定而不得不制定兼容例外时，才合并提出**一个具体问题**：“是否批准以列明的固定媒体/PCM与rate探测矩阵作为首批兼容例外，且接受哪一种已列实测或未证输出模式？”须同时列出实际缺失的格式/rate单元、官方证据和影响；目前没有依据要求用户凭空选上下界/算法/保音调。未批准且无oracle就保持Unsupported/Unknown，不自行选resampling/time-stretch、NuGet或IAudioClockAdjustment路径。

## 6. 双架构、Native与设备门及本次执行账

|门|本次|下一完成条件|
|---|---|---|
|静态合同/现有业务审查|已完成，以上精确路径/行号|不得冒充执行证据|
|新preflight managed/Native x86|NotRun：本次只完成规格，场景未实现|正式同业务三侧及独立audit；managed不能替Native|
|新preflight managed/Native x64|NotRun：同上|与x86同源冻结，各自同架构runtime、原版DLL、候选AOT身份|
|Opened后Rate错误/缓存/切源|NotRun / DeviceBlocked|真实Opened；不得以Failed分支或预开S_OK判成功|
|DSP/声学/分段clock|NotRun，未实施|先oracle，再离线正确性与取消/排空，最后原MTA及真实设备|
|设备x86/x64|承接已确认ActiveRenderEndpointCount0、GetDefaultAudioEndpoint80070490|环境真实改变后才各执行一次；不重复初始化求绿|
|旧Balance/AVI/硬输出/full/AV|本次NotRun，历史状态不变|不挪用旧绿或抵销旧红|

本次build/test/publish/sandbox/终端/脚本/子智能体调用均0；仅读取、搜索及文档修改。无二进制新hash、无新TRX、无新Native通过。下轮在实现新场景后才用专用发布和沙箱；所有沙箱调用显式outputRelativePath=Results或TestResults，仅精简结果，不整理/清理/移动/盘点artifacts、不改输出配置。同架构original→repeat→candidate各独立唯一gfx进程；监督及observer零gfx；角色只决定DLL身份和证据目录。禁止fallback、同进程双加载、候选专属补偿或宽容判据。
