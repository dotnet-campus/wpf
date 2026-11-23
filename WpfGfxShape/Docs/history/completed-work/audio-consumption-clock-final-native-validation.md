# 消费时钟最终新树 Native 双架构验证

## 当前结论与来源

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

消费时钟最终新树 Native 已在前序实际运行，非 NotRun、非仅发布。本轮只核既有收据并写文档，不运行、不调查源码、不子委派、不使用终端或脚本。所有测试事实来源为前序执行与独立核读子智能体及本轮明确列出的原件核读，不是用户确认；不把历史树的绿移绑到新树。

[Related / COM 前序核读记录](audio-consumption-clock-related-com-validation.md)：双架构 Related 各222/222、完整 Counters 其余0、process-exit0（x64 PID9472、x86 PID2624）；COM filtered 各45/45、完整 Counters 其余0、supervision OSexit0，无超时或取消、输出已收集且排空超时均false、SupervisorError=null。222=原194精确 related filter 加 timeline28，不叠加历史96或定向28；COM不是full。该记录中的 Native NotRun / 下一任务现归历史，由本报告覆盖，本轮不改写其原记录。

## Native 结果与证据位置

路径以项目根 `WpfGfxShape/` 为基准：`artifacts/audio-consumption-clock-final/readback/native-{x64,x86}/Results/`。

|架构|comparison / audit|firstDiff / totalDiff|official / candidate / harness machine|
|---|---|---|---|
|x64|均 passed=true|-1 / 0|均 Amd64|
|x86|均 passed=true|-1 / 0|均 I386|

- x64：[comparison](../../../artifacts/audio-consumption-clock-final/readback/native-x64/Results/comparison.json)、[audit-summary](../../../artifacts/audio-consumption-clock-final/readback/native-x64/Results/audit-summary.json)、[Results目录](../../../artifacts/audio-consumption-clock-final/readback/native-x64/Results/)。
- x86：[comparison](../../../artifacts/audio-consumption-clock-final/readback/native-x86/Results/comparison.json)、[audit-summary](../../../artifacts/audio-consumption-clock-final/readback/native-x86/Results/audit-summary.json)、[Results目录](../../../artifacts/audio-consumption-clock-final/readback/native-x86/Results/)。

两 comparison / audit 的 passed、firstDiff=-1、totalDiff=0 与全部 gate 为前序独立核读结果；本轮补读 audit 身份头及90–108行差异/门尾，不冒称重新逐字段核读整份 comparison。architecture、uniqueGfx、actualNative、harness、模块哈希、父及 observer 前后零gfx等门均真。三侧沿用同冻结程序、private runtime10.0.13、输入/配置/调用顺序，original→repeat→candidate独立唯一gfx，角色仅DLL及证据目录；无双加载、fallback、候选补偿或协议分流。模块观察为采样，不是连续拦截。

## 本轮补核的7份完整小进程收据

表中路径相对 readback 下对应 `native-x64/` 或 `native-x86/` 目录；全部8或10行已完整读取。父收据超时键名为 `timedOut`，其余为 `timeout`，不混写实际字段。

|架构 / 文件|PID|父 / observer PID|exit|超时字段及值|reaped|drained|
|---|---|---|---|---|---|---|
|x64 / Results/parent-process.json|10332|observerPid=3704|0|timedOut=false|true|true|
|x64 / Results/audit-process.json|7412|parentPid=3704|0|timeout=false|true|true|
|x86 / Results/parent-process.json|1252|observerPid=7632|0|timedOut=false|true|true|
|x86 / Results/audit-process.json|6772|parentPid=7632|0|timeout=false|true|true|
|x86 / Results/original-process.json|13144|parentPid=1252|0|timeout=false|true|true|
|x86 / Results/original-repeat-process.json|676|parentPid=1252|0|timeout=false|true|true|
|x86 / Results/candidate-process.json|5792|parentPid=1252|0|timeout=false|true|true|

x86三业务 `killError=null`；original/repeat selected为同任务 Reference DLL，candidate为 Native DLL。前序已核 x64三业务退出；该三份结果沿用前序独立核读，不冒称本轮重新读取。因此十份进程退出/超时/回收/排空闭环由前序三份加本轮七份构成，均exit0、无超时、reaped/drained=true。

## 六媒体原件的人工读取边界

本轮对两架构的 `original-media.json`、`original-repeat-media.json`、`candidate-media.json` 六份均读取1–61行及1360–1397行（文件尾）。**不是长行全文逐字人工核读，也不是六份60项操作全部逐项人工审查；完整逐字段比较由既有 audit 负责。**

原件直链：x64 [original](../../../artifacts/audio-consumption-clock-final/readback/native-x64/Results/original-media.json) / [repeat](../../../artifacts/audio-consumption-clock-final/readback/native-x64/Results/original-repeat-media.json) / [candidate](../../../artifacts/audio-consumption-clock-final/readback/native-x64/Results/candidate-media.json)；x86 [original](../../../artifacts/audio-consumption-clock-final/readback/native-x86/Results/original-media.json) / [repeat](../../../artifacts/audio-consumption-clock-final/readback/native-x86/Results/original-repeat-media.json) / [candidate](../../../artifacts/audio-consumption-clock-final/readback/native-x86/Results/candidate-media.json)。

六份头部均为 `E2E-media-audio-rate-preflight-v1`，failureStage/exception=null、exitCode=0，无像素/媒体资产；场景是11独立player、无Open、60操作。抽读操作1 Default缓存1、操作2 Set(0.5)输入及缓存同3FE0000000000000且不抛异常；末操作60 Close-ApplicationIdle不抛异常、缓存回1（3FF0000000000000）。场景还包括Pause/Play、负数、无穷、正负零、Epsilon、MaxValue、NaN及每episode Close，完整操作/异常/缓存一致性由audit比较。

六份尾部均 mediaEvents=[]、mediaContractPassed=true，mediaLifecycle为 opened=false、effectiveRate=Unknown、dspValidated=false、episodes=11、closed=true、handlersReleased=true。ApplicationIdle仅采样，不是native应用完成屏障；callbackDrain记录Close及采样、handler释放、dispatcher/finalizer drain，不认证未来永无事件。

## 验证边界与剩余工作

Native本次通过只认证最终消费时钟新树上的公开Rate前置合同，不直接证明消费clock实际接入/消费推进，也不证明非0/1 DSP、真实设备输出或保音调。消费时钟定向测试及实现交接另见[首切片记录](audio-rate-consumption-clock-first-slice.md)，不得将无Open preflight当其端到端证明。

DeviceBlocked承接历史端点0 / 0x80070490，本轮不重试、不认证设备成功；audio非0/1 DSP仍未实现，OverallOpen。下一开发方向仍为另行授权的真实音频Rate/DSP，不再将本次最终Native列为未跑或待验证。历史失败、缺失和旧NotRun保留原树归属，不删除、不反向认证。

本轮交付仅本报告及 current四页、两规格页、消费时钟首切片记录共8文件的编辑与回读；源码、构建、测试、发布、沙箱执行、终端、脚本、子委派均0。
