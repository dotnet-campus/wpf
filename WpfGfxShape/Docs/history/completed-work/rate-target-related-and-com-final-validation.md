# Rate-target 最终 related / COM 双架构证据核读

## 范围与当前结论

本次仅串行读取既有证据并更新文档，生产/测试源码修改 0，构建/测试执行/发布/沙箱 0，终端/脚本/子委派 0。没有重新运行，也没有清理、搬移或覆盖 artifacts。

工作区根为 `d:\lindexi\Code\dotnetcampus\WpfLab\WpfGfxShape`，项目根为其下 `WpfGfxShape/`。本文的 artifacts 路径相对工作区根，Docs 路径相对项目根。目录枚举未显示 COM 的嵌套 TRX，但按 stdout 记录的位置直接读取 `TestResults/TestResults/child.trx` 成功；以下统计来自 TRX 完整 Counters，不以 stdout 或交接计数代替。

**RelatedBothArchPassed / ComFilteredBothArchPassed / FinalTreeNativeUnvalidated / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

此处 COM 是明确 filter 的正式验收集合，不是 COM full；related 是实际 194 条集合，不回填为历史 81 或 190 条集合的重跑。两类通过不能替代最终 Native 严格对照、设备成功输出或整体替换验收。

## 亲读原件与准确统计

|集合|架构|TRX（artifacts/rate-target/ 下）|total / executed / passed / failed|进程原件与退出|
|---|---|---|---|---|
|related|x64|`final-related-x64/TestResults/related.trx`|194 / 194 / 194 / 0|同目录 `process-exit.json`：PID 11272，X64，.NET 10.0.13，exitCode 0|
|related|x86|`final-related-x86/TestResults/related.trx`|194 / 194 / 194 / 0|同目录 `process-exit.json`：PID 980，X86，.NET 10.0.13，exitCode 0|
|COM filtered|x64|`current-final-com-x64/TestResults/TestResults/child.trx`|45 / 45 / 45 / 0|`current-final-com-x64/TestResults/supervision.json`：监督 PID 1528，子 PID 5964，ExitCode 0 / 0x00000000|
|COM filtered|x86|`current-final-com-x86/TestResults/TestResults/child.trx`|45 / 45 / 45 / 0|`current-final-com-x86/TestResults/supervision.json`：监督 PID 7840，子 PID 10436，ExitCode 0 / 0x00000000|

四份 TRX 的 `ResultSummary outcome="Completed"`。已逐份读取完整 Counters：除表列 total/executed/passed 外，`failed=0, error=0, timeout=0, aborted=0, inconclusive=0, passedButRunAborted=0, notRunnable=0, notExecuted=0, disconnected=0, warning=0, completed=0, inProgress=0, pending=0`。没有计入失败、跳过或未执行用例；这些结果的失败计数为零，无失败用例需要解释。此处未声称全文逐行核读所有 TestDefinitions 或诊断日志。

related 的退出原件仅含 PID、architecture、runtime、exitCode，不含 timeout/drain 字段；不据 exit0 推断它们存在监督排空门。

## COM OS 退出、超时与输出排空

两份 supervision 均完整读取，runtime `.NET 10.0.13`，架构分别 X64/X86，Mode `filtered`，TimeoutSeconds 120。过滤表达式完全相同：`FullyQualifiedName~NativeTargetIsAccepted|FullyQualifiedName~NextGenerationTargetIsAccepted|FullyQualifiedName~StrictRatePreflightTests`。

- x64：StartedUtc `2026-11-07T11:22:51.8873983+00:00`，EndedUtc `2026-11-07T11:22:53.9374486+00:00`；测试 SHA256 `C54AE7D7200A1E932A516BB11919BA9EF68861A77EA36B32BCD2D8E0771291E2`，MVID `2cbca5b8-bb46-4647-87a2-23e55ce02b69`。
- x86：StartedUtc `2026-11-07T11:23:17.8194467+00:00`，EndedUtc `2026-11-07T11:23:19.8028643+00:00`；测试 SHA256 `892F302F0F505BDFD49B76A4A1B439454907822CD1A758D73EAA411663C8D107`，MVID `d96cb67a-649a-4d30-9505-0180326cf20e`。
- 两侧均 `Reason=exited, HasExited=true, TimedOut=false, Cancelled=false, KillAttempted=false, KillReturned=false, OutputCollected=true, OutputDrainTimedOut=false, OutputDrainCancellationTimedOut=false, SupervisorError=null`。
- 两侧 stderr 原件均无内容；stdout 完整读到末尾，显示各 45 成功、0 失败、0 跳过，并给出上述嵌套 TRX 路径。stdout 中文存在解码替换字符，不依赖乱码标签作为计数依据。

## 真实 Ready 错误与测试修正依据

已读取 [Public PCM 单项修复报告](rate-target-audio-single-resolution.md) 的合同/改动段，以及当前 `Tests/WpfGfxShape.Tests/IndependentMediaPublicAudioTests.cs` 的相关断言。既有修正不是把所有错误放宽为可接受集合：

1. 原测试在 Ready 已失败后仍无条件期待 Balance `0x80004001`，混淆了初始化失败、命令接纳及初始化成功后的单声道执行失败。
2. Ready 失败时应精确保留真实 Ready HRESULT；Ready 成功时 Balance 接纳为 0，等待 Completion 后才精确断言执行失败 `E_NOTIMPL`。当前测试在真实 owner gate 内断言 `PublicAudioBalance == ready`，随后依据 `ready < 0 ? ready : 0x80004001` 精确检查失败通知、State、Failure 和重复调用。没有生产 HRESULT 映射或多结果宽容断言。
3. 既有确定性失败 owner fixture 用真实缺失目录 `0x80070003` 验证错误、target、清理及重复调用保留；此项修正与新增边界由上述单项报告说明，本次没有重跑该 fixture，也没有重新审查全部生产实现。

本次另完整亲读 `final-related-{x64,x86}/TestResults/public-audio.json`：两侧 Ready 都为 `-2147023728 (0x80070490)`，`GetDefaultAudioEndpoint(render,console)=0x80070490`、`ActiveRenderEndpointCount=0`、`audioEvents=[8]`、`initiallyPaused=true`、`submittedFrames=0`、`completion=true`、`registryRemoved=true`。PCM 为单声道 8000Hz/16bit，OutputPath NativePCM。两侧产品 MVID `6b900e0d-70cd-4f65-b1cd-7256f10bc7ce`、SHA256 `E8CEF44B49CF62707FEF0FD42E845D3F6014669B1C5CB9192D4EE5EADB2CC737`。

因此本环境证明的仍是实际无设备初始化失败及错误保留/清理合同，不是 Ready=0 分支执行证明，也不是设备成功、可听输出或声学等价认证。

## 历史、未完成门与唯一下一任务

历史失败不可删除或改写为通过：旧 related 69/81、扩大 190 后失败、A 树 x64 180/190 与 x86 179/190、serial-fixed 各181/190，以及相对 TRX 路径缺失、NETSDK1152、COM 参数错误等仍归原轮次。最新 194/194 与 45/45 只覆盖本文明确路径和集合，不证明历史原件消失，也不能移绑旧 Native 绿。此前报告及 current 下旧段保留为历史；本文和三个入口顶部的最新摘要优先。

- **DeviceBlocked**：不重试设备；真实 Ready 成功与非零输出未验收。
- **audio 非 0/1 DSP 未实现**：目标接纳/缓存及失败生命周期通过不等于实际任意率播放实现。
- **Native 最终未验收**：按本次用户交接，最终 x64 结果在 `artifacts/rate-target/current-final-native-x64/Results`，尚未核读；x86 已 AOT 发布但 harness 未执行。本次未读取该 Results、未发布、未执行；这两条是交接来源，非本次原件核实结论。旧 `FinalTreeNativeNotRun` 统一修正为 `FinalTreeNativeUnvalidated`，避免将 x64 已有待核结果描述成确定未运行。
- 下一任务仅 Native：先核读 x64 既有 Results 的严格 gates、original/repeat/candidate 六业务原件、模块/父门、firstDiff 与所有进程退出/timeout/drain；再在另行任务范围完成 x86 harness 与同标准核读。冻结程序/runtime/input/config/序列，不引入候选补偿、fallback、角色分流，不将已发布当作已执行。两架构完整门未核齐前保持 OverallOpen，不认证发布或完全替换。

clockUI 未在本次读取原件，也未新增其数值或独立报告；related 最新总数不能代替对该单项历史修正的独立核读。
