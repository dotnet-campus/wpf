## 当前矩阵：PCM 音调政策 DecisionBlocked

[PCM 首切片报告](../history/completed-work/audio-rate-pcm-first-slice.md)为本轮事实源：实际输出链及公开系统DSP语义调查已完成，未选择变调/保音调政策，未实施非1DSP，不增未使用processor、不放开公开门。

|门|本轮x64|本轮x86|
|---|---|---|
|PCM新增正式定向|NotRun，0执行，exit不适用，无TRX|NotRun，0执行，exit不适用，无TRX|
|完整Related222 / COM filtered45|NotRun / NotRun|NotRun / NotRun|
|NativeRatePreflight / MFT激活及非1处理|NotRun / NotRun|NotRun / NotRun|
|设备 / 原版Opened声学|历史Blocked，不重试 / NotRun|历史Blocked，不重试 / NotRun|
|非0/1 DSP / 整体|未实现 / OverallOpen|未实现 / OverallOpen|

无生产/测试代码修改；build/test/publish/sandbox/终端/脚本/委派0。历史222/45/preflight通过不认证本轮DSP。唯一政策问题及4个缺失格式/速率单元见报告；系统Resampler文档不是本机激活或WMP音调等价证据。

## 历史矩阵：消费时钟最终新树双架构验证通过

|门|x64|x86|
|---|---|---|
|Related|222/222，process-exit0|222/222，process-exit0|
|COM filtered|45/45，监督OSexit0|45/45，监督OSexit0|
|NativeRatePreflight|comparison/audit passed=true，Amd64|comparison/audit passed=true，I386|
|Native差异及门|firstDiff=-1，totalDiff=0，全部gate真|firstDiff=-1，totalDiff=0，全部gate真|
|设备 / 非0/1 DSP / 整体|历史DeviceBlocked / 未实现 / OverallOpen|历史DeviceBlocked / 未实现 / OverallOpen|

[最终Native核读报告](../history/completed-work/audio-consumption-clock-final-native-validation.md)含路径、7份补核进程表及六媒体读取边界。来源为前序执行/独立核读子智能体而非用户确认；本轮7份完整process均exit0、无超时、reaped/drained=true，前序x64三业务不冒称重读。Related/COM完整Counters其余0；222包含timeline28，不叠加96/28，COM不是full。六媒体只读头尾和必要操作/生命周期，非长行全文逐字，完整逐字段audit负责。

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。无Open preflight不证明消费clock、DSP或设备；opened=false/effectiveRate=Unknown/dspValidated=false，历史端点0/0x80070490不重试。本轮只读收据及8文档编辑回读，执行/源码调查/子委派/终端脚本0。下方旧当前、未跑与失败全部保留为历史。

## 历史矩阵：消费时钟新树 related / COM 通过，Native 当时NotRun

来源：[新树 related / COM 验证记录](../history/completed-work/audio-consumption-clock-related-com-validation.md)及前序执行与核读子智能体报告，不是用户确认；本轮未重新核读原件。

|门|x64|x86|边界|
|---|---|---|---|
|Related|222/222，PID9472，process-exit0|222/222，PID2624，process-exit0|完整 Counters 其余0；原194精确 related filter 加 timeline28，不与96或28再相加|
|COM filtered|45/45，OSexit0|45/45，OSexit0|完整 Counters 其余0；不是 COM full|
|新树 Native|NotRun|NotRun|下一任务；旧Native绿不移绑|
|设备|历史Blocked|历史Blocked|历史端点0/0x80070490，不重试|
|非0/1 DSP / 整体|未实现 / OverallOpen|未实现 / OverallOpen|不认证实际改速或保音调|

两架构 COM supervision 均为 TimedOut=false、Cancelled=false、OutputCollected=true、OutputDrainTimedOut=false、OutputDrainCancellationTimedOut=false、SupervisorError=null。证据根为 `WpfGfxShape/artifacts/audio-consumption-clock-final/readback/`，related 为 `related-{x64,x86}/TestResults/{related.trx,process-exit.json}`；COM 为 `com-{x64,x86}/TestResults/supervision.json` 及其内嵌 `TestResults/child.trx`，直接链接见报告。

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / FinalTreeNativeNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。本轮仅文档编辑回读，无运行、源码调查、委派、终端或脚本。下方旧矩阵保留历史归属，不移绑、不反向认证。

## 历史矩阵：消费时钟双架构原件核证通过，其余门开放（由置顶覆盖）

依据[消费时钟核证报告](../history/completed-work/audio-rate-consumption-clock-first-slice.md)。本轮亲读四份 TRX 的完整 Counters 与四份 process-exit.json；根目录为 `artifacts/audio-consumption-clock-verified/readback/`。

|门|x64|x86|证据边界|
|---|---|---|---|
|消费时钟定向|28/28，PID6812，exit0|28/28，PID6324，exit0|`targeted-{x64,x86}/TestResults/targeted-{x64,x86}.trx` 及同目录 process-exit.json|
|消费时钟相关|96/96，PID12076，exit0|96/96，PID12844，exit0|`related-{x64,x86}/TestResults/related-{x64,x86}.trx` 及同目录 process-exit.json；96包含28，覆盖 timeline / position / owner / Balance 四类|
|最终Native / COM|未验证 / NotRun|未验证 / NotRun|新树不能移绑历史绿|
|设备|Blocked|Blocked|历史端点0、0x80070490，不重试|
|audio非0/1 DSP / 整体|未实现 / OverallOpen|未实现 / OverallOpen|消费账本不等于实际改速或保音调认证|

四份 total=executed=passed=对应28或96，完整其余字段 failed/error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending 全0；ResultSummary=Completed，runtime 均 .NET 10.0.13。不是历史70/52/194集合，不叠加28与96。此前28/52原件缺失记录仅属历史，来源为前序子智能体输出，不是用户确认；不反向认证旧目录。**CountersAndProcessExitVerified / FinalTreeNativeNotRun / FinalTreeComNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

仅八原件读取和四文档编辑回读，无源码调查/修改，无构建/测试/发布/沙箱执行、终端脚本或委派。

## 历史矩阵：前次消费时钟原件核证未闭环（由上文覆盖）

依据[消费分段时钟最终事实与证据缺口](../history/completed-work/audio-rate-consumption-clock-first-slice.md)。高水位、UInt128/内置 BigInteger 防溢出及正式边界 tests 为本次交接事实；非本轮源码或执行认证。

|门|x64|x86|证据边界|
|---|---|---|---|
|最终定向|输出交接28/28|输出交接28/28|`artifacts/audio-consumption-fix/final-{x64,x86}-targeted/` 实际存在；未找到TRX/TestResults/process-exit，完整Counters未核，PID/exit Unknown|
|最终相关|输出交接52/52|输出交接52/52|`artifacts/audio-consumption-fix/final-{x64,x86}-related/` 实际存在；同样缺原件，非70或194集合，不推断其余Counters为0或exit0|
|新树最终Native|NotRun，需新树重跑|NotRun，需新树重跑|旧Native preflight绿不移绑|
|新树COM|NotRun|NotRun|旧各45/45监督exit0仅属历史树|
|设备|历史Blocked|历史Blocked|沿用端点0/0x80070490，不重试，无成功输出认证|
|audio非0/1 DSP / 整体|未实现 / OverallOpen|未实现 / OverallOpen|消费账本不等于改速DSP|

**CountersAndProcessExitUnverified / FinalTreeNativeNotRun / FinalTreeComNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。本轮仅指定目录定位与四文档编辑回读；生产/测试0改，build/test/publish/sandbox/终端/脚本/子委派均0。下方旧194/COM45/Native及失败保持历史归属，不认证本次新树。

## 以下为前序摘要与历史矩阵

## 最新权威摘要（覆盖下方历史矩阵）

**RelatedBothArch194Passed / ComBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

依据监督者转交的前序记录（Related/COM 最终统计来自前序执行子智能体的 TRX/收据核读，Native 结果来自前序独立审计子智能体）：[最终 Native 报告与读取边界](../history/completed-work/rate-target-final-native-validation.md)。Related 双架构194/194 exit0；COM双架构45/45监督OS exit0；最终 Native 双架构 comparison/audit passed=true、firstDiff=-1、totalDiff=0，各门及十份退出/回收/排空通过。opened=false、effectiveRate=Unknown、dspValidated=false，不认证实际音频非0/1 DSP或设备。下一任务是真实音频Rate实现，不把preflight当DSP。下方 Native 未验收等旧状态和旧失败仅作历史，保留不删；本次未重新核证，终端/脚本0。

# 当前严格替换验收矩阵

## 最新权威摘要：related / COM 已核，Native 未验收

依据[最终核读报告](../history/completed-work/rate-target-related-and-com-final-validation.md)，覆盖下方旧表，不删除历史失败。

|门|x64|x86|边界|
|---|---|---|---|
|最新related|194/194，PID11272 exit0|194/194，PID980 exit0|`artifacts/rate-target/final-related-{x64,x86}/TestResults/{related.trx,process-exit.json}`；完整Counters其余0，不冒称旧81/190重跑|
|最新COM filtered|45/45，子PID5964 OS exit0|45/45，子PID10436 OS exit0|`current-final-com-{x64,x86}/TestResults/`，嵌套`TestResults/child.trx`及supervision已核；完整Counters其余0、无timeout/cancel/kill、OutputCollected true、两项drain timeout false；不是COM full|
|最终Native|交接称Results已有，未核|交接称已AOT发布，harness未执行|本次未亲读Native；FinalTreeNativeUnvalidated，下一仅Native，旧绿不移绑|
|真实音频Ready/设备|0x80070490，活动端点0、提交帧0|0x80070490，活动端点0、提交帧0|最新public-audio.json全文已读；错误保留不等于Ready成功/可听输出，DeviceBlocked|
|audio非0/1 DSP / 整体替换|未实现 / OverallOpen|未实现 / OverallOpen|不认证发布或完全替换|

本次仅读取既有证据与文档更新，生产/测试源码、构建/测试执行/发布/沙箱、终端/脚本/子委派均0。Ready测试修正按真实初始化错误与成功后的异步执行错误分层，非宽容HRESULT集合；依据及历史保留见报告。下方“唯一当前”等标题均为历史，不覆盖本摘要。

## 最终审计矩阵（唯一当前，旧表失效）

**RateTargetUnvalidated / RelatedBothArchFailed / FinalTreeNativeNotRun / DeviceBlocked / OverallOpen**。

|树/门|x64|x86|证据边界|
|---|---|---|---|
|A：Open最新边界修改前related|180通过/10失败/190，exit2 pid12476|179通过/11失败/190，exit2 pid2208|`artifacts/rate-target/repair-{x64,x86}-related/TestResults/related.trx`及同目录process-exit.json|
|B：Open最新边界修改后局部|12/12，exit0 pid3672|NotRun|`repair-x64-reopen/TestResults/reopen.trx`及同目录process-exit.json|
|B最终树related|NotRun|NotRun|不将A红冒充B执行；原81与扩大190分别待验|
|B最终树正式COM|NotRun|NotRun|旧各45/45不移绑|
|B最终树Native|NotRun|NotRun|FinalTreeNativeNotRun；旧final-native绿不得移绑|
|Rate目标模型/Open完成边界独立审查|未完成|未完成|等待自身延迟Rate控制，未改Paused断言/未补偿等待|
|Balance独立历史量化|44/44定向、97/97相关，均exit0|44/44定向、97/97相关，均exit0|97含44；仅当时树，不冒认证Rate最终树|
|设备/Opened输出/audio非0/1 DSP|DeviceBlocked/未完成|DeviceBlocked/未完成|不重试设备，不称声学等价|
|full/ABI/旧AVI/硬输出/AV|开放，历史红保留|开放，历史红保留|不可认证发布或完全替换|

三TRX完整Counters、全部失败及小退出收据已核，runtime均10.0.13；除表列total/executed/passed/failed外全部Counters为0。A共同10失败包括Paused→Opened、UI代次1→0、clock 5000000→5486968/5586144、四项80004001→80070490、帧终态Ended→Failed、direct COM负率接纳及关闭后接纳冲突；x86另Position0→55。精确测试名/Message行/未证根因Unknown见[审计报告](../history/completed-work/rate-target-independent-closeout.md)。Balance证据根`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`。

本轮仅文档：源码/构建/测试/发布/沙箱0。路径已修不抹先前filter扩大及TRX缺失历史。下一仅单失败诊断最小修复后，同一最终树双架构related→COM→Native和全文审查，不改expected追绿，不暗示计划完成。

## 以下为历史失效记录（不认证最终树）

## 当前Rate-target独立验证

详见[独立报告](../history/completed-work/rate-target-independent-closeout.md)，以下历史页不再定义当前状态。

|门|x64|x86|边界|
|---|---|---|---|
|既有定向|13通过/0失败，exit0|13通过/0失败，exit0|final-{x64,x86}-targeted/TestResults，完整Counters其余全0|
|历史related|69通过/12失败/81，exit2|未提供同轮结果|final-x64-related/TestResults，失败保留|
|本轮扩大related|180通过/10失败/190，记录exitCode2|180通过/10失败/190，记录exitCode2|independent-{x64,x86}-related/TestResults；完整TRX未回传，原81精确复跑NotRun|
|正式COM相关|45通过/0失败，监督exit0|45通过/0失败，监督exit0|final-com-x64-valid与independent-com-x86/TestResults；完整Counters其余全0|
|既有Native记录门|comparison/audit Passed|comparison/audit Passed|final-native-{x64,x86}/Results；各gate真、firstDiff=-1|
|业务与父/audit|业务0/0/0、父0/audit0|业务0/0/0、父0/audit0|十收据全文已核，无超时、回收排空|
|六业务原件独立全文核读|未完成|未完成|不得把摘要门通过冒充全文核读|
|设备/DSP/audio非0/1|DeviceBlocked/NotRun|DeviceBlocked/NotRun|不重试、不扩展实现|
|full/ABI/旧AVI/硬输出/AV|本轮NotRun|本轮NotRun|历史红保留，OverallOpen|

本轮生产/测试0改，publish3成功/sandbox3。reopen状态时序与回调首异常根因未完成确证；断言不得追绿。剩余ReviewIncomplete，不是已证明不可恢复的工具Blocked。

## 以下为历史轮次

## 当前：Rate preflight独立核验

**RatePreflightImplemented / ManagedBothArchPassed / NativePreflightBothArchFailed / BalanceQuantizationImplemented / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

|门|亲读结果|未证边界|
|---|---|---|
|harness正式测试 x64/x86|各34 total/executed/passed，其余Counters全0，失败搜索无Failed/ErrorInfo，supervision OS退出0|非生产full/非DSP|
|Native x64/x86|均passed=false；oracleStable/metadataGate/moduleGate/parentGate=true|不能以managed绿代替|
|六业务收据|每架构original/repeat/candidate退出0/0/0；均timeout=false/reaped/drained=true|60操作继续完成，不是有效播放|
|父/audit收据|每架构1/1，无超时、回收排空；父observer前后零gfx|因真实差分失败，非架构门失败|
|首差异|sequence45/episode8 +Infinity setter：官方/repeat成功，候选80004001；三侧公开缓存同+Infinity|目标接纳/错误层差异，不是缓存bug|
|后续代表|NaN setter与paused NaN→Play均ArgumentOutOfRangeException/80131502；缓存NaN；Close回1|没有第二真实操作差异；不证明未来事件|
|场景边界|11player/60操作，事件空，opened=false/effectiveRate=Unknown/dspValidated=false|非audioDSP、非Opened设备成功|
|Balance|百分量化已实施；历史定向各44/44、相关各97/97含44|不与34相加，连续非零设备输出未证|
|设备/Opened后Rate/DSP|DeviceBlocked；端点0/80070490承接未重试，均NotRun|audio非0/1实现仍开放|
|新生产目标分层slice|NotRun，本轮生产/测试源码0改|下一核闭态无owner目标接纳与Close/Open代次，新树双架构验|
|旧AVI/硬输出/full/AV|历史红保留，本轮NotRun|OverallOpen|

证据与退出PID详见[Rate独立闭环](../history/completed-work/audio-rate-preflight-independent-closeout.md)。Native为`artifacts/audio-rate-preflight/{native-x64,native-x86-final}/Results/`；managed为`managed-{x64,x86}-final/TestResults/`，TRX嵌套`TestResults/child.trx`、退出在上层`supervision.json`。本轮追加执行0，前位build1成功/publish10（9成功1失败）/专用test1失败/sandbox7（Native3 managed4）与失败原因不抹除。

## 历史：Balance闭环（下方本次/下一均为旧轮次）

**BalanceQuantizationImplemented / ManagedBothArchPassed / NativeFailed（非Balance验收） / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

|当前门|结果与证据|未证边界|
|---|---|---|
|百分量化|BalanceGains单点int(value*100+0.5)/100.0；有效范围与上游Windows long截断一致|不认证WMP连续曲线/声学等价|
|初始/后续路由|源码均ApplyBalance；缓存/队列原始double，无重复量化；mono原始非0量化前拒绝|新增10参数为真实ApplyBalance失败ABI记录，非成功owner队列/设备|
|final x64定向|44/44，exit0，PID11596|局部边界|
|final x86定向|44/44，exit0，PID4860|局部边界|
|final x64相关|97/97，exit0，PID10764|包含44，不相加|
|final x86相关|97/97，exit0，PID5696，本次补执行|包含44，不相加|
|四份final managed|error/failed/timeout/notExecuted0，runtime10.0.13；TRX Counters及退出收据均亲读|非full/硬件认证|
|Native x86/x64|各严格Failed；original/repeat80070002(inner C00D0FEA)，candidate80070490；业务0/0/0，父/audit1/1|case不含Balance，不能认证非零Balance|
|设备 x86/x64|各1执行0过1败；端点0、SubmittedFrames0，DeviceBlocked|OS exit Unknown；无端点不重试|
|成功设备控制|NotRun：非零/连续Balance、Volume0恢复、Seek/切源/Close成功输出|不能借失败路由测试宣布通过|
|audio非0/1 Rate|RateNotImplemented，当前E_NOTIMPL；0/1仅暂停/恢复；[前置合同已完成](../specifications/audio-rate-contract-and-first-slice.md)|新共同preflight x86/x64 Native均NotRun（尚未实施场景）；无设备可验控制前置，不认证DSP；Opened后门DeviceBlocked；首slice无需用户决定|
|旧AVI/硬输出/full/AV/听感|历史红保留、本次NotRun|OverallOpen|

四份证据根：`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`，文件为`balance-quantized-{targeted,related}.trx`和各`process-exit.json`。Native与设备分别`native-{x64,x86}/Results/`、`device-{x64,x86}/TestResults/`。详细filter、独立失败报告和来源见[完成报告](../history/completed-work/balance-quantization-independent-closeout.md)。
本次生产/测试源码0改；publish1成功（含编译、既有warning）/sandbox1，独立build/dotnet-test/Native重跑/设备重跑/终端脚本/委派0。回传过大历史根因Unknown，本次显式TestResults，不据父目录名判断污染，不盘点清理移动artifacts或改输出配置。

## 历史：量化前slice及独立复核（旧计数不认证当前树）
**BalanceOutputImplementedPartial / ManagedBothArchPassed / NativeBothPending / DeviceBlocked / AudioRatePartial / OverallOpen**。

|范围|当前证据|边界|
|---|---|---|
|SDK绑定|本机26100 Audioclient.h/idl完整IID、IUnknown槽3–7、Stdcall已核|复用现有手工vtable，无新依赖|
|真实输出接线|MTA GetService/GetChannelCount/SetAllVolumes；Ready前初值；命令完成后TCS；同线程Release|已编译；无设备实际执行证据|
|stereo|左右线性衰减，中性/极值/clip[0,1]|不是WMP精确curve认证|
|mono / >2|mono0实际设1；非0 E_NOTIMPL；>2格式拒绝|Partial，无假stereo效果|
|identity|初值转owner；后续真实命令；源代次隔离；目标缓存仅接纳|COM返回不是native完成；成功设备路径待证|
|Volume/Mute|原ISimpleAudioVolume，乘以stream channel gain|算术乘积已测，设备未证|
|WMP映射|上游实际提交long(value*100+0.5)，-1→-99；测试仅算术|生产直接未量化double，已知差异；精确curve/mono未知，非完全兼容|
|Rate|非0/1继续E_NOTIMPL；0/1暂停恢复|本slice无DSP/时基修改|
|x64定向 / x86定向|各34 executed/pass，failed/error/notExecuted0|正式Balance边界+算术+真实失败owner路由|
|x64相关 / x86相关|各87 executed/pass，failed/error/notExecuted0|包含34，不累计；失败队列/Close/原点/Seek/null/代次|
|构建|正常managed publish2成功，含生产依赖编译|既有分析器warning，不称零warning|
|新Native|x86 Pending / x64 Pending|生产已改，旧绿不移绑|
|旧Native / 设备|旧audioSeek双红，Opened0/Failed1/SeekNotExecuted；历史端点0|DeviceBlocked；未执行真实SetAllVolumes|
|旧AVI/硬输出/full/AV/听感|本轮NotRun，旧红保留|未skip/模拟sink，不关闭OverallOpen|

精确filter见[恢复入口](current-recovery.md)。四TRX位于 `artifacts/audio-balance-output/readback-only-{x64,x86}-{targeted,related}/TestResults/balance-{targeted,related}.trx`，Counters/失败搜索已亲读。
独立复核未发现确定Balance生命周期bug，生产/测试0改；ABI/mono提前返回释放/初始化队列收束/目标不被旧观察回写有源码证据，成功RapidBalance、Seek Reset后的gain及切源仍待真实设备。既有四TRX完整Counters已定向复读，34包含在87内。本次执行0，历史账publish2/sandbox4不变。
回传过大根因Unknown：本次无原始工具返回记录；localOutputDirectory为本地保存目录，不可据父目录含Package认定远端回传范围。下一sandbox仅outputRelativePath精准文件或纯Results，不新建工程、不扫/清artifacts。合同来源及未知见[review](../specifications/media-compatibility-review.md)。
