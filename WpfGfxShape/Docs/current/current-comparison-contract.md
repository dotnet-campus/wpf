## 当前权威摘要：消费时钟最终新树双架构通过

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

[最终Native核读报告](../history/completed-work/audio-consumption-clock-final-native-validation.md)：Related双架构各222/222 exit0、COM filtered各45/45监督OSexit0；最终新树Native已实际运行，comparison/audit均passed=true、firstDiff=-1、totalDiff=0，身份Amd64/I386且全部gate真。来源是前序执行/独立核读子智能体及本轮7份完整小process收据核读，不是用户确认。六媒体只读头尾及必要操作/生命周期，非长行全文逐字，完整逐字段比较由audit负责。

严格冻结程序/runtime/input/config/顺序、三角色独立唯一gfx与父/observer零gfx规则不变。无Open前置合同不证明消费clock或DSP/设备；opened=false、effectiveRate=Unknown、dspValidated=false。DeviceBlocked承接历史端点0/0x80070490不重试，非0/1DSP未实现、OverallOpen。以下全部旧当前、未跑与失败均为历史，保留不删。此次只读收据及8文档落地回读，运行/源码调查/子委派/终端脚本均0。

## 以下为历史摘要与规则（不覆盖置顶结论）

## 最新权威摘要（覆盖下方历史状态）

**RelatedBothArch194Passed / ComBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

依据监督者转交的前序记录（Related/COM 最终统计来自前序执行子智能体的 TRX/收据核读，Native 结果来自前序独立审计子智能体）：[最终 Native 报告与读取边界](../history/completed-work/rate-target-final-native-validation.md)。Related 双架构194/194 exit0、COM双架构45/45监督OS exit0；最终 Native comparison/audit 两架构通过、firstDiff=-1、totalDiff=0，architecture/uniqueGfx/actualNative/harness/父observer零gfx门及十份退出/回收/排空通过。opened=false、effectiveRate=Unknown、dspValidated=false，不认证实际音频非0/1 DSP或设备。下一任务是真实音频Rate实现，不把preflight当DSP。下方旧未完成状态与失败仅作历史且保留；本次未重新核证，终端/脚本0。

# 当前权威规则：严格双进程对照

## 最终审计：当前证据适用树

**RateTargetUnvalidated / RelatedBothArchFailed / FinalTreeNativeNotRun / DeviceBlocked / OverallOpen**。

[权威报告](../history/completed-work/rate-target-independent-closeout.md)已核三份完整Counters、全部失败摘要及退出：Open边界最新修改前A树related x64 180/190失败10 exit2、x86 179/190失败11 exit2；最新修改后最终B树仅x64局部12/12 exit0。证据为`artifacts/rate-target/repair-{x64-related,x86-related,x64-reopen}/TestResults/`，分别`related.trx`/`reopen.trx`及同目录`process-exit.json`。最终树双架构related/COM/Native均NotRun，旧Native绿和旧COM绿禁止移绑。

Open现等待自身提交的延迟Rate控制完成，未改Paused断言、未增加测试补偿等待；目标模型及Open边界独立审查未完成。保持同冻结runtime/input/config/调用顺序，original→repeat→candidate独立唯一gfx、父零gfx，role仅DLL及证据目录；不改字段/expected/容差，无双加载、fallback、候选补偿或协议分流。目标接纳不等于实际率应用；preflight无Open不能认证DSP/设备或发布/完全替换。

Balance量化已完成，独立历史双架构44/44和97/97（含44）四exit0证据在`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`；只认证当时量化边界，不认证Rate最终树。DeviceBlocked不重试。未确证根因Unknown；下一单失败最小修复后同树双架构related/COM/Native及完整独立审查，未完成门见报告。本轮仅文档，源码及构建/测试/发布/沙箱均0。先前扩大filter和相对TRX目录错误保留，路径现已修正，不抹失败。

## 以下为历史失效记录（不认证最终树）

## 当前Rate-target结果与证据边界

[独立报告](../history/completed-work/rate-target-independent-closeout.md)覆盖下方历史状态：既有final-native-x64/x86记录comparison/audit通过、所有gate真、firstDiff=-1；六业务exit0，双架构父/audit均0，无超时且回收排空。十收据全文已核；六业务原件及comparison转义操作长行尚未完整独立核读，故IndependentReviewIncomplete，非整体通过。定向各13/13 exit0、COM各45/45监督exit0；本轮扩大related各180通过10失败/190、进程记录exitCode2，缺回传TRX完整Counters，不替代原81最终正式复跑。

生产/测试源码本轮0改，复用Native仅限当前未改生产。严格保持同runtime10.0.13/input/config/调用序列，original/repeat/candidate独立唯一gfx、父零gfx，角色只DLL与证据目录；不改业务、字段、expected、容差，无双加载/fallback/等待补偿/协议分流。preflight无Open，opened=false/effectiveRate=Unknown/dspValidated=false，不能证明设备或DSP；audio非0/1仍未实现，DeviceBlocked不重试。旧历史失败保留，OverallOpen。

## 以下为历史轮次

## 唯一当前状态：Rate preflight

**RatePreflightImplemented / ManagedBothArchPassed / NativePreflightBothArchFailed / OracleStable / BalanceQuantizationImplemented / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

以[恢复入口](current-recovery.md)及[Rate独立闭环](../history/completed-work/audio-rate-preflight-independent-closeout.md)为当前结果。双架构managed各34/34、OS退出0不替Native；Native均严格Failed，六业务exit0、各父/audit1/1，oracleStable/metadataGate/moduleGate/parentGate=true。首差异第45条未Open Set(+Infinity)：原版/repeat返回、候选80004001，三侧公开缓存同+Infinity；不得归一化异常、删字段、改expected或容差追绿。后续NaN观察相等，不凭事件空推断未来无错误。

同架构三侧必须同冻结程序/private runtime10.0.13/配置/输入/调用顺序，original→repeat→candidate独立唯一gfx；监督/observer不加载gfx。role仅DLL和证据目录，无候选等待补偿、协议分流、fallback或同进程双加载。独立audit已按同case校验；模块记录为采样非连续拦截。

preflight不Open、不初始化端点：opened=false/effectiveRate=Unknown/dspValidated=false，60操作/11player，mediaContractPassed只代表本业务Close收束，不覆盖comparison失败。无像素，pixelComparisonApplicable=false、首像素差异null，audit totalDiff0非Passed。目标提交S_OK不等于put_rate实际应用，更不能称audioDSP/Opened设备成功。

本轮追加执行0，仅读证据与文档闭环；历史失败见报告。后续沙箱仅运行已编译程序且显式outputRelativePath=Results或TestResults，只精简回传，不回runtime/DLL/source/全包/重复全manifest；不盘点整理清理移动artifacts、不改输出配置。DeviceBlocked承接不重试。下一仅闭态无owner目标/错误分层最小生产slice，新树必须另验，不挪旧绿。

## 历史：Balance闭环状态（下方当前/本次为历史）

**BalanceQuantizationImplemented / ManagedBothArchPassed / NativeFailed（非Balance验收） / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

当前以[恢复入口](current-recovery.md)、[独立闭环报告](../history/completed-work/balance-quantization-independent-closeout.md)及矩阵为准：四份final managed证据两架构定向各44/44、相关各97/97（含定向），process-exit.json均0。新Native两架构已执行严格失败，不再Pending：media-audio-initialize-close-v1无Balance，业务0/0/0、父/audit1/1，原版80070002(inner C00D0FEA)与候选80070490不同；不能以都Failed或无像素totalDiff0宣称等价。设备端点0维持DeviceBlocked，非零Balance成功设备路径NotRun。

严格对照继续同冻结程序/runtime/输入配置/业务顺序，original→repeat→candidate，各业务进程唯一gfx，父及observer不加载；角色只选择DLL及证据目录。禁止双加载、fallback、补偿、协议分流和宽容判据，不改expected追绿。终端/脚本/委派0。

历史回传过大根因**Unknown**，没有原始工具返回链不能依据localOutputDirectory父目录名或存在Package推断传输污染。outputRelativePath仅显式Results/TestResults，按实际返回路径核验；本次补最终x86相关显式TestResults并返回final-x86-related/TestResults，不回runtime/DLL/source/全包/全manifest，不盘点清理移动artifacts、不改输出配置。

## 历史：量化前输出slice（下方旧状态不认证当前树）

**BalanceOutputImplementedPartial / ManagedBothArchPassed / NativeBothPending / DeviceBlocked / AudioRatePartial / OverallOpen**。本轮已实施原MTA IAudioStreamVolume真实SetAllVolumes、Ready前初值、后续Balance命令native完成后TCS成功、同线程释放，identity真实接线及源代次检查。stereo为明确左右线性衰减合同，不冒称WMP精确curve等价；mono仅0中性、非0 E_NOTIMPL，>2继续拒。正常managed publish2/sandbox4：x86/x64定向各34/34、相关各87/87（含定向），四TRX Counters/失败搜索已读。生产已改，新双NativePending；真实设备SetAllVolumes未执行，DeviceBlocked，不移绑旧绿。历史曾记录四次显式TestResults及专用readback；缺少原始工具返回链，回传过大根因Unknown，不能凭父目录出现发布内容推断远端回传范围或传输污染。未整理清理artifact，无脚本/委派/新项目/defaultasync/role改。精确filter、路径及未证边界以恢复入口/next/matrix及review当前摘要为准；下方均历史不认证本轮。

以[唯一当前恢复入口](current-recovery.md)及[review当前段](../specifications/media-compatibility-review.md)为准，身份集中review。当前 media-audio-initialize-close-v1：FreshNativeExecutedBothArch / NativeDifferentialFailed / OracleStableThisRun / OverallOpen。实际四发布成功、串行sandbox2，各同exe/固定输入original→repeat→candidate，仅DLL不同；private10.0.13、对应同架构官方runtimepack Reference，普通full门不关闭。
两架构官方Failed FileNotFoundException HResult0x80070002、inner0xC00D0FEA；候选Failed NotImplementedException 0x80004001。operations/metadata/lifecycle相等但mediaEvents不同，不能说都失败就等价。六业务exit0，父及独立audit各exit1，无超时、已回收排空；不retry绿。本case无Opened/Play，Pause/Volume0未执行，播放/音量/clock未验，无本次device metadata，不借历史无endpoint推断本次故障。
Results为artifacts/audio-initialize-close-native/{x86,x64}/readback/Results；六份媒体原件全文已读，summary关键项及全部进程/export收据已核，重复转义合同不冒称全文逐字人工核读。仅回Results：排收据自身x86十四文件95595字节/x64十四文件95596字节，各含收据15文件，含收据总字节未知；各含既有0字节audit-stderr。无runtime/DLL/source/完整module manifest回传。pixelComparisonApplicable=false、differingBytes/firstDifference=null，不用audit totalDiff0冒pass。下一只定位候选0x80004001来源，不改映射猜官方，详见[next-task](next-code-task.md)。
历史首次Open-return精确等价未满足、连续Seek与opennull-final等证据继续独立保留，不删除原字段/返回采样/失败、不改容差或将红改绿。下方“当前/本次”均指各历史轮次，不能认证新树。

## 历史 opennull-final sourcecase 状态（以下“当前/本次”为当时记录）

**SourceChanged / ManagedTestsPassed（前任务6/6、134/134） / FreshNativeValidated（win-x86+win-x64） / NativeDifferentialFailed / OracleStableThisRun / OverallOpen**。
本次新双Native OpenNull-return三侧HasVideo=true、Null-barrier=false，旧null返回差异本次消除；Close及Close-barrier六getter仍成功匹配0/0/null/0/false/true，error=null/HRESULT0。整例首差异仍OpenA-return height0/1、durationTicks null/10000000、HasVideo false/true，下一最小审查只核首次owner metadata发布，不硬置同步零。
两架构official/repeat/candidate exit=0/0/0，parent/audit=1/1；无超时、已回收排空，操作差分失败非崩溃。oracle operations/events均稳定、candidate operations不同/events相等，身份/module/manifest与零gfx门均通过。新Results为artifacts/opennull-final-{x86,x64}/readback/Results；新SHA及准确发布账集中于[review](../specifications/media-compatibility-review.md)。publish4/sandbox2（各observe+独立audit）/test0/build0，源码配置0；仅回Results，排收据自身x86十四文件130203字节/x64十四文件130205字节，各含收据15文件，总字节未知。原始六份media各526行及全部小收据已亲读，重复超长转义合同不冒称全文人工核读；无像素，totalDiff0非Passed。
Open(null)不再同步清presence；沿ownerClose/operation/cleanup/exitEvents/proxy admitted drain后按token/null owner/null path/closing/terminal清除。无旧工作同步完成，关闭可早于返回，不能将即时true设为永久expected；barrier不是关闭协议。新增测试为真实proxy事件信号和反射初态，非Native交错；CS8757及装配失败历史不抹。首次Open更早metadata另项未修。
本任务只新发布最终生产源码及对应正式harness，各架构固定runtime10.0.13，同exe固定A→Opened→B→Opened→null→barrier→A→Opened→Close。official两次稳定后candidate，完整operations/events/errors/queries/identity/manifest原值比较，Position不normalize。普通full参考门不关闭。下列audio-present及alpha均历史，不认证当前源码。

## 历史 sourcecase 状态

最终 AudioPresent Opening 成功false源码已回读并新发布验证：x86/x64均 NativeDifferentialFailed / OracleUnstable / OverallOpen，不再Pending。前task单项1/1、相关102/102通过（test2），本次test0/独立build0/publish4成功/sandbox2（各observe1+独立audit1），生产及验收源码修改0、终端脚本0/委派0。OpenB返回HasAudio两架构均false/error null/HRESULT0，旧0x8007139F本次消除，不声称metadata时序整体已修。首操作差异均OpenA duration null/10000000、HasVideo false/true；OpenB HasVideo true/false仍在。x86 official/repeat/candidate exit=0/1/0，x64=1/1/0；官方Position精确零断言本次不稳定（4724/9194/7578 ticks），不能把全部红归候选；父及audit均exit1，无超时已回收排空，非崩溃。候选完成约定序列，但Close getters仍ObjectDisposedException，不删错误或返回采样追绿。新证据：artifacts/audio-present-final-x86/readback/Results、artifacts/audio-present-final-x64/readback/Results；audit-summary identities/checks确认新actualNative/PE/harness、唯一gfx/父observer零gfx、module hash与manifest，完整校验在沙箱内。仅回传Results，现有导出留下空audit stdout/stderr不冒称非空；无runtime/DLL/source/全manifest/modules回传。旧六份原件全人工复核未完成，不认证本次源码。无像素，空raw totalDiff=0不是Passed；媒体按业务合同裁决。另任务最小处理源码及OpenB数据支持的跨源HasVideo缓存缺口，不统一强制Opening值、不加等待/role补偿/固定sleep。完整身份、边界见[下一任务](next-code-task.md)与[恢复入口](current-recovery.md)。PCM WAV旧红、普通full未运行及参考缺件保留。

## 当前有限结论（历史 alpha）

**OverallOpen**。`alpha-overlap-v1` x86/x64均PassedLimited；先将五页登记x86已核/x64待，再实际发布运行x64，现更新最终状态。精确身份、PID、Results及计量见[恢复入口](current-recovery.md)。两份234行summary与全部回传精简文本已全文分段核读，不是只看前42行。

## 不放宽的合同

1. 官方原版独立对照；official两次独立业务进程稳定后candidate，不得只测原版或候选自身重复。
2. 各业务进程唯一gfx，父/observer snapshot零gfx；无candidate委托原版、fallback或专属补偿。
3. 新验证必须x86+x64；各自同架构官方pack、private runtime10.0.13、同源码冻结harness/输入/调用顺序。同架构三侧harness一致，不要求跨架构hash相同。
4. 完整raw逐字节零阈值以及全部12项可观察契约和oracle契约，不以hash、点像素、无异常或加载成功替代。不得修改expected、容差、边缘忽略或关闭RequireReferenceData追绿。
5. alpha实际scene已预注册：32×32/Pbgra32/stride128/96dpi透明背景，先红#55FF0000 Rect(4,4,16,16)，后蓝#990000FF Rect(12,12,16,16)，null pen/无变换/Opacity1/source-over。四点BGRA：00000000、00005555、99000099、990022BB；全部1024像素RGB<=A且非零样点排除空白。
6. observe同sandbox独立audit，有界等待、回收和排空。全身份、module hash与完整manifest在sandbox原地校验，不先全拉再audit重推。成功保留三份4096 raw；失败保留真实失败、PNG/首差异，不retryto绿。
7. 所有新sandbox显式仅回传Results；不带Package/runtime/源码/DLL/完整manifest/modules。当前sourcecase两架构各15文件；出口收据明确排除自身：各14文件130203/130205字节（历史alpha为30890/30894字节），含收据总字节NotAvailable，不能把排除口径冒充全量。
8. 缺项明确Unknown/NotAvailable/NotRun。当前两父及两audit exit1、六业务exit0，均有回收排空收据（历史alpha均exit0）；observer最外层OS exit未明确返回，不用intendedExit替代。空stdout/stderr按导出条件省略，不冒称人工读取未回传原件。
9. role仅可改变目录、实现选择与取证，不得改变输入/顺序。snapshot不是连续拦截、签名不是完整信任链、cleanup不是无泄漏或完整生命周期认证。

## 历史alpha执行分账与未决

alpha承接x86 publish1/sandbox1（observe1/audit1）；本次x64 publish1/sandbox1（observe1/audit1）成功，不混入clip历史账。生产/验收源码/配置修改0，独立build/test0，终端脚本/委派0；不新项目/Tools、不扫描整理artifacts，仅五页文档修改及定向证据读取。

历史clip双架构PassedLimited保留，其余8case人工逐项取证未完整，不扩称10case全人工认证。本轮仅透明叠色固定RTB；mask、stroke/dash、图像文本3D、桌面媒体、完整ABI/COM/生命周期及最终Release full仍Open。旧失败/参考数据缺件保留，普通full未运行。
