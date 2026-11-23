# R03/B07 E002：F080 cpp 520–1150 有限既有文档定义对账

[唯一动态账](index.md) · [阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [队列B](../../plans/m01-av/queue-b.md#L16-L17) · [B07展开队列](../../plans/m01-av/b07-expansion-queue.md#已交付目录) · [物理库存](../../inventory/m01-av/files-002.md#L44-L46)

B07 的 F080=`core/av/wmpstateengine.cpp` 为本片唯一物理定义 owner；F081=`core/av/WmpStateEngine.h` 只核20个配对声明，不计定义。F082 归 B08，引用不重计。仅核既有文档，以下原版及候选行域来自既有报告，不是本次源码取证。按[库存002](../../inventory/m01-av/methods-b07-002.md)去重：F080 + CWmpStateEngine + 方法名/参数类型/限定；本片皆非 static，无 const 方法限定/默认参数。库存记 cpp 520–1150 无显式 `#if/#else` 定义变体，均为 default 单定义，不覆盖宏、生成或实际配置。

## 定义 → 库存、报告与真实框

键前缀为 `M01-F080-`。C=`IndependentMediaIdentity.cs`，V=`IndependentVideoPlaybackOwner.cs`。报告号后行域为报告 Markdown 行；cpp/h/C/V 行域为其转记的既有证据。库存列同时给出定义/状态行号；框链接指向[真实复选框002](../../checklists/m01-av/methods-b07-002.md)。20项均 `SourceLocated`、source/candidate `Reviewed/Reviewed`（仅报告窗口）、mapping/finding `NeedsEvidence`；20个验收子框均为 `[ ]`。

| 键 | 完整定义签名 | F080 cpp / F081 h | 报告专属段及局部证据边界 | 库存定义/状态；真实框 |
|---|---|---|---|---|
| M013 | `void CWmpStateEngine::SetDownloadProgress(__in double downloadProgress)` | 520–536 / 513–516 | [M013](M01-B07-M012-M016.md#m013--setdownloadprogress) 11–13：SharedState.cpp 188–210 读写均持 `m_lock`、连续值与超时失效；C 1111–1126/1128–1133、槽14:1237 仅 Progress/LocalStatus 0/1 与错误。 | 11/36；[9](../../checklists/m01-av/methods-b07-002.md#L9) [x] |
| M014 | `void CWmpStateEngine::SetBufferingProgress(__in double bufferingProgress)` | 538–554 / 518–521 | [M014](M01-B07-M012-M016.md#m014--setbufferingprogress) 15–17：SharedState.cpp 212–234 独立缓冲快照/超时失效；C 同 M013、槽15:1237，不是 byte Buffering。 | 12/37；[11](../../checklists/m01-av/methods-b07-002.md#L11) [x] |
| M015 | `HRESULT CWmpStateEngine::Close(void)` | 562–587 / 122–125 | [M015](M01-B07-M012-M016.md#m015--close) 19–21：Clear（playerstate.cpp 170–185）、覆盖目标并 SignalSelf；C 958/819–863 与前序校正的 892–896 仅逻辑关闭和任务组合，不证底层排空。 | 13/38；[13](../../checklists/m01-av/methods-b07-002.md#L13) [x] |
| M016 | `HRESULT CWmpStateEngine::SetTargetOcx(__in bool isOcxCreated)` | 596–611 / 127–130 | [M016](M01-B07-M012-M016.md#m016--settargetocx) 23–25：先写 bool 再排队；C Close/BeginClose 同 M015，BeginOpen **仅152–189前缀**，不是已证的等价 setter。 | 14/39；[15](../../checklists/m01-av/methods-b07-002.md#L15) [x] |
| M017 | `HRESULT CWmpStateEngine::SetTargetUrl(__in LPCWSTR url)` | 619–639 / 132–135 | [M017](M01-B07-M017-M021.md#m017--settargeturl) 7–9：先清再拷贝（util.cpp 96–135）；C Open 951–956、BeginOpen 152–219、CompleteClearSourceAsync 221–231、槽3:1225，非打开/释放全链。 | 15/41；[17](../../checklists/m01-av/methods-b07-002.md#L17) [x] |
| M018 | `HRESULT CWmpStateEngine::SetTargetActionState(__in ActionState::Enum actionState)` | 647–662 / 137–140 | [M018](M01-B07-M017-M021.md#m018--settargetactionstate) 11–13：原枚举目标与排队；C Rate 978–982/BeginPlay 491–557、Stop 972–976/BeginSeek 761–817、槽8/4，不是一对一枚举 setter。 | 16/42；[19](../../checklists/m01-av/methods-b07-002.md#L19) [x] |
| M019 | `HRESULT CWmpStateEngine::SetTargetVolume(__in long volume)` | 670–685 / 142–145 | [M019](M01-B07-M017-M021.md#m019--settargetvolume) 15–17：long 目标先写；C Volume 984/SetAudioTarget 988–1007(false)、槽9，局部 [0,1]、拒绝及缓存，不证换算。 | 17/43；[21](../../checklists/m01-av/methods-b07-002.md#L21) [x] |
| M020 | `HRESULT CWmpStateEngine::SetTargetBalance(__in long balance)` | 693–708 / 147–150 | [M020](M01-B07-M017-M021.md#m020--settargetbalance) 19–21：long 目标先写；C Balance 986/SetAudioTarget 988–1007(true)、槽10，局部 [-1,1]、错误及缓存，不证设备效果。 | 18/44；[23](../../checklists/m01-av/methods-b07-002.md#L23) [x] |
| M021 | `HRESULT CWmpStateEngine::SetTargetRate(__in double rate)` | 716–731 / 152–155 | [M021](M01-B07-M017-M021.md#m021--settargetrate) 23–25：独立速率目标；C Rate/BeginPlay 同 M018、槽8，联动播放、延后及接纳分支，非实际速率消费全链。 | 19/45；[25](../../checklists/m01-av/methods-b07-002.md#L25) [x] |
| M022 | `HRESULT CWmpStateEngine::SetTargetSeekTo(__in Optional<double> seekTo)` | 739–754 / 157–160 | [M022](M01-B07-M022-M026.md#m022--settargetseekto) 7–11：Optional 目标及排队；C Seek 966–970/BeginSeek 761–817 的整数输入与接受、合并/执行边界，未扩底层。 | 20/47；[27](../../checklists/m01-av/methods-b07-002.md#L27) [x] |
| M023 | `HRESULT CWmpStateEngine::SetTargetIsScrubbingEnabled(__in bool isScrubbingEnabled)` | 762–784 / 162–165 | [M023](M01-B07-M022-M026.md#m023--settargetisscrubbingenabled) 13–17：原仅写开关；C Scrub 1009–1021、BeginSeek 消费801–803、打开消费仅306–324，候选有状态拒绝。 | 21/48；[29](../../checklists/m01-av/methods-b07-002.md#L29) [x] |
| M024 | `HRESULT CWmpStateEngine::InvalidateDidRaisePrerolled(void)` | 786–801 / 167–170 | [M024](M01-B07-M022-M026.md#m024--invalidatedidraiseprerolled) 19–23：清标志再排队；V PrerollAsync 130–140、C ObserveOpenAsync **仅306–340成功段**，不证失效 setter。 | 22/49；[31](../../checklists/m01-av/methods-b07-002.md#L31) [x] |
| M025 | `HRESULT CWmpStateEngine::UpdateHasVideoForWmp11(void)` | 809–839 / 533–536 | [M025](M01-B07-M022-M026.md#m025--updatehasvideoforwmp11) 25–29：render-config 状态分支及尺寸 OR；C PublishMetadata 233–241/TryCommitOpen 243–253/Video 1096–1110；双正尺寸和状态门，不证动态尺寸。 | 23/50；[33](../../checklists/m01-av/methods-b07-002.md#L33) [x] |
| M026 | `void CWmpStateEngine::ErrorInTransition(__in HRESULT failureHr)` | 854–902 / 283–286（`hr`） | [M026](M01-B07-M022-M026.md#m026--errorintransition) 31–35：原回退/清栈/事件与短路；C ObserveOpenAsync **仅 catch 342–373**，不覆盖其他观察器错误。 | 24/51；[35](../../checklists/m01-av/methods-b07-002.md#L35) [x] |
| M027 | `void CWmpStateEngine::PlayerReachedActionState(__in WMPPlayState state)` | 916–990 / 99–102 | [M027](M01-B07-M027-M031.md#m027--playerreachedactionstate) 7–12：buffering/actual/Play/ended 分流；C ObservePlayAsync 568–580、OnEnded 610–620、ObserveControlAsync 638–662，仅局部完成/通知。 | 25/53；[37](../../checklists/m01-av/methods-b07-002.md#L37) [x] |
| M028 | `void CWmpStateEngine::PlayerReachedOpenState(__in WMPOpenState state)` | 1003–1030 / 104–107 | [M028](M01-B07-M027-M031.md#m028--playerreachedopenstate) 14–19：原 pending URL 确认；C ObserveOpenAsync **仅306–340成功段**、TryCommitOpen 243–253沿M025，不覆盖完整方法或音频分支。 | 26/54；[39](../../checklists/m01-av/methods-b07-002.md#L39) [x] |
| M029 | `void CWmpStateEngine::PlayerReachedPosition(__in double newPosition)` | 1043–1060 / 94–97 | [M029](M01-B07-M027-M031.md#m029--playerreachedposition) 21–26：原 double Optional 就绪标记；C ObserveSeekAsync 663–695、V SeekAsync 195–219 仅任务/整数位置及 pending 串行。 | 27/55；[41](../../checklists/m01-av/methods-b07-002.md#L41) [x] |
| M030 | `HRESULT CWmpStateEngine::EvrReachedState(__in RenderState::Enum renderState)` | 1072–1089 / 109–112 | [M030](M01-B07-M027-M031.md#m030--evrreachedstate) 28–33：原 EVR 时钟通知及固定返回；V SetPlayingAsync 185–193/SetRate 171–183、C observer 同 M027，不证时钟或线程全链。 | 28/56；[43](../../checklists/m01-av/methods-b07-002.md#L43) [x] |
| M031 | `HRESULT CWmpStateEngine::ScrubSampleComposited(__in int placeHolder)` | 1101–1116 / 114–117（`placeholder`） | [M031](M01-B07-M027-M031.md#m031--scrubsamplecomposited) 35–40：置合成标志再排队；C OnFrame 582–597、V Pump **仅285–291尾段**及 SeekAsync 同 M029；帧通知/任务完成不证消费者合成。 | 29/57；[45](../../checklists/m01-av/methods-b07-002.md#L45) [x] |
| M032 | `HRESULT CWmpStateEngine::NewPresenter(__deref_out EvrPresenterObj **ppNewPresenter)` | 1128–1150 / 86–89 | [M032](M01-B07-M032-M036.md#m032--newpresenter) 7–14：原 Create 成功才 SetPresenter；V 构造81–89/Enqueue 91–107/OpenAsync 109–128，仅 owner 与异步准备，不证 renderer 全链。 | 30/59；[47](../../checklists/m01-av/methods-b07-002.md#L47) [x] |

D=库存002中唯一完整定义键；R=五报告在本片的 4+5+5+5+1 个专属段；C（此处指集合）=20个实际 Reviewed 框键。逐定义核报告段和勾选，并逐报告段/勾选反查完整签名与 F080 owner：D=R=C={M01-F080-M013–M032}，各20且无重复。D−R、R−D、D−C、C−D、R−C、C−R 均为 ∅，**只限上述既有文档集合**。头尾共用报告的 M012、M033–M036 不计入本片；共享 Progress、SetAudioTarget、Rate、Seek 等候选入口不合并原定义键。支持 SignalSelf（cpp 4375–4405）、AddItem（StateThread.cpp 398–440）、Resolve（C 147–150）仅转引，计入0。

## 质量差异与验收缺口

- F081 配对声明计入0；M026 在 cpp public 物理区、h 声明为 private，仅一个定义键，`failureHr/hr` 与 M031 的 `placeHolder/placeholder` 都不是重载。其余仅声明/纯虚、F081 宏定义和实例均不在本片；EvrStateToIsEvrClockRunning 等 F082/B08 支持不重计。宏/WPP、SDK/PCH/ABI、继承/隐式成员、自由函数/局部闭包、生成及实际编译/链接配置仍 Unknown / Pending，不填零。
- 物理库存 `NE/P/待建` 为旧粗粒度登记；展开队列旧 `NotReviewed` 总述、库存002历史段末尾仅列 M013–M031、旧计数和旧续接不覆盖逐行现状。M032 由库存002第30/59行、真实第47行 `[x]` 与独立报告专属段交叉确认。本片只登记差异，不改历史记录、方法框或审查状态。
- 原→候选：进度生产/超时、目标写入/队列/失败与执行边界、单位和范围、preroll/seek/scrub 以及打开/结束事件的发布和消费、状态回退/错误、时钟/消费方合成确认、presenter 输出/引用转移和 DXVA/ResetToken 均未闭合。关联 [I017 M013–M031](../../issues/m01-av/M01-AV-I017.md#历史m001m031证据) 和 [I017 M032](../../issues/m01-av/M01-AV-I017.md#m032m036-历史证据登记) 验收均仍 NeedsEvidence；前序核读、报告中定向复核与本片文档对账不混同。
- 候选→原：共享槽与各原合同的归属、候选专有的同路径短路/代际过滤/异步失败与清理、时钟/renderer 层反向归属和 CandidateOnly 全量闭包仍 Pending / NeedsEvidence。后续验收需补两向生产→发布→消费及错误/寿命证据，并确认实际配置；本片不补证、不修复。Confirmed 新增0、NotImplemented 新增0；返回常量及架构差异不作缺实现判定，也不认定 Equivalent/Passed。

## 交付与唯一续接

E002 为 20/20 个既有键有限对账完成；新增 known0 / Reviewed0，M01 局部 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。独立片+1（B07 E001、E002 共两片32键），组+0：仍16/51组完成有限对账、余35组含只完成两片的B07；总键数255+12+20=287，不宣称85物理文件已核。只同步E002有限子门；方法验收及B07整组、R03、M01、全13模块阶段二父门不勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked，严格合同不变。未读改源码，未运行、构建、测试、使用终端或脚本、委派或处理 artifacts。

唯一下一待单独领取：**R03/B07 E003，F080 cpp 1164–1249，M01-F080-M033–M035**（GetSurfaceRenderer、NeedUIFrameUpdate、Shutdown）有限既有文档定义对账，按[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)交独立短账并回读；本次未执行。E004及后续片、F081定义/宏、B08和Balance/Rate不自动开放。
