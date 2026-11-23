# 原生 Rate 两项合同裁定与定向验证

## 结论与范围

两项已解决：均为旧测试把原生无源目标接纳误当作实际播放能力或终态拒绝；按具体上游代码修正两个精确 expected，未放宽为多个结果。生产源码本任务零修改。新增四行参数化正式回归（负数、NaN、正负 Infinity，Close 后新代次目标）。未触碰其他七失败、COM 执行、设备、输出配置或 artifacts 整理；无终端、脚本、子智能体。OverallOpen / FinalTreeNativeNotRun / DeviceBlocked 保留。

## 前序生产修复及最新完整基线

前序已修改 `IndependentMediaIdentity.ObserveOpenAsync`（当前324–341行）：提交延迟 Rate 后，只在 rate==0 时等待有限 Pause 控制，不等待正 Rate 的整个播放生命周期；没有修改 Paused expected 或补偿等待。此前独立报告及 current 的“等待延迟 Rate 整体完成 / B 双架构 related NotRun”描述已经落后，本报告明确记录这一生产修复事实，不将其冒作本任务生产修改。

亲读 `artifacts/rate-target/serial-{x64,x86}-related-fixed/TestResults/related.trx` 1268–1275：两架构均 total/executed190、passed181、failed9，其余 Counters 全0；同目录 process-exit.json 分别 pid11892/X64、pid12588/X86，runtime .NET10.0.13，exitCode2。该完整190是修正测试前基线，不是本任务最终38集合。本任务没有复跑190，不能宣称最终183/190或剩余失败已获得新实测。

## 原失败、调用链与错误码裁定

两架构最新 TRX 239–249、255–266 均亲读；MSTest 堆栈落点分别为：

- `IndependentMediaIdentityTests.WhenOneInstanceClosesThenOtherRemainsIndependentAndUnsupportedIsPrecise` 原99行：direct COM slot8，第二个无源实例 Rate(-1)，expected E_NOTIMPL=0x80004001 (-2147467263)，actual S_OK=0。
- `IndependentMediaLifecycleTests.WhenTwoExternalClosersRaceThenBothAreAcceptedAndNewOperationsAreRejected` 原92行：两个 Close 均0、等待 Completion 后 Rate(1)，expected RO_E_CLOSED=0x80000013 (-2147483629)，actual0，State均Closed。

上游路径均相对 `src/Microsoft.DotNet.Wpf/src/`：

1. `PresentationCore/System/Windows/Media/MediaPlayerState.cs` 424–442：托管 SpeedRatio setter 将负数钳为0；895–906 的 PrivateSpeedRatio 在调用 MILMedia.SetRate 前拒绝 NaN。910–921 在暂停且无 clock 时仅保存速度，不立即提交。不能把这些托管过滤套到 direct IMILMedia slot8；正 Infinity 在这一层并无统一拒绝，负 Infinity 经负值钳零。
2. `WpfGfx/core/api/exports.cpp` 252–259：MILMediaSetRate 仅检查空 THIS_PTR（E_INVALIDARG），随后直接调用 IMILMedia::SetRate。
3. `WpfGfx/core/av/WmpPlayer.cpp` 271–294：CWmpPlayer::SetRate 初始化 S_OK，无 rate 数值/源存在/Close 拒绝检查；调用 UpdateState::SetRateHelper 后 AddItem，返回排队 HRESULT，而非播放能力探测结果。
4. `WpfGfx/core/av/UpdateState.cpp` 91–107：非零目标写 Play 和原始 dRate，零仅写 Pause；包括负数和非有限数均不是此层同步 E_NOTIMPL。`wmpstateengine.cpp` 718–731 的 SetTargetRate 保存目标并 SignalSelf。目标接纳不证明实际倒放、非有限率或 DSP 支持。
5. `WmpPlayer.cpp` 229–260：Close 清当前源及共享源数值，提交 UpdateState::Close，不是 Shutdown。`UpdateState.cpp` 190–215 明确要求忽略 Close 前目标、honour Close 后目标；369–390 先执行 Close，再提交有效的新 Action/Rate。这是修正第二项 expected 为单一 S_OK 的直接依据，不是为绿取消生命周期保护。

当前实现 `BeginPlay` 约493–512：先拒绝 terminal；无 owner/audioOwner 且 State==Closed 时接纳目标但不创建 owner、不切换为 Playing；其余 closing 路径返回 RO_E_CLOSED，带源不支持值仍 E_NOTIMPL。`BeginClose` 重置旧 target；`BeginOpen` 创建新 source/control generation。Closed 是可复用无源状态，不等于终态；当前 BeginClose 发布 Closed 后清理任务可能仍在排空，不能把内部 `_closing` 标记单独当成所有目标都应拒绝的依据。本任务只裁定实际失败中的无源 Closed，不新增 Closing 放宽；ProcessExit/Shutdown slot22/23 拒绝仍由正式测试验证。

## 最小变更与精确回归

- IdentityTests：仅将无源 direct Rate(-1) expected 从 E_NOTIMPL 改为 S_OK，添加原生目标层说明；原隔离、引用计数、Seek、Volume、State断言不动。
- LifecycleTests：仅将两个 Close 完成后的新无源 Rate expected 从 RO_E_CLOSED 改为 S_OK，保留双 Close/Closed 精确断言。保留方法名，避免修改现有 COM 包装调用链；方法名中的拒绝不再代表可复用 Close 后所有目标都被拒绝，以断言和注释为准。
- RateTargetTests：新增 `WhenUnsupportedTargetFollowsCloseThenNewOpenAppliesNewTargetAsync` 四行参数（-1、NaN、±Infinity）：旧有效目标→Close/完成→新无源目标返回0且保持Closed→Open确定得到 Failed/E_NOTIMPL。缺失媒体路径用于证明先命中目标应用失败，不需要设备或有效播放输入。
- 同集合保留原四值 Open 应用失败、Pause保留不支持目标、Close清旧Infinity目标、slot22/23终态拒绝及回调/双Close测试。E_NOTIMPL 是当前后端应用不支持率的明确边界，不宣称上游 WMP 真实设备一定返回同码。

## 发布与最终原件

使用既有 net10.0 MSTest executable 配置、自包含 win-x64/win-x86，PublishAot=false、EnableMSTestRunner=true、DefineConstants=SANDBOX_TEST_ENTRY_POINT；未更改项目或输出配置。串行先x64两项各单跑，再x64与x86相同38项集合。以下路径相对 `artifacts/rate-target/`，全部最终 Counters/退出收据已亲读：

|证据目录|TRX|total/executed/passed|failed|进程|
|---|---|---|---|---|
|native-contract-x64-single-negative/TestResults|negative.trx，23–25行|1/1/1|0|pid11612 X64 exit0|
|native-contract-x64-single-close/TestResults|close.trx，23–25行|1/1/1|0|pid1564 X64 exit0|
|native-contract-x64-targeted/TestResults|contracts.trx，245–247行|38/38/38|0|pid6076 X64 exit0|
|native-contract-x86-targeted/TestResults|contracts.trx，245–247行|38/38/38|0|pid12844 X86 exit0|

四份 outcome 均Completed，Counters 的 error/timeout/aborted/inconclusive/passedButRunAborted/notRunnable/notExecuted/disconnected/warning/completed/inProgress/pending 均0；四份同目录 process-exit.json runtime 均 .NET10.0.13。小退出收据不提供额外排空/回收认证。

38项 filter 为 `FullyQualifiedName~IndependentMediaIdentityTests|FullyQualifiedName~IndependentMediaLifecycleTests|FullyQualifiedName~WhenUnsupportedTargetPrecedesOpenThenApplicationFailsAsync|FullyQualifiedName~WhenPauseFollowsUnsupportedTargetThenOpenStillFailsApplicationAsync|FullyQualifiedName~WhenCloseCancelsUnsupportedTargetThenNewOpenUsesResetTargetAsync|FullyQualifiedName~WhenUnsupportedTargetFollowsCloseThenNewOpenAppliesNewTargetAsync`，不是扩大190，也不是原81。

首次沙箱回传将用户的 TestResults/Results 当成单一路径，目录不存在而回传失败；未改输出配置，随后按实际 TestResults 精简回传并重新单跑取得上述完整原件。保留失败事实，不清理 artifacts。

本任务两合同解决；其他七项仍未解决/未在本任务重测。前序 serial-com-x64 待核、x86已发布未执行保持原状。本任务不是正式 COM 或 Native AOT 业务门，旧 Native 绿不得移绑，亦不构成发布/完全替换认证。
