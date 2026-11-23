# M01 B07 方法目录 002：SetDownloadProgress至NewPresenter

E002原为签名展开：F080 cpp:520–1150连续20个完整定义，M013–M032；现M013–M032依据已写报告登记局部Reviewed，非全组Ready。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F080=`wmpstateengine.cpp`，F081=`WmpStateEngine.h`；F082 inline归B08。
空白归一；保留返回类型、SAL、参数类型与定义参数名；本页均非static、无const方法限定、无默认参数。
统一逐行：source=SourceLocated；mapping/finding=NeedsEvidence；x86/x64/托管=NotRun。M013–M021 source-review/candidate-review=Reviewed/Reviewed；M013–M016见[前批报告](../../reviews/m01-av/M01-B07-M012-M016.md)，M017–M021本轮完整原体/直接候选及必要支持新读见[五方法报告](../../reviews/m01-av/M01-B07-M017-M021.md)，报告已先全文回读。M022–M026依据已写且全文回读的[五段报告](../../reviews/m01-av/M01-B07-M022-M026.md)登记Reviewed/Reviewed，候选局部边界见下表；M027–M031依据已写且全文回读的[五段报告](../../reviews/m01-av/M01-B07-M027-M031.md)登记局部Reviewed/Reviewed，候选前序核读来源及本轮必要复核边界见报告；M032依据已写且全文回读的[M032–M036报告](../../reviews/m01-av/M01-B07-M032-M036.md#m032--newpresenter)登记局部Reviewed/Reviewed；前序交接与本轮复核范围分开记录。
下表cpp范围从返回类型到完整定义闭括号，不把注释/声明重复计数。

| methodId | 完整定义签名 | F080完整定义范围 | F081声明范围/差异 |
|---|---|---|---|
| M01-F080-M013 | void CWmpStateEngine::SetDownloadProgress(__in double downloadProgress) | 520–536（签名520–524） | 513–516 |
| M01-F080-M014 | void CWmpStateEngine::SetBufferingProgress(__in double bufferingProgress) | 538–554 | 518–521 |
| M01-F080-M015 | HRESULT CWmpStateEngine::Close(void) | 562–587 | 122–125 |
| M01-F080-M016 | HRESULT CWmpStateEngine::SetTargetOcx(__in bool isOcxCreated) | 596–611 | 127–130 |
| M01-F080-M017 | HRESULT CWmpStateEngine::SetTargetUrl(__in LPCWSTR url) | 619–639 | 132–135 |
| M01-F080-M018 | HRESULT CWmpStateEngine::SetTargetActionState(__in ActionState::Enum actionState) | 647–662 | 137–140 |
| M01-F080-M019 | HRESULT CWmpStateEngine::SetTargetVolume(__in long volume) | 670–685 | 142–145 |
| M01-F080-M020 | HRESULT CWmpStateEngine::SetTargetBalance(__in long balance) | 693–708 | 147–150 |
| M01-F080-M021 | HRESULT CWmpStateEngine::SetTargetRate(__in double rate) | 716–731 | 152–155 |
| M01-F080-M022 | HRESULT CWmpStateEngine::SetTargetSeekTo(__in Optional<double> seekTo) | 739–754 | 157–160 |
| M01-F080-M023 | HRESULT CWmpStateEngine::SetTargetIsScrubbingEnabled(__in bool isScrubbingEnabled) | 762–784 | 162–165 |
| M01-F080-M024 | HRESULT CWmpStateEngine::InvalidateDidRaisePrerolled(void) | 786–801 | 167–170 |
| M01-F080-M025 | HRESULT CWmpStateEngine::UpdateHasVideoForWmp11(void) | 809–839 | 533–536 |
| M01-F080-M026 | void CWmpStateEngine::ErrorInTransition(__in HRESULT failureHr) | 854–902 | 283–286，声明参数hr |
| M01-F080-M027 | void CWmpStateEngine::PlayerReachedActionState(__in WMPPlayState state) | 916–990 | 99–102 |
| M01-F080-M028 | void CWmpStateEngine::PlayerReachedOpenState(__in WMPOpenState state) | 1003–1030 | 104–107 |
| M01-F080-M029 | void CWmpStateEngine::PlayerReachedPosition(__in double newPosition) | 1043–1060 | 94–97 |
| M01-F080-M030 | HRESULT CWmpStateEngine::EvrReachedState(__in RenderState::Enum renderState) | 1072–1089 | 109–112 |
| M01-F080-M031 | HRESULT CWmpStateEngine::ScrubSampleComposited(__in int placeHolder) | 1101–1116 | 114–117，声明参数placeholder |
| M01-F080-M032 | HRESULT CWmpStateEngine::NewPresenter(__deref_out EvrPresenterObj **ppNewPresenter) | 1128–1150 | 86–89 |

## M013–M032 当前逐行审查登记

| methodId | candidate精确签名/定位（IndependentMediaIdentity.cs） | review(source/candidate) | mapping/finding | 批次 |
|---|---|---|---|---|
| M01-F080-M013 | private static unsafe int Progress(nint self, double* value)，1111–1126；private int LocalStatus()，1128–1133；槽14:1237 | Reviewed/Reviewed | NeedsEvidence，I017 | [M013报告](../../reviews/m01-av/M01-B07-M012-M016.md#m013--setdownloadprogress) |
| M01-F080-M014 | private static unsafe int Progress(nint self, double* value)，1111–1126；private int LocalStatus()，1128–1133；槽15:1237，非byte Buffering | Reviewed/Reviewed | NeedsEvidence，I017 | [M014报告](../../reviews/m01-av/M01-B07-M012-M016.md#m014--setbufferingprogress) |
| M01-F080-M015 | private static int Close(nint self)，958；private int BeginClose(bool terminal = false)，819–863；private Task CompleteCloseAsync(IndependentVideoPlaybackOwner? owner, Task pending, MediaEventProxy? events)，892–896（前序核读说明校正，非本轮源码新读） | Reviewed/Reviewed | NeedsEvidence，I017 | [M015报告](../../reviews/m01-av/M01-B07-M012-M016.md#m015--close) |
| M01-F080-M016 | 非一对一bool setter；Close/BeginClose同M015；private int BeginOpen(string? path)仅152–189局部前缀，不登记BeginOpen全方法Reviewed | Reviewed/Reviewed | NeedsEvidence，I017 | [M016报告](../../reviews/m01-av/M01-B07-M012-M016.md#m016--settargetocx) |

| M01-F080-M017 | private static unsafe int Open(nint self, char* path)，951–956；private int BeginOpen(string? path)，152–219；private async Task CompleteClearSourceAsync(Task cleanup, object generation)，221–231；槽3:1225 | Reviewed/Reviewed | NeedsEvidence，I017 | [M017报告](../../reviews/m01-av/M01-B07-M017-M021.md#m017--settargeturl) |
| M01-F080-M018 | private static int Rate(nint self, double rate)，978–982；private int BeginPlay(double rate)，491–557；private static int Stop(nint self)，972–976；private int BeginSeek(long timestamp, bool stop = false)，761–817；槽8/4:1230/1226，非一对一枚举setter | Reviewed/Reviewed | NeedsEvidence，I017 | [M018报告](../../reviews/m01-av/M01-B07-M017-M021.md#m018--settargetactionstate) |
| M01-F080-M019 | private static int Volume(nint self, double value)，984；private int SetAudioTarget(double value, bool balance)，988–1007，false；槽9:1231 | Reviewed/Reviewed | NeedsEvidence，I017 | [M019报告](../../reviews/m01-av/M01-B07-M017-M021.md#m019--settargetvolume) |
| M01-F080-M020 | private static int Balance(nint self, double value)，986；private int SetAudioTarget(double value, bool balance)，988–1007，true；槽10:1232 | Reviewed/Reviewed | NeedsEvidence，I017 | [M020报告](../../reviews/m01-av/M01-B07-M017-M021.md#m020--settargetbalance) |
| M01-F080-M021 | private static int Rate(nint self, double rate)，978–982；private int BeginPlay(double rate)，491–557；槽8:1230 | Reviewed/Reviewed | NeedsEvidence，I017 | [M021报告](../../reviews/m01-av/M01-B07-M017-M021.md#m021--settargetrate) |

| M01-F080-M022 | private static int Seek(nint self, long time)，966–970；private int BeginSeek(long timestamp, bool stop = false)，761–817 | Reviewed/Reviewed | NeedsEvidence，I017 | [M022报告](../../reviews/m01-av/M01-B07-M022-M026.md#m022--settargetseekto) |
| M01-F080-M023 | private static int Scrub(nint self, byte value)，1009–1021；BeginSeek同M022；打开消费仅306–324局部 | Reviewed/Reviewed | NeedsEvidence，I017 | [M023报告](../../reviews/m01-av/M01-B07-M022-M026.md#m023--settargetisscrubbingenabled) |
| M01-F080-M024 | 非一对一失效setter；IndependentVideoPlaybackOwner.cs:130–140 internal async Task PrerollAsync()；ObserveOpenAsync成功路径仅306–340局部 | Reviewed/Reviewed | NeedsEvidence，I017 | [M024报告](../../reviews/m01-av/M01-B07-M022-M026.md#m024--invalidatedidraiseprerolled) |
| M01-F080-M025 | private void PublishMetadata(IndependentVideoPlaybackOwner owner)，233–241；private bool TryCommitOpen(IndependentVideoPlaybackOwner owner)，243–253；private static unsafe int Video(nint self, byte* value)，1096–1110 | Reviewed/Reviewed | NeedsEvidence，I017 | [M025报告](../../reviews/m01-av/M01-B07-M022-M026.md#m025--updatehasvideoforwmp11) |
| M01-F080-M026 | 非一对一错误恢复；private async Task ObserveOpenAsync(IndependentVideoPlaybackOwner owner, string path)仅catch局部342–373，非完整方法Reviewed | Reviewed/Reviewed | NeedsEvidence，I017 | [M026报告](../../reviews/m01-av/M01-B07-M022-M026.md#m026--errorintransition) |

| M01-F080-M027 | private async Task ObservePlayAsync(IndependentVideoPlaybackOwner owner, string path, double rate)，568–580；private void OnEnded(IndependentVideoPlaybackOwner owner)，610–620；private async Task ObserveControlAsync(IndependentVideoPlaybackOwner owner, Task command, IndependentMediaState state)，638–662 | Reviewed/Reviewed | NeedsEvidence，I017 | [M027报告](../../reviews/m01-av/M01-B07-M027-M031.md#m027--playerreachedactionstate) |
| M01-F080-M028 | private async Task ObserveOpenAsync(IndependentVideoPlaybackOwner owner, string path)，仅306–340成功局部；private bool TryCommitOpen(IndependentVideoPlaybackOwner owner)，243–253依前序M025报告 | Reviewed/Reviewed | NeedsEvidence，I017 | [M028报告](../../reviews/m01-av/M01-B07-M027-M031.md#m028--playerreachedopenstate) |
| M01-F080-M029 | private async Task ObserveSeekAsync(IndependentVideoPlaybackOwner owner, Task command, IndependentMediaState after)，663–695；V:195–219 internal async Task SeekAsync(long timestamp, bool stop = false, bool scrub = false) | Reviewed/Reviewed | NeedsEvidence，I017 | [M029报告](../../reviews/m01-av/M01-B07-M027-M031.md#m029--playerreachedposition) |
| M01-F080-M030 | V:185–193 internal Task SetPlayingAsync(bool playing, double? rate = null)；V:171–183 private void SetRate(double rate)；ObserveControlAsync同M027，时钟/线程支持来源及局部边界见报告 | Reviewed/Reviewed | NeedsEvidence，I017 | [M030报告](../../reviews/m01-av/M01-B07-M027-M031.md#m030--evrreachedstate) |
| M01-F080-M031 | private void OnFrame(IndependentVideoPlaybackOwner owner, long timestamp)，582–597；V:285–291 private void Pump()仅完成/通知尾段；SeekAsync同M029，非已证已合成回调 | Reviewed/Reviewed | NeedsEvidence，I017 | [M031报告](../../reviews/m01-av/M01-B07-M027-M031.md#m031--scrubsamplecomposited) |

| M01-F080-M032 | V=IndependentVideoPlaybackOwner.cs：internal IndependentVideoPlaybackOwner()，81–89；internal Task OpenAsync(string path)，109–128；private Task Enqueue(Action action)，91–107；非已证一对一EVR工厂，所有权及renderer支持待证 | Reviewed/Reviewed | NeedsEvidence，I017 | [M032报告](../../reviews/m01-av/M01-B07-M032-M036.md#m032--newpresenter) |

本页known20 / Reviewed20 / NotReviewed0；M01 known515 / Reviewed438 / 已知未审77；B07 known113 / Reviewed36 / NotReviewed77。本批M032–M036仅433→438、31→36，known不增；本页仅新增M032一个Reviewed。下一真实未审为004页M037 Run，cpp:1278–1290、h:228–232，不在本批范围。验收gate及父门未勾；完整分母与支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown；Confirmed新增0、NotImplemented新增0。Stage3GlobalLocked。

## 去重、配置与候选证据边界

唯一键采用owner F080 + CWmpStateEngine + 方法名/参数类型/限定；本页20项与001页M001–M012不同，h声明不新增known。
ErrorInTransition虽在cpp public物理区，h为private声明；仅按定义顺序登记，不另造private重复项。
参数名hr/failureHr、placeholder/placeHolder差异不拆成两个方法；SAL/模板参数照录，无行为或缺陷结论。
已分段读取cpp:520–1150完整连续定义边界与h对应声明；本段无显式#if/#else定义变体，记default单定义，不代表宏、生成文件或所有配置闭包已覆盖。
宏调用/继承/ABI及实例支持不转成虚构方法；配置支持仍PendingExpansion / Unknown，不加分母。
候选仅沿用queue-b文件入口C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/`下IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs。
M013–M032仅按上表报告登记局部候选已审；M027–M036候选既有核读来源与本轮必要复核区别见各报告，不冒称完整读完ObserveOpenAsync/Pump/Run、renderer或时钟发布全链。全部20项完整调用链及状态、失败、所有权验收合同仍NeedsEvidence，不猜测一对一映射，不判Equivalent或NotImplemented。

## E002签名展开历史快照（非当前计数或续接）

本页known+20、Reviewed+0、NotReviewed20；B07累计known32 / Reviewed0 / NotReviewed32，完整分母Unknown。
M01 known414→434，Reviewed402保持不变；已知NotReviewed32；Confirmed新增0、NotImplemented新增0。
下一唯一任务E003-01：M01-F080-M033，从F080 cpp:1164–1168签名 `HRESULT CWmpStateEngine::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppISurfaceRenderer)` 开始，完整定义1164–1183；h:205–208。
先完成public区余下至cpp:1252的小页，再进入protected；不得为了凑20跨既定逻辑区。
cpp:1164之后其余主类、节点、嵌套栈、尾部SetSafeForScripting / RaisePrerolledIfNecessary均PendingExpansion；宏、仅声明、自由函数/局部闭包排除、配置生成与CandidateOnly反向闭包仍PendingExpansion，数量Unknown。
[同号checklist](../../checklists/m01-av/methods-b07-002.md)；[展开队列](../../plans/m01-av/b07-expansion-queue.md)。以上为E002历史展开记录；当前M013–M031 Reviewed，其他方法与全部验收及父框不勾，Stage2未完成。
Stage3GlobalLocked：全部13模块第二阶段全局完成且另获授权前禁止修复。无委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。
