# Balance 百分量化独立复核与交付闭环

**BalanceQuantizationImplemented / ManagedBothArchPassed / NativeFailed（非Balance验收） / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

## 范围与源码结论
独立读取生产 WasapiSharedOutput.cs、IndependentAudioPlaybackOwner.cs、IndependentMediaIdentity.cs，正式 IndependentAudioBalanceBoundaryTests.cs 与 SandboxTestEntryPoint.cs，以及上游 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/{WmpPlayer.cpp,wmpstateengine.cpp,util.inl}`。本次未发现确定需追加修复的bug，生产/测试源码0改，不实施Rate DSP。

- WasapiSharedOutput.BalanceGains 在有限[-1,1]校验后唯一执行 `(int)(value * 100 + 0.5) / 100.0`。上游WmpPlayer.cpp SetBalance执行 `long((dblBalance * 100) + 0.5)`；Windows C++ long和C# int均32位，在有效输入中中间值[-99.5,100.5]，向零截断一致、无溢出。-1→-99、-0.5→-49、+1→100。这不是对上游NaN/越界转换行为的等价声明：候选仍提前拒绝非有限/越界。
- identity缓存、owner.InitialBalance、SetBalanceAsync队列都保留原始double。RenderCore初始147行和后续189行共同调用ApplyBalance→BalanceGains，一次量化，不把结果写回目标或再次量化。负值重复量化会漂移，本实现无该落点。
- ApplyBalance量化前拒绝mono原始非0：即使-0.005量化为0仍E_NOTIMPL；mono0走实际SetAllVolumes。AudioPcmFormat及服务通道匹配仍拒绝>2。已完成失败命令返回原HRESULT、不更新缓存；异步接纳目标不等于已应用。
- 线性左右衰减只是当前实现合同。量化匹配不证明WMP连续gain曲线、mono或声学等价，尤其-1实际量化后右侧0.01，不应继续写“满左”。Volume乘积算术不证明硬件静音恢复。

## 测试覆盖的准确边界
新增10参数测试不是纯公式：真实COM预开目标缓存→owner初值属性，并反射调用生产ApplyBalance，固定失败ABI记录器读取SetAllVolumes双声道参数且返回E_FAIL；后续反复COM设置读取原始缓存再调用同一生产ApplyBalance。包括负端点、正端点、负舍入、半百分边界及重复目标。

但测试未把owner装配为成功播放中的_audioOwner，后续没有通过真实owner命令队列消费至ABI；初值也未通过成功RenderCore设备初始化。测试名中的InitialAndRepeated不应扩大成端到端初始/连续队列覆盖。其他失败owner、初始化失败、Close/退出队列收束回归只证失败路径。成功Opened后的非零Balance/连续更新、Volume0恢复、Seek Reset后gain保持、切源/Close成功输出均NotRun。

## 四份最终managed证据（均亲读Counters及退出收据）
路径相对 `WpfGfxShape/artifacts/balance-quantized/`：

|目录|TRX|total/executed/passed/failed|process-exit.json|
|---|---|---|---|
|final-x64-targeted/TestResults|balance-quantized-targeted.trx|44/44/44/0|X64，PID11596，exitCode0|
|final-x86-targeted/TestResults|balance-quantized-targeted.trx|44/44/44/0|X86，PID4860，exitCode0|
|final-x64-related/TestResults|balance-quantized-related.trx|97/97/97/0|X64，PID10764，exitCode0|
|final-x86-related/TestResults|balance-quantized-related.trx|97/97/97/0|X86，PID5696，exitCode0|

四份runtime均.NET10.0.13；error/timeout/aborted/notExecuted/notRunnable均0。相关97包含定向44，不能相加。前三份为前序执行，本次仅补最终x86相关；早期无exit收据的同名非final结果不替代这四份。

定向filter：`FullyQualifiedName~IndependentAudioBalanceBoundaryTests`。
相关filter：`FullyQualifiedName~IndependentAudioBalanceBoundaryTests|FullyQualifiedName~IndependentAudioPlaybackOwnerTests|FullyQualifiedName~IndependentAudioPositionTests|FullyQualifiedName~WhenPublicAudioSeek|FullyQualifiedName~IndependentMediaControlsTests|FullyQualifiedName~IndependentMediaControlGenerationTests|FullyQualifiedName~IndependentMediaCloseQueryTests|FullyQualifiedName~IndependentMediaNullPresenceTests`。

本次专用发布：现有Tests项目 Release/win-x86、self-contained、EnableMSTestRunner=true、DefineConstants=SANDBOX_TEST_ENTRY_POINT、RuntimeFrameworkVersion=10.0.13，默认既有发布目录，无输出配置修改。发布成功，仍有既有CA1416等warning，不称零warning。沙箱只执行已编译WpfGfxShape.Tests.exe，上述相关filter和TRX参数；显式outputRelativePath=TestResults，实际返回final-x86-related/TestResults。未请求runtime/DLL/source/全包/全manifest回传，未盘点/清理/移动artifacts。

## Native双架构：严格Failed，不是Balance验收
证据：[x86 audit](../../../artifacts/balance-quantized/native-x86/Results/audit-summary.json)、[x64 audit](../../../artifacts/balance-quantized/native-x64/Results/audit-summary.json)。各目录的parent-process.json、audit-process.json、original-process.json、original-repeat-process.json、candidate-process.json均逐份亲读；六media原件的Failed事件亦定向读取。

两架构均passed=false；case为media-audio-initialize-close-v1，sceneInput明确不含Balance/Rate/Play/Seek。oracle mediaOperations/mediaEvents稳定；candidate两项均不等，不能用totalDiff0（无像素）宣布通过。original/repeat均FileNotFoundException 0x80070002，inner0xC00D0FEA；candidate COMException 0x80070490。三侧业务exit0/0/0，父/audit=1/1；全部无超时、reaped/drained=true。

x86业务PID2072/2284/13300、父12508、audit6364；x64业务11668/10288/9380、父6508、audit1168。审计各角色architecture/uniqueGfx/actualNative/harness和eachModuleHash/packageManifest均true，父/observer前后noWpfGfx均true。证据支持同冻结harness/runtime/固定输入和调用顺序、只选择DLL及证据目录；module观测是采样，不宣称连续拦截。未双加载/fallback/补偿/协议分流，不改expected/宽容判据、不重跑同一失败。此初始化失败既不认证非零Balance成功，也不认证完整替换。

## 真实设备：DeviceBlocked
[x86设备证据](../../../artifacts/balance-quantized/device-x86/TestResults/audio-position-device.json)及[x64设备证据](../../../artifacts/balance-quantized/device-x64/TestResults/audio-position-device.json)均亲读：GetDefaultAudioEndpoint=0x80070490、ActiveRenderEndpointCount=0、SubmittedFrames=0。各device.trx Counters为total/executed1、passed0、failed1，error/timeout/notExecuted0。TRX RunInfo记录MTP退出指示2，但没有独立明确OS exit收据，OS exit仍Unknown，不虚构。无端点不重试。成功设备控制及听感仍NotRun，旧AVI缺件/硬输出/full/AV红不抵销。

## 后续唯一主任务：audio非0/1 Rate合同决策后实施
已核源码：identity初始audio选择及BeginPlay对非0/1返回E_NOTIMPL；0/1仅Pause/Resume。上游wmpstateengine.cpp:3723–3755在状态线程调用IWMPSettings.put_rate；util.inl:26–39把NS_S_WMPCORE_COMMAND_NOT_AVAILABLE转WGXERR_AV_UNEXPECTEDWMPFAILURE，其余HRESULT原样传播。因此不能把“设备不支持”静默当S_OK，候选当前E_NOTIMPL也不是已证上游逐值等价。

[官方IWMPSettings.rate文档](https://learn.microsoft.com/en-us/previous-versions/aa391509(v=vs.85))本次取得正文：WMP可能选择保音调、不保音调或无音频模式，取决于格式/位置/OS等；部分媒体不能改速，需isAvailable。例子的0.5–2只是控件范围，不是通用audio支持合同；视频格式范围也不能移用为候选纯audio参数。文档不保证统一保音调。IAudioClockAdjustment.SetSampleRate为shared-mode要求（既有已核文档），API存在不证明WMP兼容，也不等于time-stretch。

实施前必须明确：首批媒体/PCM格式、保音调必需还是允许变调、有限正rate的具体支持集合与边界、unsupported的同步/异步HRESULT及状态保持、0暂停/1恢复合同。现有材料不能替产品决定数值。决策后才选择resampling/time-stretch和依赖；先补可离线验证的DSP/分段clock/取消与排空测试，再原MTA接线。Position应以Seek锚点和已消费输出clock分段rate积分，Pause冻结，Seek/Reset清旧DSP状态；不得顺带扩展AV或改既有Seek时基。设备门待有端点再执行，不循环探测求绿。

本次执行账：publish1成功（含编译）/sandbox1（97/97，exit收据0）/独立build0/dotnet-test0/Native重跑0/设备重跑0/终端脚本0/委派0。交付完成仅指量化独立复核及证据/文档闭环，非媒体完整验收。下一入口：[next-code-task](../../current/next-code-task.md)。
