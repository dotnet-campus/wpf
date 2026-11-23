# Audio Rate preflight 独立串行闭环

## 1. 结论与范围

**RatePreflightImplemented / ManagedBothArchPassed / NativePreflightBothArchFailed / OracleStable / BalanceQuantizationImplemented / DeviceBlocked / RateNotImplemented（audio非0/1） / OverallOpen**。

本轮为唯一串行收尾，未委派。已审阅前位新增的正式 harness/测试，亲读双架构 TRX 完整 Counters、失败搜索、supervision 退出收据，六业务及两个父/两个 audit 小原件、comparison 门、audit checks、六份 media 的首差异/终态原件。未声称逐字读完 audit/comparison 中重复转义的全操作数组；操作全量严格相等性由既有监督及独立 audit 计算，人工定位直接读未转义 media 原件。没有把上一摘要当作通过证据。

本轮生产/测试源码0改，文档7份；build/publish/test/sandbox/终端/脚本/子智能体调用均0。未整理、清理、移动 artifacts，未修改输出配置。设备、DSP、full、ABI重跑均 NotRun。前位执行账与本轮严格分账，见§6。

## 2. harness 审查

审阅文件（相对 WpfGfxShape）：
- `Tests/WpfGfxShape.ComAcceptance/Scenes/StrictMediaSource.cs:80–146,280–287`：独立方法，11个独立 MediaPlayer，订阅/释放各自事件；没有 Open、媒体输入或端点初始化；每次调用后含异常均采公开缓存。Close 后统一 ApplicationIdle，不能解释为 native 应用完成。分派先命中 preflight 并 return，不落旧纯视频路径。
- `Scenes/StrictRatePreflight.cs:1–44`：固定 episode/步骤；11组共60条。double 保留64位十六进制、分类、有限值十进制；NaN/Infinity不写JSON数值，-0不归一化。非致命异常被记录后继续后续同序调用。无 role 参数/候选专属分支。
- `Scenes/StrictRenderGeometry.cs:16–45`：case、IsKnown、IsMedia、CaseId、固定输入元数据均注册。
- `Comparison/StrictRenderSupervisor.cs:30–69,159–176`：原版→repeat→候选串行；同一冻结程序/输入配置/每架构 private runtime10.0.13；角色仅选择DLL和证据目录。独立 audit 注册同 case，原有 ContractKeys 严格比较不变，原版重复稳定先于候选通过。没有 fallback、候选补等待、协议分流、容差或 expected 修改。
- `Harness/StrictRenderBusiness.cs:18–85`：SHA/PE认证在WPF前；选择唯一native句柄，导入解析返回该句柄，不按业务角色分流。audit 两架构均确认各业务 uniqueGfx/actualNative/harness/architecture、每模块hash和冻结manifest；父及observer前后 noWpfGfx 均true。模块证据为采样，不扩大为连续拦截。
- `StrictRatePreflightTests.cs:1–88`：11顺序+9输入编码+1NaN payload+11异常继续+1无role参数+1注册=34。此组验证 harness，不是设备或候选DSP测试。

项目为 net10.0-windows、Nullable enable；局部 global.json SDK10.0.107/latestFeature，runner Microsoft.Testing.Platform。没有更改 SDK/TFM/C#版本/项目/输出配置。

## 3. managed：真正通过，不能替 Native

根：`artifacts/audio-rate-preflight/managed-{x64,x86}-final/TestResults/`。

两份 `TestResults/child.trx:220–224` 完整 Counters 均：total/executed/passed=34/34/34；failed/error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending全0；ResultSummary=Completed。定向正则检查未命中 Failed outcome/ErrorInfo/RunInfo。stdout同报34成功0失败0跳过，stderr空。

|架构|监督PID/业务PID|OS退出|运行时|监督状态|
|---|---|---|---|---|
|x64|9632/676|0 / 0x00000000|.NET10.0.13|HasExited=true，TimedOut/Cancelled=false，OutputCollected=true，无drain超时/监督错误|
|x86|3372/4652|0 / 0x00000000|.NET10.0.13|同上|

退出以 `supervision.json` 为准，不以 TRX 内测试框架退出提示冒充OS收据。这里两份确实通过，并非初始化失败或0测试。34不是生产full测试；不与Balance44/97相加。

## 4. Native：双架构严格失败，完整进程收据

根：`artifacts/audio-rate-preflight/native-x64/Results/`、`artifacts/audio-rate-preflight/native-x86-final/Results/`。

两份 comparison：passed=false、oracleStable/metadataGate/moduleGate/parentGate=true。独立 audit：contract:mediaOperations=false，oracle:mediaOperations=true，其余业务合同字段true；parentOsExit=false对应父因差分退出1，不是架构/模块门失败。无像素：pixelComparisonApplicable=false，differingBytes/firstDifference=null；audit totalDiff=0不表示通过。

|架构|original PID/exit|repeat PID/exit|candidate PID/exit|parent PID/exit|audit PID/exit|observer PID|
|---|---|---|---|---|---|---|
|x64|5924/0|5072/0|11176/0|8064/1|7540/1|11464|
|x86|6852/0|12328/0|7516/0|4584/1|6848/1|13144|

上述十份 `*-process.json` 全文亲读：timeout/timedOut=false、reaped/drained=true；业务killError=null。两 execution.json 亦 parentExit=1/auditExit=1/intendedExit=1/timedOut=false。六业务均执行至sequence60，不是崩溃或提前退出。

六 media 原件终态：mediaEvents=[]、episodes=11、closed/handlersReleased=true、mediaContractPassed=true；**opened=false / effectiveRate=Unknown / dspValidated=false**。mediaContractPassed只表示该业务Close收束，不能覆盖严格comparison失败，更不是audioDSP或Opened设备成功。

身份（来自audit-summary identities；同架构三侧harness一致）：

|架构|官方SHA256|候选SHA256|harness SHA256|
|---|---|---|---|
|x64|AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1|D62AD51B3EF8F2E829574CC099C0B5EF04953F1D1DA81EF36E709E207804F313|5969760B8DFD75148988D8E8B678D4406E8FC223CFFFE2E3EA93A1EBE27F0289|
|x86|5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834|BFB072AA8CEC5F3E3273762D4861EDB2BC5B464BDE3F4E3C9068D10471EBB81F|954100409FB90BDC0753F4CE89E9492988C04EFE0E366CF19979055D36ECE64E|

官方为对应架构runtimepack10.0.13，签名Microsoft，PE x64=Amd64/x86=I386。按既有export-receipt小原件，排收据自身x64十四文件336397字节、x86十四文件336394字节；含收据总大小未重新统计，不冒称已知。不请求/回传runtime、DLL、source、整包或完整manifest。

## 5. 第一真实差异、代表观察及根因

两架构六份 `*-media.json:1021–1045` 亲读：第45条（数组index44）、episode8、Set(+Infinity)，输入位 `7FF0000000000000`。
- official/repeat：threw=false、异常type/HRESULT=null。
- candidate：threw=true、System.NotImplementedException、HRESULT -2147467263（0x80004001）。
- 三侧公开getter缓存均为+Infinity，同位模式；无缓存回滚差异。ApplicationIdle继续，Close重置1。两架构均同一差异。

后续代表不是新增差异：第50条未paused Set(NaN)三侧同步 ArgumentOutOfRangeException，HRESULT -2146233086（0x80131502），公开缓存仍NaN `FFF8000000000000`；第56条paused Set(NaN)成功只缓存，第57条Play再抛同异常；59/60 Close及采样缓存回1。六份终态均正常收束。前置代表：负数/-Infinity经公开setter夹+0；-0保留 `8000000000000000`；0.5、paused置2及Play、Epsilon/MaxValue仅接纳/缓存观察，不是有效音频速率认证。

依据与解释：
1. `src/.../PresentationCore/System/Windows/Media/MediaPlayerState.cs:423–441,895–922`：公开负数先夹0，getter读 `_speedRatio`；先缓存后提交；PrivateSpeedRatio仅拒NaN。paused无clock延后提交（Play:665–672），Close成功才Init重置（706–721）。因此direct COM负数拒绝与公开负数行为不能混账；NaN未到native，缓存不证明native生效。
2. `src/.../WpfGfx/core/av/WmpPlayer.cpp:269–292` SetRate只有SetRateHelper/AddItem；`UpdateState.cpp:89–108` 非0存目标并Play、0仅Pause。同步S_OK是目标提交，不是put_rate支持+Infinity。
3. `wmpstateengine.cpp:3723–3760` DoRateArc在状态线程put_rate，成功才更新actual/current。不能从未Open、事件空推断+Infinity得到应用或设备支持。
4. `Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs:479–507` 在状态判断之前拒所有非有限值，所以闭态+Infinity同步E_NOTIMPL，正是首差异来源。`BeginOpen:150–200`又会清_deferredRate；该字段不是公开getter缓存，也不是上游持久target/current/actual模型。

未发现公开缓存bug，不能把先缓存后异常“修”为回滚。此处已确认是候选native目标接纳/同步错误层差异，但当前证据不足以把shared BeginPlay所有状态的非有限过滤直接删除：会同时影响opened video/audio真实执行，现有 `Tests/WpfGfxShape.Tests/IndependentMediaPositiveRateTests.cs:8–18` 还明确记录direct COM非有限拒绝。仅为无Open场景特判成功而不建立后续目标应用/清除合同，会隐藏未实现速率或丢目标；不作这种追绿修复。本轮生产0改，严格红保留。设备不是定位此差异的阻塞；下一最小生产任务可无设备实施，见§7，需独立验证而非顺带放开DSP。

## 6. 历史失败与执行账（不遮掩）

以下为前位执行历史，来源用户交接，不伪称本轮重新执行或所有失败日志已全文核读：
- build1成功；publish10（9成功1失败）；专用test1失败；sandbox7（Native3、managed4）；终端/脚本0。
- 首次x86 Native未传AotRuntimeIdentifier，默认win-x64导致架构门拒绝，parent/audit=-532462766；补 AotRuntimeIdentifier=win-x86 重跑，未改验证。最终收据见§4，不用失败轮冒充最终差分结论。
- 首次managed直接publish目录缺aot.sha256，初始化失败；最终从正式com-acceptance-package重跑，双架构34/34及OS退出已独立核实。
- 专用run_tests因.NET10 MTP不支持VSTest失败，不改项目/runner规避，不将该次写通过。

本轮追加执行0；复用既有充分结果。未跑项目full/设备/DSP等仍NotRun，旧AVI/硬输出/full/AV红不抵销。前位五份源码修改为StrictMediaSource、StrictRatePreflight、StrictRenderGeometry、StrictRenderSupervisor、StrictRatePreflightTests；本轮只审阅不改。

## 7. 下一唯一最小生产任务与完成条件

**闭态无owner Rate目标接纳与应用分层**：以第45条为回归，按WmpPlayer/UpdateState建立闭态目标接纳（不把目标当effectiveRate），最小修改 IndependentMediaIdentity 对“无源、无owner、非closing”的目标保存/错误时点；同时核Close/后续Open的target代次，不直接放开已有audio/video owner非有限执行，不发明DSP。先补正式公开preflight回归及真实COM边界/Close测试；必须保留direct COM与公开过滤区别，按上游证据更正候选专属历史断言而非修改严格expected。若无法证明局部生命周期安全，保留红并扩大目标模型源码审查，不能假成功。

实现后使用新树正式构建/定向与相关测试、双架构AOT和同冻结preflight三侧+独立audit验证；本轮未做这些，均NotRun。禁止只让Set返回0而吞掉随后应用错误或借旧二进制绿认证新树。audio非0/1 DSP保持开放，Opened设备slice承接DeviceBlocked，ActiveRenderEndpointCount0/GetDefaultAudioEndpoint80070490未重试。Balance已百分量化但设备非零连续输出未证，OverallOpen不关闭。

文档闭环：current四页、media review、Rate合同及本报告；恢复顺序从 `Docs/current/current-recovery.md` 开始。来源路径中 `src/...` 展开为 `src/Microsoft.DotNet.Wpf/src/` 下对应模块；其余生产/测试/证据路径相对WpfGfxShape。
