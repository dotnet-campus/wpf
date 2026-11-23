# Public PCM Balance 单项修复交付

## 范围与结论

仅处理 `IndependentMediaPublicAudioTests.cs` 中 `WhenPublicPcmOpensThenRealReadyControlsNotificationAndVideoCanRecover` 原第 70 行 Balance 期望 `0x80004001`、实际 `0x80070490` 的合同错误，并增强现有失败 owner 边界 fixture。生产代码无需修改。未扩大到其他失败或全量测试；没有 HRESULT 映射、skip、多结果宽容断言、设备替身或生产钩子。

工作区根为 `d:\lindexi\Code\dotnetcampus\WpfLab\WpfGfxShape`；项目根为其下 `WpfGfxShape/`。下述 artifacts 路径均相对工作区根，源码及本文位于项目根。

## 根因与正式边界依据

已读取历史 `artifacts/rate-target/audio-x64-single-baseline-valid/TestResults/single.trx` 和 `public-audio.json`。PCM 解析成功，但 `GetDefaultAudioEndpoint(render,console)` 原始返回 `0x80070490`，活动渲染端点数为 0。Ready 为 -2147023728，通知仅 `[8]`，提交帧数为 0。这不是 Ready 成功的单声道输出。

- `IndependentAudioPlaybackOwner.Run` 在 finally 保存原始 `_result`，用该负值完成 Ready；`Enqueue` 对已退出 owner 返回原始负值。`CloseAsync` 完成清理而不改写 Ready 或原始结果。
- `IndependentMediaIdentity.SetAudioTarget` 在持有 audio owner 且 State 为 Failed 时直接返回 Failure；否则提交命令，异步结果由 `ObserveAudioControlAsync` 设置 Failed 并发出通知 8。失败时不更新 target 缓存。
- `WasapiSharedOutput.ApplyBalance` 仅在真正初始化后的单声道流执行非零 Balance 时返回 `0x80004001`。初始化失败不能越过该边界强行期待 E_NOTIMPL。
- 既有 `IndependentAudioBalanceBoundaryTests.WhenFailedAudioOwnerExistsThenBalanceRetainsOriginalNativeFailure` 已明确使用真实缺失路径 owner，要求保留 `0x80070003`，而不是 E_NOTIMPL。

原测试虽按 Ready 判断打开通知，却对之后的 Balance 无条件期待 E_NOTIMPL，错误地把无设备失败 owner 当作可执行单声道控制的 owner；还把异步命令提交与执行结果混淆。

## 改动

1. 公共 PCM 生命周期测试在会改变 owner 生命周期的非零 Seek/Stop 之前验证 Balance。
2. Ready 失败时，首次及重复 Balance 精确等于原始 Ready HRESULT；随后精确断言 Failed、Failure、失败通知值、Seek/Stop 错误保留。
3. Ready 成功时，首次 Balance 精确返回提交成功 0；等待 identity.Completion 后精确要求执行失败 E_NOTIMPL、Failed 状态和通知。沿用该测试的私有 owner 观察方式，仅在提交期间持有真实 owner gate，防止执行线程抢先完成造成“提交/执行”竞态；不改写 owner 状态或实现。
4. 增强现有确定性失败 owner fixture 的三个 Balance 数据行：真实缺失目录产生唯一 `0x80070003`，验证 Ready、Balance、target 不变、CloseAsync 原始结果、Completion 完成、位置归零以及关闭后重复 Balance/Ready 错误不变。该合同不依赖音频设备。
5. 保留原公共工厂 PCM、打开/失败通知、暂停零位置及零帧、关闭、同一 identity 重新打开真实无音轨 AVI 到 Opened、null source 关闭、注册表移除和事件代理释放验证。

因此分离了确定性失败 owner 生命周期合同与实际设备状态观察；未新增独立设备成功测试门，避免将无设备环境的通过计入设备成功认证。所有条件均由实际 Ready 决定，每个状态只有一个精确期望，不接受 HRESULT 集合。

## 构建与定向运行

使用现有 net10.0/MSTest 4.0.1 项目及 SandboxTestEntryPoint，自包含 Release 发布 win-x64 与 win-x86，参数为 EnableMSTestRunner=true、DefineConstants=SANDBOX_TEST_ENTRY_POINT。两次最终发布成功；存在项目既有分析器警告，未顺带处理。使用既有默认 publish 输出目录，未更改输出配置，未整理 artifacts。

Windows 沙箱直接执行已编译 WpfGfxShape.Tests.exe，无终端、脚本或子委派；每次显式 outputRelativePath=TestResults，仅回传结果。

最终版本先执行原目标单测试，再按完全相同筛选执行两架构定向集。定向筛选仅含：

- WhenPublicPcmOpensThenRealReadyControlsNotificationAndVideoCanRecover
- WhenFailedAudioOwnerExistsThenBalanceRetainsOriginalNativeFailure（三个数据行）

已亲读以下 TRX Counters 和 process-exit.json：

| 最终证据目录（均含 TestResults） | Counters total/executed/passed/failed | notExecuted / inconclusive | 架构 / exitCode |
| --- | --- | --- | --- |
| artifacts/rate-target/audio-x64-single-final | 1 / 1 / 1 / 0 | 0 / 0 | X64 / 0 |
| artifacts/rate-target/audio-x64-targeted-final | 4 / 4 / 4 / 0 | 0 / 0 | X64 / 0 |
| artifacts/rate-target/audio-x86-targeted-final | 4 / 4 / 4 / 0 | 0 / 0 | X86 / 0 |

单测试文件为 single.trx；定向集文件为 targeted.trx。进程运行时均为 .NET 10.0.13。

两架构最终 public-audio.json 均已亲读：Ready=0x80070490、audioEvents=[8]、initiallyPaused=true、submittedFrames=0、completion=true、registryRemoved=true；原始输出证据均为 GetDefaultAudioEndpoint=0x80070490、ActiveRenderEndpointCount=0。产品模块 MVID 为 6b900e0d-70cd-4f65-b1cd-7256f10bc7ce，SHA256 为 E8CEF44B49CF62707FEF0FD42E845D3F6014669B1C5CB9192D4EE5EADB2CC737，与历史基线相同，符合未修改生产代码。

## 证据边界

本次通过的是无设备初始化失败时的公共 ABI、原始 HRESULT 保留、通知、清理及后续视频恢复，以及确定性失败 owner 生命周期合同。真实设备 Ready=0 分支未在本环境执行验证，不称为通过；没有声卡播放、可听输出、NativeAOT 或设备成功认证结论。
