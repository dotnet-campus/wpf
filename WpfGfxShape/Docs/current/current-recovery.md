# 当前恢复：wpfgfx 逐模块源码审查

<a id="stage2-current-navigation"></a>
## 当前恢复导航

**修订范围阶段二探索完成。** 按[修订方案](../source-audit/plans/m01-av/stage2-reconciliation.md#stage2-revised-closeout)，当前导航指向[统一阶段三移交表（待授权）](../source-audit/stage3-revised-handoff.md)；[唯一动态结转](../source-audit/reviews/m01-av/index.md#stage2-revised-handoff-current)记录 19 条具名职责／验证项，未移交差集为 0。正式待证、历史覆盖、四格 `NotRun` 与 `Stage3=GlobalLocked` 不变，未授权阶段三实施或宣告最终验收。

### 历史：M01 有限对账与正式待证（不作当前调度）

[M01 动态索引](../source-audit/reviews/m01-av/index.md)及[原续接与正式待证记录](../source-audit/reviews/m01-av/index.md#stage2-evidence-blocker)保留原任务、既有交付与未勾的正式父门。[R04/C01–C07 有限批级汇总](../source-audit/reviews/m01-av/stage2-reconciliation-r04.md)已交付并全文回读，不再领取；原记录无已领取批次。M01 局部待证保留，不作本轮全局前置。E012/支持闭包验收与 Balance/Rate 不开放；四格 NotRun，Stage3GlobalLocked。本轮不改变这些记录；下方旧入口也不再调度。

## 历史恢复入口（原B006摘要，不作当前调度）

最新摘要：**全13模块清单创建及覆盖核对完成，976/976组、1356/1356文件，C14已勾；第二阶段继续，尚未完成。** 见[覆盖汇总](../source-audit/checklists/coverage-root.md)、[第二阶段复选框总表](../source-audit/checklists/index.md)和[执行规则](../source-audit/checklists/rules.md)。来源为前序独立核对子智能体完整核读13份coverage与root的结论，不是用户确认或本轮重新调查。13模块审查/验收未勾；revision/hash Unknown。
B001–B005累计5方法Reviewed，CompositionNotifier局部5/8、余3未审；M004/M005已有勾选及review，本轮新增审查0，全M01方法分母Unknown。I001仍NeedsEvidence 1、Confirmed0、模块验收待证。下一唯一 **M01-B006 / M01-F012-M006 `void CompositionNotifier::NotifyComposition(void)`** 复杂单方法，待另派，本轮不审。每个子智能体仅有限方法，串行交付；交付前实际勾已审方法项、按证据同步父门并回读，未展开PendingExpansion不可勾。GlobalStage3Locked：全阶段二完成后才可另行授权修复。本轮仅文档落盘回读，不子委派、不运行、不读取或修改源码；C02后继等旧计划不再调度。
第三阶段GlobalLocked，只有全部13模块第二阶段全局门达成后才可另派修复，禁止模块/批次提前修复；运行NotRun，不修改源码或artifacts，不执行或子委派。下方旧“首批B001–B003”仅历史，不再调度。

**FileInventoryReconciled / Stage1PlansReady / MethodInventoryIncomplete / NativeX86NotRun / NativeX64NotRun / OverallOpen**。

用户新路线优先：第一阶段按原始源码模块探索并写计划；第二阶段大量有限小批逐类逐方法只排查；第三阶段按独立问题另派修复。监督者只读文档，由唯一串行执行者探索源码，一个结束再分派下一位，禁止调用其他子智能体。

恢复顺序：[章程](../specifications/00-migration-charter.md) → [严格合同](current-comparison-contract.md) → [审查入口](../source-audit/README.md) → [工作流](../source-audit/workflow/review-rules.md) → [源基准](../source-audit/source-baseline.md) → [模块索引](../source-audit/module-index.md) → [当前唯一任务](next-code-task.md)。

原始根 `src/Microsoft.DotNet.Wpf/src/WpfGfx`，候选根 `WpfGfxShape/Code/WpfGfxShape`。[全根对账](../source-audit/inventory/root-reconciliation.md)以Parts 01–04完整递归逐路径核验及独立R/core/common/include直属范围闭包证明1356唯一物理文件/976模块限定组；全部13模块Stage1PlansReady，未分派路径0。M08=197/126，旧218无效；M12=122/122、M13=45/45。不是模块求和代替外层闭包。revision/dirty/hash Unknown，不称冻结快照、Reviewed/Equivalent/Passed；未运行，不借旧绿认证新源码。

下一唯一阶段二首批计划：**M01 CompositionNotifier 1–3方法**，沿用M01-B001–B003/M01-F012-M001–M003，复杂Init独立批。正式审查前补签名/定义/分支、头/实现/inline去重与候选证据；本轮只计划，不开始审、不建空review、不修复。全局类型/方法Unknown / MethodInventoryIncomplete，未审NotReviewed，映射缺证NeedsEvidence；26 known定义不是M01方法分母。修复仍第三阶段独立任务。所有新文档落盘回读，每页约150行内。

音频DSP路线暂停，原PCM政策 **DecisionBlocked / DeviceBlocked / AudioNonZeroOneDspNotImplemented** 保持历史事实，不解除、不重试设备、不再作为当前首任务。以下累计摘要全部为历史，不产生当前调度；旧矩阵和旧绿只属原证据范围。严格父零gfx、业务独立唯一gfx、同冻结合同、双架构Native门不变。

本轮仅结构探索与Docs写入回读：生产/测试源码修改0；构建/测试/发布/运行/终端/脚本/其他子智能体0；不整理artifacts。

## 历史恢复摘要：PCM 音调政策待决，未实施非1 DSP

**DecisionBlocked / AudioNonZeroOneDspNotImplemented / DeviceBlocked / OverallOpen**。

[PCM 首切片 decision-blocker](../history/completed-work/audio-rate-pcm-first-slice.md)已核实际 decoder/owner/output、WMP源码和Windows Resampler/MFT/SAR公开语义。Resampler可转换采样率但不提供WMP保音调依据；SAR是需端点的完整sink，不是离线PCM processor。原版对目标PCM的非1音调模式不可由官方通用说明推定，当前环境历史端点0/0x80070490不重试。

本轮不写未使用processor，不改生产/测试，不放开非0/1；只交付具体政策阻碍。唯一待决策：是否批准报告所列PCM16/8000Hz/单及双声道×0.5及2的内部变调兼容例外（公开门仍关闭），否则先在真实端点环境取得原版/repeat声学证据。0.5/2不是支持区间。完整related222、COM45、Native及MFT执行本轮均NotRun，无新TRX/exit；历史绿仅属原树。build/test/publish/sandbox/终端/脚本/委派均0，未改输出配置或整理artifacts。

## 历史恢复摘要：消费时钟最终新树 Native 已通过

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

[最终Native报告及证据链接](../history/completed-work/audio-consumption-clock-final-native-validation.md)：双架构Related各222/222 exit0、COM filtered各45/45监督OSexit0、Native comparison/audit均passed=true、firstDiff=-1、totalDiff=0，身份Amd64/I386且所有gate真。Native为新树前序实际执行，不是仅发布或旧绿移绑。事实来源为前序执行/独立核读子智能体及本轮其余7份完整process收据，非用户确认；7份均exit0、无超时、reaped/drained=true，结合前序x64三业务核读闭合十份。

六媒体原件仅头尾及必要操作/生命周期人工核读，非长行全文逐字；完整逐字段audit负责。opened=false/effectiveRate=Unknown/dspValidated=false，preflight不证明消费clock或DSP设备。历史DeviceBlocked端点0/0x80070490承接不重试，非0/1DSP仍未实现、OverallOpen。Native不再是待跑任务；下一方向为另行授权真实音频Rate/DSP。本轮仅只读收据及8文档编辑回读，无运行、源码调查、子委派、终端脚本。下方全部旧当前、NotRun及失败保留历史归属。

## 历史：消费时钟新树 related / COM 已通过，Native 为当时下一任务

依据[新树 related / COM 验证记录](../history/completed-work/audio-consumption-clock-related-com-validation.md)及前序执行与核读子智能体报告（不是用户确认；本轮未重新核读原件）：related x64/x86 各222/222，完整 Counters 其余0，process-exit0，PID分别9472/2624；COM filtered 各45/45，完整 Counters 其余0，supervision OSexit0、TimedOut=false、Cancelled=false、OutputCollected=true、OutputDrainTimedOut=false、OutputDrainCancellationTimedOut=false、SupervisorError=null。

证据根为 `WpfGfxShape/artifacts/audio-consumption-clock-final/readback/`：`related-{x64,x86}/TestResults/{related.trx,process-exit.json}`、`com-{x64,x86}/TestResults/supervision.json`，COM 内嵌 `TestResults/child.trx`；可点击链接见报告。222为原194精确 related filter 加 timeline28，不和96或28再次相加。

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / FinalTreeNativeNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。下一任务仅为新树 Native 双架构最终验证，本轮不执行。设备历史Blocked、DSP未实现不变；下文全部旧状态保留历史归属，不移绑旧Native绿。本轮仅文档编辑回读，无运行、源码调查、委派、终端或脚本。

## 历史：消费时钟双架构测试原件已核（由置顶新树记录覆盖）

[消费时钟核证报告](../history/completed-work/audio-rate-consumption-clock-first-slice.md)：本轮亲读 `artifacts/audio-consumption-clock-verified/readback/{targeted,related}-{x64,x86}/TestResults/` 四份 TRX 的完整 Counters 与四份 process-exit.json。定向 x64 28/28、PID6812、exit0；x86 28/28、PID6324、exit0；相关 x64 96/96、PID12076、exit0；x86 96/96、PID12844、exit0。各份 total=executed=passed=对应28或96；failed/error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending 全0；runtime 均 .NET 10.0.13。

相关96包含定向28，覆盖 timeline / position / owner / Balance 四类，不是历史70/52/194集合。此前28/52缺原件记录保留为历史，来源为前序子智能体输出，不是用户确认；不据新路径反向认证旧缺失目录。

**CountersAndProcessExitVerified / FinalTreeNativeNotRun / FinalTreeComNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。Native/COM 最终未验证，设备历史端点0/0x80070490 Blocked，不重试；非0/1 DSP 未实现。仅八原件读取及四文档编辑回读，无源码调查/修改、执行、终端脚本或委派。

## 历史：消费时钟修复交接时原件核证未闭环（由上文覆盖）

[消费分段时钟最终事实与证据缺口](../history/completed-work/audio-rate-consumption-clock-first-slice.md)：按交接，AudioConsumptionTimeline 已加消费高水位及 UInt128/内置 BigInteger 防换算溢出，正式边界 tests 已补。输出交接为定向 x64/x86 各28/28、相关各52/52（不是70或194）。本轮定向检查 `artifacts/audio-consumption-fix/` 四个 final 目录实际存在，但未找到真正 TRX、TestResults 或 process-exit 收据；完整 Counters 未核，PID/exit Unknown，不能宣称 exit0 或测试原件认证通过。

**CountersAndProcessExitUnverified / FinalTreeNativeNotRun / FinalTreeComNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。Native 最终需在新树另行重跑；COM 新树未跑；设备沿用历史端点0/0x80070490 Blocked，不重试；非0/1 DSP 未实现。下方194/COM45/Native绿及失败仅属各自历史树，不移绑。仅四文档编辑回读，生产/测试0改，build/test/publish/sandbox/终端/脚本/子委派均0。

## 以下为前序摘要与历史记录（不认证本次消费时钟新树）

## 最新权威摘要（覆盖下方历史状态）

**RelatedBothArch194Passed / ComBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

依据监督者转交的前序记录（Related/COM 最终统计来自前序执行子智能体的 TRX/收据核读，Native 结果来自前序独立审计子智能体）：[最终 Native 报告与读取边界](../history/completed-work/rate-target-final-native-validation.md)。Related 双架构194/194 exit0、COM双架构45/45监督OS exit0；最终 Native 双架构 comparison/audit passed=true、firstDiff=-1、totalDiff=0，全部门及十份退出/回收/排空通过。opened=false、effectiveRate=Unknown、dspValidated=false，不认证实际音频非0/1 DSP或设备。下一任务是真实音频Rate实现，不把preflight当DSP。下方旧未完成状态和失败仅作历史，保留不删；本次仅文档落档，非重新核证，终端/脚本0。

# 唯一当前恢复入口

## 最新：最终 related / COM 双架构原件已核

[核读报告](../history/completed-work/rate-target-related-and-com-final-validation.md)覆盖下方旧当前状态：related x64/x86 各194/194，完整 Counters 其余全0，process-exit 分别 PID11272/PID980、exit0；COM filtered 各45/45，完整 Counters 其余全0，监督子 PID5964/PID10436、OS exit0，无 timeout/cancel/kill，输出已收集且两项 drain timeout 均 false。证据分别为工作区 `artifacts/rate-target/final-related-{x64,x86}/TestResults/` 和 `current-final-com-{x64,x86}/TestResults/`；COM TRX 位于其下 `TestResults/child.trx`。不是 COM full，也不是旧81/190集合重跑。

真实 Ready 两侧均0x80070490、活动端点0、提交帧0；测试按真实 Ready 精确保留初始化失败，不能把单声道 E_NOTIMPL 执行错误冒充初始化失败。DeviceBlocked、audio非0/1 DSP未实现、OverallOpen 保留。历史失败及缺失不可删除，旧Native绿不得移绑。

最终 Native **Unvalidated**：按用户交接，x64 `current-final-native-x64/Results` 已有结果但本次未核；x86已AOT发布而harness未执行，此为交接而非亲读。下一仅Native。本次源码/构建/测试执行/发布/沙箱/终端/脚本/子委派均0，仅原件核读与文档更新；下方旧段仅作历史。

## 串行追加：原生 Rate 两合同已裁定（覆盖下方过时树状态）

[两合同报告](../history/completed-work/rate-target-native-contract-resolution.md)：direct无源负Rate及可复用Close后Rate均为上游允许的目标接纳，修正两项旧测试expected为唯一S_OK，生产源码零改；新增Close后负数/NaN/±Infinity新代次四行正式回归。先两项单跑各1/1，再双架构同一定向集合各38/38、Counters其余全0、process-exit0（x64 pid6076、x86 pid12844），证据 `artifacts/rate-target/native-contract-{x64,x86}-targeted/TestResults/{contracts.trx,process-exit.json}` 已亲读。

前序生产修复必须保留：ObserveOpenAsync只等待延迟Pause有限控制，不等待正Rate整个播放；此前文档尚未同步。本任务前最新完整 `serial-{x64,x86}-related-fixed` 各181/190、失败9、exit2，Counters/退出已核；本任务仅解决其中两合同，另七项不处理。未重跑190，不宣称183/190。下文“B related NotRun/等待所有延迟Rate”已过时。COM前序状态不变，FinalTreeNativeNotRun / DeviceBlocked / OverallOpen继续；旧Native绿不得移绑。不整理artifacts、不改输出配置。

## 最终审计：唯一当前状态

**RateTargetUnvalidated / RelatedBothArchFailed / FinalTreeNativeNotRun / DeviceBlocked / OverallOpen**。

本轮仅阅读与七份文档编辑/回读；生产/测试源码0改，构建/测试/发布/沙箱0，终端/脚本/其他子智能体0。最新完整收据及全部失败见[权威审计报告](../history/completed-work/rate-target-independent-closeout.md#最终审计交付当前权威状态覆盖下方所有旧当前本轮)。

A树（结果目录修正后、Open边界最新修改前）：`artifacts/rate-target/repair-x64-related/TestResults/related.trx` 180通过/10失败/190，pid12476 exit2；x86对应`repair-x86-related`为179通过/11失败/190，pid2208 exit2，额外reopen Position 0→55。完整Counters其余全0，退出收据均同目录`process-exit.json`，runtime10.0.13。

B树（最终生产树）Open完成边界现等待自身提交的延迟Rate控制完成，未改Paused断言、未补偿等待。`repair-x64-reopen/TestResults/reopen.trx`局部12/12、其余Counters全0，pid3672 exit0；只有x64局部证据。B双架构related/COM/Native全部NotRun，旧Native绿不得移绑。Rate目标模型及Open边界仍未完成独立审查，不认证发布或完全替换。

Balance百分量化已完成；独立历史`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`各44/44、97/97（含44）、四exit0仅属于Balance当时树，不被Rate修改冒认证。DeviceBlocked不重试，非零设备输出及audio非0/1 DSP仍未完成。

下一按[下一任务](next-code-task.md)单失败定位/修复，再在同一最终树双架构related→COM→Native严格验证及全文审查。未知根因标Unknown，不改expected。先前filter扩大81→190及相对TRX目录错误已记录，目录已修、旧缺失/失败不删除；完整历史以报告保留。以下全部旧“当前/本轮/下一”为历史，不能覆盖本节。

## 以下为历史失效记录（不认证最终树）

## 当前：Rate-target独立有限验证（未完成闭环）

**RateTargetImplemented / TargetedBothArchPassed / NativePreflightBothArchPassedByRecordedGates / ComRelatedBothArchPassed / ManagedRelatedBothArchFailed / IndependentReviewIncomplete / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

以[Rate-target独立报告](../history/completed-work/rate-target-independent-closeout.md)为当前事实源，下方preflight及下一生产任务均为历史。定向x64/x86各13/13、完整Counters其余0、process-exit0；正式COM各45/45、完整Counters其余0、监督exit0（x64复用final-com-x64-valid，x86新增independent-com-x86）。Native final-native-{x64,x86}/Results记录passed=true、各gate真、firstDiff=-1，六业务及父/audit十份退出均0，无超时且回收排空；六业务原件全文独立核读尚未完成，不能冒称完整独立认证。

本轮扩大related两架构各190执行180通过10失败，进程记录exitCode2；TRX被相对路径写到沙箱任务外，精简回传缺完整Counters，原81精确集合最终重跑仍NotRun。旧69/81、两次NETSDK1152及首次COM参数错误保留。暂停切源断言虽有持久目标依据，本轮实际Opened仍失败，不得追绿；失败态视频有限目标接纳有上游WmpPlayer/UpdateState依据但非实际率支持。

本轮生产/测试源码0改，publish3成功/sandbox3，仅已编译exe及显式TestResults回传，无终端脚本/委派/清理整理移动artifacts/输出配置变更。下一只完成报告列出的related根因、正式Counters与六原件核读缺口；不扩展DSP，不重试DeviceBlocked。若修改生产，重新发布双架构Native/harness再strict，不能移绑既有绿。

## 以下为历史轮次

## 当前：Rate preflight独立串行闭环

**RatePreflightImplemented / ManagedBothArchPassed / NativePreflightBothArchFailed / OracleStable / BalanceQuantizationImplemented / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

- 已审阅前位五份harness/正式测试修改，生产源码未改。同冻结程序/private10.0.13/输入配置/调用序列，各架构original→repeat→candidate；角色仅DLL与证据目录，无候选补偿/分流/fallback。双audit确认六业务各唯一gfx、父observer前后零gfx，模块为采样证据。
- managed两份TRX完整Counters各34/34，其余全0；失败搜索无Failed/ErrorInfo，supervision OS退出均0，无超时/排空错误。证据`artifacts/audio-rate-preflight/managed-{x64,x86}-final/TestResults/`，TRX在`TestResults/child.trx`。
- Native双架构严格Failed，oracleStable/metadataGate/moduleGate/parentGate=true；六业务exit0，各父/audit1/1，十份进程收据无超时、已回收排空。证据`artifacts/audio-rate-preflight/native-x64/Results/`及`native-x86-final/Results/`。
- 第一真实差异为sequence45/episode8 Set(+Infinity)：官方/repeat成功，候选NotImplementedException/80004001；公开缓存三侧均+Infinity。根因为候选BeginPlay状态判断前拒非有限值，与上游目标排队/应用错误分层不同；不是缓存回滚bug。后续NaN及paused NaN→Play三侧一致、Close回1，未发现第二真实差异。未全局放开非有限执行或只为绿特判返回0。
- 每业务11player/60操作、事件空，opened=false/effectiveRate=Unknown/dspValidated=false；不得称audioDSP或Opened设备成功。Balance已百分量化；DeviceBlocked端点0/80070490承接不重试，非零连续Balance及audio非0/1 Rate仍开放，旧AVI/硬输出/full/AV红保留。
- 本轮生产/测试源码0改、文档7份、追加build/publish/test/sandbox0、终端脚本委派0。前位build1成功/publish10（9成功1失败）/专用test1失败/sandbox7（Native3 managed4）；首次x86架构门拒绝及managed缺aot.sha256失败不遮掩，详见报告。

恢复顺序：本页→[严格合同](current-comparison-contract.md)→[矩阵](current-validation-matrix.md)→[下一任务](next-code-task.md)→[媒体review](../specifications/media-compatibility-review.md)→[Rate合同](../specifications/audio-rate-contract-and-first-slice.md)。唯一下一最小生产任务为闭态无owner Rate目标接纳与错误分层，先核Close/Open代次再最小实现，新树双架构验；本轮未执行。完整身份、退出、首差异原件位置、历史失败及证据边界见[独立闭环](../history/completed-work/audio-rate-preflight-independent-closeout.md)。

## 历史：Balance独立闭环（下方本次/下一不再表示当前调度）

**BalanceQuantizationImplemented / ManagedBothArchPassed / NativeFailed（非Balance验收） / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

## 当前独立复核与交付
- 已独立读取生产、测试及上游源码：BalanceGains唯一执行`(int)(value*100+0.5)/100.0`；有效[-1,1]内与Windows C++ long向零截断一致。初始及后续ApplyBalance共用一次量化，缓存/命令保留原始double。mono原始非0在量化前拒绝，>2仍拒绝；未发现确定需追加修复的bug，本次生产/测试源码0改。
- -1量化为-99，当前线性gain为(1,0.01)，不能再把端点描述成精确满左；量化映射匹配不认证WMP连续曲线或声学等价。
- 四份最终TRX及process-exit.json均亲读：x64/x86定向各44/44，相关各97/97（含44，不相加），failed/error/timeout/notExecuted均0，四exitCode均0、runtime10.0.13。证据根`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`，定向`balance-quantized-targeted.trx`、相关`balance-quantized-related.trx`。
- 本次补发布并执行最终x86相关97/97，收据PID5696/exit0；其余三轮复用前序最终结果，不多跑。新增10参数调用真实ApplyBalance和固定失败ABI记录器，但后续仅COM预开缓存→ApplyBalance，不是成功owner队列/设备覆盖。初始owner属性传递有测，成功RenderCore初始设备路由只有源码证据。
- Native双架构均严格Failed：`artifacts/balance-quantized/native-{x64,x86}/Results/`；原版/repeat FileNotFoundException80070002(inner C00D0FEA)，候选COMException80070490。业务exit0/0/0，父/audit1/1，无超时且回收排空。case不含Balance，不能作非零Balance验收，不再Pending、不追绿。
- 设备双架构`device-{x64,x86}/TestResults/`各1执行0过1败；GetDefaultAudioEndpoint80070490、ActiveRenderEndpointCount0、SubmittedFrames0；TRX的MTP退出指示2不冒充OS收据，OS exit Unknown。无端点不重试，真实非零/连续Balance、Volume0恢复、Seek/切源/Close成功输出均NotRun。
- 本次publish1成功（含编译，既有warning保留）/sandbox1；独立build/dotnet-test/Native重跑/设备重跑/终端脚本/委派均0。显式outputRelativePath=TestResults，实际只指向结果目录；不清理/移动artifacts、不改输出配置。历史回传过大根因Unknown，不凭父目录名推断污染。

完整计数、收据、覆盖边界及Rate来源见[完成报告](../history/completed-work/balance-quantization-independent-closeout.md)。恢复顺序：本页→[严格合同](current-comparison-contract.md)→[矩阵](current-validation-matrix.md)→[下一任务](next-code-task.md)→[媒体review](../specifications/media-compatibility-review.md)。下一主目标为[Rate共同前置合同场景](../specifications/audio-rate-contract-and-first-slice.md)：本轮已查实默认值、负数夹零、缓存、Close及错误分层，生产/测试源码0改、执行0；首个无设备三侧slice无需用户决定，不实施DSP。保音调/格式/支持范围先采官方oracle，不能让用户重选已查实兼容事实。旧AVI/硬输出/full/AV红继续保留。

## 历史：量化前输出slice及前次复核（以下状态/计数不认证当前树）
**BalanceOutputImplementedPartial / ManagedBothArchPassed / NativeBothPending / DeviceBlocked / AudioRatePartial / OverallOpen**。

已实施原 MTA 真实 Balance 小 slice，不再把缺绑定当无限阻塞。生产改动仅 IndependentAudioPlaybackOwner、WasapiSharedOutput、IndependentMediaIdentity；无新项目/NuGet/Tools/生产测试钩子/模拟 sink，未动 AV、Rate DSP、Seek 时基、defaultasync 或 role。

## 实际合同
- 本机 SDK 10.0.26100.0 Audioclient.h:2187–2286、Audioclient.idl:1394–1476 已核：IID 93014887-242D-4068-8A15-CF5E93B90FE3，IUnknown 继承；槽3 GetChannelCount、4 SetChannelVolume、5 GetChannelVolume、6 SetAllVolumes、7 GetAllVolumes；STDMETHODCALLTYPE 为 __stdcall。当前选择一次 SetAllVolumes，不做易部分成功的逐声道组合。
- 原 MTA GetService 获取 stream volume，校验通道数等于客户端格式，Ready 前真正应用 InitialBalance；后续 Balance 命令原生调用返回后才完成 TCS。初始化失败/Close 沿原队列收束；原 MTA finally 释放 streamVolume 后释放 client/CoUninitialize。
- stereo 明确线性衰减：left=1-max(0,b)，right=1+min(0,b)，各夹[0,1]；-1满左、0中性、+1满右。这是当前实现合同，不宣称 WMP 精确曲线等价。mono 仅0中性（实际 SetAllVolumes(1,[1])），非0 E_NOTIMPL；>2通道仍拒。
- Volume 仍由 ISimpleAudioVolume.SetMasterVolume 设置，和 channel gain 自然相乘；未改 endpoint 全局音量。identity 将缓存初值传给 owner，后续公开 COM 为异步接纳，失败由既有 Failed 事件报告；已完成失败命令返回原 HRESULT，不改目标。完成观察增加 source generation 检查，保留既有 control generation 检查，不用旧完成回写缓存。
- 明确兼容差异：上游 WmpPlayer.cpp:408,426 实际提交 long(value*100+0.5)，-1→-99、-0.5→-49；当前 identity→owner→BalanceGains 直接使用未量化 double，生产没有应用该百分量化。现测试只证算术，不能写成映射兼容；不在曲线未知时发明新 mapping。WMP 官方 Settings.balance/IWMPSettings.balance 页已取得，中性/左右描述存在，但抓取文本丢失负号（两端均呈100）；无精确连续曲线或mono证明，严格差分保未知/Partial。

## 本轮验证
正常 managed publish2 成功，编译正式生产依赖；net10.0/private10.0.13、现有 SandboxTestEntryPoint 和正确 StartupObject。串行 x64定向→x86定向→x64相关→x86相关，sandbox4均exit0。
- 定向 `FullyQualifiedName~IndependentAudioBalanceBoundaryTests`：两arch各34 executed/passed，failed/error/notExecuted0。
- 相关 filter：`FullyQualifiedName~IndependentAudioBalanceBoundaryTests|FullyQualifiedName~IndependentAudioPlaybackOwnerTests|FullyQualifiedName~IndependentAudioPositionTests|FullyQualifiedName~WhenPublicAudioSeek|FullyQualifiedName~IndependentMediaControlsTests|FullyQualifiedName~IndependentMediaControlGenerationTests|FullyQualifiedName~IndependentMediaCloseQueryTests|FullyQualifiedName~IndependentMediaNullPresenceTests`：两arch各87 executed/passed，failed/error/notExecuted0，包含定向34，不相加。
- 保留范围/Rate/布局拒绝、原点/Seek/null/Close等回归；更新真实失败owner的Balance返回原80070003，补stereo中性/极值/中间值、上游百分量化、Volume乘积算术，以及初始化失败/退出/Close的Balance命令收束。算术不证硬件，失败owner路由不证成功输出。
- 四TRX Counters及失败结果搜索已亲读：`artifacts/audio-balance-output/readback-only-{x64,x86}-{targeted,related}/TestResults/balance-{targeted,related}.trx`。

## 独立复核（本次执行0）
源码核对 WasapiSharedOutput:58–63,134–167,181–188,201–205,326–337：IID/Stdcall/槽3与6正确；格式只许1/2声道，匹配GetChannelCount后栈上2个float足够，mono只传第1个。mono非0在申请streamVolume后返回E_NOTIMPL，但必经finally释放，不构成已证泄漏。owner Run:173–208在正常HRESULT/已捕获异常路径终结Ready、Metadata及排队命令；不把此结论推广为任意进程/清理异常保证。
Seek只Stop/Reset，不重建client或服务，Balance/Volume引用保留；Reset后真实增益保持和再次设置仍待设备验证。FIFO处理RapidBalance；identity:455–476,961–978的完成观察不回写目标，Close/source generation/owner隔离旧观察，COM S_OK只证接纳；已完成负HRESULT不改缓存，异步失败可以保留已接纳目标并报Failed，不等于已应用。成功RapidBalance/切源/Seek组合无设备覆盖，不能借通用代次测试宣称通过。
未找到确定需修的Balance生命周期bug，生产/测试0改；四既有TRX完整Counters定向亲读：各34/34、87/87，无failed/error/notExecuted，87含34；核到StereoBalance、UpstreamPercent及EveryAdmittedCommand关键用例。本次build/test/publish/sandbox/Native/脚本/委派均0。

## 导出与未完成
此前记录显式 outputRelativePath=TestResults、全新 localOutputDirectory；但本次无原始工具回传记录，回传过大根因 Unknown，不能据父目录有 Package 推断传输了发布目录或限定导出失败。工具参数将 outputRelativePath 定义为远端任务内待拉取相对路径，localOutputDirectory 仅为本地保存目录；须结合实际返回路径核验，不能混同两者。下一次每个 sandbox 只选精准结果文件或纯 Results；本次未执行、不建传输工程、不盘点或清理 artifacts。
账：publish2/sandbox4/独立build0/dotnet-test0/Native0/retry0/终端脚本0/委派0。没有执行真实设备 SetAllVolumes，不认证 device；历史端点0保DeviceBlocked。生产已变，新x86/x64 NativeBothPending，旧audioSeek双Native红不移绑；旧AVI缺件/硬输出红单列NotRun，未skip隐藏。整体Open，下一见[next](next-code-task.md)，事实及边界见[review](../specifications/media-compatibility-review.md)。
