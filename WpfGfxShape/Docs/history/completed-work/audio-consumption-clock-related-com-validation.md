# 消费时钟新树 related / COM 双架构验证记录

## 来源与范围

事实来源为前序执行与核读子智能体报告，不是用户确认。本轮仅文档编辑及回读，不重新核读测试原件，不调查源码、不运行、不委派、不使用终端或脚本。以下结果仅绑定 `audio-consumption-clock-final` 新树；历史记录保留，不将历史 Native 绿移绑到新树。

## 新树结果

|门|x64|x86|
|---|---|---|
|Related|222/222，process-exit 0，PID9472|222/222，process-exit 0，PID2624|
|COM filtered|45/45，supervision OSexit 0|45/45，supervision OSexit 0|
|Native|NotRun|NotRun|
|设备|历史 Blocked|历史 Blocked|
|非0/1音频 DSP|未实现|未实现|

Related 两架构完整 Counters 均为 total=executed=passed=222；COM filtered 两架构均为 total=executed=passed=45。四份完整 Counters 其余字段均0：failed/error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending。

222 为原194精确 related filter 加 timeline28；不与历史96或定向28再次相加。COM 仅为 filtered，不宣称 COM full。

两架构 COM supervision 均为：OSexit=0、TimedOut=false、Cancelled=false、OutputCollected=true、OutputDrainTimedOut=false、OutputDrainCancellationTimedOut=false、SupervisorError=null。

## 证据位置（前序已核读，本轮未重新核读）

工作区路径根为 `WpfGfxShape/artifacts/audio-consumption-clock-final/readback/`：

- [related x64 TRX](../../../artifacts/audio-consumption-clock-final/readback/related-x64/TestResults/related.trx)、[process-exit](../../../artifacts/audio-consumption-clock-final/readback/related-x64/TestResults/process-exit.json)。
- [related x86 TRX](../../../artifacts/audio-consumption-clock-final/readback/related-x86/TestResults/related.trx)、[process-exit](../../../artifacts/audio-consumption-clock-final/readback/related-x86/TestResults/process-exit.json)。
- [COM x64 supervision](../../../artifacts/audio-consumption-clock-final/readback/com-x64/TestResults/supervision.json)、[嵌套 child.trx](../../../artifacts/audio-consumption-clock-final/readback/com-x64/TestResults/TestResults/child.trx)。
- [COM x86 supervision](../../../artifacts/audio-consumption-clock-final/readback/com-x86/TestResults/supervision.json)、[嵌套 child.trx](../../../artifacts/audio-consumption-clock-final/readback/com-x86/TestResults/TestResults/child.trx)。

## 当前结论与下一任务

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / FinalTreeNativeNotRun / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

下一任务为消费时钟新树 Native 双架构最终验证，本轮不执行。设备沿用历史端点0/0x80070490 Blocked，不重试；消费时钟及 filtered 测试通过不等于真实音频非0/1 DSP或保音调认证。旧194、96、28、COM及Native结果继续保留各自历史归属。
