# 当前任务导航：以M01唯一动态索引及阶段二计划为准

只从[M01 唯一动态索引](../source-audit/reviews/m01-av/index.md)和[阶段二覆盖对账计划](../source-audit/plans/m01-av/stage2-reconciliation.md)领取任务。[R04/C01–C07 有限批级汇总](../source-audit/reviews/m01-av/stage2-reconciliation-r04.md)已交付并全文回读，不再领取。[Q05 组级文档对账报告](../source-audit/reviews/m02-composition/M02-Q05-static-evidence-reconciliation.md)可回查；当前交付、唯一续接及正式待证均见[权威动态索引](../source-audit/reviews/m01-av/index.md#stage2-evidence-blocker)，本页不复制进度或续接范围。M01 局部待证保留，不作其他有限任务的全局前置。本页不另造队列；正式父门不动，E012/支持闭包和 Balance/Rate 不开放，四格 NotRun，Stage3GlobalLocked。下方旧入口均为历史，不执行。

## 历史：B006 NotifyComposition复杂单方法（非当前待办）

最新摘要：**全13模块清单创建及覆盖核对完成，976/976组、1356/1356文件，C14已勾；第二阶段继续，尚未完成。** 当前权威：[覆盖汇总](../source-audit/checklists/coverage-root.md)、[第二阶段复选框总表](../source-audit/checklists/index.md)及[规则](../source-audit/checklists/rules.md)。来源为前序独立核对子智能体完整核读13份coverage与root的结论，不是用户确认或本轮重新调查。13模块审查/验收未勾，B001–B005累计5方法Reviewed，CompositionNotifier局部5/8、余3未审；全M01方法分母Unknown / MethodInventoryIncomplete，本轮新增审查0；revision/hash Unknown。下一唯一 **M01-B006 NotifyComposition复杂单方法**。每个子智能体仅有限方法，串行交付；交付前勾已审方法项、按证据同步父门并回读。GlobalStage3Locked：全阶段二完成后才可另行授权修复。本轮仅文档落盘回读，不子委派、不运行、不读取或修改源码；C02后继等旧计划不再调度。
B001–B005已根据既有review确认静态Reviewed并勾5个方法框，M004/M005原已勾；I001仍NeedsEvidence 1、Confirmed0，不再领取这5个方法作首批。下一审查唯一优先 **M01-B006 / M01-F012-M006 `void CompositionNotifier::NotifyComposition(void)`**，复杂单方法待另派，见[签名复选框](../source-audit/checklists/m01-av/methods-d01.md)。本轮仅文档收尾，无新增审查或修复。
全部第二阶段13模块达全局门前第三阶段GlobalLocked，禁止模块/批次提前修复。每批结束实际勾已审方法、同步父条件并回读；PendingExpansion及未排查待证不勾。方法Reviewed与模块验收NeedsEvidence正交，x86/x64/托管NotRun。禁止子委派、终端、脚本、执行/构建/测试/发布、生产测试源码及artifacts整理。

## 历史：首批1–3方法计划（已由上述B006入口接续，不执行）

权威路线为[源码审查入口](../source-audit/README.md)。当前 **FileInventoryReconciled / Stage1PlansReady / MethodInventoryIncomplete**；[全根对账](../source-audit/inventory/root-reconciliation.md)已组合Parts 01–04完整递归路径核验与独立根范围闭包，1356唯一物理文件/976模块限定组；M08以197/126为准，旧218无效。不是仅将13模块相加。

唯一后继范围：原始`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`中CompositionNotifier，首批限1–3方法。沿用[既有批次](../source-audit/plans/m01-av/batches-001.md)M01-B001–B003及M01-F012-M001–M003；可先单方法，复杂Init保持独立批，不因“1–3”合并复杂方法或扩到整类。

正式审查前先核该批完整签名/定义定位、头/实现/inline去重、宏/模板/条件分支及候选映射/调用链证据；未证NeedsEvidence，未映射Unmapped，未审NotReviewed。26已知定义不是M01方法总分母；全局类型/方法Unknown，保持MethodInventoryIncomplete。使用既有ID，不提前生成空review或问题单。

本次只登记后继计划，**尚未开始任何方法审查**；不授予并发、其他模块审查或修复范围。后续唯一串行执行，不子委派；修复仍第三阶段独立问题任务。revision/dirty/hash Unknown，不称冻结快照；x86/x64=NotRun、OverallOpen。新改文档全部落盘回读。

禁止生产/测试源码修改、构建/测试/发布/运行、终端/脚本、artifacts整理。音频DSP路线暂停，历史DecisionBlocked / DeviceBlocked / AudioNonZeroOneDspNotImplemented保留；以下旧下一任务全部历史，不执行。Reviewed不等于Equivalent/Passed，不移绑历史绿，严格对照合同不变。

## 历史下一任务：解除 PCM 输出政策阻碍后实施一个闭环

依据[PCM 首切片 decision-blocker](../history/completed-work/audio-rate-pcm-first-slice.md)，本轮已完成实际输出链与系统公开DSP调查，非1DSP仍未实施。不要再重复无Open preflight替代DSP进展。

先取得报告唯一问题的决定：是否批准固定PCM16/8000Hz/单及双声道×探测0.5及2的内部变调兼容例外、默认1逐字节旁路且公开非1仍Unsupported；若不批准，则在真实端点环境先取得原版/repeat音调证据。不得把Resampler格式转换称为保音调，也不得把探测点扩为通用范围。

政策解除后先正式失败测试，再生产reader→processor→WASAPI最小闭环；覆盖分块/帧数/排空、通道独立、1倍字节一致、动态边界、取消/SeekReset、真实消费映射、Pause与旧命令隔离，单项过后双架构定向及相关回归。相关222、COM45、Native本轮均NotRun，无新TRX或exit；设备历史Blocked不重试。**DecisionBlocked / AudioNonZeroOneDspNotImplemented / DeviceBlocked / OverallOpen**。本轮无生产/测试变更及任何执行、委派、终端脚本。

## 历史下一方向：真实音频 Rate / DSP（另行授权，本轮不执行）

最终新树Native已实际运行并验证通过，不再列为待跑。[最终Native报告](../history/completed-work/audio-consumption-clock-final-native-validation.md)记录双架构Related各222/222 exit0、COM filtered各45/45监督OSexit0、Native comparison/audit passed=true、firstDiff=-1、totalDiff=0，身份Amd64/I386且全部gate真。

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。测试来源为前序执行/独立核读子智能体，非用户确认；本轮补核7份完整process均exit0、无超时、reaped/drained=true，六媒体原件头尾及必要操作/生命周期已读，非长行全文逐字，完整逐字段audit负责。

前置无Open不证明消费clock或DSP设备，opened=false/effectiveRate=Unknown/dspValidated=false；非0/1DSP未实现，设备沿历史端点0/0x80070490 Blocked不重试。不得将preflight当实际改速/保音调认证。本轮任务止于只读收据及8文档落地回读，运行/源码调查/子委派/终端脚本0。下方旧下一任务、未跑与失败均保留历史，不再作为当前待办。

## 历史下一任务：消费时钟新树 Native 双架构最终验证

依据[新树 related / COM 验证记录](../history/completed-work/audio-consumption-clock-related-com-validation.md)，事实来自前序执行与核读子智能体报告，不是用户确认，本轮不重新核原件：related x64/x86 各222/222、完整 Counters 其余0、process-exit0，PID9472/2624；COM filtered 各45/45、完整 Counters 其余0，supervision OSexit0、TimedOut=false、Cancelled=false、OutputCollected=true、OutputDrainTimedOut=false、OutputDrainCancellationTimedOut=false、SupervisorError=null。

证据根 `WpfGfxShape/artifacts/audio-consumption-clock-final/readback/` 下为 `related-{x64,x86}/TestResults/{related.trx,process-exit.json}` 及 `com-{x64,x86}/TestResults/supervision.json`，COM TRX 内嵌于 `TestResults/child.trx`；链接见报告。222=原194精确 related filter + timeline28，不与96或28叠加。

**下一仅做新树 Native 双架构最终验证；当前 Native NotRun，本轮不执行。** 设备仍为历史Blocked，非0/1 DSP未实现，OverallOpen。不得借旧Native绿认证新树；下文旧下一任务及旧统计保留历史、不移绑。本轮仅文档编辑回读，无运行、源码调查、委派、终端或脚本。

## 历史下一任务：消费时钟原件已核，其余门保持开放（由置顶覆盖）

[消费时钟核证报告](../history/completed-work/audio-rate-consumption-clock-first-slice.md)：本轮已亲读 `artifacts/audio-consumption-clock-verified/readback/{targeted,related}-{x64,x86}/TestResults/` 四份 TRX 的完整 Counters 和四份 process-exit.json。定向 x64 28/28、PID6812、exit0；x86 28/28、PID6324、exit0；相关 x64 96/96、PID12076、exit0；x86 96/96、PID12844、exit0。各 total=executed=passed=28或96，failed/error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending 均0；runtime 均 .NET 10.0.13。

相关96包含定向28，覆盖 timeline / position / owner / Balance 四类，非历史70/52/194，不再把本次完整 Counters/退出原件列为待补。此前28/52缺失仅保留历史，来源为前序子智能体输出，不是用户确认；旧目录不被新证据反向认证。

下一仅在另行授权后处理新树 Native/COM 最终验证及真实音频 Rate 后续工作；本轮不执行。**FinalTreeNativeNotRun / FinalTreeComNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen** 保持。设备沿用端点0/0x80070490 Blocked，不重试；不将消费账本当非0/1 DSP或保音调认证，不移绑旧绿。本轮仅八原件读取、四文档编辑回读，无源码调查/修改、执行、终端脚本或委派。

## 历史下一任务：前次消费时钟证据缺口（由上文覆盖，本轮不执行）

[消费分段时钟最终事实与证据缺口](../history/completed-work/audio-rate-consumption-clock-first-slice.md)：按交接，高水位、UInt128/内置 BigInteger 防溢出及正式边界 tests 已完成；已运行输出交接为两架构定向各28/28、相关各52/52，不是70或194。本轮在 `artifacts/audio-consumption-fix/` 内未找到真正 TRX、TestResults 或 process-exit 收据；完整 Counters 未核、PID/exit Unknown，不将输出计数写成原件认证通过。

后续仅另行授权后补核对应 final 目录的完整 Counters/退出原件；新树最终 Native 需重跑，COM 新树未跑。不得借旧194、COM45或Native preflight绿认证新树。DeviceBlocked 继续沿用历史端点0/0x80070490，不重试；audio非0/1 DSP未实现，OverallOpen。本轮仅四文档编辑回读，生产/测试0改，build/test/publish/sandbox/终端/脚本/子委派均0；不执行、不扩修复。下方旧下一任务均保留历史归属。

## 以下为前序摘要与历史任务

## 最新权威摘要与唯一下一任务

**RelatedBothArch194Passed / ComBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

依据监督者转交的前序记录（Related/COM 最终统计来自前序执行子智能体的 TRX/收据核读，Native 结果来自前序独立审计子智能体）：[最终 Native 报告与读取边界](../history/completed-work/rate-target-final-native-validation.md)。Related双架构194/194 exit0、COM双架构45/45监督OS exit0；最终 Native 双架构 comparison/audit 与各门通过，firstDiff=-1、totalDiff=0，十份退出全0且无timeout、回收排空通过。

**下一任务：真实音频 Rate 实现**，不是再将旧 Native 未运行状态作为当前任务。opened=false、effectiveRate=Unknown、dspValidated=false，不把preflight当DSP，不认证实际音频非0/1 DSP或设备。下方所有旧下一任务、未完成状态及失败仅作历史，保留不删；本次只做文档落档，未重新核证，终端/脚本0。

# 下一项：完成Rate-target既定验证缺口，不扩大功能

## 最新唯一下一任务：Native 最终证据与双架构门

[related / COM 核读报告](../history/completed-work/rate-target-related-and-com-final-validation.md)：最新related两架构各194/194、完整Counters其余0、process-exit0（x64 PID11272、x86 PID980）；COM filtered两架构各45/45、完整Counters其余0、监督子PID5964/PID10436、OS exit0，无超时且输出排空正常。已核原件，不以交接计数推断；不是COM full或旧81/190集合重跑。

下一只做Native：按用户交接，先核工作区 `artifacts/rate-target/current-final-native-x64/Results` 既有结果；x86已AOT发布但harness未执行，再于下一任务完成其harness及核读。上述Native状态本次未亲读或执行，不将已发布当已通过；FinalTreeNativeUnvalidated / DeviceBlocked / OverallOpen。核齐严格gates、六业务原件、模块/父门、firstDiff、全部退出/timeout/drain，冻结runtime/input/config/序列，不用旧绿移绑、fallback或候选补偿。

真实Ready失败应精确保留0x80070490，不无条件期待单声道执行E_NOTIMPL；设备成功输出仍Blocked，audio非0/1 DSP未实现。历史失败/缺失均保留，不继续处理旧红或扩范围。此次仅核读和文档，生产/测试源码及构建/测试执行/发布/沙箱/终端/脚本/子委派均0。下方所有旧下一任务与旧当前状态仅作历史。

## 串行追加：两项原生合同已解决，余项另行串行分派

[合同裁定与最终证据](../history/completed-work/rate-target-native-contract-resolution.md)：无源direct负Rate、Close完成后新Rate的旧断言已按WmpPlayer/UpdateState修正；不是播放率能力放宽。新增Close后负数/NaN/±Infinity新代次回归。两项先分别1/1，最终x64/x86定向各38/38、完整Counters其余0、退出0，原件已亲读。生产零改；前序ObserveOpenAsync只等延迟Pause有限控制、不等正Rate全程的生产修复已补记。

最新完整190仍为前序 `serial-{x64,x86}-related-fixed` 两架构181通过/9失败、exit2；本任务解决其中两项，不冒称最终183/190，另外七项未重测。UI代次、clock精确时基、设备HRESULT、帧终态留给后续串行任务，不混入本次。前序COM x64待核、x86发布未执行不动。最终树Native仍未执行，旧Native绿不得移绑，OverallOpen / DeviceBlocked保留。下方旧树结果及待办为历史，不覆盖本追加。

## 最终审计后的待办（本轮不执行代码修复）

**RateTargetUnvalidated / RelatedBothArchFailed / FinalTreeNativeNotRun / DeviceBlocked / OverallOpen**。

[审计报告](../history/completed-work/rate-target-independent-closeout.md)为当前事实源。A树Open边界最新修改前related x64 180/190失败10 exit2、x86 179/190失败11 exit2（额外Position0→55）；B最终树Open等待自身提交的延迟Rate控制完成，未改Paused断言/未补偿等待，仅x64局部12/12 exit0。证据`artifacts/rate-target/repair-{x64-related,x86-related,x64-reopen}/TestResults/`下TRX及process-exit.json均已核。B双架构related/COM/Native全部NotRun，旧Native绿不得移绑。

后续另行授权的明确顺序，以下各项均未完成：
1. 固定树身份与filter，原81与扩大190分清；从报告失败表选择单一失败，复核公开合同/上游与真实调用链，未确证根因写Unknown，不归因旧失败或环境，不改expected。
2. 独立审查Rate目标模型及Open/Close完成边界、代次和重入，仅对该失败最小修复及回归，再逐项处理剩余失败。局部12绿不等于完整审查或所有红已修，不扩展DSP。
3. 同一最终树完成双架构定向、related，原81和扩大集合明确标记，读取完整Counters/所有失败/退出收据；再完成双架构正式COM。
4. 生产树稳定后重新发布对应双架构Native/harness，冻结runtime/input/config/序列，original→repeat→candidate严格对照及独立audit，全文核六业务原件、模块/父门/首差异/全部退出；禁止挪用旧绿、fallback、候选补偿或协议分流。
5. 七页同步实际树与结果，未通过门继续开放；不能宣布计划完成、发布认证或完全替换。

Balance量化已完成，独立历史双架构各44/44、97/97（含44）、四exit0，`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`不被Rate新树冒认证。DeviceBlocked不重试；成功非零设备输出、audio非0/1 DSP/full/ABI等仍开放。

先前filter扩大及相对结果目录错误保留，SandboxTestEntryPoint已修路径，不删除旧失败/缺失。本轮仅阅读和七文档编辑回读，源码0改、构建/测试/发布/沙箱0、终端/脚本/委派0，不清理组织artifacts。

## 以下为历史失效待办与记录（不代表当前已完成）

当前生产slice已存在；以下原“下一生产任务”为历史。事实源为[独立有限报告](../history/completed-work/rate-target-independent-closeout.md)。状态ManagedRelatedBothArchFailed / IndependentReviewIncomplete / OverallOpen，不能宣布闭环完成。

下一仅：取得原81精确related两架构完整Counters与退出；定位reopen实际Opened/Paused时序及首帧回调失败唯一根因，按上游合同作最小正确修复；核六业务原件全文。上一位reopen改Paused有目标持久依据但本轮仍失败，不能改回或接受两态追绿；失败态视频Rate2接纳有WmpPlayer目标排队依据，不认证实际率。扩大filter新发现无源direct COM负值与Close完成后新目标两项旧断言冲突亦须按边界审查。

已核定向各13/13 exit0、COM各45/45监督exit0；Native既有记录各Passed、firstDiff=-1、六业务及父audit全exit0，但原件独立核读未完成。本轮扩大related各190执行180通过10失败、记录exitCode2，TRX未精简回传，原81最终复跑NotRun。若改生产必须新发布双Native/harness再strict。

DeviceBlocked承接不重试；audio非0/1、Opened设备、DSP及全量ABI/full本轮NotRun。禁止终端脚本/其他子智能体、artifact清理整理移动或输出配置变更；沙箱只运行已编译exe且显式Results/TestResults。

## 历史：闭态无owner Rate目标接纳与错误分层

**RatePreflightImplemented / ManagedBothArchPassed / NativePreflightBothArchFailed / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

事实源：[独立闭环](../history/completed-work/audio-rate-preflight-independent-closeout.md)、[Rate合同](../specifications/audio-rate-contract-and-first-slice.md)。共同preflight已实施并执行，不再安排重复开发场景或无端点初始化。

## 唯一下一最小生产任务

1. 以双架构第45条（episode8 Set +Infinity）为回归：官方/repeat同步成功；候选NotImplementedException/80004001，三侧公开缓存同为+Infinity。上游WmpPlayer.SetRate→UpdateState是目标提交，非put_rate实际完成；候选BeginPlay在状态判断前拒非有限值是差异来源。不是公开缓存bug。
2. 最小落实IndependentMediaIdentity闭态无源/无owner且非closing的目标接纳与错误分层；先核Close、后续Open与target代次，不能只特判返回0后丢目标。不得全局删除非有限过滤从而改变已有audio/video owner执行。getter缓存与native target/current/actual分开，不新增GetRate导出。
3. 补正式COM边界/Close回归，保留公开负数夹0、NaN先缓存后抛及paused延后验证。候选专属历史direct COM非有限拒绝断言须按上游证据审查，不改严格比较字段、expected或容差追绿。不能确定生命周期安全时保持准确红并继续目标模型审查。
4. 改生产后新树定向/相关/full/ABI/构建按章程记录，双架构AOT及同冻结preflight original→repeat→candidate和独立audit验证。上述新树执行本轮NotRun，不挪旧绿。

## 已核结果与边界

- managed x64/x86各34/34，完整TRX Counters其余全0，supervision OS退出0；这是harness测试，不代替Native。
- Native双架构passed=false，oracleStable/metadataGate/moduleGate/parentGate=true；六业务exit0，各父/audit1/1，无超时、已回收排空。后续NaN及paused NaN→Play相等，无第二真实操作差异；Close重置1。
- opened=false/effectiveRate=Unknown/dspValidated=false；预开接纳不认证audioDSP或Opened设备成功。Opened设备/DSP/分段消费clock另slice，端点0/80070490承接DeviceBlocked，不重试。audio非0/1仍未实现，不自行选范围/算法/保音调。
- Balance已百分量化；历史managed各44/44、相关97/97（含44）不与本次34相加。非零连续设备输出未证；旧AVI/硬输出/full/AV红保留。

证据：`artifacts/audio-rate-preflight/native-x64/Results/`、`native-x86-final/Results/`；managed为`managed-{x64,x86}-final/TestResults/TestResults/child.trx`及上层`supervision.json`。

本轮生产/测试源码0改、追加执行0，前位失败及计数完整记录在闭环报告。终端/脚本/委派0；沙箱仅运行已编译程序，显式outputRelativePath=Results或TestResults，只精简回传，不回全包/runtime/DLL/source/重复全manifest，不盘点整理清理移动artifacts、不改输出配置；禁止双加载/fallback/候选专属等待补偿/协议分流。
