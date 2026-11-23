## 当前兼容摘要：PCM 音调政策待决

[PCM 首切片 decision-blocker](../history/completed-work/audio-rate-pcm-first-slice.md)已核实际生产链及公开系统处理能力。系统Resampler不等于WMP保音调；WMP允许依环境选择不同输出模式，缺目标PCM的Opened声学oracle，不能推导通用0.5–2范围。公开非0/1继续Unsupported，不加入未使用processor或假sink。

**DecisionBlocked / AudioNonZeroOneDspNotImplemented / DeviceBlocked / OverallOpen**。本轮仅调查与文档，生产/测试修改0，定向/Related222/COM45/Native及本机DSP执行均NotRun，无新TRX/exit；设备历史Blocked不重试。唯一具体兼容例外问题与缺失矩阵见报告，不拿历史绿认证DSP。

## 历史兼容摘要：消费时钟最终新树有限验证通过

**RelatedBothArch222Passed / ComFilteredBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

[最终Native核读报告](../history/completed-work/audio-consumption-clock-final-native-validation.md)：双架构Related各222/222 exit0、COM filtered各45/45监督OSexit0，新树Native实际comparison/audit均passed=true、firstDiff=-1、totalDiff=0，身份Amd64/I386且全部gate真。测试事实来自前序执行/独立核读子智能体，非用户确认；本轮补核7份完整process均exit0、无超时、reaped/drained=true。六媒体原件读头尾及必要操作/生命周期，非长行全文逐字，完整逐字段audit负责。

此绿仅为无Open Rate前置合同，不证明消费clock、非0/1DSP、真实设备、保音调或整体替换；opened=false/effectiveRate=Unknown/dspValidated=false。DeviceBlocked承接历史端点0/0x80070490不重试，非0/1DSP仍未实现，OverallOpen。下方旧当前/NotRun/失败均保留历史，不能反向认证旧树。本轮只读收据及8文档编辑回读，运行/源码调查/子委派/终端脚本0；下一方向另行授权真实音频Rate/DSP。

## 以下为历史审查摘要（不覆盖置顶）

## 最新权威摘要（覆盖下方历史状态）

**RelatedBothArch194Passed / ComBothArch45Passed / NativeRatePreflightBothArchPassed / DeviceBlocked / AudioNonZeroOneDspNotImplemented / OverallOpen**。

依据监督者转交的前序记录（Related/COM 最终统计来自前序执行子智能体的 TRX/收据核读，Native 结果来自前序独立审计子智能体）：[最终 Native 报告与读取边界](../history/completed-work/rate-target-final-native-validation.md)。Related双架构194/194 exit0、COM双架构45/45监督OS exit0；最终 Native 双架构 comparison/audit passed=true、firstDiff=-1、totalDiff=0，各门及十份退出/回收/排空通过。opened=false、effectiveRate=Unknown、dspValidated=false，不认证实际音频非0/1 DSP、设备或整体替换。下一任务是真实音频Rate实现，不把preflight当DSP。下方旧未完成状态及失败仅作历史，保留不删；本次未重新核证，终端/脚本0。

# 媒体公开语义兼容性审查

## 最终审计：当前兼容结论仍开放

**RateTargetUnvalidated / RelatedBothArchFailed / FinalTreeNativeNotRun / DeviceBlocked / OverallOpen**。

Rate目标模型及Open完成边界独立审查尚未完成，不认证发布、不声称完全替换。最终B树Open等待自身提交的延迟Rate控制完成，未改Paused断言、未增加测试补偿等待；这不是本轮源码修改。本轮源码0改，构建/测试/发布/沙箱0，仅七文档审计与回读。

[权威完整报告](../history/completed-work/rate-target-independent-closeout.md)记录版本与全部失败：A树（结果目录修正后、Open最新边界修改前）related x64 180通过10失败/190 exit2、x86 179通过11失败/190 exit2，x86额外reopen Position0→55；B树仅x64局部12/12 exit0。证据为`artifacts/rate-target/repair-{x64-related,x86-related,x64-reopen}/TestResults/`内`related.trx`/`reopen.trx`及`process-exit.json`，三份完整Counters/全部失败Message/退出已核。B双架构related/COM/Native全部NotRun，旧Native记录绿和旧COM各45/45不得移绑。

A的Paused→Opened、UI代次、clock偏移、四项错误码差异、帧终态失败、direct COM负率和关闭后接纳冲突均保留，未知唯一根因Unknown，不凭摘要归因旧缺陷或环境、不改expected。最新12绿不代表这些失败全部修复或x86已验证。同步目标接纳与异步实际率应用分层仍需独立证明。

Balance量化已完成，独立历史`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`定向各44/44、相关各97/97（含44）、四exit0仅认证当时局部量化，不被Rate修改冒认证、不代表真实设备声学等价。DeviceBlocked承接不重试，audio非0/1 DSP/成功非零Balance输出/full/ABI/旧AVI/硬输出/AV仍开放。

先前filter81→190扩大和相对TRX目录错误已记录，SandboxTestEntryPoint现修路径，旧失败/缺失不删除。下一仅另行授权单失败诊断最小修复，再同一最终树双架构related→COM→Native严格对照与六业务全文独立审查；不暗示计划完成。

## 以下为历史失效审查记录（不认证最终树）

## 当前Rate-target：有限验证未完成，禁止整体Passed

权威事实见[独立报告](../history/completed-work/rate-target-independent-closeout.md)。本轮生产/测试源码0改；目标模型已实施，不再将闭态目标接纳列为未开发。0只Pause、保留最后非零Rate，Close重置隔离，Open/同源/切源、失败目标与同步接纳/异步应用错误层分别审查；不声称应用率已支持。

定向x64/x86各13通过0失败、完整Counters其余0、exit0；正式COM各45通过0失败、完整Counters其余0、监督exit0。Native final-native-{x64,x86}/Results记录comparison/audit Passed、gate真、firstDiff=-1，六业务0/0/0、父/audit各0/0，十退出收据全文已核，无超时且回收排空。六业务原件及转义操作全文尚未完整独立核读，明确IndependentReviewIncomplete。

本轮扩大related双架构各190执行180通过10失败，进程记录exitCode2，完整TRX因相对目录写到沙箱任务外未回传；不是原81精确集合最终重跑。旧69/81、两次NETSDK1152、首次COM参数错误保留。失败态视频有限目标接纳断言有WmpPlayer/UpdateState上游依据；切源暂停断言不能凭模型追绿，本轮reopen仍实际Opened而失败。其余帧观察、连续clock、DeviceBlocked错误分层及回调失败均在报告逐项列出，未全部确定唯一根因或修复，故ManagedRelatedBothArchFailed/OverallOpen。

预开无Open不能证明DSP/设备，audio非0/1仍未实现；DeviceBlocked不重试。Opened后Rate/DSP/声学/全量ABI/full/旧AVI/硬输出/AV本轮NotRun。保持同冻结程序/runtime/input/config/顺序、三角色独立唯一gfx与父零gfx、角色只DLL及证据目录，无fallback/补偿/分流；本轮publish3成功/sandbox3，未用终端脚本或其他子智能体、未整理移动清理artifacts或改输出配置。

## 以下为历史轮次

## 当前Rate推进：preflight已执行并独立闭环

**RatePreflightImplemented / ManagedBothArchPassed / NativePreflightBothArchFailed / OracleStable / BalanceQuantizationImplemented / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

完整依据见[Rate合同](audio-rate-contract-and-first-slice.md)与[独立报告](../history/completed-work/audio-rate-preflight-independent-closeout.md)。前位新增五份harness/测试源码已审阅，本轮生产/测试源码0改；追加执行0、文档7份，不挪旧绿。双managed完整TRX Counters各34/34其余全0，supervision OS退出0；Native双架构严格Failed，oracleStable/metadataGate/moduleGate/parentGate=true，六业务exit0、父/audit各1/1，无超时、回收排空。各业务唯一gfx，父observer前后零gfx，同冻结程序/runtime10.0.13/输入配置/顺序，无角色业务分流/等待补偿/fallback。

首差异第45条episode8未Open置+Infinity，官方/repeat返回成功，候选NotImplementedException/80004001；三侧公开缓存同+Infinity。MediaPlayerState先缓存后提交且只拒NaN，WmpPlayer/UpdateState为目标接纳，DoRateArc put_rate才是实际应用；候选BeginPlay提前拒非有限值导致同步错误层差异，不是getter缓存bug。后续NaN及paused NaN→Play相等、Close回1，无第二真实操作差异。禁止回滚公开缓存或全局放开非有限owner执行追绿；下一最小生产任务是闭态无owner目标接纳/Close与Open代次及错误分层，新树必须双架构验。

六业务各11player/60操作、事件空；opened=false/effectiveRate=Unknown/dspValidated=false，不是audioDSP/Opened设备成功。端点0/80070490维持DeviceBlocked，本轮未重试，Opened后Rate/DSP仍NotRun。Balance百分量化已完成但设备非零连续路径未证，旧AVI/硬输出/full/AV红保留。前位首次x86架构门拒绝、managed缺aot.sha256初始化失败、专用test因MTP/VSTest失败及完整执行账均见独立报告，不以最终绿遮掩。

## 历史：Rate规格交付（下段尚未实施/NotRun已被上述结果取代）

[Audio Rate可执行前置合同与首个实施slice](audio-rate-contract-and-first-slice.md)为本次Rate事实源。已核WPF默认1、负数夹0、getter目标缓存、setter先缓存后提交、paused延后提交、成功Close重置、切源公开缓存保持及native目标/应用错误分层；这些不再交用户决定。现有media-speed-ratio-v1为纯视频，不是audio证据；下一新增无设备三侧共同preflight业务，x86/x64 Native本次均NotRun（场景尚未实施），不以未Opened接纳认证DSP。Opened后门仍DeviceBlocked，不重跑无端点初始化。首slice无需用户决定；后续先采官方格式/rate/输出oracle，不猜DSP或参数。本轮执行0、生产/测试源码0改，旧证据不升级。

## Balance独立复核摘要（以下Rate待决策措辞由上述新合同收敛）

**BalanceQuantizationImplemented / ManagedBothArchPassed / NativeFailed（非Balance验收） / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

独立源码及小证据复核完成；详见[完整闭环报告](../history/completed-work/balance-quantization-independent-closeout.md)，当前恢复以[current](../current/current-recovery.md)为准。下方旧状态/旧计数均为历史，不认证当前树。

- 唯一量化在WasapiSharedOutput.BalanceGains：有限[-1,1]内`(int)(value*100+0.5)/100.0`与上游WmpPlayer.cpp的Windows long向零截断一致；-1→-99、-0.5→-49、1→100。identity缓存/owner初值/命令均原始double；初始及后续ApplyBalance共用单点，无重复量化或量化回存。mono原始非0量化前E_NOTIMPL，>2拒绝未变。本次无确定bug需修，生产/测试源码0改。
- 当前线性曲线在-1的gain实际(1,0.01)，不再称精确满左。量化兼容不证明WMP gain曲线、mono或声学等价。新增10参数为真实COM预开缓存/owner初值及真实ApplyBalance固定失败ABI记录器，不模拟设备成功；后续未经过成功owner队列消费，成功RenderCore初始化仍仅源码证据。
- 四份final TRX Counters及process-exit.json均亲读：x64/x86定向各44/44，相关各97/97（含44，不相加），failed/error/timeout/notExecuted0；四exitCode0/runtime10.0.13。证据`artifacts/balance-quantized/final-{x64,x86}-{targeted,related}/TestResults/`，TRX分别balance-quantized-targeted.trx、balance-quantized-related.trx。本次仅补最终x86相关，publish1成功（既有warning）/sandbox1，PID5696/exit0；其他三份复用前序最终证据。
- 双Native `native-{x64,x86}/Results/audit-summary.json`均passed=false，mediaOperations/mediaEvents严格不同、oracle稳定。六业务进程退出0，各父/audit1/1，无超时且回收排空；三侧收据/父/audit亲读。原版/repeat Failed FileNotFoundException80070002(inner C00D0FEA)，候选COMException80070490，六media原件对应事件已定向核读。各角色唯一gfx/身份/harness检查通过，监督前后零gfx；模块采样不扩为连续拦截。此media-audio-initialize-close-v1明确无Balance/Rate/Play，不能认证非零Balance或完整替换，不再写Pending，不重跑/改expected追绿。
- 双设备 `device-{x64,x86}/TestResults/audio-position-device.json`均GetDefaultAudioEndpoint80070490、ActiveRenderEndpointCount0、SubmittedFrames0；device.trx各1执行0过1败。TRX内MTP退出指示2不冒充独立OS exit（Unknown）。无端点保DeviceBlocked、不重试；非零/连续Balance、Volume0恢复、Seek/切源/Close成功输出仍NotRun。旧AVI/硬输出/full/AV/听感红继续保留。
- 后续audio非0/1 Rate仍E_NOTIMPL，0/1仅暂停恢复。上游DoRateArc经put_rate和IsSupportedWmpReturn：COMMAND_NOT_AVAILABLE转WGXERR_AV_UNEXPECTEDWMPFAILURE，其余HRESULT原样；不支持不能假成功。[官方rate正文](https://learn.microsoft.com/en-us/previous-versions/aa391509(v=vs.85))本次取得，WMP可能保音调/变调/无音频，依媒体等因素；0.5–2只是例子控件范围，不是通用audio合同。首批格式、保音调要求、具体正rate集合/范围及unsupported同步/异步错误与状态保持须先决策，不猜产品参数。本任务未实施DSP；后续先离线DSP/分段消费clock/取消排空，再原MTA接线，不扩大AV或改既有Seek时基。
- 历史回传过大根因Unknown，不能凭父目录含Package或发布文件推断传输污染。本次显式outputRelativePath=TestResults，实际返回final-x86-related/TestResults，不请求runtime/DLL/source/全包/全manifest，不盘点清理移动artifacts或改输出配置。独立build/dotnet-test/Native重跑/设备重跑/终端脚本/委派0。

## 历史：量化前Balance真实输出最小slice（严格兼容仍Partial）
**BalanceOutputImplementedPartial / ManagedBothArchPassed / NativeBothPending / DeviceBlocked / AudioRatePartial / OverallOpen**。
生产仅改 IndependentAudioPlaybackOwner、WasapiSharedOutput、IndependentMediaIdentity；正式Tests仅改原BalanceBoundary及owner测试。无新工程/NuGet/抽象/模拟sink/生产测试钩子，未动AV、Rate DSP、Seek时基/defaultasync/role。

### SDK事实与实际实现
本机 `C:\Program Files (x86)\Windows Kits\10\Include\10.0.26100.0\um\Audioclient.h` 2187–2286及Audioclient.idl 1394–1476亲读：IID `93014887-242D-4068-8A15-CF5E93B90FE3`，继承IUnknown，槽3 GetChannelCount(UINT32*)、4 SetChannelVolume(UINT32,float)、5 GetChannelVolume(UINT32,float*)、6 SetAllVolumes(UINT32,const float*)、7 GetAllVolumes(UINT32,float*)；shared/basetyps.h确认STDMETHODCALLTYPE为__stdcall。idl明确SetAllVolumes数量必须等于GetChannelCount。复用现有delegate* unmanaged[Stdcall]，采用一次SetAllVolumes，不做逐channel部分成功组合。
原MTA GetService获取streamVolume，GetChannelCount匹配客户端sourceFormat；InitialBalance在Start/NotifyOutputReady前真实调用，失败沿原Ready/Completion及pending队列收束；后续Balance命令执行SetAllVolumes后才TrySetResult，Close取消后原finally同线程Release(streamVolume)，先于client/CoUninitialize。官方[IAudioStreamVolume](https://learn.microsoft.com/en-us/windows/win32/api/audioclient/nn-audioclient-iaudiostreamvolume)确认仅shared、通道gain与session master等因子相乘、Release须在GetService线程。Volume继续原ISimpleAudioVolume.SetMasterVolume，不改endpoint全局。
stereo采用明确局部合同left=1-max(0,b)、right=1+min(0,b)，clip[0,1]，-1满左/0中性/+1满右；不是WMP精确curve承诺。mono0实际SetAllVolumes(1,[1])，非0 E_NOTIMPL；>2继续格式拒绝。identity不再把所有合法Balance含0假unsupported，缓存初值真实传owner；后续COM为异步接纳，owner任务才是native完成，失败既有事件报告；已完成失败返回原HRESULT、不更新目标。观察完成额外校验sourceGeneration，保留controlGeneration，完成不回写目标缓存。
已知映射差异：上游WmpPlayer.cpp:408,426实际把long(value*100+0.5)提交目标，-1→-99、-0.5→-49；当前IndependentMediaIdentity:971,976→owner:106→WasapiSharedOutput:50–63使用未量化double，生产未应用百分量化。现测试只证算术，不能称映射兼容；不为未知曲线发明mapping或删严格对照。WMP官方[Settings.balance](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/wmp/settings-balance)及[IWMPSettings.balance](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/wmp/wmplibiwmpsettings-iwmpsettings-balance--vb-and-c)本次取得文本：stereo、0左右等响及左右单侧描述；抓取丢失负号，两端均显示100，不能当精确符号原文证据。无连续gain曲线或mono合同，因此精确差分未知/Partial，不把量化算术推为gain。

### 本轮真实回归、导出及未完成
正常managed publish2成功，编译正式生产依赖，net10.0/private10.0.13，现有SandboxTestEntryPoint正确StartupObject。串行x64定向→x86定向→x64相关→x86相关，sandbox4均exit0；无独立build/dotnet-test/Native/retry/终端脚本/委派。
定向filter `FullyQualifiedName~IndependentAudioBalanceBoundaryTests`：两arch各34 executed/passed，failed/error/notExecuted0。相关filter `FullyQualifiedName~IndependentAudioBalanceBoundaryTests|FullyQualifiedName~IndependentAudioPlaybackOwnerTests|FullyQualifiedName~IndependentAudioPositionTests|FullyQualifiedName~WhenPublicAudioSeek|FullyQualifiedName~IndependentMediaControlsTests|FullyQualifiedName~IndependentMediaControlGenerationTests|FullyQualifiedName~IndependentMediaCloseQueryTests|FullyQualifiedName~IndependentMediaNullPresenceTests`：两arch各87 executed/passed，failed/error/notExecuted0，包含34不相加。保留范围/Rate/布局/原点/Seek/null/Close等回归，失败owner Balance更新为原80070003；补stereo中性/极值/中间值、WMP百分量化、Volume乘积算术及初始化失败/退出/Close的Balance队列收束。算术仅证算术，失败owner仅证路由，不认证成功输出。
四份TRX Counters完整亲读且失败搜索无命中：`artifacts/audio-balance-output/readback-only-{x64,x86}-{targeted,related}/TestResults/balance-{targeted,related}.trx`。此前记录显式outputRelativePath=TestResults和全新localOutputDirectory；本次没有原始工具回传记录，回传过大根因Unknown，不再由父目录含Package推断发布目录被回传或限定导出失败。工具参数语义：outputRelativePath是远端任务内待拉取路径，localOutputDirectory只是本地保存目录，需以实际返回路径核对。下一sandbox只outputRelativePath精准文件或纯Results，不新建传输工程，不扫/清artifacts。
本轮没有执行真实设备SetAllVolumes，没有新Native产物；生产已改，x86/x64 NativeBothPending，旧绿或旧audioSeek红不移绑。历史端点0维持DeviceBlocked，不重试初始化求绿。旧AVI缺件与硬输出红单列本轮NotRun，无skip/expected隐藏。公开成功设备接线、mono非零、精确WMP曲线、Rate、Seek设备/AV/听感/full均未证，整体Open。下一任务只做公开Balance双架构对照和设备门，见current三页。

### 串行独立复核（本次执行0，生产/测试0改）
未找到确定需修的Balance生命周期bug。源码WasapiSharedOutput:58–63,134–167,326–337确认IID/Stdcall/槽3 GetChannelCount和6 SetAllVolumes，uint数量及float*签名；格式入口只许1/2声道且要求channel count一致，栈上2个float不存在>2越界，mono0只读首项。mono非0虽在GetService之后E_NOTIMPL，但仍经finally Release(streamVolume)，先于client/CoUninitialize，未见该路径泄漏。
owner Run:173–208在正常HRESULT及已捕获异常路径对Ready、Metadata和所有排队TCS作最终收束；Balance命令:185–188,264–267在原生返回后完成，不以入队冒充完成。不声称进程异常或任意清理异常也有保证。
Seek:201–205仅Stop/Reset，未重建client或释放服务；后续Balance/Volume仍使用原接口。Reset后实际gain保留及再次命令有效仍需设备验证。RapidBalance按同一FIFO处理；identity:455–476观察仅更新失败/状态、不回写目标，:961–978只在接纳时更新缓存，已完成负HRESULT直接返回不改目标；异步S_OK不保证已应用，后续失败报告Failed而保留接纳目标是当前合同。Close/sourceGeneration/owner检查隔离旧观察，不会由旧continuation回写新目标；不把通用代次回归当成功音频RapidBalance/切源测试。
定向复读四既有TRX完整Counters，各34/34、87/87且failed/error/notExecuted0，87包含34；核到StereoBalance、UpstreamPercent、EveryAdmittedCommand关键用例。算术/失败owner绿不认证设备，成功RapidBalance、初始非零、Seek/Volume/切源组合待验。本次build/test/publish/sandbox/Native/脚本/委派均0，无重复失败设备循环。
新源码x86/x64 Native仍双Pending；官方曲线未知、mono非0不支持均为真实产品边界。后续最小真实代码差异是audio非0/1 Rate仍未实现，须先定合同再选DSP；AV同步尚未开展，不以Balance功能实现认证官方等价或完全替换。

## 以下为上任务 Balance 边界记录（非本轮，不认证当前生产树）
## 上任务摘要：Balance 合同边界已回归，公开输出当时仍阻塞
**BalanceContractBoundaryTested / BalancePublicUnsupported / AudioRatePartial / DeviceBlocked / OverallOpen**。
本轮生产源码0改；新增正式 `IndependentAudioBalanceBoundaryTests`，不是新Tools/mock工程或生产注入。当前可靠交付为确切源码结论、可执行边界回归及下一规格，不声称完成Balance小slice输出。

### 已核源码及阻塞
上游 `PresentationCore/System/Windows/Media/MediaPlayerState.cs` Balance拒绝NaN，DoubleUtil边界夹取[-1,1]，HRESULT成功后更新缓存；Mute经Volume=0/恢复旧缓存。`WpfGfx/core/av/WmpPlayer.cpp` SetBalance直接越界E_INVALIDARG，以 `long(value*100+0.5)` 入目标，C++向零截断使-1映射-99；Volume相同百分整数映射。`wmpstateengine.cpp` DoBalanceArc/DoVolumeArc在状态线程调用IWMPSettings.put_balance/put_volume；DoRateArc调用put_rate并经IsSupportedWmpReturn。不能从这些代码证明WMP实际衰减曲线、mono行为或把Balance当pan。
当前 IndependentMediaIdentity.SetAudioTarget：无audio owner仅缓存Balance，有owner所有合法值含0均E_NOTIMPL；选择audio时预置非零Balance也失败。Volume走原MTA队列ISimpleAudioVolume.SetMasterVolume。AudioPcmFormat已支持对齐mono/stereo、16-bit PCM/32-bit float、8k–192k，>2通道拒绝，非mono-only。非0/1 Rate在audio owner路径和初始audio选择时E_NOTIMPL；0/1仅Pause/Resume，未实现速率DSP。
官方 IAudioStreamVolume 概述已核：shared-mode流通道音量，与session master等因子相乘，同GetService线程Release；完整SDK IID/vtable/Stdcall/通道数绑定本轮未取得，不猜。旧WMP合同页多次404/500，停止继续拉取；左右曲线/mono未知，因此不实现未经证实gain，也未新增owner Balance命令。此为合同和绑定阻塞，不是硬件缺失能证明实现正确。
官方 IAudioClockAdjustment.SetSampleRate文档明确shared-mode要求，不能误称仅exclusive；这仍不证明WMP Rate兼容，尚需核RATEADJUST标志、APO范围及音调合同。下一规格：明确保音调与rate支持范围后选择resampling/time-stretch、限定mono/stereo转换/format negotiation；Position使用seek锚点加已消费输出clock的分段rate积分，Pause冻结、Seek/Reset清旧DSP延迟与时基，不能简单改设备采样率。完整最小任务见next-code-task。

### 本轮真实回归与边界
正常managed publish2成功（含生产依赖编译），现有SandboxTestEntryPoint/正确StartupObject/private runtime10.0.13。串行x64定向、x86定向、x64相关、x86相关四sandbox，全部exit0。
定向FQN `WpfGfxShape.Tests.IndependentAudioBalanceBoundaryTests` 两arch各19 executed/passed、failed0/notExecuted0；覆盖COM Balance范围/初值缓存/真实失败owner E_NOTIMPL、audio非0/1 Rate拒绝与mono/stereo格式策略。相关filter为 `FullyQualifiedName~IndependentAudioBalanceBoundaryTests|FullyQualifiedName~IndependentAudioPlaybackOwnerTests|FullyQualifiedName~IndependentAudioPositionTests|FullyQualifiedName~WhenPublicAudioSeek`，两arch各49 executed/passed、failed0/notExecuted0；包含定向19及既有命令初始化失败全部收束、Close、clock与公开Seek，不能相加宣称68独立覆盖。
四TRX Counters全文亲读：`artifacts/audio-balance-boundary/readback-{x64,x86}-{targeted,related}/TestResults/balance-{targeted,related}.trx`。没有gain计算/Volume联动/同源reset新实现或设备认证，没有skip/mock sink；旧AVI全量与硬输出门本轮未运行。
每sandbox显式outputRelativePath=TestResults，但工具实际回传根含System.Private.CoreLib.dll；不满足仅小TRX导出要求。首次定位Counters误命中DLL，随后只读TestResults真正TRX；未清理/整理/盘点返回包，不宣称只有小结果回传。此工具限制尚未解决。
账：publish2/sandbox4/独立build0/dotnet-test0/Native0/retry0/终端脚本0/委派0；生产0，新测试1文件，既有4current与本review更新，无新轮次报告。旧双Native红、端点0/SeekNotExecuted不重跑，不认证Balance；未来生产接通后x86/x64 NativePending。设备Balance/Rate、Seek/AV同步/听感/full仍Partial/Blocked，OverallOpen。

## 以下为前序audio-seek Native摘要（非本轮）
**FreshNativeExecutedBothArch / NativeDifferentialFailed / OracleStableThisRun / SeekNotExecuted / DeviceBlocked / OverallOpen**。

## 当前摘要：正式audio-seek-v1双Native已执行，Seek因初始化失败Blocked
本轮新增独立正式`media-audio-seek-v1`，未改变旧audio初始化case语义；沿用固定有效PCM WAVE content.bin（64044bytes、mono8000Hz16bit、4s静音，SHA256 BFF9AE2D1C0DEFB0F2B9070F43439FCB723621DBEB1CCA5E2DBADCD9BFB13C68）。同业务仅按公共Opened/Failed分支：Open、20s有界终态，Opened才Pause及连续Position0.5→1.5→1s，每次立即查询原始ticks，20s内观察最后目标或Failed，再Close/barrier/释放handler；无Play/听感。公开Position目标可见不是owner完成，无公开seek-completed事件；本轮未进入Opened分支，不认证pending即时语义。

### 实际双架构裁决与责任
当前生产ReleaseNativeAOTShared x86/x64及正式StrictRender x86/x64正常四publish成功；串行sandbox2，各同exe original→repeat→candidate，原地独立audit。private .NETCore/Desktop10.0.13；对应官方runtimepack Reference与本轮新AotDllPath，普通full参考门未关闭。生产源码0、既有harness三文件修改，无新Tools/项目/报告/defaultasync/生产测试钩子/role补偿。
两arch均严格Passed=false，oracle operations/events与所有合同字段稳定。首操作diff为Open返回durationTicks原版null/候选40000000、HasAudio false/true（Position0）；失败事件原版System.IO.FileNotFoundException HResult=-2147024894(80070002)，inner COMException C00D0FEA/URLDOWNLOADFAILED；候选COMException -2147023728(80070490)，原HR/detail保留，不改扩展或硬映射。Failed metadata同差异；Close及barrier duration null、Position0，HasAudio原版false/候选true保留，不强修。
六业务均Open不throw、Opened0/Failed1，无超时，Close与barrier成功、handlersReleased=true；SeekNotExecuted、finalTargetObserved=false、seekPassed=false。mediaContractPassed=true仅表示失败链/关闭观察有效，不是seek成功或skip。两候选Close后独立只读能力：GetDefaultAudioEndpoint(render,console)=80070490，active render count0；不是内部trace，不能据此推断原版WMP确切调用。
DeviceBlocked；公开Position pending即时语义、连续目标最后完成、真实设备Stop→Reset→Start、clock推进/freeze/恢复均未实测。整体Open，禁止再循环相同初始化/文件扩展追绿；下一转Rate（非0/1）/Balance源码缺口，或用户提供可用输出端点后专验Seek。

### 本轮集中身份与真实进程
SHA256均取实际PE/收据审计，官方路径为`C:/Users/lindexi/.nuget/packages/microsoft.windowsdesktop.app.runtime.win-{x86,x64}/10.0.13/runtimes/win-{x86,x64}/native/wpfgfx_cor3.dll`；Microsoft签名thumbprint BB793DB742624269BB5F4515BBE9A3DF418F588D。
|arch/PE|official SHA256/bytes|candidate SHA256/bytes|harness DLL SHA256/bytes|
|---|---|---|---|
|x86/I386|5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 /1807144|D108BEC43B8A036671A89121510B246F771F80493CF96EA83268572BFA07558D /8130560|1C4AFB40AD7CB30E23A59D0EC10C06EDE4EBD2ED78BA263327E5EA3D0EE93B84 /2217984|
|x64/Amd64|AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 /1956648|82799A4D815E48108491FE5D44A062EC64212C7C2F525C854F93626F7E5017E0 /9245184|3275C8D656F16E95A80115BD32CC4A98ADFFDF57AC1C3CAC9C477A8E86A5FE97 /2217472|
生产输出`artifacts/audio-seek-native/{x86,x64}/native/wpfgfx_cor3.dll`，harness为同根`harness/WpfGfxShape.ComAcceptance.exe`；AotDllPath各指本轮绝对native路径。
x86 observer8204；父12112 exit1；original8160/repeat1032/candidate9076各exit0；audit5364 exit1。x64 observer4852；父3116 exit1；original3704/repeat9900/candidate9716各exit0；audit6052 exit1。父、三子、audit均无timeout且reaped/drained；execution intendedExit均1。
两audit确认父/observer前后noWpfGfx、三子uniqueGfx/actualNative/architecture/harness、fixedWaveInput/fixedWaveReceipts、eachModuleHash/packageManifest=true。contract:mediaOperations与mediaEvents=false，其余合同相等；parentOsExit=false对应父真实exit1。无像素，totalDiff0/firstDiff-1不是Passed。

### Results与执行账
`artifacts/audio-seek-native/x86/readback/Results`和`artifacts/audio-seek-native/x64/readback/Results`。显式outputRelativePath=Results；export排收据自身各17文件，x86 116738bytes、x64 116737bytes，各含收据18文件、含收据总字节未知；audit-summary约51KB、业务每份约10KB，含真实父三子audit进程/execution/export、关键operations/events/errors与独立能力。无runtime/DLL/源码/包/全modulemanifest/raw回传；未整理扫描清理artifacts。
已立即亲读两summary身份/checks、六业务关键失败详情/lifecycle、父三子audit进程及execution/export收据；不冒称summary重复超长转义合同全文逐字人工核读。本轮publish4成功、sandbox2（各observe+原地独立audit）、独立build/test0、managed重跑0、retry0、终端脚本0、委派0。四文档及时更新，三current全文及本新增段最终回读。
managed targeted两arch11/11、x64related183/183仍仅前序历史（反射identity/受控observer）；x86related NotRun，不能冒充本轮Native。旧AVI缺32bytes、AV同步/full/听感仍Open。

## 以下为前序managed任务历史摘要（其中本次/NativePending不代表当前轮次）

## 当前阶段：公开audio Seek已接，managed已核，Native待验
公开audio identity非零Seek已接现有owner.SeekAsync，包含完成/失败传播、目标及位置状态收束。本任务生产/测试/harness源码0，不扩代码调查；不是尚待接入，也不以接入事实宣称公开Native成功。
前序audio-identity-seek定向双架构各11/11真实通过，本次不重跑；两份TRX Counters再次亲读，均Completed，total=11/executed=11/passed=11/failed=0，其余计数全0。identity用例反射设置状态/owner及受控observer，验证identity责任而非device或Native交错。三个identity真实方法共7例，两个owner方法共2例、reader Seek False/True共2例，总11例。
本次仅执行已发布managed-x64/related-publish/WpfGfxShape.Tests.exe一次，win-x64/.NET10.0.13，183/183 Passed。亲读TRX ResultSummary=Completed，Counters total=183/executed=183/passed=183/failed=0，其余计数全0；检查无Failed结果、ErrorInfo或StackTrace，无本次首failure。x86related NotRun。历史229/229及229/226+3fail不作为本次回归，旧4/9/207/215不替代当前结果。

### 本次精确filter与证据
旧related filter无法从当前nexttask确定，按清楚的现有相关全组与真实方法并集执行，不追凑229，不纳入硬件AVI类。实际传入的--filter为：
`FullyQualifiedName~IndependentMedia|FullyQualifiedName~IndependentVideo|FullyQualifiedName~MediaComEventBridge|FullyQualifiedName=WpfGfxShape.Tests.MediaFoundationResourceTests.WhenPublicAudioSeekReachesFailedOwnerThenOriginalFailureSettlesAndTargetsClear|FullyQualifiedName=WpfGfxShape.Tests.MediaFoundationResourceTests.WhenPublicAudioSeekIsPendingThenLatestQueryOrSourceRetirementWins|FullyQualifiedName=WpfGfxShape.Tests.MediaFoundationResourceTests.WhenPublicAudioOpeningHasTargetThenRealInitializationFailureClearsIt|FullyQualifiedName=WpfGfxShape.Tests.IndependentAudioPlaybackOwnerTests.WhenCloseRacesCommandsThenNoCommandWaitIsLost|FullyQualifiedName=WpfGfxShape.Tests.IndependentAudioPlaybackOwnerTests.WhenInitializationFailsThenEveryAdmittedCommandCompletesWithOriginalError|FullyQualifiedName=WpfGfxShape.Tests.IndependentAudioTests.WhenWaveSeeksThenRealPcmAndTimestampRestartAtTarget`。
以上11例包含于183，不另相加。方法来源为现有测试代码与前序TRX TestDefinitions，不以IndependentMediaAudioSeekTests文件名代替真实MediaFoundationResourceTests类名。
精确TRX（相对于artifacts/audio-identity-seek/）：
- `managed-x64/targeted-final/TestResults/audio-identity-seek-x64.trx`：前序11/11。
- `managed-x86/final/TestResults/audio-identity-seek-x86.trx`：前序11/11。
- `managed-x64/related-final/TestResults/audio-identity-seek-related-x64.trx`：本次183/183。
本次调用账：sandbox1；publish0、独立build/test0、Native0、x86related0、定向重跑0、终端脚本0、委派0。已读现csproj及既有SandboxTestEntryPoint参数，沿用已发布包；显式outputRelativePath=TestResults，实际只回收TRX，无小JSON，不回收runtime/源码/DLL。仅修改四页文档，不新增报告/工具/项目，不整理artifacts。三current全文及本次review所有修改段最终回读；下方长历史原件不审不改。

### 已实现的公开audioPosition与设备阻断边界
前序已确认 source audioPosition 实际由 owner MTA 读 IAudioClock frequency/position，以 UInt128 换算100ns并锁内发布snapshot；不以frameCount或wallclock假推进。Pause/Resume完成前采样，Close清零，前序已build/测试。当前公开audioPosition已实现device快照，不再是Position E_NOTIMPL；本次不重读源码，不把实现事实写成设备实测通过。
历史已核 artifacts/audio-position/managed-{x86,x64}/device/TestResults/audio-position-device.json 两份小JSON：均Ready=-2147023728（0x80070490）、SubmittedFrames=0；MF/PCM/Duration成功后GetDefaultAudioEndpoint(render,console)失败，active render0，未到真实device clock采样。本次不重读这些JSON。DeviceBlocked；设备Stop→Reset→Start未执行，实际推进、暂停freeze、恢复及听感未实测，JSON无clock frequency/position测量值，均Unknown。paused/resumed/ended/closed返回0不能替代真实输出验证。公开错误context未因此补齐，managed Evidence不回填旧Native内部调用。

### 失败metadata与HRESULT：保留既有裁决
沿用前序合同审查而非本次重读源码：SharedState初值0/false，新源重置presence，Streams识别后赋值；MediaError只取原HR并RaiseEvent，无任意失败清零规则。原版识别前unknown/false与候选reader成功后4s/true不强置等值，同阶段失败清除合同Unknown/差异不修；Close presence保留。本任务源码0，不改HRESULT、metadata或Seek/Rate/Balance，不凭相同HR归因WMP内部，也不机械改.wav。

### 当前验证结果：双managed通过不等于Native通过
当前Seek managed targeted双架构各11/11为前序真实执行，本次x64 related183/183为已发布包真实执行，x86 related NotRun，详见上方精确filter与TRX；历史audioPosition managed各9/9、related各215/215及旧229不认证本次范围。当前实现后新x86/x64 Native均Pending；旧双Native音频初始化差异Failed仍保留，不能用managed通过覆盖。
历史已核 artifacts/audio-position/managed-x86/device/TestResults/position-device-x86.trx：ResultSummary outcome=Failed；Counters total=2、executed=2、passed=0、failed=2，其余计数0。x86/x64 device均0/2 Failed；本次不重读设备TRX。两device都DeviceBlocked，不skip、不改预期，当前managed11/11及本次related183/183均未覆盖真实设备StopResetStart。
既存正式media-audio-initialize-close-v1双Native仍严格红：同exe/private10.0.13/content.bin仅DLL不同，official repeat稳定，双方Failed1/Opened0、Close成功；原版FileNotFoundException 80070002/inner C00D0FEA（既证下载失败包装），候选80070490。旧Native内部确切调用Unknown；本次未发布/执行Native，不把managed定位当Native source trace。
### 下一唯一任务：正式公共音频Seek case双Native验证
公开audio非零Seek已接owner.SeekAsync，不再重复安排接入。下一正式任务是当前实现的公共音频Seek case双Native x64/x86验证，保留完成/失败、位置重锚及源退役/Close边界；缺endpoint只能验证真实失败链，不得no-op或随意改expected假造Seek success。真实首failure如出现，保留原TRX/stack并交下一task修复，不跳过或隐瞒。本任务未发布/执行Native，不能以managed反射identity或reader通过替代公开Native、听感及真实设备StopResetStart验收。
设备StopResetStart未执行，旧AVI缺32bytes未解；Rate（非0/1）、Balance、AV同步、实际听感及full保持Open。公开Position实现完成不等于设备推进/freeze或Native等价验收完成。下方均为历史原件，历史slice的Position/测试数/执行陈述不作为当前状态。

## 既存有限来源诊断（下列“本次”均指该历史slice）：NativeExecutedBothArch / NativeDifferentialFailedBothArch / OracleStableThisRun / OverallOpen
正式media-audio-initialize-close-v1新冻结harness双架构各一次，Results=artifacts/audio-source-diagnostic/{x86,x64}/readback/Results。只增加两侧相同只读系统endpoint诊断（公开COM接口），业务case/严格比较/输入未变；候选复用下方Seek0可信Native，生产源码及发布0，无新Tools/工程/测试钩子/defaultasync变更/role补偿/HR硬映射。harness修改Scenes/StrictMediaSource.cs、Comparison/StrictRenderSupervisor.cs，publish2成功且串行sandbox2（各observe+独立audit）；独立build/test0，文档4。未执行终端/脚本/委派。首次相对Docs路径不存在、SDK精确搜索与少数检索路径失败已纠正；一次误将新发布package纳入文本搜索命中runtime二进制，未盘点/清理/重组artifacts，随后收窄至指定Results，不把该误搜当证据。

### 原版错误的确切含义与传播
先亲读本机C:/Program Files (x86)/Windows Kits/10/Include/10.0.26100.0/um/nserror.h:2560–2567：NS_E_WMP_URLDOWNLOADFAILED=_HRESULT_TYPEDEF_(0xC00D0FEAL)，官方MessageText为“Windows Media Player encountered a problem while downloading the file.”。不是凭记忆映射，不是媒体类型不支持码。相同头文件明确NS_E_WMP_CANNOT_FIND_FILE=C00D1197、NS_E_WMP_UNSUPPORTED_FORMAT=C00D1199、NS_E_WMP_DSHOW_UNSUPPORTED_FORMAT=C00D119A；Mferror.h:294–309另定义MF_E_UNSUPPORTED_SCHEME=C00D36C3（URL scheme不支持）/MF_E_UNSUPPORTED_BYTESTREAM_TYPE=C00D36C4（byte stream类型不支持）。这些不同错误不能合并解释。
上游src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp:3777–3798的BeginUrlArc把URL交给IWMPPlayer.put_URL；WmpEventHandler.cpp:520的Error事件被忽略，873–898的MediaError从IWMPMedia2.get_error/IWMPErrorItem.get_errorCode取failureHR并RaiseEvent(AVMediaFailed,failureHR)。PresentationCore/.../mediaeventshelper.cs:275–277在AVMediaFailed调用HRESULT.ConvertHRToException；Common/Graphics/wgx_render.cs:774起先Marshal.GetExceptionForHR保留原COM原因，925–926对NS_E_WMP_URLDOWNLOADFAILED返回new FileNotFoundException(Media_DownloadFailed,exceptionForHR)。MediaPlayerState.cs:465–475只是把MediaFailed订阅转交helper，并不是本例凭路径重新生成错误。
本次两架构原始events均为FileNotFoundException 80070002、文本“媒体文件下载失败。”，inner COMException C00D0FEA。因此外层80070002源于.NET异常类型包装，不能说底层返回ERROR_FILE_NOT_FOUND，更不能据此认定输入缺失。父创建content.bin=64044字节，三侧读同SHA通过仅证明字节身份，不证明WMP识别同一格式。上游这里只证委托WMP，没有证明按扩展名注册使.bin失败；WMP内部下载/解析/协议/设备的精确根因Unknown，未注册或运行.wav对照，旧.bin红保留，不机械试格式追绿。

### 候选真实范围与本次独立能力证据
shared/winerror.h:7565–7572：ERROR_NOT_FOUND=1168(0x490)，文本“Element not found.”；80070490为其Win32 HRESULT，不等于音频格式不支持，也不能与官方C00D0FEA强映射。
真实链：IndependentMediaIdentity.ObserveOpenAsync:259–289执行ProbeAudioOnlyPcm（真实MFCreateSourceReaderFromURL/GetNativeVideoType/RefreshFormat，不按URL猜格式）后创建initiallyPaused音频owner；IndependentAudioPlaybackOwner.Run:98–111再Create audio reader、验证duration并完成Metadata后调用WasapiSharedOutput.Render。ObserveAudioOpenAsync:377–401先await Ready，再即使result负仍提交已成功Metadata，仅result>=0才SetVolumeAsync(TargetVolume)，最后按原result发Opened/Failed。
WasapiSharedOutput.RenderCore:65起所有失败保留原HR：CoInitializeEx/CoCreateInstance/GetDefaultAudioEndpoint(render,console)，失败时附EnumAudioEndpoints/GetCount后仍返回原endpoint HR；随后GetId/Activate/GetMixFormat/Initialize/SetEventHandle/GetBufferSize/GetService(RenderClient/Clock/Volume)/clock frequency/position均各自可失败。IsFormatSupported只记录、Initialize才权威；initiallyPaused不Start，Ready在初始化服务及clock后才NotifyOutputReady。owner finally用真实失败result完成Ready，pending初始Volume可再收到真实command或失败HR，不存在把80070490仅限制到endpoint的源码保证。Create本身也有MF原HR；但本次4s/HasAudio=true结合metadata仅由reader成功后写入的源码，证明本次已跨过probe及reader metadata，范围缩至后续输出初始化/初始控制，具体内部函数仍Unknown。
正式harness在公开Close及barrier后，以相同Task.Run MTA+公开IMMDeviceEnumerator COM接口，三侧均只读default(render,console)、active render枚举/数量，正常Release/CoUninitialize；无驱动安装/服务更改/role fallback/渲染。六份*-audio-capability.json全部实测CoInitializeEx S_FALSE、CoCreate S_OK、GetDefaultAudioEndpoint=80070490、Enum/GetCount S_OK/count0。此为本次无active render/default endpoint不可用的直接系统能力证据，不是播放器内部调用trace，不能因同HR就认定Failed必来自该调用，也不把原版错误归因无设备。

### 当前身份、结果与调用账（集中）
三侧每架构同冻结harness/private10.0.13/操作/输入，仅DLL不同；official→repeat稳定后candidate，原地独立audit身份/architecture/actualNative/uniqueGfx/eachModuleHash检查通过，snapshot不是持续拦截。SHA256如下：
|架构/PE|official|candidate（复用未变）|新harness|
|---|---|---|---|
|x86/I386|5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834|2AFE89A41141C62845331772041D7B4DF13A20D781F19175A7B089FEB3250D3E|C7F1D8186E393756F860CC1A354A674905C354AC22DC40EF576495F53069A4A8|
|x64/Amd64|AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1|EE46CC01AF533751DC2B25C109C90571A85319FAC2C893E14B2EED6A3E0CA998|256D2C8A55CC0512CDFC9184AF13E8C25057A0119C40571D67C8E597F23794CB|
输入仍content.bin=64044 bytes，SHA256=BFF9AE2D1C0DEFB0F2B9070F43439FCB723621DBEB1CCA5E2DBADCD9BFB13C68；fixedWaveInput/fixedWaveReceipts=true。official pack10.0.13，candidate/harness product1.0.0+07574e78cc611bd01173dfe2a30bd90247111e7a。发布现有ComAcceptance csproj -c StrictRender -r win-x86或win-x64 --self-contained true，AotDllPath精确指artifacts/audio-seek0-native/{arch}/package/Native/wpfgfx_cor3.dll，PublishDir为artifacts/audio-source-diagnostic/{arch}/package；未重发生产。sandbox执行正式exe --strict-render-observe media-audio-initialize-close-v1，显式outputRelativePath=Results。
x86 task0e5e244790894dfcbafe33a126e65d9f，observer3156，parent9760、original5200、repeat5248、candidate6812、audit10572；x64 task99ee5436873b46f1b7add9c75fde934b，observer8644，parent10028、original8716、repeat6332、candidate4740、audit3680。每架构exit顺序1/0/0/0/1，无timeout且reaped/drained=true；execution parentExit/auditExit/intendedExit=1/1/1。工具未单独返回observer最外层OS exit，不拿intendedExit替代。
两架构官方repeat稳定；双方Failed1/Opened0，官方80070002 innerC00D0FEA、候选COMException80070490原始detail非空。官方null/false，候选4s/true且Close-barrier仍true；mediaOperations/mediaEvents严格不等，双方Close/barrier成功，noPlay不认证输出/clock/听感。无像素，totalDiff0不是通过。已定向核summary身份/checks、六份capability、进程退出与export，以及媒体关键operations/events/errors/assetSHA；未冒称超长转义重复合同全字人工核读。
export收据每架构17文件（receipt自身排除），x86=97369/x64=97375字节，非独立重测。相较旧14项新增三份capability各517字节；逐文件字节顺序x86/x64：audit-process116/115、audit-stderr0/0、audit-stdout314/314、audit-summary43524/43527、candidate-capability517/517、candidate-media8470/8470、candidate-process244/245、comparison25317/25317、execution110/110、original-capability517/517、original-media8519/8519、original-process247/248、repeat-capability517/517、repeat-media8519/8519、repeat-process247/248、parent-process118/119、parent-stdout73/73。仅回Results，无runtime/DLL/source/全manifest；空audit-stderr按既存导出保留，非空异常在media内。含receipt总字节Unknown。
该历史有限诊断停止；原“失败metadata需修复”提议已由上方本slice合同审查替代：没有同阶段失败清零依据，Unknown/差异不修，Close presence不回退。上方新增managed实际Evidence只定位该次endpoint失败，不认证旧双Native内部调用或真实输出。旧AVI/首Open/连续Seek/full红、Position getter/Balance/clock/AV同步仍AudioPartial / OverallOpen。

以下Seek0及更早“当前/本次”均为历史，不能替代上述最新证据。

## 初始化 Seek0 最终收尾：ManagedPassedX64（历史207） / NativeExecutedBothArch / NativeDifferentialFailedBothArch / OracleStableThisRun / AudioPartial / DeviceBlocked / OverallOpen
当前Seek0的win-x86、win-x64均已实际执行正式media-audio-initialize-close-v1：同exe official→original-repeat→candidate后独立audit，Results为artifacts/audio-seek0-native/{x86,x64}/readback/Results，不再Pending。两架构官方repeat稳定；双方均Failed1/Opened0，官方0x80070002 inner0xC00D0FEA，候选0x80070490；历史E_NOTIMPL仅本case当前观察消失。官方duration=null/HasAudio=false，候选4s/true且Close后仍true；严格mediaOperations/mediaEvents均不同，差分仍红。双方Close/barrier成功，本case noPlay，音频输出未验；候选HR无直接Ready阶段记录，不能称endpoint根因。以下managed和旧Native为历史，不替代当前Native。

### 当前双Native身份与收据（本次定向核对）
身份取各Results/audit-summary.json identities；三业务architecture/actualNative/harness/uniqueGfx及eachModuleHash检查通过，是模块采样而非连续拦截。official为对应架构private10.0.13；candidate与harness product均1.0.0+07574e78cc611bd01173dfe2a30bd90247111e7a。
|架构/PE|official SHA256|candidate SHA256|harness SHA256|
|---|---|---|---|
|x86/I386|5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834|2AFE89A41141C62845331772041D7B4DF13A20D781F19175A7B089FEB3250D3E|EC4E42C5FDC68ECEB73E8BF3F6BF4ADA6413AD1309242671B67ADCD58812C37D|
|x64/Amd64|AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1|EE46CC01AF533751DC2B25C109C90571A85319FAC2C893E14B2EED6A3E0CA998|98AF38B2F04A1E33D35C47970732EAC5BFD128DC43BDC84F68F5B8FE6D682028|
同固定资产content.bin=64044字节、4s mono8000Hz16bit PCM，SHA256=BFF9AE2D1C0DEFB0F2B9070F43439FCB723621DBEB1CCA5E2DBADCD9BFB13C68；summary fixedWaveInput/fixedWaveReceipts=true。官方file exception不证明源文件缺失；不未经证据扩展解释。
进程收据均全文亲读：x86任务3fee02d7d69648d09e3da134abcd3f85，observer10612，parent12032 exit1、original6188 exit0、repeat4224 exit0、candidate11704 exit0、audit12164 exit1；x64有效任务c78308bd5cf5442f9f2550f576251839，observer1220，parent6740 exit1、original5648 exit0、repeat1720 exit0、candidate9560 exit0、audit12028 exit1。全部timeout/timedOut=false、reaped/drained=true，三业务killError=null；各execution.json的parentExit/auditExit/intendedExit=1/1/1、timedOut=false。exit0只表示业务观测完成，不表示差分通过；parent/audit exit1保留红。
各export-receipt.json全文亲读，目录列名对应：各14个文件（另有receipt本身明确不计），x86=95827字节、x64=95821字节；以下为收据字节，未独立重测文件大小。
|文件|x86字节|x64字节|
|---|---:|---:|
|audit-process.json|117|116|
|audit-stderr.txt|0|0|
|audit-stdout.txt|314|314|
|audit-summary.json|43525|43527|
|candidate-media.json|8470|8470|
|candidate-process.json|246|244|
|comparison.json|25317|25317|
|execution.json|111|110|
|original-media.json|8519|8519|
|original-process.json|248|247|
|original-repeat-media.json|8519|8519|
|original-repeat-process.json|248|247|
|parent-process.json|120|118|
|parent-stdout.txt|73|73|
调用账按前任务承接：x86生产+harness publish2/sandbox1；x64 publish2/sandbox2，首次错case无Results，后一次才是有效三方业务。未重获原调用receipt，不冒称发布调用/首次错case均本次亲证；当前Results仅证明上述有效执行。本次新增执行0、生产/测试修改0、仅文档4，终端脚本/委派0，无新报告/Tools/生产测试钩子。
承接原关键字段，本次只定向读两Results的小process/execution/export JSON及summary身份/checks，未重读全部526行原始contract，未声称逐字全文复核媒体合同。下一仅有限源码审查source resolution、原版0xC00D0FEA本机SDK含义和候选Ready失败实际阶段；不扩大音频框架、不无谓继续播放样例。音频部分实现而非支持完成，整体Open。

### 历史managed Seek0验证（不认证当前Native）
初始化根因：WPF 在 Open 后提交 Position=0，旧代码把该 pending seek 与真实音频定位一并拒绝为0x80004001；当前仅新 PCM、initiallyPaused 且尚在原点的初始化零定位是 no-op，可重复并覆盖 Ready 先完成的竞态。不等于实现 Seek：非零、Stop、Play 后 Seek0 仍拒绝；Play 清原点，Close/换源/空源清原点，新独立源重建原点。Position getter、Balance、其他 rate、clock/AV同步仍未实现；不能据此排除 probe.Result 等其他原HR来源。
前任务定向4例3pass1fail的测试装配原因是重开相同 URL 走同源 no-op，不会产生新源；测试现用 File.Copy 后独立 replacement.wav。保留初始0合同及非零/Stop/播放后0拒绝断言，未改 expected 追绿。退休测试在无设备时反射组装 transport State，是真实 ABI/owner 生命周期检查，不是成功设备 Play 认证。
本收尾实际：Release win-x64 自包含 managed publish1成功（exit0，有既存分析器警告），随后同包 sandbox2，定向4/4、相关207/207，独立build0/本地test0/Native0/终端脚本0/委派0；生产修改0、测试文件1（仅补实际加载身份JSON）、文档4，无新工程/Tools/artifacts整理。x86未新发布或执行，不将历史双204或编译成功算当前x86通过。
发布参数：现有 Tests csproj、-c Release -r win-x64 --self-contained true、PublishAot=false、EnableMSTestRunner=true、DefineConstants=SANDBOX_TEST_ENTRY_POINT、StartupObject=WpfGfxShape.Tests.SandboxTestEntryPoint；输出 artifacts/audio-seek0-managed/x64/package。当前 Tests ProjectReference 指向 Code/WpfGfxShape/WpfGfxShape.csproj；发布成功后两次 public-audio.json 实际加载任务目录 wpfgfx_cor3.dll，Architecture=X64，MVID=4e0cb784-8f0a-4cc3-9d25-df7f5fd99117，SHA256=0F36F605005086BA24F3BBD9A8AD1061354E24DF2126ECD9A0C032007460DF66，未复用旧测试包。
真实类为 WpfGfxShape.Tests.MediaFoundationResourceTests：WhenPublicPcmOpensThenRealReadyControlsNotificationAndVideoCanRecover 一例，加 WhenPublicPcmOriginRetiresThenOnlyNewSourceCanInitializeAtZero 的 play/source/null 三行，共4例（不是4个不同方法，不用文件名假类过滤）。定向任务ecb5e19a9a1d49caa636e493a7f6c9cb；related任务cb5fa7e40df7481aa22bec6f65e6e910，MSTest4.0.1/.NET10.0.13。
证据根 artifacts/audio-seek0-managed/x64：focused-final/TestResults/seek0-focused-x64.trx 的 Results8–11与Counters41–43亲读，Completed total=executed=passed4；related-final/TestResults/seek0-related-x64.trx 的新增Results113–115/125及Counters1283–1285亲读，Completed total=executed=passed207；两次其余Counters全0，无Failed stack。全部测试修改在两次运行前完成，两次后无测试或生产代码修改。
两sandbox均显式 outputRelativePath=TestResults；focused-final/TestResults仅TRX+public-audio.json，related-final/TestResults仅TRX+public-audio.json+audio-ready.json，目录已核，未回传runtime/DLL/source。两份public-audio及audio-ready JSON全文已读：Ready0x80070490/Failed事件8、initiallyPaused=true/submittedFrames0/completion=true/registryRemoved=true；PCM mono8000Hz16bit/align2/Duration40000000，active render0/default endpoint0x80070490。MF/reader/collection/event清理有记录，但未执行AudioClient Initialize/Start，不认证输出、听感或全面无泄漏。
相关207=历史适用204+原点退休3数据行。--filter OR的FullyQualifiedName子串为 IndependentMedia、IndependentVideo、MediaComEventBridge、IndependentAudioPlaybackOwnerTests、WhenPcmFormatIsMalformed、WhenNativeFormatIsChecked、WhenBoundedBuffer、WhenBufferReceivesPartialFrame、WhenBufferWraps、WhenAudioOnlyPcmIsRequired、WhenWaveMetadataSucceedsThenReadinessStillRequiresRealOutput、WhenMissingSourceOpensThenReadyAndMetadataFailWithoutWaitingForEos、WhenPublicPcmOpensThenRealReadyControlsNotificationAndVideoCanRecover、WhenPublicPcmOriginRetiresThenOnlyNewSourceCanInitializeAtZero。
适用集明确不含真实硬件输出 WhenPcmOwnerRendersWaveThenRealEndpointAndDrainAreRequired，以及历史AVI/双容器/输出三红 WhenRealAudioDecodesThenFixedOracleAndEosPass（64000≠63968）、WhenWaveAndAviAreComparedThenBothFixedOraclesAreRequired、WhenCompleteWaveIsRenderedThenEndpointClockAndDrainAreRequired；历史 WhenAviInitialSeekIsComparedThenNativePcmEvidenceIsRecorded 也未纳入。本次未skip隐藏、不改oracle、不sleep、不重试追绿；full、旧首Open/连续Seek0xC00D36B2及其他历史红仍Open。
下方双Native只属 Seek0 变更前历史，不能认证当前树；本次当前双Native实际执行与最终红状态见上方集中表。官方 FileNotFoundException 0x80070002、inner COMException 0xC00D0FEA 原值保留；fixture与官方失败关联仍未知，固定资产hash已过，不能从异常名称推断源文件缺失/设备故障；managed设备观测不能外推Native实际失败阶段。当前已无双Native待执行项，下一只做上列有限源码审查，整体Open。
实际工具错误：首次按根目录结构查询返回“Error: Function failed.”，随后显式slnx成功。publish日志工具仅保留末尾20000字符（总1077984字符），生产编译输出行不在保留片段，不冒称该行亲读；当前ProjectReference、publish exit0与实际已加载生产身份及行为一起作为当前managed执行证据。

## 历史摘要：audio初始化Close双Native真实差分
**FreshNativeExecutedBothArch / NativeDifferentialFailed / OracleStableThisRun / AudioPartial / OverallOpen**。
当前生产源码Release NativeAOT Shared win-x86后win-x64，各配正式ComAcceptance StrictRender/private10.0.13；publish4成功，串行sandbox2各observe+同沙箱独立audit，不改业务/生产/配置，不新工程/Tools或整理artifacts，无新增轮次报告。独立build/test0、终端脚本/委派0。真实Results：artifacts/audio-initialize-close-native/{x86,x64}/readback/Results。六份336行媒体原件已全文核读，summary身份/checks/边界及全部进程/audit/execution/export收据已核；summary/comparison重复超长转义合同未冒称逐字全文人工读取。
两架构三业务同exe同输入顺序original→original-repeat→candidate，仅DLL选择不同，official repeat完全稳定。comparison.passed=false/oracleStable=true，唯一业务合同差异mediaEvents：官方两次Failed为System.IO.FileNotFoundException HResult=-2147024894（0x80070002），message“媒体文件下载失败。”，detail含COMException 0xC00D0FEA；候选Failed为System.NotImplementedException HResult=-2147467263（0x80004001），message/detail为“The method or operation is not implemented.”，无inner。不因两边都Failed称等价，不猜官方映射、不retry追绿。
六业务Open均不抛、Opened0/Failed1、terminal未超时；四操作Open/terminal-snapshot/Close/Close-ApplicationIdle-barrier及事件metadata均width0、height0、durationTicks=null、HasAudio=false、HasVideo=false，getter exception type/hresult/message/detail全null，operation exception全null；顶层exception/failureStage=null。Close/barrier成功，handlersReleased=true，dispatcher shutdown/finalizers drained，native module保留到进程退出。mediaContractPassed=true仅是观测关闭契约；mediaOperations/mediaLifecycle严格相等，失败事件原HR不相等。
固定父生成content.bin=64044字节、4s、mono8000Hz16bit PCM WAVE，SHA256=BFF9AE2D1C0DEFB0F2B9070F43439FCB723621DBEB1CCA5E2DBADCD9BFB13C68；三业务只读，audit fixedWaveInput/fixedWaveReceipts=true。pixelComparisonApplicable=false、differingBytes/firstDifference=null；audit totalDiff0/firstDiff-1/wholeRawRead=[]不代表像素通过。

### 本轮源身份集中表（SHA256全文）
| 架构 | 官方Reference / PE / bytes | 当前候选Native / PE / bytes | harness / PE / bytes |
|---|---|---|---|
| win-x86 | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 / I386 / 1807144 | AEA715570FDB51A331739796A72943D3E9341278B6F747D4990A856E5DCBE4D3 / I386 / 4403200 | DDAF920B48B9862C6ADF0723139A0D538D0B1FBFB0B04514D10A183205F31F84 / I386 / 2207232 |
| win-x64 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 / Amd64 / 1956648 | 90B4BD4BBCF25324D1B6F81B6AC042A62B61F9DF52FD26F5C8749A4A0723ADD4 / Amd64 / 4977664 | F6B73E3E484DF082497FF954E564A9FB91B17B546093414D43880EFD200DE30C / Amd64 / 2206720 |
官方实际来源分别C:\Users\lindexi\.nuget\packages\microsoft.windowsdesktop.app.runtime.win-x86\10.0.13\runtimes\win-x86\native\wpfgfx_cor3.dll及同路径win-x64两处架构替换；package/official-source.txt与summary一致。官方version10,0,1326,50504，product10.0.13-servicing.26504.104，commit4099f83977f4d29604a9aeb971fb0a7bc1d5f699，signer CN=.NET/O=Microsoft Corporation，thumbprint BB793DB742624269BB5F4515BBE9A3DF418F588D。候选/harness product1.0.0+07574e78cc611bd01173dfe2a30bd90247111e7a，当前dirty源码由本轮真实publish取得，product commit不冒充全源码树hash。runtimeconfig两framework均10.0.13。候选发布输入artifacts/audio-initialize-close-native/{x86,x64}/native/wpfgfx_cor3.dll，通过AotRuntimeIdentifier与AotDllPath传入正式StrictRender，包位于同架构package/Native；未复用历史候选。

### 本轮进程、出口与边界
x86沙箱任务bc9f1c4c0a104237958844552c95adb6：observer4336、parent10916、official2432/repeat4400/candidate8624、audit11396。x64任务558bd1e6b39d4daa9d95cd8e8dbe14d8：observer7172、parent6368、official1260/repeat10464/candidate4632、audit12476。六业务exit0，父与audit真实OS exit两架构均1，timeout=false/reaped=true/drained=true；业务killError=null。execution.intendedExit=1不冒充observer最外层OS exit（工具未报告）。audit只有contract:mediaEvents及parentOsExit=false；固定资产/同harness/实际Native/同架构/uniqueGfx/父observer零gfx快照/eachModuleHash/packageManifest均true，moduleFailures=[]。
显式outputRelativePath=Results，未回runtime/DLL/source/完整重复module manifest；x86出口排receipt自身14文件95595字节，x64为14文件95596字节，各实际含receipt15文件，含receipt总字节未测。各audit-stderr=0字节（既有导出保留，不能称所有导出非空），audit-stdout287字节、parent-stdout73字节；summary43453/43457字节、comparison各25246字节，仍含重复转义合同，不称已完全去重。沙箱原地检查moduleCount514/500、manifestCount694/693，snapshot非连续拦截/签名非完整信任链/Close barrier非任意晚回调或无泄漏认证。没有本次endpoint数/device metadata，不假造devicefault，不借历史0x80070490解释本次0x80004001。无Opened，Pause/Volume0未执行，无Play，真实播放/音量/audio clock及声音仍未验。
下一最小根因：沿真实候选0x80004001审查ProbeAudioOnlyPcm返回→切换audio前pending seek/balance/deferredRate拒绝→Ready失败与关闭清理HR。已读源码ObserveOpenAsync保留probe.Result及error.HResult、关闭owner后RaiseEvent(8,error.HResult)；ObserveAudioOpenAsync沿Ready通知，当前证据尚不能指定失败阶段。不改映射猜原版、不加角色补偿。普通full及旧首Open/Seek红继续Open。
工具实际错误保留：首次结构查询“Error: Function failed.”；一次将IndependentMediaIdentity.cs作目录检索返回“目录不存在: WpfGfxShape\\Code\\WpfGfxShape\\Core\\Av\\IndependentMediaIdentity.cs”，随后改用真实文件读取完成；不假能力缺失。

## 历史摘要：公开audio部分接入串行收尾
**SourceChanged / BuildPassedViaManagedPublish / 公开audioPartial / Managed204BothArchSandbox / DeviceBlocked / win-x86 NativePending / win-x64 NativePending / OverallOpen**。
当前源码已接audio-only native PCM真实类型probe、initiallyPaused owner、Ready成功Opened/失败原HR Failed、metadata/Close/换源、Volume及0/1 PlayPause。公开入口不再一刀限制纯视频；含音轨视频仍拒绝，压缩audio不在该公开slice。Position/Seek/其他rate/Balance、audio clock/AV同步未实现。
前任务focused-final TRX全文已读：WhenPublicPcmOpensThenRealReadyControlsNotificationAndVideoCanRecover单项Passed；Completed total/executed/passed=1，其余Counters0。public-audio.json全文已读：Ready=0x80070490、active endpoint0、initiallyPaused=true、submittedFrames0、completion=true、registryRemoved=true；事件8。reader.Release0/MFShutdown0/collection.Release0/enumerator.Release1/OwnedEvent.Close/CoUninitialize有实证；AudioClient Initialize/Start未执行，不称成功设备控制、播放或无泄漏认证。本地Ready0不外推沙箱。
当前同源双架构限定managed已实际执行：现有Tests Release自包含publish2成功，SandboxTestEntryPoint sandbox2，win-x64/win-x86各204/204。artifacts/audio-public-closeout/{x64,x86}/TestResults/public-related-{arch}.trx的ResultSummary/Counters1261–1263/1265–1267分别亲读：Completed total=executed=passed204，failed/error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending全0；定向搜索未见Failed，无本轮失败stack。公开单项UnitTestResult143/155两架构Passed。
两public-audio.json和两audio-ready.json全文已读：默认endpoint0x80070490、active render0、Enum/GetCount HR0，公开initiallyPaused=true/submittedFrames0/completion=true/registryRemoved=true，事件8；metadata mono8000Hz/16bit/align2/Duration40000000成功，Ready/Completion/controls实际0x80070490。清理reader.Release0/PropVariantClear0/MFShutdown0/collection.Release0/enumerator.Release1/OwnedEvent.Close/CoUninitialize可证；AudioClient Initialize/Start/Stop/Reset未获实证。不称成功设备控制、播放、听感或完全无泄漏；不硬编码设备错误expected，不外推本地Ready0。
本轮确证并只修Ready成功后audio.Completion未持续观察的遗漏，新增私有观察任务并纳入RetireAudio等待；source generation与owner一致才Failed、事件去重。metadata旧continuation已有source generation及owner双校验；owner退出pending命令原错误/异常完成已有。未改Close/Dispose/Registry源代次、不强释活动COM、不加钩子/补偿/接口、不改默认async。不新增测试，优先执行已有scope；成功设备Ready后运行失败通知仍缺设备路径专测，当前无endpoint不能冒称覆盖。
204=原IndependentMedia/IndependentVideo/MediaComEventBridge名称范围172+owner16+格式/buffer11+audio-only selection2+Ready/Metadata2+新publicaudio1。实际partial类新公开audio不匹配IndependentMedia，已显式加入 WhenPublicPcmOpensThenRealReadyControlsNotificationAndVideoCanRecover；另显式加入WhenPcmFormatIsMalformed、WhenNativeFormatIsChecked、WhenBoundedBuffer、WhenBufferReceivesPartialFrame、WhenBufferWraps、WhenAudioOnlyPcmIsRequired、WhenWaveMetadataSucceedsThenReadinessStillRequiresRealOutput、WhenMissingSourceOpensThenReadyAndMetadataFailWithoutWaitingForEos，并包含IndependentAudioPlaybackOwnerTests。
排除未明确选择的IndependentAudioTests方法，尤其旧红 WhenRealAudioDecodesThenFixedOracleAndEosPass（AVI64000≠63968）、WhenWaveAndAviAreComparedThenBothFixedOraclesAreRequired、WhenCompleteWaveIsRenderedThenEndpointClockAndDrainAreRequired，以及设备必需 WhenPcmOwnerRendersWaveThenRealEndpointAndDrainAreRequired；不是skip/销账，不称全音频绿。历史本地225/217+8fail、203/201+2fail（continuous seek0xC00D36B2）、NativeDifferentialFailed/OracleUnstable、首Open红及普通full Open均保留；旧双203不是当前源码证据。
两次sourceDirectory=artifacts/audio-public-closeout/publish-x64、publish-x86正常managed包，执行WpfGfxShape.Tests.exe，EnableMSTestRunner=true/SANDBOX_TEST_ENTRY_POINT/PublishAot=false；显式outputRelativePath=TestResults，真实返回同根x64/TestResults、x86/TestResults，各一级仅TRX、public-audio.json、audio-ready.json，无DLL回传污染证据。一次父目录搜索误命中正常publish DLL，未作测试证据；未整理artifact。账独立：本轮publish2/sandbox2，独立build0/本地test0/Native0/终端脚本0/委派0，生产文件1/测试0/文档4，无新增轮次报告。前任务最终单项1过与此前异步通知/含音轨视频fixture两失败修订、本地build0error1503warn独立保留，不混成本轮。
下一公开WPF双Native最小audio初始化与Close case（initiallyPaused不Start不发声）、同冻结公开case及独立官方原版对照仍待执行；audio Position/Seek/非0或1 rate/Balance/clock/AV同步缺口保留，双Native Pending、整体Open。

## 历史摘要：Ready / Metadata 收尾核验（整体 Open）
**BuildPassed / Managed203BothArchSandbox / AudioPartial / AudioNotImplementedPublic / DeviceBlocked / win-x86 NativePending / win-x64 NativePending / OverallOpen**。
当前同源 Release 自包含 managed x64/x86 publish 均成功（沿用前任务记录，本次未执行）；不是 Native 发布或认证。已分别亲读 artifacts/audio-ready-final/{x64,x86}/TestResults/ready-related-{x64,x86}.trx 的 ResultSummary 与 Counters（两者1259–1262）：均 Completed，total=executed=passed=203，failed=notExecuted=0，其余 Counters 全0。清除当前 BuildFailing 恢复口径，历史失败不覆盖。
直接 Ready/Metadata 的 UnitTestResult 实际为两项、双架构均 Passed：WhenMissingSourceOpensThenReadyAndMetadataFailWithoutWaitingForEos；WhenWaveMetadataSucceedsThenReadinessStillRequiresRealOutput。不能写成已证实12项 Ready 专测。相关 owner 16项包含背压4、非法padding2、Volume范围5、源初始化失败、初始化失败命令收尾、失败退出后命令、Close竞态、重复Close；双架构相应结果均Passed。初始化失败命令诊断为 Pause、Volume三次、Resume 全部 NotExecuted:0x80070003，不是设备操作成功。
两份 audio-ready.json 全文1–66已读，实际一致：metadata=mono/8000Hz/16bit/blockAlign2/nonfloating，Duration100ns=40000000；ready/completion/controls两项均 -2147023728（0x80070490），completionBeforeClose=true，framesBeforeClose=SubmittedFrames=0，status=DeviceBlocked。MF reader创建、格式及Duration HR0；GetDefaultAudioEndpoint(render,console)=0x80070490，Enum/GetCount HR0，ActiveRenderEndpointCount=0。两架构本次设备证据相同，不能外推本地设备相同；endpoint ID/名称 Unknown。IAudioClient.Initialize/Start、controls对应命令名及调用诊断、initiallyPaused字段均未记录，记Unknown，不补猜。initiallyPaused契约要求就绪时不Start；本组无设备，未验证成功初始化或该硬件路径。Ready success也只代表初始化就绪，不代表提交、输出或听感成功；本次实际Ready失败。
清理已记录 currentType.Release:0、PropVariantClear:0、reader.Release:0、MFShutdown:0、collection.Release:0、enumerator.Release:1、OwnedEvent.Close:void、两次CoUninitialize:void；未记录的AudioClient Stop/Reset/释放诊断Unknown，不以清理记录推导全资源无泄漏。初始化/元数据/失败传播接口在上述测试范围内已有可靠证据，真实输出、暂停缓冲、恢复/音量听感、持续多包/EOS drain/播放中Close仍需active endpoint硬门，不能skip。
历史本地225执行/217pass/8fail，以及203执行/201pass/2fail保留；后者continuous seek 0xC00D36B2未获本地修复复验证据。沙箱双203绿不证明本地红根因已修。旧AVI全量64000≠63968、双容器、endpoint红不撤销；历史NativeDifferentialFailed/OracleUnstable、首Open红、普通full Open保留。
仅定向枚举两个TestResults一级，均只有对应TRX与audio-ready.json，无DLL；没有实际TestResults回传污染证据。正常publish父目录含DLL不算污染；前任务原始工具返回路径记录在本次上下文不可见，sourceDirectory/回拉参数原文Unknown，不伪称已复核，不扫描父目录或整理artifacts。下一任务是公开identity类型分流及Opened/Ready成功与Failed原HR接线；Seek/rate/Balance未支持不得静默成功，之后双Native冻结公开case仍必需。
本次仅证据与文档收尾，执行账：build/test/publish/sandbox/Native/终端脚本/委派/程序运行/源码修改全0。前任务历史同源managed publish2、sandbox2（各203）与本地红账分开；更早owner轮账见下，不累计成本轮。四页同步，整体Open。

## 历史摘要：PCM owner Pause/Resume 与真实 Volume 小 slice（以下为上一轮）
**SourceChangedAudioPartial / AudioNotImplementedPublic / TestsFailing / DeviceBlocked / win-x86 NativePending / win-x64 NativePending / OverallOpen**。
内部 IndependentAudioPlaybackOwner 新增 FIFO PauseAsync/ResumeAsync/SetVolumeAsync，由原单 MTA 在 WasapiSharedOutput 输出循环执行 IAudioClient.Stop/Start 和 ISimpleAudioVolume.SetMasterVolume（IID 87ce5498-68d6-44e5-9215-6da47ef883d8，slot3/float/null event context）。Volume 按原 public 有限0..1范围，Mute→Volume0；不是只保存数字。命令TCS在实际设备调用返回后才完成；失败原HR传播并终止session，未执行pending按实际终止错完成。初始化失败/退出后/Close竞态均不遗失等待，Close后拒绝新命令。Pause不Reset、不读取reader或提交PCM，保留包/设备buffer，等待命令或取消而非busy spin；Resume继续，暂停不计15秒无进展期限。Close取消唤醒等待，timeout不强释活动COM；同步MF/COM仍可能晚退出。资源仍同线程释放，一次性Render入口保留，清理Stop/Reset HR不覆盖首失败。
公开requireVideoOnly:true及视频source/seek/clock/控制代次保持；Balance/音频变速/AV同步/本owner公开clock未支持或未接，没有对应成功API。既有public identity target保存不等于audio consumer，本轮未改其行为，不暗示完整public能力。无新抽象框架/sink/工程/public测试接口/生产钩子/候选上层补偿，未改默认async。
真实验证：本地专用test1执行16/16通过；生产Release build1成功（1503 warnings/0 errors）。正常依赖Build2后managed publish2，既有SandboxTestEntryPoint/.NET10.0.13实际sandbox4：x64focused17=16pass1fail/exit2；x64related首次199通过（漏partial选择2），修筛选后201/201；x86同最终筛选201/201，skip及其他Counters0。201=原媒体/视频/事件172+owner16+格式/独立buffer11+选择2，非全部音频绿。证据artifacts/audio-owner-controls/{x64-focused,x64-related,x64-related-final,x86-related}/TestResults，各TRX真实Counters145/1226/1244/1248及focused失败stack38–46已读；pcm-owner.json全文1–60与命令诊断已亲读。
唯一一次本轮设备实查GetDefaultAudioEndpoint=0x80070490，Enum/GetCount HR0、active render0、SubmittedFrames0；PCM reader及清理成功。四控制Pause/Volume0/Volume0.5/Resume均NotExecuted且实际返回0x80070490，未把enqueue当成功。设备必需测试保留Failed，不skip、不无依据重试设备、不安装驱动/改系统。尚未进入Initialize/GetBuffer/Stop/Start/SetMasterVolume：真实暂停保缓冲/恢复/音量听感、多包/EOS drain/播放中Close仍DeviceBlocked。历史AVI全量/双容器/endpoint三红未重跑保留，无新AVI实验，不借相关201绿称音频完成。
本轮Nativepublish0/终端脚本0/委派0，publish工具共4含依赖Build2；每次sandbox显式outputRelativePath=TestResults仅TRX小JSON，不回runtime/DLL/source、不盘点清理改造artifacts。managed双架构非Native认证；公开audio identity生命周期/错误/事件/控制完成/rate-clock Unsupported边界接入前提仍待，接入后须新x86+x64冻结公开对照，双NativePending。旧NativeDifferentialFailed/OracleUnstable、首Open红、普通full Open保留，生产audio进展不代表AV或音频完成。精确执行账及下一任务见current三短页。

## 历史摘要：PCM owner 第一 slice（以下为上一轮）
**SourceChangedAudioPartial / AudioNotImplementedPublic / TestsFailing / DeviceBlocked / win-x86 NativePending / win-x64 NativePending / OverallOpen**。
新增生产 Core/Av/IndependentAudioPlaybackOwner：构造启动单 MTA，Run 创建真实 MediaFoundationAudioReader(requireAudioOnlyPcm:true)、调用 WasapiSharedOutput.Render(reader,token)，finally reader.Close；Completion含清理，CloseAsync(timeout)取消并有界等待，不跨线程强释活动COM。输出复用原COM绑定，新增 RenderCore/WritableFrames，以实际PCM格式构建WAVEFORMATEX；一个65536-byte待供包、消费完再Read、设备capacity-padding背压、正确blockAlign拷贝及GetBuffer/ReleaseBuffer配对。EOS最后sample仍消费，包空且padding0才完成；15秒无进展期限不再总时长截断。诊断有界、frames用ulong；reader Unlock错误先释放sample/buffer再传播。超大sample返回原0x8007007A、格式变化拒绝，不加无限队列或补样。
公开MediaExports requireVideoOnly:true和视频source/seek/clock/控制代次不变；Pause/实际Volume本slice未做，下一阶段在owner线程实现Start/Stop与真实consumer，未冒称支持公开audio/AV/音频变速。原版CStateThread.cpp:400–445队列拥有AddRef、590–610析构等线程退出、725–758同线程CoUninitialize，候选StateThread现为STA事件线程；本slice是独立MTA PCM资源owner，不改既有事件线程或默认async，不宣称与原WMP音频全语义等价。
实测：专用test2，首次8项7pass1fail（测试误把不存在目录预期为FILE_NOT_FOUND；真实PATH_NOT_FOUND 0x80070003，已修测试未改生产），复跑8/8。生产Release build1成功；托管Tests publish1成功；x64/.NET10.0.13 sandbox2，focused11=10pass1fail/exit2，related193/193 Completed（原媒体172+owner8+选择2+格式/独立buffer11）。已读TRX实际Counters和输出失败：artifacts/audio-pcm-owner/{focused,related}/TestResults/{pcm-focused,pcm-related}.trx，focused/TestResults/pcm-owner.json全文已读；其余Counters0。不是音频全组绿，旧AVI全量/双容器/endpoint三红未重跑且保留，不再调查AVI。
本次设备实际查询仍GetDefaultAudioEndpoint=0x80070490、Enum/GetCount HR0、active render0、SubmittedFrames0；reader创建/PCM格式成功，但未进入ReadSample/AudioClient.Initialize/GetBuffer。reader.Release0/MFShutdown0、output释放与两次CoUninitialize已记录。持续多包/EOS drain/播放中取消和Close/格式转换输出均DeviceBlocked，不能凭源码断言Passed。Close超时保留owner责任，无法保证同步MF/COM返回有界；Stop/Reset清理HRESULT记Evidence不覆盖首失败。初始化失败/退出后重复Close和纯背压计算已测试，既有friend访问不新增public或测试sink。
本轮Nativepublish0/终端脚本0/委派0，无新项目、Tools修改、生产测试开关、注入输出或上层补偿。两次仅outputRelativePath=TestResults，回TRX/小JSON，未盘点整理清理artifacts。下一Pause/实际Volume与active endpoint验证，随后公开audio identity接入及新x86+x64公开验证仍待；旧NativeDifferentialFailed/OracleUnstable、首Open红、普通full Open保留。精确账与未证边界见current三短页。

## 历史摘要：AVI有限诊断（以下“本轮”为上一轮，不认证本slice）
**SourceChanged / AudioPartial / AudioNotImplementedPublic / TestsFailing / DeviceBlocked / win-x86 NativePending / win-x64 NativePending / OverallOpen**。
当前已有生产增量：MediaFoundationAudioReader.Create(requireAudioOnlyPcm=false)；true以FIRST_VIDEO_STREAM探测确认无视频（仅0xC00D36B3判无视频），拒绝视频及native压缩源，接受满足完整格式契约的PCM/Float。默认false不走新增条件分支。公开MediaExports.cs:19仍requireVideoOnly:true，audio未接入播放器。WasapiSharedOutput仍为64000字节/8kHz/mono一次性试验，缺持续供样、Pause、实际Volume及完整owner；本次不扩架构。
前轮当前源码publish后用既有SandboxTestEntryPoint在x64/.NET10.0.13实跑：WhenAudioOnlyPcmIsRequiredThenWaveSamplesAreDeliveredExactly与WhenAudioOnlyPcmIsRequiredThenAudioVideoInputIsRejected共2/2通过（逐字节PCM、duration40000000及AV拒绝0xC00D36B4）；原IndependentMedia|IndependentVideo|MediaComEventBridge相关172/172通过，不含IndependentAudioTests。artifacts/audio-selection-closeout/{selection,media}/TestResults/{audio-selection,media-regression}.trx均Completed，total=executed=passed=2/172，其他Counters全0，已亲读。这是有限回归，不是公开音频/Native认证。
历史artifacts/audio-only-selection/focused/TestResults/audio-focused.trx完整Results:7–76及Counters:226为28=25pass+3fail；related/TestResults/media-audio-related.trx完整Results:7–248及Counters:1258为200=197pass+3fail；summary均Failed、退出2，其他Counters全0，已分段亲读并核三stack。①AVI解码IndependentAudioTests.cs:176 expected64000/actual63968；②容器对照ComparisonTests.cs:160要求wavResult.Passed && aviResult.Passed，实际WAVE通过/AVI失败；③OutputTests focused stack:67、related stack:14期望hr=0且RenderingSubmittedAndClockAdvanced，实际0x80070490/UnavailableNotCovered。全部原断言及失败历史保留，未改63968、容差或Skipped。
AVI保存证据：Create/Read HR=0、EOS=true，首包1568字节、PTS20000，整体63968/31984frames与原PCM偏移32匹配，duration仍40000000；WAVE为64000/32000frames、PTS0、原hash匹配。comparison.json顶层Passed来自WAVE，不代表双容器通过。fixture源码40×800×2=64000且独立解析hash通过，reader只复制MF buffer current长度、没有按duration裁剪且不丢EOS sample；新默认false分支本身无依据解释32字节缺失。本轮已亲核Create确实在首次Read前seek0，并在既有Tests新增一个最小直接系统MF合同用例；同一fixture、同一流选择和native/current PCM类型（IsEqual flags15），只差SetCurrentPosition(0)。无seek组与seek组均首PTS20000、首length1568、total63968、sourceOffset32、40次Read HR0、EOS=true，seek HR0，输出SHA256同为73CE958AB2ED55F7535EE2BD9DC5532FDF5CA0480F3A06D4B475C61847B7E41B。排除初始seek是该差异的必要原因；不经过产品reader且不seek已复现，差异定位在系统MF容器读取边界，但内部机制仍未知，不宣称新参数回归或原版等价。音频strh为initialFrames0/start0/scale2/rate16000/sampleSize2/length32000，AVIH为100000,16080,0,0,40,0,2,1600,2,1,0,0,0,0；已核Microsoft AVIStreamHeader规范，未发现可证头字段违规，不改fixture。无生产修复依据，原64000硬门仍红；正式合同Passed只是类型/连续源后缀/EOS诊断，不是全量PCM保证。有效JSON及TRX全文已读，见current matrix；两组到此停止，不继续扩调查。
设备精确证据为GetDefaultAudioEndpoint(render,console)=0x80070490，EnumAudioEndpoints(active,render)/GetCount成功但count=0、SubmittedFrames=0，WAVE PCM前后hash正确；只证明本沙箱无active render endpoint，输出能力未证，不归咎整个Windows、不无设备pass。原版本次未跑，不能宣称同设备等价。双Native未跑，win-x86/win-x64 NativePending；旧NativeDifferentialFailed/OracleUnstable、首Open红及普通full Open保留。
本轮账：Tests托管publish2成功兼编译，sandbox2；首次COM S_FALSE被测试初始化误拒绝，未进入MF对照，修正接受S_OK/S_FALSE并平衡COM后第二次唯一有效运行1/1通过、含两有效组。专用build0/test0、Native0、脚本0、委派0。新增IndependentAudioSeekContractTests.cs一个正式最小合同用例、生产/fixture修改0及四页文档更新；不新增项目、不改Tools/default async、不生产测试耦合、不盘点清理artifact。sourceDirectory=artifacts/publish/audio-avi-seek-contract，exe=WpfGfxShape.Tests.exe，两次显式outputRelativePath=TestResults，仅TRX/小JSON。有效artifacts/audio-avi-seek-contract-valid/TestResults/avi-seek.trx为Completed、Counters1/1/1其余0；avi-initial-seek.json两组完整已读。首次失败TRX在artifacts/audio-avi-seek-contract/TestResults。历史WAVE/选择2项/媒体172项不重跑也不计本轮actualtests。下一实际实现仅既有正式项目内部audio-only PCM owner：以完整WAVE输入先做单线程资源拥有、有界持续供样/背压、取消Close排空，再Pause及实际Volume；设备输出须active endpoint，公开限制保持至真实端到端证据齐全，不承诺AVI全量。将来生产改后相关非硬件音频及172组必回归，并重置新双NativePending，不借旧视频Native认证；暂无公开audio case，不乱发布Native。以下稳定差异表与旧阶段正文保留历史边界，不覆盖本摘要。

## 音频与失败语义稳定差异表
路径前缀：原版 `src/Microsoft.DotNet.Wpf/src/`；候选 `Code/WpfGfxShape/`，测试 `Tests/WpfGfxShape.Tests/`。

| 主题 | 原版亲核源码 | 候选亲核源码及结论 | 证据/未决 |
|---|---|---|---|
| 产品能力三分 | WpfGfx/core/av/WmpClientSite.cpp:119–153从实际图HasMedia发布音视频；wmpstateengine.cpp:3540–3605枚举IWMPMedia3 Streams判audio。没有候选式全媒体音轨拒绝策略 | Abi/MediaExports.cs:19公开固定requireVideoOnly=true；IndependentMediaIdentity.cs:252–257只要HasAudio=true就以MF_E_INVALIDMEDIATYPE(0xC00D36B4)失败，视频也不preroll。内部默认false则只处理视频、无音频输出；音频only还会因选择视频失败。公开音频渲染 **NotImplemented**，内部音频工具 **Partial** | 真实MF WhenPublicVideoOnlyPolicySeesAudioThenRealOpenFailsBeforePrerollAsync本轮1/1：内部PCM AVI含音轨，HasAudio=true、Failed、零帧、owner线程退出。是拒绝政策回归，不是兼容变绿 |
| 所有音轨/流索引 | 原版WMP11枚举Streams直到audio；旧图路径HasMedia | MediaFoundationSample.cs:318–349查询GetNativeMediaType(FIRST_AUDIO_STREAM=0xFFFFFFFD, typeIndex=0)，不是硬编码stream0；MF_E_INVALIDSTREAMNUMBER(0xC00D36B3)映射无音轨，其他错误保留未知并在公开策略失败。随后ALL_STREAMS=0xFFFFFFFE取消选择，再FIRST_VIDEO_STREAM选择 | 任意位置存在首个音轨即可拒绝，不必解码所有音轨；未枚举全部track/type，也没有多音轨/disabled轨真实证据，不能声称完整轨选择兼容。未发现可证的索引常量错误，不为扩大覆盖改成猜测扫描 |
| PCM与输出 | 实际codec/设备处理依赖仓外闭源WMP，完整支持矩阵 **Unknown** | MediaFoundationAudioReader.cs:31–88独立first-audio reader验证native PCM或请求decoded PCM；WasapiSharedOutput独立输出试验。生产Av内无播放器调用这两个组件的连接；IndependentVideoPlaybackOwner只维护视频reader/时钟 | 不以独立PCM/endpoint试验冒称公开集成。既有官方0xC00D11BA是具体endpoint失败观察，非所有codec/设备不可测、非无证据系统异常 |
| 已知metadata与错误值 | CWmpPlayer::HasAudio:804–825返回SharedState缓存/S_OK，不把媒体失败HR用作getter HR；SharedState.cpp:146–190独立保存audio/length。WmpEventHandler::MediaError:874–906从IWMPErrorItem取真实failureHR | IndependentMediaIdentity.PublishMetadata及ObserveOpenAsync失败前保存metadata；AudioPresent:847–876、Dimension:882–893、QueryLength:762–781在Failed可成功返回已知值/未知默认值，Failure另存。公共拒绝人为选0xC00D36B4不是WMP真实错误等价证明；ABI null pointer E_POINTER、closed RO_E_CLOSED另属调用错误 | FailedMetadataTests四数据行+null替换属反射装配，并非原版真实codec失败；本轮覆盖通过。音频only在视频选择失败前只有部分metadata，完整已知duration发布时机仍待真实输入定位，不发明补丁 |
| 失败payload/恰一次/旧owner | 原版mediaeventproxy.cpp:285–370发AVEventData：eventType、failureHr、两个length及尾字符；mediaeventshelper.cs:260–277按原HR转MediaFailed异常。WMP媒体事件与状态引擎均可能报错，原版全生命周期恰一次不能仅凭仓内包装代码保证 | MediaEventProxy.BuildPacket:147–171保留HR位值/20字节基础包。OnFailed:429–444同owner且非Failed才转换和通知；ObserveOpenAsync:295–325清理后检查Failed抑制重复；BeginOpen:164–199 invalidate旧proxy并更换owner，回调检查ReferenceEquals。已admitted callback不能当作可撤销 | 本轮COM桥真实vtable/descriptor保留失败包与释放；Failed重复与旧owner规则仅源码审查 **Partial**，不是所有原生竞态通过。不能将回调返回HR与媒体failureHR概念混同 |
| 失败Close/恢复 | SharedState与源生命周期分离；WMP内部资源安全细节仓外Unknown | ObserveOpen失败await owner.CloseAsync后Failed通知；owner.CloseAsync请求取消/结束命令队列，Run finally释放reader；BeginClose聚合owner、operation、events完成，BeginOpen旧owner cleanup串联。运行期OnFailed自身不立即Close，停止播放后资源可留至Close/换源，不等于已证明泄漏 | OpenFailureTests实际空路径失败验证线程退出、Close幂等、失败后新owner；本轮34小集覆盖。真实MF拒绝验证线程退出。完整设备失效/取消交错安全仍Open |
| Volume/Balance/IsMuted | wmpstateengine.cpp:3618–3705实际调用IWMPSettings.put_volume/put_balance；MediaPlayerState.cs:339–380静音通过Volume=0并缓存/恢复，不是独立native mute接口 | SetAudioTarget:704–715合法范围仅存_targetVolume/_targetBalance并S_OK；生产搜索只有字段/内部getter，无消费或DSP/endpoint连接。WPF属性getter来自上层cache，mute也只变目标值 | setter成功 **Partial（目标存储）**，实际音量/平衡/静音输出 **NotImplemented**。这是真实高优先功能缺口，不应以让setter拒绝/含音轨拒绝变绿替代实现 |

### 下一真正实现入口（按依赖与规模）
1. 高优先：在既有IndependentMediaIdentity/owner生命周期中设计最小音频owner接入边界，先audio-only PCM端到端（源metadata、取消/Close、failure HR/事件、实际输出与Volume/Mute），复用独立reader/output已有实现；这是明确功能实现项，不是本任务可安全塞入的小补丁，不先取消公开限制。
2. 再接AV共同时间基准、音轨选择/切换和Balance实际PCM或endpoint控制；之后才以双架构公开COM/Native比较证明设备可用与不可用两条路径，再评估压缩音频。不得承诺所有codec，不能官方fallback。
3. 可独立失败语义入口：用真实audio-only/多轨输入定位“视频选择提前失败时已经可知的metadata是否遗漏”，先明确原版同输入HR/事件与失败getter值，再决定最小metadata发布修复；当前证据不足，不把推测写成已修bug。失败恰一次/旧owner污染需要真实事件归属和自然交错证据，反射初态不能替代。

## 历史：双架构rate有限证据收尾
以下为上一任务账，非本轮新增执行。x86、x64 的 media-speed-ratio-v1 均已有真实执行；状态仍NativeDifferentialFailed / OracleUnstable / OverallOpen。

三角色（official / repeat / candidate）两架构公开 SpeedRatio=0.5/2 setter 均无同步 throw、HRESULT=0、getter 分别0.5/2且 error=null。x86 三份原 media 的 sequence4–6、8–10 本次逐段核读；x64 操作数值引用已读恢复记录，本次只重核身份。

| 架构/角色 | 0.5：Play→红帧 Position ticks | 2：Resume-via-Play→蓝帧 Position ticks | frame 样本（红/蓝） |
|---|---|---|---|
| x86 official | 29860→952446 | 962656→20105964 | 1/32，全部 nonempty |
| x86 repeat | 0→913809 | 931478→20046278 | 1/30，全部 nonempty |
| x86 candidate | 34007→992309 | 1011130→24119606 | 1/5，全部 nonempty |
| x64 candidate（引用已读） | 3570→922166 | 937194→23451806 | 已读红/蓝帧存在 |

以上观察均 frameDelivered/positionAdvanced=true，只支持有限正rate接受/getter/Position推进/帧存在，不是倍率精度、解码PTS或像素认证。PTS/PauseCompleted不可得，音频Unknown。x86 official/repeat HalfRate ticks 952446/913809、x64既有754684/896146不相等：非锁步 raw Position 的 OracleUnstable 保留；首个 Open 即时 height/duration 瞬态旧差异不改时间比较，不据此伪造新的rate根因。

两架构各三业务exit0、parent/audit各1，退出与回收沿用此前实际已读账，本任务不冒称重新核读进程文件。x86本次核读audit全部checks：仅 contract:mediaOperations、oracle:mediaOperations、parentOsExit=false，其余true；x64引用同样已读结果。comparison.oracleStable=false；audit.oracleRawStable=true、totalDiff=0/firstDiff=-1仅媒体无像素文件，不表示操作稳定或NativePassed。

### 源身份集中表（原记录，不是当前树同源供应链证明）
证据仅 artifacts/media-speed-ratio-{x86,x64}/readback/Results；x86既有14文件149073字节，x64既有14文件149046字节，均不含export-receipt.json，数量/字节沿用已读账，未重盘点。以下来自两架构 audit-summary.identities，本次均核读。

| 身份 | x86 / I386 SHA256 | x64 / Amd64 SHA256 |
|---|---|---|
| candidate | F809AC2672A0FEB9F1108BD0F6C16A4EAA5567D243F0BBEF32CC49219818B479 | B78551749BB51FBC2F7DF12F5629DD71F661E8D70D00723D6CA2CB9FA7F6C336 |
| harness | A99815BDC001A49CC73FF3A83225E6E27F757E8D1CEA860AE364E8681FCAC3C3 | 67191D910CF4EFD20AD069DF72CFB7C955E3E02E02636F58DBF7D3F64E967CD1 |
| official | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 |

四个candidate/harness的product均为1.0.0+07574e78cc611bd01173dfe2a30bd90247111e7a、version均1.0.0.0；这是记录版本标签一致，不证明两次构建期间源码未变。构建源快照/时序与当前树一致性Unknown，不能声称当前同源供应链已闭环。official分别来自win-x86/win-x64官方runtime包10.0.13、Microsoft签名；身份门的已读结果为architecture/actualNative/harness/uniqueGfx、eachModuleHash、packageManifest均true。仅核对记录，未复制audit原件。

下一最小实现审查主题：音频不支持时是否明确拒绝并进入正确媒体错误状态。先对照原版与候选的音频流选择/拒绝、HRESULT到MediaFailed及失败后查询/Close状态，定位首个静默成功或状态不一致的具体缺口；volume getter/存储不当作有声输出证明。不承诺立即实现音频框架，不再安排相似rate播放循环；本轮未进行该源码审查。

## 历史：rate生产修改与托管收尾（当时记录）

现生产IndependentMediaIdentity.BeginPlay接受有限非负double：0暂停，正值驱动播放；负值、NaN、±Infinity沿用E_NOTIMPL(0x80004001)，关闭对象优先RO_E_CLOSED。IndependentVideoPlaybackOwner.SetRate先按旧rate重锚query position及frame origin再切换rate；ReadPosition同比缩放，Tick按rate换算frame due，解码PTS不改。ScaleElapsed及position相加饱和，due转换毫秒前限幅；double.Epsilon等待可中断，double.MaxValue缩放饱和。没有添加任意上下界E_NOTIMPL限制，不承诺极端rate真实媒体质量。
Pause(rate0)不覆写owner rate，Seek完成重锚位置/帧时钟但保留rate，Open清_deferredRate且新owner默认_rate=1。WPF原源码MediaPlayerState.SpeedRatio setter将负值夹0，PrivateSpeedRatio另检查NaN并HRESULT.Check，SetSpeedRatio受paused/clock影响；直接COM非法输入结果不等于公开WPF负速合同，未改上层合同。

旧WhenOneInstanceClosesThenOtherRemainsIndependentAndUnsupportedIsPrecise失败已修：rate2成功、另断言负rate E_NOTIMPL，双实例Close幂等/closed HRESULT/另一实例状态/volume独立性均保留。新增非法rate4条（-1/NaN/±Infinity）与有限极值/reset2条。现有0.5/2真实MF性质测试覆盖query clock与frame due同速、原PTS、pause/seek/reopen；controlgeneration16条覆盖排队rate4及旧续体意图12。极值反射检查私有rate/ScaleElapsed明确为托管状态装配验证，不是Native自然交错认证。

最终tests源码之后串行真实执行：旧失败单项1/1，小集24/24，IndependentMedia|IndependentVideo|MediaComEventBridge全组172/172；三份TRX Counters total/executed/passed分别1/1/1、24/24/24、172/172/172，failed/error/timeout/notExecuted均0，已亲读。证据artifacts/media-rate-closeout/old-failure/TestResults/old-failure.trx、rate-focused/TestResults/rate-focused.trx、full-group/TestResults/media-related-full.trx。正常依赖publish及仅入口宏publish均成功（2次），现有SandboxTestEntryPoint执行3次，win-x64/.NET10.0.13/MSTest4.0.1/PublishAot=false；每次显式outputRelativePath=TestResults，未请求回运行包，未用run_tests仅build作执行绿。最终全组后只改文档，无未测源码/tests变动。本轮生产追加修改0、tests文件2；无新Tools工程/生产测试钩子/defaultasync修改/上层role补偿、终端脚本或委派，不整理清理artifacts。

前任务定向18/18及全组166中165pass/1fail、历史160仅为阶段记录，由172托管闭环替代。此处托管收尾的“尚无fresh Native/下一步双架构发布”已由页首既有双架构执行证据取代，不再是任务指令。历史strict红、非锁步official Position OracleUnstable及旧17项/148/pausedseek红保留；音频变速Unknown。Pause无公开完成协议、Rendering非媒体帧，完整cleanup/晚回调/WPF cache等仍Open，不sleep/epsilon/normalize/删字段追绿。

## 历史：rate修改前双架构公开播放控制最小验证
以下“当前/本轮/下一重点”均为修改前时点，不是现rate源码认证；其原值、严格失败及身份事实保留。
**ManagedTestsPassed160TRX / generation12 / FreshNativeExecutedx86x64 / LimitedPositionProgressObserved / NativeDifferentialFailed / OracleUnstable / OverallOpen**。
前任务在正式现有项目新增唯一 media-play-pause-resume-v1，验收场景已改、生产源码修改0；当前树双架构新Native已实跑，不等于NativePassed。当前 ownerqueryclock＋controlgeneration 同源分别新发 Release NativeAOT Shared 与 StrictRender harness，串行 x86 完整 observe＋独立 audit、亲读后再 x64。private 两框架10.0.13、正确arch官方pack Reference、新 AotDllPath；未复用旧Native。既有 continuous-seek/sourcecase 含义、strict字段、输出机制不变。
预注册同业务顺序：固定4秒/2x1/10fps纯视频 A（864 bytes，SHA256 F277087DA15898B6C96720AAEF17062A6E9D221856055CD2B51014FED323E7E4）→Open/Opened/Play→真实 CompositionTarget.Rendering 中 Position>调用前值→Pause提交→3次Rendering原值观察→公开Play恢复→Rendering推进→快速Pause/Play最终意图→Rendering推进→Close。各观察5秒上界仅超时保护，无固定sleep、epsilon、归一化或候选分流；未Open B，沿用资产清单B不构成多源测试。
六业务全部 exit0、无同步控制异常/查询错误/MediaFailed；各仅 sequence2 OpenA opened，Position0、2x1、duration40000000、audio=false/video=true。三侧 mediaContractPassed=true 仅表示有限Position推进/合法调用，不是strict通过、真实解码帧/像素或全部控制完成认证。
源码依据：IndependentVideoPlaybackOwner.Position100ns 独立于frame PTS，SetPlayingAsync入owner队列后才SetPositionClock；IndependentMediaIdentity.BeginPlay返回提交成功，ObserveControlAsync按代次完成但不向公开MediaPlayer发PauseCompleted。Rendering是合成回调不是媒体帧/暂停完成通知；3次相等也不构成完成协议。Pause完成后查询冻结、Resume全程连续/不回跳、无新解码frame下推进均不可裁决；没有把返回后的微量漂移判bug。下一重点代码语义审查：先对照原版与候选代码，确证rate 0/1之外缺失（前次静态已指出）或明确暂停完成/时钟命令协议的具体缺口，再仅针对差异安排双架构真实验证，不重复play观测；rate能力依媒体，不承诺原版支持任意rate。若无可靠公共协议继续保持Unknown，不盲改生产，不以固定sleep、epsilon、normalize、删字段或候选测试钩子补绿。

### 当前原值与严格裁决（official / repeat / candidate，ticks）
| arch | Play首次Rendering | Pause返回 | 三次Pause Rendering（各侧内部相等） | Resume首次Rendering | final Play首次Rendering | Close及barrier |
|---|---|---|---|---|---|---|
| x86 | 1044527 / 1034119 / 1158004 | 1137461 / 1140935 / 1235410 | 1138612 / 1141983 / 1235737 | 1196320 / 1228461 / 1302188 | 1344610 / 1367971 / 1371501 | 0 / 1550781 / 0 |
| x64 | 1058944 / 1053566 / 1091908 | 1193023 / 1115845 / 1163510 | 1193730 / 1116870 / 1163830 | 1265681 / 1174329 / 1221687 | 1381965 / 1297746 / 1341941 | 1579849 / 0 / 0 |
两架构 official自身Position精确不稳，operations oracle=false/candidate contract=false；events两门true，audit passed=false，failedChecks精确为 contract:mediaOperations、oracle:mediaOperations、parentOsExit。无像素，totalDiff0不算绿。首Open瞬态独立标记：official/repeat height0、duration null、video=false，candidate height1、duration40000000、video=true；Position均0、width0，不把其混作播放失败证据或硬置零。

### 当前集中身份、证据及执行账
Results：artifacts/media-play-control-{x86,x64}/readback/Results；native与package同根。四次正常publish均成功：各arch Code/WpfGfxShape/WpfGfxShape.csproj -c Release -r win-{arch} PublishAot=true NativeLib=Shared → native；Tests/WpfGfxShape.ComAcceptance/WpfGfxShape.ComAcceptance.csproj -c StrictRender -r win-{arch} AotDllPath=该新native/wpfgfx_cor3.dll → package。各sandbox执行正式exe --strict-render-observe media-play-pause-resume-v1，显式outputRelativePath=Results；只回15个精简文件，无DLL/runtime/源码/全manifest/module或raw图像。排收据自身14文件字节 x86=168099、x64=168113，含收据总字节Unknown。
| 身份 | PE / bytes | SHA256 |
|---|---|---|
| x86 official | I386 / 1807144 | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 |
| x86 candidate | I386 / 4340224 | EF058DFEDEEDC17A2D3DDF7EA478C5F7E2078D936026D3704EE9B4A5CD002CC8 |
| x86 harness | I386 / 2185728 | 2F1FCA6F46884F2AB3301C93F7290120F3ACE299B94F10E13C062085DE6FDA0E |
| x64 official | Amd64 / 1956648 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 |
| x64 candidate | Amd64 / 4904960 | 48E1723840D60D12205114DFC06C9F63BAAB5AED3F9E9F547E327B49A89F4F85 |
| x64 harness | Amd64 / 2185216 | DCB53CB1714D34317495861834EEB5C3FB11F8F4BB620BD8C3459EEC7F1E72BC |
官方来源 microsoft.windowsdesktop.app.runtime.win-{arch}/10.0.13/runtimes/win-{arch}/native/wpfgfx_cor3.dll，签名thumbprint BB793DB742624269BB5F4515BBE9A3DF418F588D。三侧actualNative/PE/harness/uniqueGfx、父observer前后noWpfGfx、eachModuleHash/packageManifest全true，沙箱原地校验；module/manifest计数x86=592/693、x64=577/692，moduleFailures=[]，snapshot非连续拦截。
x86 observer2912、父13024、业务10748/12496/12520、audit13120；x64 observer10244、父12200、业务11304/12428/12184、audit4120。两arch业务真实exit0/0/0、父/audit真实exit1/1，全部无超时、reaped/drained=true、业务killError=null；差分失败非crash。observer最外层OS exit未记录，不拿intendedExit替代。两arch audit stdout311 bytes、parent stdout73 bytes均非空且亲读；audit stderr0字节，不冒称非空。
前任务执行账：publish4成功、sandbox2（各同沙箱observe1＋独立audit1）、独立build0/test0、终端脚本0、委派0；验收源码仅3文件，生产/项目配置0，无新Tools、不盘点整理清理artifacts、不改输出。六份media各678行已分段全文阅读，以及全部小进程/执行/出口/非空管道及summary身份/checks/尾段已读，均为前任务报告，本次未重核；summary/comparison中重复超长转义合同未声称全文人工核读，原始合同由六份media完整保留。
前置完整160 TRX Passed（160/160/160、failed/notExecuted=0/0）路径 artifacts/media-control-generation/recovery-full-group/TestResults/media-related-full.trx，本轮不重读不重跑；generation12=排队rate2＋旧控制完成意图10，托管真实MF＋反射续体不等于Native自然交错证明。旧红、旧历史及完整cleanup/晚回调/WPF cache/音频/null/Failed/ABI等Open保留；本次仅四页文档收尾，所有程序执行及build/test/publish/sandbox均0、源码及artifacts改动0、终端脚本0、委派0，未研究源码、未重读TRX或media原件。以下历史原文不作当前认证，也未声称全文历史复审。

## 历史：媒体查询时钟双架构Native收尾（以下“当前/本轮/新树”均为当时状态）

**SourceChanged / ManagedTestsPassed（148/148） / FreshNativeExecuted（新win-x86+win-x64） / SeekReturnPositionMatched / NativeDifferentialFailed / OracleUnstable / OverallOpen**。
先在四页保存新x86 done/x64 Pending中间状态，现按真实双架构结果更新。前置x86 publish2/sandbox1；本次x64 publish2均成功/sandbox1，严格串行生产Release NativeAOT Shared→同项目正式StrictRender harness→单case observe+独立audit。固定runtime10.0.13及对应arch官方pack Reference，AotDllPath绑定 artifacts/media-clock-native-x64/native/wpfgfx_cor3.dll。生产/验收源码修改0，无新Tools项目、终端脚本、委派或artifacts整理；未运行旧几何。

### 当前原始Position、事件与有限判定
| 新架构（official / repeat / candidate） | Seek-return（三侧各同值） | ApplicationIdle ticks | Close及Close-barrier ticks |
|---|---|---|---|
| x86 | 5000000 / 25000000 / 10000000 | 10007722 / 10004953 / 10000000 | 0 / 0 / 0 |
| x64 | 5000000 / 25000000 / 10000000 | 10003357 / 10005940 / 10000000 | 10003357 / 10005940 / 0 |
两arch三侧仅一个OpenA opened事件，sequence2、Position0、2x1/duration40000000、HasAudio false/HasVideo true；事件contract/oracle均true，mediaContractPassed三侧true。首Open候选height1/duration40000000/HasVideo true，官方height0/duration null/HasVideo false，宽及Position0；独立源瞬态未裁，不硬置零。x64官方Close及barrier保留各自idle值，不可写成三侧Close0。
两archaudit passed=false，失败检查原文均为 ["contract:mediaOperations","oracle:mediaOperations","parentOsExit"]。无像素case，totalDiff0/firstDiff-1不能当媒体通过；原版两次精确Position自身不稳仍OracleUnstable，候选严格差分红保留，但不因此断言候选clock必错。pausedseek未执行Play/resume推进，不证明Native播放时钟推进、最终目标帧或Seek异步完成；ApplicationIdle不是SeekCompleted，完整cleanup/晚回调/WPF cache/音频仍Open。固定原值，无normalize/epsilon/sleep/retry追绿，未盲改生产。

### 集中身份与证据路径（本轮新树）
证据根为 artifacts/media-clock-native-{x86,x64}/readback/Results/；各含 audit-summary.json（PE/SHA、officialSource/runtimeconfig、checks）、{original,original-repeat,candidate}-media.json（原始operations/events）、对应-process.json、parent-process.json、audit-process.json、execution.json、非空管道及export-receipt.json。仅回Results，不回Package/runtime/source/DLL/全重复modulemanifest；旧x86已有readback内容未整理或重传。
| 身份 | PE / bytes | SHA256 |
|---|---|---|
| x86 official | I386 / 1807144 | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 |
| x86 candidate | I386 / 4340224 | D3F032D43A23C1BF309807E5EA44E8D660252C524A508C80CE6A993F83C3DC08 |
| x86 harness | I386 / 2182144 | EDA24FDD2EAC7C7B6BD67D495FA4E50F997BEFC12DD5B983E46B7D44CD1B29C5 |
| x64 official | Amd64 / 1956648 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 |
| x64 candidate | Amd64 / 4903936 | 1FDF4EEA3F0F6EE5476DDE0511601E86D1289D10A7FEDA83A56B66D5C1D14296 |
| x64 harness | Amd64 / 2181632 | A64DF37E7730B411DF69C5B8DABA4931EF98AFA53ED10790070646D465F5115A |
官方源分别 microsoft.windowsdesktop.app.runtime.win-{x86,x64}/10.0.13/runtimes/win-{x86,x64}/native/wpfgfx_cor3.dll，Microsoft .NET签名thumbprint BB793DB742624269BB5F4515BBE9A3DF418F588D；runtimeconfig两框架均10.0.13。三业务架构/实际Native/harness/uniqueGfx检查均true；父及observer前后noWpfGfx均true，eachModuleHash/packageManifest true，模块观察是采样非连续拦截。

### 真实进程、管道及执行账
x86 observer5732；父6108 exit1；三业务11968/2708/6180 exit0；独立audit8836 exit1。x64 observer12360；父9336 exit1；三业务1576/2512/12120 exit0；独立audit1732 exit1。两arch父/三业务/audit均timeout=false、reaped=true、drained=true，业务killError=null；execution parentExit1/auditExit1/intendedExit1。外层observer OS退出未单独回执不臆造，不因Unknown重复包装。
两archparent-stdout均73字节，原文 {"passed":false,"differences":0,"first":-1,"original":0,"translated":0}；audit-stdout各309字节记录上述三失败检查，audit-stderr空。Results没有非空业务stdout/stderr或parent-stderr（按既有出口仅拷非空），不伪造输出。x86导出收据14文件/116091字节，x64为14/116167，均明确不含收据自身；目录实际各15文件（含空audit-stderr及收据）。x64 moduleCount567/manifestCount692，x86为583/693，未回整份modulemanifest。
前置新x86 publish2/sandbox1与本次新x64 publish2/sandbox1分账；本次没有build/test调用，managed148/148为此前真实执行，不冒称重跑。此前账仍为专用test2仅编译、生产build1、测试publish5（失败2/成功3）、sandbox4；当前托管原件 artifacts/media-clock-managed/{owner,clock,clock-fixed,full}/TestResults/*.trx。旧Native双架构红及历史其它未裁不覆盖。
下一最小播放/PauseResume代码审查点：owner实际命令完成与公开Position查询、无新frame播放推进、Pause冻结/resume连续、Seek重锚及旧owner隔离，明确有界观察与完成边界；本轮不实施新case或源码调查。以下只保留历史过程，未声称全文审阅长历史。

## 历史：托管时钟收尾过程（以下Native发布0及待验证均为当时账）
有限复核保留既有 owner/identity 时钟修改，本收尾未追加生产修改：原 LastTimestamp 只随帧发布；原 WMP UpdatePosition 读真实 currentPosition，而非帧 PTS。查询时钟在 owner 命令实际执行播放/暂停时启停，CompleteSeek 成功后按目标重锚，非提交时刻或第一帧 PTS；帧时间戳和渲染调度未改。Stopwatch.GetElapsedTime(...).Ticks 使用框架高精度100ns转换，不做 timestamp*10000000 的整数乘法；位置累加饱和，已知 duration clamp。Pause冻结、resume延续、Seek冻结后重锚、失败/Close归零、EOS duration均保持。仅支持既有rate0/1，任意rate仍未实现。
锁序为 identity gate → position gate 或 owner gate → position gate，position gate 内不取外层锁、不回调。旧 owner 回调及异步完成仍检查身份，不能清新源状态；Position仍优先_seekPosition，链末才恢复owner clock。已有反射测试仅操纵托管identity初态锁，不证明Native交错。原版WMP闭源时间精度Unknown，不模拟漂移。
新增正式 IndependentMediaPositionClockTests 4例，沿既有公开COM/vtable和真实MF：首帧回调内有界查询证明无新帧Position仍推进；暂停完成后冻结、恢复后推进且不回退、暂停Seek精确新锚后恢复推进；EOS精确duration，Close/null/不同有效源复位及退役owner归零。没有生产clock注入、可见性修改或新工程/Tools。首次3/4因测试用同一路径Open命中既有不换源语义；改成不同有效源后4/4，未放宽零位断言。
真实结果：现有owner渲染1/1；新增4/4；IndependentMedia|IndependentVideo|MediaComEventBridge全组148/148，失败0/跳过0，已亲读执行汇总。Results证据为 artifacts/media-clock-managed/{owner,clock,clock-fixed,full}/TestResults/*.trx。执行使用现有SandboxTestEntryPoint，win-x64/.NET10.0.13/MSTest4.0.1；首两次专用dotnet test exit0只有编译无计数，不计执行通过。自包含测试publish先因入口冲突失败，明确原文 CS0017: 程序定义了多个入口点；指定既有StartupObject后成功，无源码入口改动。第一失败publish日志被警告截断，未臆断其首错；第二次关闭分析器才取得上述完整错误。执行包仅关闭分析器，随后生产Release专用build exit0、0错误/1503既有警告；未改工程分析配置。
调用账：专用test2（无执行计数），生产build1，测试包publish5（失败2/成功3），sandbox4（owner1/1、新例3/4→4/4、全组148/148），终端脚本0/委派0。无生产测试钩子/defaultasync/任意rate扩展，不整理artifacts。本轮Native发布0，旧144及下述Native身份不认证新时钟树。
下一仅新源码x86→x64生产Release NativeAOT Shared及正式StrictRender harness验证既有公开Position case，Results精简。查询时钟正确不要求跨进程两次官方Position精确一致；非锁步wallclock oracle仍不稳，既有NativeDifferentialFailed/OracleUnstable、首Open源瞬态和完整资源生命周期未裁原样保留，不加epsilon/normalize追绿。

## 历史：Seek 立即 Position 查询目标生命周期修复（以下“当前/本收尾”均属旧树）

**SourceChanged / ManagedTestsPassed（历史144/144） / FreshNativeExecuted（win-x86+win-x64） / SeekReturnPositionMatched / NativeDifferentialFailed / OracleUnstable / OverallOpen**。
生产仅改 IndependentMediaIdentity，一个 nullable long _seekPosition 分离查询可见目标与 _pendingSeek 排队意图。合法目标接受时同步记录；Opening 取走排队项、Seeking 串行 flush/paused scrub 期间不丢查询目标。ObserveSeekAsync 在同一 identity 锁内先消费最新排队目标，只在整条链完成且无更新时清目标；旧 owner 的完成因 owner 身份检查不能清新源。Open 成功提交（无后续目标）、Close、新源/null Open、当前 owner 失败清目标，失败后新提交意图仍沿既有合同接受。完成后退回 owner.LastTimestamp，EOS 仍读 duration，不永久钉住播放目标。
上游依据：WmpPlayer.cpp:498-524 SetPosition 设置 SharedState timed-out 位置并 SetTargetSeekTo；540-558 GetPosition 同步更新 transients，超时走目标缓存。wmpstateengine.cpp:143-185 UpdatePosition 优先 targetState/targetInternalState seekTo，再取 IWMPControls.currentPosition，EOS 用 mediaLength；2342-2378 PostSeek 只在 target 等于 pending 时清 target，再清内部 seek 标记，不保留最后 seek 作为永久位置。候选 owner:146-185 flush/CompleteSeek 后设置 LastTimestamp，scrub:223-236 发布帧后才完成；Tick:334-365 用 Stopwatch 调度 PTS 并发布 LastTimestamp。本轮不扩该时钟为完整 currentPosition/rate 实现。
正式 IndependentMediaContinuousSeekTests 扩展：每次 accepted Seek 立即经 vtable[6] 查询 0.5/1/2s；最新目标合并、旧 scrub 帧回调仍见最新目标；Close/null/非null Open 复位；真实 scrub 回调重入 Seek，旧完成不清新目标；Opening 接受目标后真实缺失源失败清目标。仍用既有有效 AVI，无新工程/Tools/生产钩子/可见性修改。反射只持既有 identity gate，非 Native 线程交错；scrub 重入用真实 FrameReady 直接调用 COM/vtable。测试输出位于随机 Results 子目录，不清理 artifacts。
前一源码修复阶段历史 test3（非本收尾重测）：定向5/5 → 补重入/失败后7/7 → IndependentMedia|IndependentVideo|MediaComEventBridge 144/144，均失败0/跳过0/exit0；已亲读精确汇总及最终16行完整日志。无测试失败，无修改 expected 迎合候选；编译有既有分析警告。publish0/sandbox0/独立build0/终端脚本0/委派0；测试内构建不冒称独立 build。
当前树双架构已串行实跑 media-continuous-seek-v1 observe + 同沙箱独立 audit。生产 Release/PublishAot=true/NativeLib=Shared，随后正式 StrictRender/ComAcceptanceSandbox=false/AotRuntimeIdentifier=对应RID/AotDllPath=本轮新native/wpfgfx_cor3.dll；输出 artifacts/seekposition-native-{x86,x64}/{native,package}。固定 private runtime10.0.13 与对应架构官方 pack，三侧同源码 harness；入口参数 [--strict-render-observe,media-continuous-seek-v1]，显式 outputRelativePath=Results，仅精简回传，不含runtime/DLL/source/全modulemanifest。

| 当前实测（official / repeat / candidate） | x86 | x64 |
|---|---|---|
| Results | artifacts/seekposition-native-x86/readback/Results | artifacts/seekposition-native-x64/readback/Results |
| sandbox task | a4a6901ff53b4ae8a5d1e9f42d679cb6 | ab503e45651a4d2684dc0077f315c4df |
| 三次Seek-return Position，三侧各自 | 5000000,25000000,10000000 | 5000000,25000000,10000000 |
| Seek接受及同步getter | threw=false / HRESULT0 / error=null | 同左 |
| ApplicationIdle原始Position ticks | 10008152 / 10004116 / 10000000 | 10003143 / 10008096 / 10000000 |
| Close及Close-barrier Position | 10008152 / 10004116 / 0（两点相同） | 10003143 / 10008096 / 0（两点相同） |
| operations oracle稳定 / candidate相等 | false / false | false / false |
| events oracle稳定 / candidate相等 | true / true | true / true |
| 业务exit；parent/audit exit | 0/0/0；1/1 | 0/0/0；1/1 |
| observer/parent/official/repeat/candidate/audit PID | 12176/3448/12060/6048/10348/12996 | 10988/2468/11812/6092/11356/10592 |
| moduleCount / manifestCount | 583 / 693 | 567 / 692 |
| export收据排自身文件数 / bytes | 14 / 116167 | 14 / 116170 |
| candidate actualNative SHA256 / PE / bytes | E4465D7A0BB015B8AB75DA701272FF904E66CC525C83E4B7F6D420258781694E / I386 / 4338176 | A0215782F439F2B7C177DD75387B1B801CF28F495305DFD2971B5F5D2C2AEFAC / Amd64 / 4902912 |
| harness SHA256 / PE / bytes | DED25D754DBBCA40E4DA51922F76558CBC24CACAF25944126B4DF8AEF61E9096 / I386 / 2182144 | 92469A40C46AB8EFE2E8DD8F1FDE2458B816535D2EBC370BA9198D46E5B2AA82 / Amd64 / 2181632 |
| official actualNative SHA256 / PE / bytes | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 / I386 / 1807144 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 / Amd64 / 1956648 |

身份实际路径为各task/Reference（official两侧）与task/Native（candidate），harness为task根 WpfGfxShape.ComAcceptance.dll。officialSource为 .nuget/packages/microsoft.windowsdesktop.app.runtime.win-{x86,x64}/10.0.13/runtimes/win-{x86,x64}/native/wpfgfx_cor3.dll；audit核三侧actualNative、architecture、uniqueGfx、harness均true，父/observer前后零gfx、eachModuleHash/packageManifest均true；snapshot非持续拦截。
有限修复已生效：旧候选立即查询三个0的缺口在当前双Native已消失。整体仍 NativeDifferentialFailed / OracleUnstable：首业务差异 sequence1 OpenA-return height官方0/候选1、duration null/40000000、HasVideo false/true，首Open源瞬态独立未裁，不能强行同步全零；两官方 sequence9 Position 原值不同，未满足完整oracle稳定门。既有supervisor仍执行candidate取红，不宣称稳定门通过。x64三侧各一次opened（2×1、duration40000000、position0、audio false/video true），无failed/ended；Close/barrier均threw=false/HRESULT0，宽高0/0、duration null、audio false/video true，不能认证完整晚回调释放。
双架构五个受控进程均timeout=false/reaped=true/drained=true，业务killError=null。parent stdout各73字节、audit stdout各309字节已亲读，audit stderr均0；无其它非空管道导出。audit失败仅 contract:mediaOperations、oracle:mediaOperations、parentOsExit；空raw totalDiff0/firstDiff-1不是像素Passed。observer外层OS exit工具未报告，Unknown；execution.intendedExit=1不替代实际外层exit。出口各15文件含收据，自身字节排除、含自身总bytes Unknown。
本收尾生产/验收源码0，test0/独立build0/终端脚本0/委派0；自身x64 publish2成功/sandbox1（含独立audit1），此前新x86 publish2/sandbox1另账，合计当前双架构publish4/sandbox2；既有警告保留。144/144与test3是上一源码修复阶段历史，不冒称本轮重测。亲读本轮x64三个Seek-return/HRESULT、原始ApplicationIdle、首Open、事件/Close、身份checks、五进程与execution、非空stdout及export；未重审重复转义长合同或全modulemanifest。未retry、normalize、epsilon、sleep、删除采样或更改默认async/上层补偿，不整理盘点artifacts。
下一仅最小 currentPosition/clock 源码审查（本轮不开展）：对照上游SharedState/WmpPlayer与owner.LastTimestamp/PTS调度，区分pending target、完成后实际位置与时钟/rate；先明确合同与最小修复边界，不新增播放样例或直接扩rate。第一Open瞬态、最终目标帧/paused异步完成、null/Failed全合同及晚回调资源仍未裁。见[恢复](../current/current-recovery.md)、[下一任务](../current/next-code-task.md)、[矩阵](../current/current-validation-matrix.md)。

## 历史：连续 Seek 双 Native 有限实证（以下本任务为旧树）

**FreshNativeValidated（x86+x64已执行，不等于通过） / NativeDifferentialFailed / OracleUnstable / OverallOpen**。
本任务生产修改0，仅正式ComAcceptance内StrictMediaSource及注册/比较/audit复用增加media-continuous-seek-v1，无新工程/Tools。既有纯视频AVI A=4s/2×1/10fps/前2秒红后蓝，864字节，SHA256 F277087DA15898B6C96720AAEF17062A6E9D221856055CD2B51014FED323E7E4。Open→Opened→明确Pause→ScrubbingEnabled=true→连续Position ticks 5000000/25000000/10000000；三次之间仅同步getter记录，无等待/yield/sleep/Close或磁盘checkpoint，三次后才checkpoint。三侧同源码同case，无role业务分支。
预注册公开完成边界：MediaPlayer.cs:247-266 Position仅seek/set/get，公开事件Opened/Ended/Buffering不含SeekCompleted；ApplicationIdle仅固定逻辑观测，不是最终帧/seek/paused完成协议。未做目标轮询、墙钟位置断言、像帧选择、阈值或补偿。没有帧证据，**仅稳定证明同步接受；最终最新目标帧/paused异步完成未裁**，mediaContractPassed只表示合法提交与Opened/未Failed有限合同，不是全通过。

| 本轮实测 | x86 | x64 |
|---|---|---|
| official/repeat/candidate实际exit | 0/0/0 | 0/0/0 |
| parent/audit实际exit | 1/1 | 1/1 |
| 三次同步接受/查询 | 全部threw=false/HRESULT0/error=null | 同左 |
| Seek返回Position，官方两次/候选 | 5000000,25000000,10000000 / 0,0,0 | 同左 |
| ApplicationIdle Position，official/repeat/candidate | 10006551/10005413/10000000 | 10007309/10007022/10000000 |
| oracle operations/events稳定 | false/true | false/true |
| candidate operations/events相等 | false/true | false/true |
| moduleCount/manifestCount | 583/693 | 567/692 |
| 出口排收据自身文件/字节 | 14/116042 | 14/116074 |

首差异均sequence1 OpenA-return height官方0/候选1，另duration null/40000000与HasVideo false/true；首次Open瞬态单独保留未裁，不以该字段要求同步全零。Seek自身首差异sequence6返回Position官方5000000/候选0。sequence9两官方Position不等，故OracleUnstable，未改标准。sequence10 Close/11 Close-barrier均未throw；x86官方Close position0、repeat Close0/barrier10005413，x64官方Close/barrier10007309、repeat均0，候选均0；其余关闭getter均0/0/null/false/true。每侧仅opened事件一次，2×1/40000000/position0/audio false/video true，无failed/ended。不能由Close返回及barrier证明所有晚回调资源生命周期。

| SHA256 / PE | x86 | x64 |
|---|---|---|
| candidate actualNative | A5DA61020BB509569700BDEE77F43EAB89ED82A0F2A65D63E1F60DF1FA54C39F / I386 | BE9806DF4019F785D51C14DCB77EA929B7A0222A4D52A5CE1A0E6A583189BDF2 / Amd64 |
| harness DLL | 1A7A49DA565BE825D6C597FDE69ABBBBAFCF89C657484792925E07EBC977248C / I386 | 368C7B38E103A358CD2743D955B7CC7BE083DA83C9A7584A40F89C490E27B956 / Amd64 |
| official actualNative | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 / I386 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 / Amd64 |

Native长度4338176/4902400；harness长度2182144/2181632。固定private runtime10.0.13及对应arch官方pack，Reference/Reference/Native实际绑定；同架构harness三侧一致。architecture/uniqueGfx/actualNative/harness、父observer前后零gfx、eachModuleHash/packageManifest均true，moduleFailures=[]。完整module/manifest同沙箱独立audit，不回全表；snapshot非持续拦截。
根d:/lindexi/Code/dotnetcampus/WpfLab/WpfGfxShape/WpfGfxShape。生产Code/WpfGfxShape/WpfGfxShape.csproj Release、对应RID、NativeLib=Shared，输出artifacts/continuous-seek-public-{x86,x64}/native；正式harness Tests/WpfGfxShape.ComAcceptance/WpfGfxShape.ComAcceptance.csproj StrictRender、对应RID、ComAcceptanceSandbox=false、AotDllPath指向该轮新Native，输出同架构package。既有NativeAOT/Shared、SDK/TFM/defaultasync及普通full参考门不改。
入口WpfGfxShape.ComAcceptance.exe，arguments=[--strict-render-observe,media-continuous-seek-v1]；严格串行x86生产/harness发布→observe+独立audit→读原件，再x64同序。official两实例先执行；完整operation oracle未稳定，candidate仍由既有supervisor执行取红，不冒称满足“稳定后candidate”的认证门，不重跑追绿。
- [x86 Results](../../artifacts/continuous-seek-public-x86/readback/Results)，task=b1c856ada45641a9a2dcd16af0f3953b；observer1608/parent5872/official816/repeat8736/candidate6276/audit11372。
- [x64 Results](../../artifacts/continuous-seek-public-x64/readback/Results)，task=d888b911975a4a15b5d3031d02649eae；observer4780/parent7840/official1168/repeat5716/candidate3008/audit3100。
五进程均timeout=false/reaped=true/drained=true，业务killError=null；observer外层OS exit工具未报告，Unknown，不用intendedExit代替。audit失败项仅contract:mediaOperations、oracle:mediaOperations、parentOsExit。非空parent stdout各73字节、audit stdout各309字节已读；业务/parent无非空stderr导出，audit stderr0字节。仅Results回传，各含收据15文件，含自身总字节Unknown；无runtime/DLL/source/全modulemanifest。空raw totalDiff0不是像素Passed。
六份原始media各453行已全文分段亲读；身份/checks/尾部、真实五进程及execution/出口计量与非空stdout已读，重复超长转义合同不冒称全文人工阅读。publish4成功/sandbox2（含独立audit2）/本任务test0/独立build0/终端脚本0/委派0；既有警告保留，不盘点清理重组artifacts。
前任务141/141另账，真实托管MF加反射锁非Native交错；不由该绿认证新Native。本任务只有同步接受有限证据，旧sourcecase首次Open红及未裁原样保留，不改整体Passed。下一仅源码Position/clock：IndependentMediaIdentity.Position:691-705在Seeking仍读owner.LastTimestamp，核对原版WmpPlayer/SharedState目标缓存与时钟；不再新增相似播放例，不扩rate功能或本轮改生产。

## 前任务：连续 Seek 最小修复；首次 Open 独立未裁（以下Pending为历史）

**SourceChanged / ManagedTestsPassed（本轮141/141） / FreshNativePending（win-x86+win-x64） / OverallOpen**。
生产仅修改 IndependentMediaIdentity：Seeking 接受并合并最新合法目标；ObserveSeekAsync 在当前 owner.SeekAsync（含 flush/paused scrub）完成后串行提交最新目标，不让旧完成发布最终状态。_seekAfter 保持 Playing/Paused/Stop 意图；replay 使用同链；失败清 pending，Close/换源仍依原 owner 取消和完成链隔离。未修改 owner、MF callback、PTS、rate/timeclock、输入范围/100ns 单位/HRESULT、defaultasync、可见性或添加钩子。
原版依据：WmpPlayer.cpp:498-524 SetPosition 将100ns转秒并 SetTargetSeekTo/AddItem，无 Seeking 拒绝；UpdateState.cpp:151-160 同锁替换最新目标；wmpstateengine.cpp:741-750 更新 target，PostSeek:2341-2354 仅在 target 等于完成目标时清除，避免旧完成吞新目标。候选原 BeginSeek 的 Seeking/0x8007139F 与此不符；owner.SeekAsync 单 flight 必须保留，不能直接删除 owner 的 _seek 拒绝：BeginFlush 取消旧 read，OnFlush/活动回调排空后 CompleteSeek/EndFlush 才推进 epoch，scrub 还需等待新帧。
首次 Open：检查 TryCommitOpen、Dimension、Length/QueryLength、Video/AudioPresent 与原 SharedState 逐 getter 持锁，未确证已完成信息跨 getter 的内部不变量违反；宽旧高新/末 presence 新可由合法提交穿过多次查询解释。**首次Open-return精确等价未满足/不能由当前非锁步方法裁决普遍兼容**。同一生命周期同步点可比较；返回附近并发观测应审查合法轨迹而非单次墙钟锁步。这仅是方法问题讨论，不改变用户完全相同要求、原字段、失败、阈值或将红改绿。下方旧双Native红证据原样保留，不认证新 Seek 树；不再构造 Open 反射测试或反复发布。
本轮正式测试 IndependentMediaContinuousSeekTests（既有 MediaFoundationResourceTests partial）：真实托管 MF owner，反射只持既有 identity gate 确保连续提交，非 Native 真交错；5000000→10000000→20000000 最新目标、paused scrub、Close、Open(null) 打断。先3/3，补 scrub 后4/4，随后 IndependentMedia|IndependentVideo|MediaComEventBridge 141/141；各失败0/跳过0/exit0，亲读日志。有既有分析警告；不宣称覆盖 Playing/失败注入/新非null源全边界。
本轮 test3、publish0、sandbox0、独立build0、终端脚本0、委派0；无新工程/Tools，不整理 artifacts。x86+x64 必须 FreshNativePending，旧137及旧Native不认证新树。下一仅为连续Seek双架构最小公开case，规格见[next-task](../current/next-code-task.md)；整体Open。

## 历史：首次Open最终源码双Native实证（以下“本任务/当前”均为该轮记录）

**SourceChanged / ManagedTestsPassed（前任务最终137/137） / FreshNativeValidated（x86+x64已实跑，不等于通过） / NativeDifferentialFailed / OracleStableThisRun / OverallOpen**。
本任务生产/验收源码及配置修改0；成功metadata仍在preroll及pending seek后由TryCommitOpen同_gate检查owner/closing并提交Opened/presence，不再提前PublishMetadata。实际串行x86生产Release NativeAOT Shared publish→正式StrictRender harness publish→observe及同沙箱独立audit→亲读，再x64同序，没有重跑追绿。
**异步瞬态精确相等未满足**。sequence1 OpenA-return六getter顺序width/height/durationTicks/positionTicks/HasAudio/HasVideo：官方及repeat两arch均0/0/null/0/false/false；候选x86=0/0/null/0/false/true（首差异HasVideo），x64=0/1/10000000/0/false/true（首差异height，另有duration/HasVideo）。不得标sourcecase PassedLimited，不以旧Native或托管绿替代。

### 新结果与原始记录

| 实测 | win-x86 | win-x64 |
|---|---|---|
| official/repeat/candidate实际exit | 0/0/0 | 0/0/0 |
| parent/audit实际exit | 1/1 | 1/1 |
| oracle operations/events | true/true | true/true |
| candidate operations/events相等 | false/true | false/true |
| metadata/module/parent gate | true/true/true | true/true/true |
| 三侧mediaContractPassed | true | true |
| moduleCount/manifestCount | 583/693 | 567/692 |
| 出口排收据自身文件/字节 | 14/130195 | 14/130206 |

两arch三侧OpenB-return、OpenNull-return=0/0/null/0/false/true；Null-barrier及ReopenA-return=0/0/null/0/false/false；Close及Close-barrier=0/0/null/0/false/true。三个opened事件及snapshot分别2×1/10000000、4×2/20000000、2×1/10000000，position0、audio false/video true。全部查询error=null/HRESULT0、操作threw=false；原始Position所有值0但不设永久零前提，不normalize、不删除return采样或改容差。
五进程各自timeout=false、reaped=true、drained=true，业务killError=null。parent实际exit1为diff非崩溃；audit仅contract:mediaOperations及parentOsExit失败。observer最外层OS exit工具未明确，不用intendedExit替代。无像素，mediaNoPixels=true、空raw totalDiff0不是视频pixel通过。

### 新身份（不复用旧绿）

| SHA256 / PE | win-x86 | win-x64 |
|---|---|---|
| candidate Native | D62ACF4F035908855EE5382056ADF4A193C6AE3A7ACB3C16E012FAEEE3CB3F7D / I386 | 90EB108B40E89FC4CD05EA5F3918B6A32053322FC359391FDF8B7C8193A8A283 / Amd64 |
| harness DLL | 639DDCB292C11BF64380B0DF73A66CBAFAB06773E68FF7255838BE98E46D865E / I386 | A07740C5C97C0E093F91F0737AA825EF4481F22134E80C2E5EA0E1A0B0842765 / Amd64 |
| official Native | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 / I386 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 / Amd64 |

Native长度4336128/4899840，harness DLL长度2176000/2175488；产品版本1.0.0+07574e78cc611bd01173dfe2a30bd90247111e7a。三业务同架构同冻结harness，actualNative分别Reference/Reference/Native，与新SHA一致。architecture/uniqueGfx/actualNative/harness均true；parent/observer前后零gfx、eachModuleHash/packageManifest均true，moduleFailures=[]。完整module/manifest同沙箱原地独立审计，不回表；snapshot非持续拦截、签名非完整信任链、排空非完整生命周期认证。
官方来自对应架构microsoft.windowsdesktop.app.runtime.win-{x86,x64}/10.0.13/runtimes/对应RID/native，隔离Reference；候选隔离Native。private Microsoft.NETCore.App及WindowsDesktop.App均10.0.13，SDK/TFM/defaultasync/输出机制不改；ComAcceptanceSandbox=false仅现有strict，不关闭普通full RequireReferenceData。

### 发布、Results、进程与调用账

根d:/lindexi/Code/dotnetcampus/WpfLab/WpfGfxShape/WpfGfxShape。生产Code/WpfGfxShape/WpfGfxShape.csproj：-c Release -r对应RID -p:NativeLib=Shared -o artifacts/open-first-final-对应架构/native，既有PublishAot=true/SelfContained=true。harness Tests/WpfGfxShape.ComAcceptance/WpfGfxShape.ComAcceptance.csproj：-c StrictRender -r对应RID -p:ComAcceptanceSandbox=false -p:AotDllPath=上述根/artifacts/open-first-final-对应架构/native/wpfgfx_cor3.dll -o artifacts/open-first-final-对应架构/package。
入口WpfGfxShape.ComAcceptance.exe，arguments=[--strict-render-observe,media-source-v1]，sourceDirectory=对应package；显式outputRelativePath=Results，localOutputDirectory=artifacts/open-first-final-对应架构/readback。official两独立业务进程后candidate，同逻辑固定A→Opened→B→Opened→null→barrier→A→Opened→Close→barrier。
- [x86 Results](../../artifacts/open-first-final-x86/readback/Results)，task=68de011b3afe4b20b7020f4bef7c3d78；observer11200、parent5156、official11152、repeat11388、candidate7944、audit2036。
- [x64 Results](../../artifacts/open-first-final-x64/readback/Results)，task=53ee0c0bc39748cbadb110743a17d1fc；observer9788、parent7908、official10132、repeat1896、candidate1308、audit10024。
各含收据15文件；排除收据自身的出口计量见上表，含收据总字节NotAvailable。不回包/runtime/DLL/source/完整module或manifest。非空parent stdout各73字节、audit stdout各275字节已读；audit stderr空，其余空管道按既有规则省略。
六份原始media各526行已分段亲读至EOF，完整operations/events/queries/errors/metadata和原position值保留。已读小summary、checks/identities、actualNative/harness与进程/导出收据；重复超长转义合同副本不冒称人工全文读。
本次publish4成功/sandbox2（observe2+内部独立audit2）/test0/独立build0/终端脚本0/委派0。两正式项目，无新Tools/工程，无源码配置修改、不盘点整理artifacts、不sleep/retry追绿；托管137/137为前任务，不伪记本次测试。

### 确切源码风险与下一可执行差异

IndependentMediaIdentity.cs:228-237 TryCommitOpen同锁提交State和presence，只保证提交本身；:255-274后台preroll提交可以发生在连续COM getter之间，:677-693 QueryLength与:720-725 Video分别按当时State查询。x86末项已新而前项旧，x64宽旧高新，说明移除早发布不能承诺消除跨getter完成竞争。原版多getter亦分别持锁，不保证瞬间全等或Open返回前全零；本次oracle稳定不变成任意调度保证。
下一最小代码差异只在现有测试项目补受控提交交错回归，沿IndependentMediaOpenPublicationTests/FailedMetadataTests既有反射装配与同步信号验证提交前后逐getter不变量、旧owner/closing拒绝；不新增生产钩子或更改可见性。先以不变量和原版发布阶段证明真实缺口，再决定生产缓存阶段是否要改；当前证据不足以给出保证跨进程瞬态全等的生产补丁，禁止盲delay/同步硬置零/role补偿/删return采样/normalize或放宽容差。连续Seek可另项明确Open，不假设sourcecase已过。
null可早于返回完成，barrier不是关闭协议；null/Failed全合同、真实WPF cache/epoch/cleanup并发/完整生命周期、Seek/Position/rate/失败清理/音频仍Open。历史audio-present OracleUnstable、PCM WAV旧红、alpha/clip有限绿及普通full未跑/旧失败/参考缺件保留。合同页旧opennull-final“当前”段仅旧树历史，以本段及三个current页面新open-first-final结果为当前裁决。

## 历史：首次Open成功发布阶段已修改，托管最终验证完成（以下Pending及本次均为当时记录）

**SourceChanged / ManagedTestsPassed（最终137/137） / FreshNativePending（win-x86+win-x64） / OverallOpen**。
IndependentMediaIdentity.ObserveOpenAsync成功路径不再在owner.OpenAsync后提前PublishMetadata；preroll及pending seek处理后，经TryCommitOpen在同一_gate内核对当前owner及closing，提交Opened与presence。失败路径PublishMetadata、旧owner隔离、Close/null完成链保持；未改变默认async、SDK/TFM或可见性，无生产测试钩子。
IndependentMediaOpenPublicationTests反射装配当前/旧owner/closing三例，前段3/3通过，不是Native reader/preroll真实交错证明。IndependentMediaFailedMetadataTests.WhenFirstOpeningOrClearedThenComPresenceIsFalse将null清除断言放到现有Completion完成之后，保留断言；不再要求提交null立即false。
前段完整组136通过/1失败（共137）；上述完成合同修正后，本次先精确筛选FullyQualifiedName=WpfGfxShape.Tests.IndependentMediaFailedMetadataTests.WhenFirstOpeningOrClearedThenComPresenceIsFalse，1/1通过；再筛选FullyQualifiedName~IndependentMedia|FullyQualifiedName~IndependentVideo|FullyQualifiedName~MediaComEventBridge，137/137通过。两次exit0、失败0/跳过0，已亲读结果；当前修改的测试均包含于最终通过组，有既有警告。
本次收尾test2、独立build0、publish0、sandbox0、终端脚本0、委派0；不新Tools/工程，不整理artifacts。前段3/3及136/137为历史调用，不能改写成一次全绿。
原版多getter分别持锁，不能保证跨getter原子快照，也不保证Open返回前各字段全零。移除提前发布不能承诺消除跨getter与异步完成竞争。返回采样保留原值、所有字段及HRESULT/error，仍完整严格比较；不normalize Position、不删断言、不sleep或重试追绿。
旧134/134及下方opennull-final/close-final双Native仅认证各自旧树，不能认证当前首次Open源码；旧NativeDifferentialFailed/OracleStableThisRun不外推当前树。本树两架构FreshNativePending，整体Open。
下一任务只对当前树串行x86生产publish→正式harness publish→media-source-v1 observe及同沙箱独立audit→亲读，再x64同序，不扩大Native范围或研究新源码。
根d:/lindexi/Code/dotnetcampus/WpfLab/WpfGfxShape/WpfGfxShape；下列项目/输出相对此根。生产Code/WpfGfxShape/WpfGfxShape.csproj：-c Release -r win-x86（然后win-x64） -p:NativeLib=Shared -o artifacts/open-first-final-{x86,x64}/native；项目既有PublishAot=true/SelfContained=true不改。
harness Tests/WpfGfxShape.ComAcceptance/WpfGfxShape.ComAcceptance.csproj：-c StrictRender -r对应RID -p:ComAcceptanceSandbox=false -p:AotDllPath=上述根/artifacts/open-first-final-对应架构/native/wpfgfx_cor3.dll -o artifacts/open-first-final-对应架构/package。入口WpfGfxShape.ComAcceptance.exe，arguments=[--strict-render-observe,media-source-v1]，sourceDirectory=上述package，outputRelativePath=Results，localOutputDirectory=artifacts/open-first-final-对应架构/readback。
固定private runtime10.0.13及对应架构official pack隔离Reference；同架构同冻结exe，official/repeat稳定性先判，再candidate，完整身份/module/manifest同沙箱审计；每次仅回精简Results，不回包/runtime/DLL/source/完整重复module表。不关闭普通full RequireReferenceData。新SHA/PE及真实exit/计数待新实测，不填旧值。
null/Failed全合同、真实WPF cache/epoch/cleanup并发/完整生命周期、Seek/Position/rate/失败清理/音频仍Open。

## 历史：Open(null) presence 生命周期最小修复（以下“当前/本次/下一”均为当时记录，不认证当前树）

**SourceChanged / ManagedTestsPassed（新小组6/6、相关134/134，前任务） / FreshNativeValidated（win-x86+win-x64） / NativeDifferentialFailed / OracleStableThisRun / OverallOpen**。

源码依据：上游WmpPlayer.cpp:169-182同步清position/length/width/height，未清presence；UpdateState.cpp:48-85提交null目标Stop及有效URL；wmpstateengine.cpp:3777-3844在状态线程BeginUrlArc成功put_URL之后SetHasAudio(false)/SetHasVideo(false)。SharedState.cpp:122-141持锁缓存bool。因此提交与清除不是同一阶段，线程排队不保证晚于调用返回。

IndependentMediaIdentity.BeginOpen不再在提交null时清presence；先捕获旧owner metadata，仍立即移除owner，尺寸/position/length按原查询路径清零。CompleteClearSourceAsync等待原CompleteCloseAsync链（旧owner.CloseAsync、既有operation/cleanup/exitEvents及retired proxy admitted drain），成功后持_gate核对source token、null path/null owner及非closing/terminal，再清bool。新Open更换token，旧清源不能覆盖新源；Close及terminal继续阻止旧提交。重复null/同源字符串no-op保持；无旧工作时同步完成，不人为排队。Invalidate、finally Dispose及Source.NotifyFrame原位置保持，不强释仍用COM资源、不加reaper/等待/sleep/defaultasync改动。

新增IndependentMediaNullPresenceTests共6例：待排空即时保留、排空后清除、重复null保持同一Completion、新Open不被旧清源覆盖、首次重复null同步、同源no-op。反射装配初值/替代源metadata；实际MediaEventProxy已admit的外部回调由事件信号释放，不mock本项目实现，不是Native decode真实交错证明。替代源使用无效源等待既有完成后再装配metadata，仅证明代次隔离。未改变可见性或添加生产测试钩子。

本任务test调用5次：前2次exit1且大量警告截断未显示诊断；随后独立build1次exit1明确测试回调ABI签名CS8757；修正后第3次test为5通过/1失败（初始装配缺owner），补齐owner后第4次小组6/6，第5次filter IndependentMedia|IndependentVideo|MediaComEventBridge为134/134，失败0/跳过0/exit0。已亲读两次通过结果；不称无警告。publish0/sandbox0/终端脚本0/委派0；不新Tools/项目、不盘点或整理artifacts。

未知边界：关闭链可能在Open(null)返回前完成，不能把即时true作为无条件永久expected；dispatcher barrier也不是本链完成协议。清理失败沿现有任务传播，不认证失败后完整合同。原版BeginUrlArc与候选关闭完成并非等价调度点；本次新双Native返回/barrier采样已吻合，仍不认证任意调度。OpenA-return早metadata另项不修；当前Close由本次新Native采样认证，旧成功不绑定新源码。

以上test5/build1、publish0/sandbox0为源码修复任务历史；本次真实验证独立记账如下，不用旧Close hash认证。

## 历史：Open(null)当时最终源码双Native结果（非当前首次Open树）

串行x86生产publish→正式harness publish→observe+同沙箱独立audit→亲读，再x64同序；仅media-source-v1，同架构同冻结exe固定A→Opened→B→Opened→null→barrier→A→Opened→Close→barrier。official两次独立运行精确稳定，candidate随后运行；原值完整合同比较，无删字段、Position normalize、候选补偿、等待或容差变更。

| 本次实测 | win-x86 | win-x64 |
|---|---|---|
| official/repeat/candidate exit | 0/0/0 | 0/0/0 |
| parent/audit exit | 1/1 | 1/1 |
| oracle operations/events | true/true | true/true |
| candidate operations/events相等 | false/true | false/true |
| metadata/module/parent gate | true/true/true | true/true/true |
| 三侧mediaContractPassed | true | true |
| OpenNull-return六getter | 三侧0/0/null/0/false/true | 同左 |
| Null-barrier及ReopenA-return | 三侧0/0/null/0/false/false | 同左 |
| Close及Close-barrier | 三侧0/0/null/0/false/true | 同左 |

六getter顺序width/height/durationTicks/positionTicks/HasAudio/HasVideo；以上查询均error=null/HRESULT0、操作threw=false。旧OpenNull-return true/false采样差异本次两架构消除；不代表任何调度下必须返回true，关闭可早于返回，barrier非关闭协议。ReopenA opened与snapshot均2×1/10000000/0/false/true，未观察到旧清源覆盖；非任意并发证明。
首差异仍sequence1 OpenA-return：官方/候选height0/1、durationTicks null/10000000、HasVideo false/true；width0/0、position0/0、HasAudio false/false。OpenB-return三侧0/0/null/0/false/true。三个opened事件与snapshot分别2×1/1s、4×2/2s、2×1/1s，events严格相等，全部查询无错误。本次Position原值均0，不提升为精确0硬前提。首次Open早metadata为下一独立最小审查项：沿BeginOpen首次owner创建、metadata捕获/缓存发布与原版状态线程发布核对；不得硬置同步全零或顺带重构。

### 本次身份集中页（新SHA，不引用旧Close）

| SHA256 / PE | win-x86 | win-x64 |
|---|---|---|
| candidate Native | 1E16D9CA6B23572E1CC13CF2AB493E4ED083E64FF8D7B56C9599FBCB7F88674E / I386 | 1B4E3D922BD92CAFC0D9E47478BB4EA2793E412902AEDC4D7ADF5C01D11054C1 / Amd64 |
| harness DLL | 664044B363C3AEA4AE41BF9A94AD89207FB59A4B57519C4FF014B102634E250F / I386 | C51B3D736EBE6547A958A023D36D4AC8689232142FD142B894485BD2A3E242EF / Amd64 |
| official Native | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 / I386 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 / Amd64 |

工作区外层根d:/lindexi/Code/dotnetcampus/WpfLab/WpfGfxShape；下列命令路径相对此根。生产源WpfGfxShape/Code/WpfGfxShape/WpfGfxShape.csproj，参数-c Release -r win-x86或win-x64 -p:NativeLib=Shared，项目PublishAot=true/SelfContained=true，-o WpfGfxShape/artifacts/opennull-final-{x86,x64}/native。正式harness源WpfGfxShape/Tests/WpfGfxShape.ComAcceptance/WpfGfxShape.ComAcceptance.csproj，-c StrictRender -r对应RID -p:ComAcceptanceSandbox=false -p:AotDllPath=d:/lindexi/Code/dotnetcampus/WpfLab/WpfGfxShape/WpfGfxShape/artifacts/opennull-final-对应架构/native/wpfgfx_cor3.dll，-o WpfGfxShape/artifacts/opennull-final-对应架构/package。四次专用publish成功，有既有分析器警告。新DLL长度x86=4336128/x64=4899840；harness DLL=2176000/2175488。
private Microsoft.NETCore.App和WindowsDesktop.App均10.0.13；官方对应架构NuGet microsoft.windowsdesktop.app.runtime.win-{x86,x64}/10.0.13/runtimes/对应RID/native隔离Reference，Microsoft签名；候选Native隔离。三侧实际architecture/uniqueGfx/actualNative/harness均true；parent及observer前后零gfx、eachModuleHash/packageManifest均true，moduleFailures=[]。x86 module583/manifest693，x64 module567/manifest692，全表留同沙箱原地审计。

### 本次Results、进程和回传边界

- [x86 Results](../../artifacts/opennull-final-x86/readback/Results)，task=4b90ef485f3b4dd69475377e517ce54b；observer10044、parent2528、official1440、repeat1844、candidate2020、audit6748。
- [x64 Results](../../artifacts/opennull-final-x64/readback/Results)，task=f2a8baa1406b48169d4b155ce70e2088；observer12528、parent7680、official2260、repeat1652、candidate3840、audit148。

五进程各自timeout=false/reaped=true/drained=true，业务killError=null。parent及audit实际exit1仅contract:mediaOperations及parentOsExit，不称崩溃；observer最外层OS exit未明确返回，不用intendedExit替代。audit独立进程与业务处于同沙箱。
每次显式outputRelativePath=Results；出口收据排自身：x86十四文件130203字节、x64十四文件130205字节，各含收据15文件；含收据总字节NotAvailable。不回包/runtime/DLL/source/完整重复module/manifest。非空parent stdout73字节、audit stdout275字节均亲读；audit stderr为空，parent/业务空stderr按规则省略。
六份原始media各526行分段亲读至EOF，完整operation/event/error/query/metadata已核；comparison标量与普通合同、audit identities/checks/实际三侧身份及尾部、execution/五进程/导出收据均读。重复嵌入超长转义operations/events不冒称全文人工读取，原始media已读。mediaNoPixels=true，空raw totalDiff0不是Passed。
本次publish4成功/sandbox2（observe2+内部独立audit2）/test0/独立build0/终端脚本0/委派0；生产及验收源码配置修改0，不新Tools/工程，不盘点清理artifacts、不重跑几何或retry追绿。SDK/TFM/defaultasync、普通full RequireReferenceData不变。
仍Open：null/Failed全合同、真实WPF cache/epoch/cleanup并发/完整生命周期、Seek/Position/rate/失败清理/音频。历史audio-present OracleUnstable、PCM WAV旧红、alpha/clip有限绿及普通full未跑/旧失败/参考缺件均保留；134/134托管通过不是全NativePassed。

## 历史：Close 最终源码双 Native 实际验证（以下本任务指历史验证任务）

**SourceChanged / ManagedTestsPassed（前任务） / FreshNativeValidated（win-x86+win-x64） / NativeDifferentialFailed / OracleStableThisRun / OverallOpen**。
本任务生产/验收源码及配置修改0；不复用旧Native认证。前任务新增17例、相关128/128与单项6/6是确定性COM边界测试，含反射装配，不是本次新test或真实异步交错证明。

| 实测 | win-x86 | win-x64 |
|---|---|---|
| official / repeat / candidate exit | 0 / 0 / 0 | 0 / 0 / 0 |
| parent / 独立audit exit | 1 / 1 | 1 / 1 |
| oracle operations / events | true / true | true / true |
| candidate operations / events相等 | false / true | false / true |
| metadata / module / parent gate | true / true / true | true / true / true |
| 三侧mediaContractPassed | true | true |
| Close及Close-barrier六getter | 成功且匹配 | 成功且匹配 |

六getter顺序：NaturalVideoWidth、NaturalVideoHeight、NaturalDuration、Position、HasAudio、HasVideo。
sequence12 Close、13 Close-barrier：两架构三侧均 **0 / 0 / null / 0 / false / true**，每项error=null、HRESULT0，操作threw=false。null duration对应Duration.Automatic。旧候选ObjectDisposedException/-2147483629在这两个实际采样点已消除，不能因其它diff称修复无效；也不能称整case Passed。
首操作差异均sequence1 OpenA-return：official/candidate = width 0/0、height 0/1、durationTicks null/10000000、positionTicks 0/0、HasAudio false/false、HasVideo false/true，均无错误。独立getter可跨异步完成，不直接据此硬置同步全零。
sequence4 OpenB-return三侧0/0/null/0/false/true。sequence7 OpenNull-return仅HasVideo official/candidate=true/false，其余0/0/null/0/false且无错误；sequence8 Null-barrier均0/0/null/0/false/false。sequence9 ReopenA-return同此值。
三侧完成A→Opened→B→Opened→null→barrier→A→Opened→Close→barrier；三个opened事件与snapshot分别2×1/10000000、4×2/20000000、2×1/10000000，presence=false/true，error=null。events精确相等。本次所有原始成功positionTicks均0，是观测值，不恢复精确零硬断言，不归一化或删采样。官方两独立实例本次精确稳定，不覆盖历史OracleUnstable。

## 新身份与发布收据

根：d:/lindexi/Code/dotnetcampus/WpfLab/WpfGfxShape/WpfGfxShape。
生产正式Code/WpfGfxShape/WpfGfxShape.csproj：dotnet publish，-c Release -r win-x86或win-x64 -p:NativeLib=Shared，项目PublishAot=true，-o WpfGfxShape/artifacts/close-final-{x86,x64}/native（命令相对外层工作区）。
harness正式Tests/WpfGfxShape.ComAcceptance/WpfGfxShape.ComAcceptance.csproj：-c StrictRender -r对应RID -p:ComAcceptanceSandbox=false -p:AotDllPath=上述根/artifacts/close-final-对应架构/native/wpfgfx_cor3.dll，-o WpfGfxShape/artifacts/close-final-对应架构/package。四次专用publish均成功；最后x64日志exit0并指向新package，有既有分析器警告，不称无警告。
StrictRender固定private Microsoft.NETCore.App及WindowsDesktop.App 10.0.13；官方来自对应架构microsoft.windowsdesktop.app.runtime包10.0.13/runtimes/对应RID/native，Microsoft签名，隔离Reference；候选隔离Native。SDK/TFM/defaultasync不改，ComAcceptanceSandbox=false仅受限strict，不关闭普通full可信参考门。

| SHA256 / PE | x86 | x64 |
|---|---|---|
| candidate Native | 84A243211C3F1D3456271DAC34BC9B77D614B7E6EC49902AA2463097A52D8CB0 / I386 | FD32ED88EB5CFC760749256880074C72B100474380A2DDF439EBF8459ABEAC93 / Amd64 |
| harness DLL | B1E1B1369DD07FA2749F22807261B73F541EF77055F3A82E3BBAC41D0C346FB7 / I386 | A20A046C50D42FCD1FE428ABFBB9C97E9FA9DEC08101CBDCDFBFD6CEF60B24ED / Amd64 |
| official Native | 5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834 / I386 | AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1 / Amd64 |

三侧actualNative/harness收据与上表相符；同架构同冻结exe及sourcecase，只DLL选择不同。audit的architecture/uniqueGfx/actualNative/harness、父与observer前后零gfx、eachModuleHash/packageManifest均true，moduleFailures=[]。x86 moduleCount583/manifestCount693；x64 567/692。完整module及manifest在同沙箱原地独立审计，不回传表。

## Results、退出与调用账

- [x86 Results](../../artifacts/close-final-x86/readback/Results)，task=b20c9fc2c83b40f48d0786939029c9a6；observer11388、parent11528、official13076、repeat11456、candidate8364、audit2036。
- [x64 Results](../../artifacts/close-final-x64/readback/Results)，task=36a9cb24a1a1490ab7ed268019439f68；observer10164、parent4508、official10288、repeat6928、candidate13088、audit4224。

严格串行x86生产publish→harness publish→observe及同沙箱独立audit→亲读，再x64同序。入口WpfGfxShape.ComAcceptance.exe --strict-render-observe media-source-v1；内部独立--strict-render-audit。sandbox2、publish4成功、test0/独立build0/终端脚本0/委派0，无新Tools/工程、产品修复、artifacts盘点清理重组、输出改造或追绿重跑。
两架构五进程收据均timeout=false、reaped=true、drained=true，业务killError=null。parent与audit实际exit1因mediaOperations差异，不是崩溃；audit failedChecks仅contract:mediaOperations及parentOsExit。observer最外层OS exit工具未明确，不以intendedExit=1代替。parent与业务stderr按非空导出规则未回传，audit-stderr实为空；非空parent-stdout各73字节、audit-stdout各275字节已读。
每次显式outputRelativePath=Results；出口收据排除自身：x86十四文件130214字节、x64十四文件130213字节，各含收据15文件，含收据总字节未知。不回包/runtime/DLL/source/完整modulemanifest。
六份原始media JSON各526行已全文分小段读至EOF；完整operations/events/metadata/错误及资产已核。comparison标量/普通合同/尾部、audit identities/checks/三侧实际身份及尾部、execution/五进程/导出计量/非空管道已读。重复嵌入超长转义合同未声称全文人工读取，其原始operations/events已全读。mediaNoPixels=true，空raw totalDiff0非像素Passed。

## 已修边界与下一最小项

前任务IndependentMediaIdentity.BeginClose保留presence，六getter按terminal而非源closing拒绝；CanPause/Progress源关闭成功false/0。真实指针/E_POINTER、Failed、最终Release/Shutdown/ProcessExit、owner发布隔离、帧与cleanup责任保留；本次未扩修或逐一Native认证这些边界。
原版Close清width/height/length/position缓存而不清presence；BeginUrlArc put_URL后的异步清false是另一阶段。此次Close采样吻合不证明完整缓存中间时序与cleanup并发。
下一独立最小源码项：只沿Open(null)立即返回与dispatcher barrier之间的presence发布/清除路径核对原版与候选，证实后再最小修复OpenNull-return HasVideo提前清除；不把Close回退，不顺带改OpenA metadata为同步零。OpenA-return另留账。
历史[hasvideo x86](../../artifacts/hasvideo-final-x86/readback/Results)、[x64](../../artifacts/hasvideo-final-x64/readback/Results)中的Close disposed是修复前证据，不认证当前源码；audio-present-final双架构OracleUnstable及PCM WAV旧红保留。null/Failed全合同、epoch/真实WPF cache/完整生命周期、Seek/Position/rate/失败清理/音频仍Open。alpha/clip有限绿不外推，普通full未跑、旧失败/参考缺件保留，RequireReferenceData不关闭。
参见[恢复入口](../current/current-recovery.md)、[下一任务](../current/next-code-task.md)、[矩阵](../current/current-validation-matrix.md)、[严格合同](../current/current-comparison-contract.md)。
