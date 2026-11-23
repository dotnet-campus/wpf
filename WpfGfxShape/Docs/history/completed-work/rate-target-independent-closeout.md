## 最新权威摘要（覆盖下方历史审计状态）

**RelatedBothArch194Passed / ComBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

依据监督者转交的前序记录（Related/COM 最终统计来自前序执行子智能体的 TRX/收据核读，Native 结果来自前序独立审计子智能体）：[最终 Native 报告与读取边界](rate-target-final-native-validation.md)。Related双架构194/194 exit0、COM双架构45/45监督OS exit0，来源为[最终related/COM报告](rate-target-related-and-com-final-validation.md)；最终 Native comparison/audit 双架构通过、firstDiff=-1、totalDiff=0，各门及十份退出/回收/排空通过。上个审计的局部亲读与audit完整逐字段比较须区分，详见最终报告；本次不伪称原件亲读。

opened=false、effectiveRate=Unknown、dspValidated=false，不认证实际音频非0/1 DSP或设备。下一任务是真实音频Rate实现，不把preflight当DSP。下方旧未完成状态和失败仅作历史且保留，不表示最新最终结果；本次只做文档落档，终端/脚本0。

# Rate-target 独立有限闭环：验证未完成，禁止整体通过

## 最终审计交付：当前权威状态（覆盖下方所有旧“当前/本轮”）

**RateTargetUnvalidated / RelatedBothArchFailed / FinalTreeNativeNotRun / DeviceBlocked / OverallOpen**。

本轮仅定向阅读收据及编辑、回读七份文档；生产/测试源码0改，构建/测试/发布/沙箱执行均0，无终端、脚本或其他子智能体。不是代码修复完成或发布认证，不能声称完全替换。

### 树版本与完整收据

这里用语义版本界定证据，不编造提交号或二进制哈希：A为 SandboxTestEntryPoint 相对结果目录修正后、IndependentMediaIdentity Open 完成边界最新修改前；B为当前最终生产树，Open 完成边界等待自身提交的延迟 Rate 控制完成。B未改 Paused 断言，未增加测试补偿等待；此变更来自前序工作，本轮没有修改源码。Rate目标模型、Open/Close代次及完成边界仍未完成独立审查，局部通过不能替代并发安全或上游兼容证明。

以下路径均相对 `WpfGfxShape/artifacts/rate-target/`，三份TRX完整Counters、全部失败Message及三份小进程退出收据均已核读：

|树/架构/门|TRX路径及结果|退出收据（与TRX同目录）|
|---|---|---|
|A/x64/扩大related|`repair-x64-related/TestResults/related.trx`，1280–1286：Failed；total/executed=190，passed=180，failed=10|`process-exit.json`：pid12476，X64，.NET10.0.13，exitCode2|
|A/x86/扩大related|`repair-x86-related/TestResults/related.trx`，1292–1298：Failed；total/executed=190，passed=179，failed=11|`process-exit.json`：pid2208，X86，.NET10.0.13，exitCode2|
|B/x64/局部reopen|`repair-x64-reopen/TestResults/reopen.trx`，89–92：Completed；total/executed/passed=12，failed=0|`process-exit.json`：pid3672，X64，.NET10.0.13，exitCode0|

三份Counters其余字段逐项均0：error、timeout、aborted、inconclusive、passedButRunAborted、notRunnable、notExecuted、disconnected、warning、completed、inProgress、pending。两份related的RunInfo均为Error并明确进程退出2，与failed计数并不矛盾。小收据仅含pid/architecture/runtime/exitCode，不提供超时、回收、排空证明，不能自行补全这些属性。

### A树全部失败摘要（不是B树结果）

下表行号均指各架构 `repair-*-related/TestResults/related.trx`，列出全部10项共同失败及x86额外1项；保留原expected，不把断言冲突直接判为生产或环境根因。

|测试|Message行|真实expected → actual|
|---|---|---|
|WhenIndependentMediaOldControlCompletesThenNewIntentRetainsState("reopen")|33|Paused → Opened（两架构）|
|WhenWpfStatusCasesRunThenRealMetadataRequestsAndFailureArePreserved|50|UiConsumedGeneration 1 → 0（两架构）|
|WhenComControlsPauseSeekResumeThenRealEventsAndDrawVideoRemainOrdered|66|before (0,5000000,0,1) → x64 (0,5486968,0,1)、x86 (0,5586144,0,1)|
|WhenPublicPcmOpensThenRealReadyControlsNotificationAndVideoCanRecover|87|PublicAudioBalance：-2147467263（80004001）→ -2147023728（80070490），两架构|
|WhenPublicPcmOriginRetiresThenOnlyNewSourceCanInitializeAtZero("play")|100|IdentitySeek(pointer,0)：80004001 → 80070490，两架构|
|同上("source")|113|IdentitySeek(pointer,0)：80004001 → 80070490，两架构|
|同上("null")|126|IdentitySeek(pointer,0)：80004001 → 80070490，两架构|
|WhenComIdentityPlaysThenRealStateAndTransportReachDrawVideo|147|(Ended,40,39000000,2) → (Failed,1,0,0)，两架构|
|WhenOneInstanceClosesThenOtherRemainsIndependentAndUnsupportedIsPrecise|254|direct COM Rate(-1)：80004001 → 0，两架构|
|WhenTwoExternalClosersRaceThenBothAreAcceptedAndNewOperationsAreRejected|270|(0,0,-2147483629,Closed) → (0,0,0,Closed)，两架构|
|WhenIndependentMediaClockEndsThenDurationAndSourceResetArePreserved("reopen")|x86 321|QueryContinuousSeekPosition：0 → 55，仅x86失败|

尚未找到或独立确证的唯一根因均 **Unknown**；尤其首帧/回调失败、clock/Position漂移及目标接纳/关闭断言冲突不能凭摘要归因旧缺陷或环境。B局部12/12支持局部结果，不证明A的所有失败已修复，亦不证明x86对应行为。

### 最终B树门状态与不可移绑证据

- B/x64 related=NotRun，B/x86 related=NotRun；RelatedBothArchFailed标识最新完整related（A树）两架构失败，不冒称B已重跑。
- B/x64 COM=NotRun，B/x86 COM=NotRun；旧各45/45及定向各13/13只属于旧树。
- B/x64 Native=NotRun，B/x86 Native=NotRun，即FinalTreeNativeNotRun。旧 `final-native-{x64,x86}/Results/` 的记录绿只属于旧树，六业务原件全文独立审查缺口仍保留；绝不能移绑B或认证发布。
- Balance百分量化已完成：独立历史 `artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/` 定向各44/44、相关各97/97（含44、不相加），四退出0。该证据只认证当时Balance量化局部，不被后续Rate修改冒认证；不证明B树回归或真实设备声学等价。
- DeviceBlocked沿用且不重试；Opened设备、非零连续Balance成功输出、audio非0/1 Rate/DSP及声学仍未完成。preflight无Open、effectiveRate=Unknown、dspValidated=false不能替代这些门；full/ABI/旧AVI/硬输出/AV历史红不抵销。

### 采证错误与恢复步骤（未执行）

先前filter从81扩大到190，并非原81精确复跑；相对results-directory曾导致TRX写到任务目录外、精简回传缺Counters。SandboxTestEntryPoint现已修正相对路径，以上repair原件已可读；这不把旧 `independent-{x64,x86}-related` 的缺失补成完整收据，也不抹除旧69/81、两次NETSDK1152、首次COM参数错误或本次A树红。原81精确集合的最终树复跑仍NotRun。

后续仅在另行授权修复任务中：
1. 固定最终树身份、原81与扩大190的明确filter/清单，先选择一个真实失败；按公开合同及上游证据定位唯一根因，Unknown未证不得归因环境或修改expected追绿。
2. 独立审查Rate缓存/目标/实际率、0保留非零目标、Close清理与新代次、同源/切源Open及自身延迟控制完成边界；仅作该单失败最小修复并通过其回归，再逐项处理其余失败，不扩大DSP。
3. 修复稳定后在同一最终树完成x64/x86定向及related（原81与扩大集合分别标记），收齐完整Counters、全部失败与真实退出；新生产修改使相关旧绿失效。
4. 同树完成双架构正式COM，再发布匹配双架构Native/harness，按冻结runtime/input/config/顺序 original→repeat→candidate 严格对照及独立audit。完整核六业务原件、比较字段/首差异、模块/父进程门与全部退出收据；三业务独立唯一gfx、父零gfx、role仅DLL及证据目录，禁止fallback/候选补偿/协议分流。
5. 结果及树身份同步回七页；设备阻塞与full/ABI等开放项继续明确，不以局部绿宣布计划完成、可发布或完全替换。

### 本次修改文档清单

`Docs/current/current-recovery.md`、`current-comparison-contract.md`、`current-validation-matrix.md`、`next-code-task.md`；`Docs/specifications/audio-rate-contract-and-first-slice.md`、`media-compatibility-review.md`；`Docs/history/completed-work/rate-target-independent-closeout.md`。均在原文前置当前章节，旧记录保留但下方旧“当前/本轮/下一”均为历史，不定义当前调度或认证。

## 以下全部为旧轮次记录（历史失效，不认证最终B树）

状态：**RateTargetImplemented / TargetedBothArchPassed / NativePreflightBothArchPassedByRecordedGates / ComRelatedBothArchPassed / ManagedRelatedBothArchFailed / IndependentReviewIncomplete / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

## 范围与执行账

本轮不修改生产或测试源码，不扩大到DSP、设备或全量ABI；未修改严格字段、expected、容差、输出配置。串行publish3成功（Tests x64/x86、COM x86），sandbox3；只运行已编译exe，均显式outputRelativePath=TestResults。无终端、脚本、其他子智能体；未清理、移动或盘点artifacts。以下证据根均为 `WpfGfxShape/artifacts/rate-target/`。

**本报告是未完成交付，不是根因全部修复的认证。** 两次related执行使用的filter扩大到了190项，不是原81项的精确复跑。相对results-directory导致TRX写到任务目录外，回传仅含process-exit.json/public-audio.json，完整Counters未能核读；这是本轮采证错误，不能包装成工具已证明的通过。未用脚本或扩大回传范围弥补。

## 测试与退出收据

|门|真实结果|证据与核读边界|
|---|---|---|
|既有x64定向|13执行13通过0失败，exitCode0，PID2476|final-x64-targeted/TestResults/rate-target-targeted.trx:96及process-exit.json；完整Counters其余字段全0|
|既有x86定向|13执行13通过0失败，exitCode0，PID11552|final-x86-targeted/TestResults/同名文件；完整Counters其余全0|
|历史x64 related|81执行69通过12失败，exitCode2，PID5924|final-x64-related/TestResults/rate-target-related.trx:641及process-exit.json；error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending全0|
|本轮x64扩大related|工具输出190执行180通过10失败、跳过0；process-exit记录2，PID2020，runtime10.0.13|independent-x64-related/TestResults/process-exit.json；**完整TRX Counters缺失，非正式完整收据通过**|
|本轮x86同filter扩大related|工具输出190执行180通过10失败、跳过0；process-exit记录2，PID10164，runtime10.0.13|independent-x86-related/TestResults/process-exit.json；**完整TRX Counters缺失**|
|正式COM x64复用|45执行45通过0失败；监督子exit0，PID9660/监督9488|final-com-x64-valid/TestResults/TestResults/child.trx:288，supervision.json全文；其余Counters全0|
|正式COM x86新增|45执行45通过0失败；监督子exit0，PID9656/监督3940|independent-com-x86/TestResults/TestResults/child.trx:288，supervision.json全文；其余Counters全0|

COM两监督Reason=exited，HasExited/OutputCollected=true，TimedOut/Cancelled/OutputDrainTimedOut/OutputDrainCancellationTimedOut=false，SupervisorError=null。不能用沙箱外层成功替代子进程收据。两份COM TRX通过定向路径读取，不能因目录列表未列出嵌套目录而说文件不存在。

正式COM filter来自既有收据并经ExitDiagnostics.Parse/Options核读：`FullyQualifiedName~NativeTargetIsAccepted|FullyQualifiedName~NextGenerationTargetIsAccepted|FullyQualifiedName~StrictRatePreflightTests`。已编译入口参数为 `--supervise-exit TestResults 120 <filter>`。x86发布使用Release、PublishAot=false、WpfGfxShapeManagedAcceptance=true、ComAcceptanceSandbox=true、ComAcceptanceRequireReferenceData=false、RuntimeFrameworkVersion=10.0.13、AotRuntimeIdentifier=win-x86，默认既有com-acceptance-package；未改项目输出配置。

本轮扩大related filter为 `FullyQualifiedName~IndependentMedia|FullyQualifiedName~WhenWpfStatusCases|FullyQualifiedName~WhenComControls|FullyQualifiedName~WhenPublicPcm|FullyQualifiedName~WhenComIdentity|FullyQualifiedName~WhenClosedSource|FullyQualifiedName~WhenMissingOpen|FullyQualifiedName~WhenDurationSource|FullyQualifiedName~WhenUnsupportedTarget|FullyQualifiedName~WhenPauseFollowsUnsupportedTarget|FullyQualifiedName~WhenOpenFailureCrossesTarget`。包含UnsupportedTarget与PauseFollowsUnsupportedTarget；不重复定向、不将13与190或45相加。原81同集合正式最终重跑仍NotRun。

## 生产模型与上游依据

已读IndependentMediaIdentity的BeginOpen、ObserveOpenAsync、BeginPlay、BeginClose相关段及上游WmpPlayer.cpp:269–294、UpdateState.cpp:89–110。WmpPlayer.SetRate调用SetRateHelper再AddItem，不是IWMPSettings.put_rate应用完成。UpdateState非0设置Play及targetRate，0仅Pause不覆盖最后非零目标（含负零）。

候选分离_targetRate、_targetPlaying、_deferredRate。无源/无owner Closed接纳目标；0保留_targetRate。ObserveOpenAsync先验证最后非零目标，故非有限→0→Open不应因暂停隐藏失败；现有13项定向覆盖此链。已有owner仍保留非有限/负值过滤，audio非0/1继续E_NOTIMPL。有限视频目标提交成功不能宣称已应用；失败态接纳目标不抹除原异步Failure。

BeginClose重置targetRate=1/targetPlaying=null/deferredRate=null并失效control代次；BeginOpen同路径且非closing早返回；不同源更新source/control代次，按持久目标构造deferredRate；Close之后新目标与旧代次隔离的完整并发证明仍未完成。Closed分支位于_closing检查之前：关闭后下一代目标可被接纳，不能仅凭旧生命周期拒绝断言推断生产bug，也不能凭preflight绿宣称所有closing竞态安全。

公开SpeedRatio缓存与native目标/实际率不是一层：公开负数夹0、NaN缓存后提交抛错、paused延后提交、成功Close重置1沿用Rate合同；本轮没有修改这些语义，没有新增GetRate或应用率支持声明。

## 历史12项失败逐项审查

1. OldControlCompletes("reopen")：旧期望Opened实际Paused；上一位改Paused具有“切源不等于Close、暂停目标持久”的模型依据，**但不足以认证该测试正确**。InterruptContinuousSeek对reopen走默认0，并未Close，随后换源；本轮两架构反而实际Opened，断言仍失败。可能涉及ObserveOpenAsync调用BeginPlay后_operation替换与旧observer完成时序，尚未证明唯一根因；不能改回Opened或接受二者追绿。保留失败，阻止闭环。
2. WpfStatusCases：UiConsumedGeneration期望1实际0。BeginOpen明确将UI generations清零，测试在Open前提出请求却继续期待消费1；已发现请求生命周期与断言不一致，但未完成上游/UI合同核定，未改生产或断言。两架构复现。
3. ComControlsPauseSeekResume：期望position严格等于5000000，实际旧5549177、新x64 5395561/x86 5610456。播放期间连续clock不等于帧PTS，固定位置断言缺少冻结边界；未放宽容差或修改测试，仍Failed。
4. PublicPcmOpens：PublicAudioBalance期望80004001实际80070490。public-audio.json记录Ready=80070490、GetDefaultAudioEndpoint失败、SubmittedFrames0；设备失败优先于执行期Balance能力判断，属于旧错误分层断言/DeviceBlocked路径。未将设备失败改成成功或重试端点。
5–7. PublicPcmOriginRetires("play"/"source"/"null")：IdentitySeek(0)期望80004001实际80070490。失败owner保留端点原错误而不是进入成功owner的Seek能力分支；同一设备失败层问题。未吞错或改expected追绿；两架构三项均复现。
8. ComIdentityPlays：期望Ended/40frames/39000000/2samples，实际Failed/1frame/0/0。OnFrame回调断言query==timestamp与连续播放clock合同相冲突，回调异常会进入失败链；本轮只核到源码及最终失败，未取得首个内部异常原件，**唯一根因未确证**，不归咎设备，不改生产规避。
9–12. OpenFailureCrossesTargetUpdates(false/true × rate0/1)：旧断言失败态视频SetRate(2)应80004001，实际0；上游WmpPlayer目标排队与异步失败分层支持改为接纳。现行测试仍检查原80070057、Failed态、失败事件一次、Close重开owner退休；本轮扩大related未再报告这四项失败。此修改有源码依据，不表示2倍实际率支持。

本轮扩大filter另外发现两项旧测试失败：OneInstanceCloses的无源第二实例direct COM -1期望E_NOTIMPL实际0（与上游不预验目标及新合同冲突；公开API负数夹0不可混淆）；TwoExternalClosers完成后Rate(1)期望ClosedError实际0（与下一代Closed目标接纳合同冲突，仍需明确关闭期间/关闭完成边界）。本轮未修改这两项，未扩大到全量ABI。

上述12项已分类，但至少reopen时序与首帧回调失败根因未完整确证，故不能称“全部根因已解决”。

## Native最终既有证据

本轮生产0改，复用 `final-native-{x64,x86}/Results/`。comparison均passed=true、oracleStable/metadataGate/moduleGate/parentGate=true、threshold0；audit均passed=true、totalDiff0、firstDiff=-1、failedChecks=[]。关键checks已逐项核到：三业务uniqueGfx/actualNative/architecture/harness=true，parent及observer before/after noWpfGfx=true。采样模块记录不是连续拦截证明。

十份进程收据全文已读：

|架构|original PID/exit|repeat PID/exit|candidate PID/exit|parent PID/exit|audit PID/exit|
|---|---|---|---|---|---|
|x64|4004/0|12856/0|9788/0|10448/0|11108/0|
|x86|3036/0|5932/0|12572/0|9180/0|9904/0|

全部timeout/timedOut=false、reaped/drained=true；业务killError=null。六业务原件为各Results下original-media.json、original-repeat-media.json、candidate-media.json。已读六份头部及comparison/audit合同、生命周期摘要，**六份各约1400行的业务原件尚未完整核读，comparison转义mediaOperations长行亦被读取工具截断，不冒称全文审计完成**。因此记录门Passed不等于独立原件核读已完成。

原件描述11player/60操作，无Open、无端点初始化；事件空、opened=false、effectiveRate=Unknown、dspValidated=false。先前sequence45/+Infinity差异在本轮记录门中已不存在，firstDiff=-1；不能拿无像素差异或S_OK认证DSP/设备。保持同架构同冻结harness/private10.0.13/input/config/顺序，original→repeat→candidate独立唯一gfx、父零gfx，角色只DLL与证据目录；禁止双加载、fallback、候选等待补偿及协议分流。

## 历史失败与剩余工作

保留本任务上游两次NETSDK1152发布失败、首次COM参数错误、历史related69/81，不删除历史。更早audio-rate-preflight首差异45/80004001、x86缺AotRuntimeIdentifier架构拒绝、managed缺aot.sha256初始化失败、MTP/VSTest专用测试失败均沿用前报告，不被新绿抵销。本轮没有重复NETSDK1152或错误COM参数。

剩余：原81精确集合双架构正式重跑及完整Counters、扩大related完整TRX精简回传、reopen与回调唯一根因定位及最小修复、六业务原件完整核读与最终独立审计均未完成。不是已证明的工具不可恢复阻碍，状态为ReviewIncomplete/Failed，不能简单标全部Blocked。若以后修改生产，必须重新发布双架构Native/harness再strict，旧证据不得移绑。

设备门继续DeviceBlocked，不安排重复无端点初始化；Opened后Rate、audio非0/1 DSP、声学、消费clock分段验收、全量ABI/full/旧AVI/硬输出/AV均本轮NotRun，既有红保留，OverallOpen。下一任务仅完成本报告缺口，不新增DSP功能。
