# Audio Rate 首切片：消费分段时钟

## 最新摘要：消费时钟最终新树双架构门已通过

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

[最终Native验证报告](audio-consumption-clock-final-native-validation.md)覆盖下方旧NotRun/未验证状态：新树双架构Related各222/222 exit0、COM filtered各45/45监督OSexit0、Native实际comparison/audit passed=true、firstDiff=-1、totalDiff=0，身份Amd64/I386且全部gate真。来源为前序执行/独立核读子智能体，不是用户确认；本轮补核其余7份完整process均exit0、无超时、reaped/drained=true，前序x64三业务不冒称重读。

六媒体原件已读头尾及必要操作/生命周期，非长行全文逐字，完整逐字段audit负责。无Open前置合同不证明消费clock实际推进或DSP设备；opened=false/effectiveRate=Unknown/dspValidated=false。首切片消费账本不等于非0/1DSP，后者仍未实现；DeviceBlocked承接历史端点0/0x80070490不重试，OverallOpen。本轮只读收据及8文档编辑回读，无运行、源码调查、子委派、终端脚本。下方旧测试集合、旧未跑及缺失均保留为历史，不叠加222与96/28、不反向认证旧树。

## 以下为首切片历史核证与实现交接记录

状态：ConsumptionFixImplementedByHandoff / TargetedBothArch28Passed / RelatedBothArch96Passed / CountersAndProcessExitVerified / FinalTreeNativeNotRun / FinalTreeComNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen。

## 最新核证：双架构消费时钟测试原件已读

本轮亲读四份 TRX 的完整 Counters 与四份完整 `process-exit.json`，不执行测试、不调查源码、不委派。以下路径相对应用目录 `WpfGfxShape/`，证据根为 `artifacts/audio-consumption-clock-verified/readback/`；不是下方旧 `audio-consumption-fix` 缺失产物的补造或原地认证。

|集合|架构|TRX（证据根下）|total / executed / passed|PID|exitCode|
|---|---|---|---|---|---|
|定向|x64|`targeted-x64/TestResults/targeted-x64.trx`|28 / 28 / 28|6812|0|
|定向|x86|`targeted-x86/TestResults/targeted-x86.trx`|28 / 28 / 28|6324|0|
|相关|x64|`related-x64/TestResults/related-x64.trx`|96 / 96 / 96|12076|0|
|相关|x86|`related-x86/TestResults/related-x86.trx`|96 / 96 / 96|12844|0|

四份退出收据均为各 TRX 同目录的 `process-exit.json`，runtime 均为 `.NET 10.0.13`，architecture 分别为 X64/X86。四份 ResultSummary 均为 Completed；每份完整 Counters 除表列 total/executed/passed 外，`failed=0, error=0, timeout=0, aborted=0, inconclusive=0, passedButRunAborted=0, notRunnable=0, notExecuted=0, disconnected=0, warning=0, completed=0, inProgress=0, pending=0`，没有省略计数字段。

每架构相关96包含定向28，覆盖 timeline / position / owner / Balance 四类；不是96加28，不是历史70、52或194集合，也不宣称重跑这些历史集合。当前测试原件核证通过不等于源码独立认证、设备输出或实际改速认证。最终 Native / COM 仍未验证（新树 NotRun），设备继续 Blocked，非0/1 DSP 未实现，OverallOpen。此前28/52证据缺失历史保持下文原归属，来源为前序子智能体输出，不是用户确认。

本轮仅八份证据原件读取与指定四文档编辑回读；生产/测试源码0改，build/test/publish/sandbox/终端/脚本/子委派均0，不清理或移动产物。

## 最终修复事实与范围

按本次交接，AudioConsumptionTimeline 已加入消费高水位，避免时钟倒退导致已消费位置回退；使用 UInt128 与 .NET 内置 BigInteger 避免换算中间值溢出，正式边界 tests 已补。本轮仅核既有产物并更新文档，未重新审查生产/测试实现，不把交接事实写成新增执行或独立源码认证。

先实施输出帧→源帧的消费映射，不选择 resampling/time-stretch，不开放非0/1 Rate。生产接入点为 IndependentAudioPlaybackOwner 与 WasapiSharedOutput；以 IAudioClock 的频率单位换算，只有 ReleaseBuffer 成功才登记区段，Seek.Reset 后清除旧段，Close 清除状态。现有1倍PCM字节复制不变。测试放现有 WpfGfxShape.Tests，定义1倍、分块连续性、输入/输出帧比例、跨段积分、未消费padding、终段、Reset、时钟倒退与频率校验。无需设备，不创建sink或生产测试钩子。

映射来源：src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp:3723–3760 与 UpdateState.cpp:89–110 确定提交/应用分层；内部独立音频输出非原WMP算法直译。此偏差只建立未来DSP所需的消费账本，不认证WMP声学等价。

## 权威依据与原报告边界

原报告记录已读 current 四职责页、audio-rate-contract-and-first-slice、media-compatibility-review、rate-target 最终related/COM与Native报告、章程三页；已核 decoder、owner命令、WASAPI复制/Seek/Pause/消费clock代码。此为前序阅读记录，不冒称本轮重复核读。

Microsoft Learn Settings.rate：https://learn.microsoft.com/en-us/previous-versions/windows/desktop/wmp/settings-rate 。官方明确可选择保音调、变调、无音频或关键帧模式，取决于媒体与环境；某些媒体不能改速，应通过 isAvailable 判断。因此不能从文档发明通用0.5–2支持范围或保音调保证。现有decoder不变，owner尚无Rate命令，非0/1执行仍拒绝。

## 历史：前次28/52交接值与原件缺失定位（不代表最新核证）

下列路径均相对应用目录 `WpfGfxShape/`（相对工作区根目录需加此前缀）。本轮只在 `artifacts/audio-consumption-fix/` 内定向定位，不扫描整个 artifacts。四个 final 目录实际存在；目录内名称查找未找到任何真正的 `.trx` 文件（仅命中 TrxReport DLL）、`TestResults` 目录或 `process-exit` 文件。故无法亲读完整 Counters 或进程退出收据；这属于证据缺失，不等于测试失败，也不能据输出推断 exit0。

|集合|架构|实际存在的产物目录|输出交接计数（非本轮原件核证）|完整 Counters|process-exit / PID / exit|
|---|---|---|---|---|---|
|定向|x64|`artifacts/audio-consumption-fix/final-x64-targeted/`|28/28|未找到 TRX，未核|未找到收据，Unknown|
|定向|x86|`artifacts/audio-consumption-fix/final-x86-targeted/`|28/28|未找到 TRX，未核|未找到收据，Unknown|
|相关|x64|`artifacts/audio-consumption-fix/final-x64-related/`|52/52|未找到 TRX，未核|未找到收据，Unknown|
|相关|x86|`artifacts/audio-consumption-fix/final-x86-related/`|52/52|未找到 TRX，未核|未找到收据，Unknown|

本次相关集合明确为每架构52，不是前序70或194；不把不同集合拼接或声称重跑194。28/28、52/52来自前序子智能体输出，不是用户确认，本轮没有读取到对应输出文件或TRX，不能声称 total/executed/passed 已核，亦不能将 failed/error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending 其余计数写为0。完整 Counters 和真实退出码均保持 Unverified，未通过文档核证闭环。

`red-x64/`、`green-x64/` 为同目录内前序产物，未据其推断最终树结果，未清理或移动。

## 当前验证边界与剩余项

- 最终 Native 需要在本次新生产树上另行重新发布/运行并核证；本轮不执行。前序双架构 Native preflight Passed 仅属当时树，不得移绑。
- 本次新树 COM 未跑；前序 COM 各45/45监督exit0仅保留历史归属。
- 前序 related 各194/194 exit0 亦为历史基线，不认证本次52集合或新树。
- 设备继续沿用历史 Blocked：活动端点0、0x80070490；不重试初始化，不声称成功设备输出。
- audio 非0/1 DSP 未实现，消费账本不等于 resampling/time-stretch、实际改速或保音调认证；OverallOpen。
- 后续仅在另行授权后补齐对应最终树 TRX 完整 Counters 与 process-exit 原件；本轮不为补证执行或扩展修复。

## 本轮操作边界

仅串行原件定位、报告及 current 三页编辑回读。生产/测试源码0改，build/test/publish/sandbox均0，终端/脚本/子委派均0。不整理、移动、清理 artifacts，不改输出配置。历史失败、缺失及认证均保留原归属。
