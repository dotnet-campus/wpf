# M02-S2-Q08：呈现时点行为验收合同（B33 / B37 试点）

唯一 owner：M02 / B / Q08。本页只规定未来如何验收请求、呈现观测和帧回告，不扩大源码审查，不裁决整个 Q08。静态证据：[B33 Present](#b33-present-static-evidence)、[B37 NotifyPresentListeners](#b37-notify-present-listeners-static-evidence)；[Q08 局部静态对账](q08-static-reconciliation.md)保留范围与支持边界。[正式组门](../../checklists/m02-composition/checklist-001.md#q08) · [支持与映射待证](../../checklists/m02-composition/methods-q08.md#pending-evidence) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。

## 冻结输入、环境与实现绑定

- 继承[严格对照合同](../../../current/current-comparison-contract.md#不放宽的合同)。每个模式、架构及用例分别按 `official → official repeat → candidate` 启动三个独立业务进程。同格冻结调用程序（同构建哈希）、官方 pack、private runtime 10.0.13、输入/配置及调用顺序；角色只改变 gfx 实现选择与取证目录，不改路径行为。记录进程架构、实际加载的 gfx 路径、PE 架构、版本和 SHA-256，与冻结的官方包及候选构建身份核对；每个业务进程唯一 gfx，父/observer 模块快照零 gfx。保留有界监督、真实退出、回收与排空收据；快照不等于连续拦截。不可双加载、fallback、候选补偿等待、分流或改 expected/容差。
- 预登记并固定同一场景、目标/频道标识和生命周期、每帧可辨识标记、提交顺序、订阅数与原始请求字节、窗口可见性、目标数/类型及失败触发阶段；记录实际 OS/session、适配器/驱动、显示输出与刷新模式、分辨率、合成状态和设备状态。同格三侧必须能证实同一前置条件，并分别记录实际命中的分支；不要求内部实现路径相同，也不把候选行为分歧当作环境无效。不能复现或绑定不明的用例不得换成更易通过的分支。纳入单监听、多监听（零和多个非零相混且可区分极小值）、仅零、单独最大值哨兵，以及空监听对照。
- 运行前冻结观测点、帧关联键、时钟换算/有效性校验、每个场景的起止标记和超时、排空条件、及要验收的时序关系；正常用例至少包含能把请求值与呈现观测区分开的样本。无经核证并预登记的时序判据不得事后拟合容差；严格合同要求逐字节相同的输出保持零阈值，不删字段或把实时刻度改写成相同常数。

## 分开记录三类值

| 记录 | 来源与时基 | 必须保留的证据 |
| --- | --- | --- |
| 请求 `T_req` | 请求命令载荷，由调用方产生；另记请求提交的采样时点，两者不能互代 | 每条原始字节、频道/帧、原值位宽/符号/端序、时钟域/单位/频率/基准与 0/最大值的语义；记录该帧实际交给等待边的值（如可见），没有则标明缺项。B33 原生选严格小于 `UINT64_MAX` 的最小非零值，无选中则为 0；B37 候选选择可保留单独的 `ulong.MaxValue`，已核候选边不把请求时点用作等待输入。 |
| 呈现观测 `T_obs` | 来自可与目标和帧独立关联的呈现事件或设备/显示观测；标明测到的是哪一阶段（例如提交完成、桌面可见；如主张物理扫描，须有该层独立证据） | 事件源、输出/目标、序号、原始刻度、时钟域/单位/频率/基准、跨域对时与测量不确定性。原生管理器输入和返回的三值分开留存；管理器写回时间、ETW Begin/End、候选返回或窗口回调均不能无证当物理扫描时间。只有请求、管理器输出或通知自证时，`T_obs` 仍未取到。 |
| 通知 `N_raw` | 发送/接收端帧监听消息，不以桌面观测或窗口恢复回调替代；投递/接收采样时钟另记，不等于载荷时钟 | 原字节、消息类型、长度/偏移/位宽/端序、结果枚举原值、刷新率原值、时间原位值及来源/时基（含不可用/哨兵），并保留频道、帧、次数、顺序及可观察的返回/错误。B37 原生复制调用者三值，不自行验证时点；候选已核路径为每监听 64 字节、类型 `0x0A`、字段偏移 `8/12/16`，可呈现时写固定 `60` 和选中请求值，否则写不可呈现结果和零值。这不是已核双架构 ABI，也不是实测刷新率或时点。 |

每个角色留原始回执与解码；没有可验证的共同时间域或时间来源就不比较跨源刻度，也不比较不同进程的绝对实时 tick。确定字段、哨兵、次数、顺序等按已绑定的精确预期比较；动态时点按预登记的同阶段关联、时序关系及可核证时基比较，保留原始值和差异。这不豁免父合同要求的任何精确输出比较。

## 场景与验收

| 场景 | 必看的结果 |
| --- | --- |
| 正常呈现 | 核实同一输入及正常呈现前置条件，分别记录各角色是否有独立观测关联到本帧；分别核请求值、实际观测、载荷值与其来源，核结果枚举、刷新率、每个监听的通知次数/顺序及下一帧是否重复回告。只收到消息或只看见窗口变化，均不能替代三项证据。请求值碰巧等于回告值不证明回告来自呈现观测。 |
| 无法呈现，但有回告 | 观察有效的不可呈现分支（含无目标）；B37 记录原生另有 `NoPresent,0,0` 调用边，此三值是实际消息，不是缺消息。记录结果/刷新率/时间原值、投递与订阅是否消费；不能把所有遮挡、无目标或失败都预设为该三值。 |
| 无回告或局部失败 | 分开取证原生 Present 遮挡早退（`S_PRESENT_OCCLUDED`）、管理器失败跳过通知，以及空监听对照；保留返回码、是否进入通知、已有投递前缀、后续监听是否仍投递及下一次有效帧的保留/消费。部分失败、频道销毁或仅观察到回调而未收到消息不自动等于无回告；须有同一帧/频道的有界观察与排空证据，区分未发送、已发送未交付和漏采，不能证明时标为未知。B33/B37 的寿命、重入、等待/推进、诊断及布局疑点仍按原待证项保留。 |

- **可判等价（限本格、本用例）**：身份、输入、环境、分支、抓取完整性与时基均有效，官方两次对预登记判据稳定；候选在全部必比项相同，包括三类观测各自适用的来源语义和时序关系、实际回告或有证据的无回告、字段及订阅消费。整格须覆盖所有预登记场景才可汇总等价。
- **可判不等价（限已证差异）**：基线稳定且该差异的前置、绑定与证据完整，候选违反冻结判据，例如同一边界上稳定的无消息变成实际投递、原字段值或次数不同，或经独立观测及时间来源核证后证明把请求回显当作不同的呈现时点。报告首差异、原始证据与影响范围；不据此补勾或直接登记确认缺陷。
- **证据不足**：官方不稳定、分支/身份不明、消息 ABI 未绑定、观测丢失或未排空、没有独立呈现观测或无法对时等，使对应判据不可判。已严证的字段差异可独立记录，但缺项不能被其余相同字段抵消，更不能把 `NotRun` 写成通过。

| 未来执行 | x86 | x64 |
| --- | --- | --- |
| Managed | NotRun | NotRun |
| Native | NotRun | NotRun |

当前结论：验收待证。仅复用既有静态证据，不宣称静态取证已穷尽；原方法勾选及审计计数不变，支持/映射及 Q08、B、M02、全局验收父门未勾，`Stage3GlobalLocked`。不授予运行或修复权限。

## 既有静态证据（不作为运行裁决）

以下为原 B33、B37 独占批报告的迁移记录，沿用原 methodId、owner M02 / B / Q08 和既有核读范围。各批交付时的历史计数留在[权威索引](../m01-av/index.md#stage2-evidence-blocker)的对应交付条目，不是当前进度；组范围与分母口径仍见局部静态对账。

<a id="b33-present-static-evidence"></a>

### B33 / M02-F013-M013：Present 静态证据

[独立签名框](../../checklists/m02-composition/methods-q08-f013.md#present-next)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。`HRESULT CComposition::Present(__in_ecount(1) CPartitionManager* pPartitionManager) override`：`core/uce/composition.cpp:971–974` 签名、975–1068 体；`core/uce/composition.h:152–154` 声明不重计。仅该独占签名及必要直边；该批未领取后续状态分类和分发签名。

- **原生入口。** 参数不使用，无输出槽或本体持有新引用、加锁。遮挡直接以非负 `S_PRESENT_OCCLUDED` 走 Cleanup，不委托也不通知。正常分支在 ETW 开启时写 Begin，QPC 不支持则写 0；先设 `VSyncUnsupported`、刷新率 0（非注释所称 60），选严格小于 `UINT64_MAX` 的最小非零监听时间，未选中设 0。三值由管理器原位填充；`IFC` 失败跳过通知，成功则传三值到通知边。不把 zombie 注释当作本体状态转移。
- **原生下游与清理。** `core/uce/rendertargetmanager.cpp:588–655` 检查 GPU 节流、按需等待 GPU，再 `WaitToPresent`，保存刷新率、按当前目标数组初始长度对 HWND 调用 Present 并处理错误；管理器 Cleanup 会推进帧，即使等待或提交失败。没有本地快照/逐项保活证据。`composition.cpp:2380–2410` 以同一组结果打包并投递，通知无 HRESULT 回传。入口 Cleanup 在成功码且 ETW 开启时写 End（遮挡可能有 End 无 Begin）；`#ifdef DEBUG`（1053）验证字形缓存，任何正常返回边都 Trim；`RRETURN1` 允许遮挡成功码，不合并为 `S_OK`。
- **候选直边。** 沿 [B31](M02-F013-M010.md) `Targets.Render` 核 `WpfGfxShape/Code/WpfGfxShape/Core/` 的 `SameThreadChannel.cs:29–53,64–83,121–131`、`GeneratedTargetRegistry.cs:24–41`、`GeneratedVisualTargetResources.cs:324–351`：调用合成时即在目标 Render 边传 `signalPresent`，硬件返回的窗口呈现标志还按 HWND 筛选；Render 期间持有目标与根引用。成功窗口回调仅处理 `NoDevice → Normal`，与帧监听消息分开。分区非负结果时按显示及 `CanPresent` 发消息，写固定 60 或 0、最小请求时间或 0；不是观测到的 VSync 时间，也不把请求时间用作这一边的等待输入。负值记录首个 `Failure`、跳过帧监听消息；已核边没有独立原生式 Present、ETW 对应或字形缓存收尾证据。
- **下一取证。** 核双架构消息布局与 HRESULT/诊断绑定，遮挡、无目标与部分失败下的边界通知、刷新率/时基、重入保活、GPU 等待、帧推进及 glyph 设备寿命。静态不判等价、缺实现或确认缺陷。

`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；原批定义、CandidateOnly、Confirmed、NotImplemented 净增 0。正式门未勾，四格 `NotRun`，`Stage3GlobalLocked`。

<a id="b37-notify-present-listeners-static-evidence"></a>

### B37 / M02-F013-M043：NotifyPresentListeners 静态证据

[独立签名框](../../checklists/m02-composition/methods-q08-f013.md#notify-present-listeners-next)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。`void CComposition::NotifyPresentListeners(MilPresentationResults::Enum ePresentationResults, UINT uiRefreshRate, QPC_TIME qpcPresentationTime)`：`core/uce/composition.cpp:2379–2384` 签名、2385–2421 体；`core/uce/composition.h:478–482` 声明不重计。仅单签名与必要直边；本体无显式条件编译，诊断及 ABI 绑定待证。

- **原生装配及消费。** 空表无操作；有监听时建一个栈上 `Presented` 消息，按枚举、UINT 与 LARGE_INTEGER 大小复制传入三值，不在本体重算或验证时点。初始计数遍历实时数组，局部 `hr` 被每次 `MIL_THR` 更新但无 `IFC`，负 HRESULT 不跳过后续监听；void 不向上返回。正常循环后 `Reset(FALSE)` 消费一帧订阅并保留容量，无本地锁、快照或 AddRef。`composition.cpp:1683–1695` 登记拷入时间与裸频道指针；`serverchannel.cpp:179–185` 仅证明交给 transport，不证明栈消息复制或频道跨回调保活。`composition.cpp:750–759,1029–1033` 分别以 `NoPresent,0,0` 或成功管理器输出触发；遮挡、委托失败时 Present 本体不走该调用，不能推定订阅已消费。
- **候选直接对照。** 沿 [B33](#b33-present-static-evidence)/[B36](M02-F013-M012-M040.md) 定位，核 `WpfGfxShape/Code/WpfGfxShape/Core/SameThreadChannel.cs:29–53,56–83,262–279,529–532,666`：12 字节请求读取 little-endian 时间，追加频道元组，销毁路径按身份移除；合成结果非负时调用帧通知。非空时用显示与 `CanPresent` 推导结果，选最小非零请求（可保留 `ulong.MaxValue`，而原生 Present 的严格哨兵比较不能选中该单值），每监听独立 64 字节消息，`0x0A` 及偏移 `8/12/16`，能呈现则写 60 和请求时间，否则全按不可呈现值。无实测时点保证。逐频道入队持锁、销毁时丢弃、无 HRESULT；列表正常遍历后才清空，投递/分配抛出可能留下整表和已投递前缀；两方实际可达的重入尚未证实。
- **下一取证。** 核 x86/x64 原生与候选消息布局、枚举值和传输复制；核遮挡、无目标、部分失败和频道销毁下的订阅保留/消费，重入登记、投递寿命及请求时间与实际设备时点的可观察差异。静态不判等价、缺实现或确认缺陷。

`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；原批定义、CandidateOnly、Confirmed、NotImplemented 净增 0。正式门未勾，四格 `NotRun`，`Stage3GlobalLocked`。
