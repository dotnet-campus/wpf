# M01 B07 方法目录 008：能力查询、属性arc、URL与seek

## 当前串行交付 M081（以下旧计数为历史）
M081 `HRESULT CWmpStateEngine::FinishSeekToArc(void)`：cpp4049–4117（签名4049–4053；体4054–4117），h369–372；[独立报告](../../reviews/m01-av/M01-B07-M081.md)已全文回读，checklist Reviewed[x]。候选IndependentMediaIdentity.cs ObserveSeekAsync663–695及VideoOwner SeekAsync197–219/Pump局部；SourceLocated，Reviewed/Reviewed，mapping/finding NeedsEvidence。
M01 Reviewed483/known515，B07 Reviewed81/known113，未审均32；008页10/10、未审0。known不增，支持不重计，Confirmed/NotImplemented新增0。下一M082在009页；验收/支持/父门未勾，Stage3GlobalLocked，NotRun。

## 历史串行交付 M080
M080 `HRESULT CWmpStateEngine::BeginSeekToArc(void)`：cpp3923–4038（签名3923–3927；体3928–4038），h354–357；[独立报告](../../reviews/m01-av/M01-B07-M080.md)已全文回读，checklist Reviewed[x]。候选IndependentMediaIdentity.cs BeginSeek761–817；SourceLocated，Reviewed/Reviewed，mapping/finding NeedsEvidence。
M01 Reviewed482/known515，B07 Reviewed80/known113，未审均33；008页9/10。known不增，Confirmed/NotImplemented新增0。下一M081；验收/支持/父门未勾，Stage3GlobalLocked，NotRun。

## 历史串行交付 M078–M079
| methodId | 完整签名；定义/声明 | 状态 / 报告 |
|---|---|---|
| M01-F080-M078 | `HRESULT CWmpStateEngine::BeginUrlArc(void)`；cpp3775–3859；h344–347 | SourceLocated；Reviewed/Reviewed；mapping/finding NeedsEvidence；[报告](../../reviews/m01-av/M01-B07-M078.md) |
| M01-F080-M079 | `HRESULT CWmpStateEngine::ContinueUrlArc(void)`；cpp3871–3911；h349–352 | SourceLocated；Reviewed/Reviewed；mapping/finding NeedsEvidence；[报告](../../reviews/m01-av/M01-B07-M079.md) |
M01 Reviewed481/known515，B07 Reviewed79/known113，未审均34；008页8/10。known不增。下一M080。验收/支持/父门未勾；Stage3GlobalLocked；x86/x64/托管NotRun。

## 当前唯一有效状态：M073–M077本批交付收尾

M073–M076四份既有独立报告已全文读取；M077定向核读直接候选及必要局部证据，新独立报告已落盘并全文回读。下表五项source=SourceLocated、source-review/candidate-review=Reviewed/Reviewed；精确一对一映射Unknown，mapping/finding=NeedsEvidence。Reviewed仅指报告限定的有限静态交付。

| methodId | 完整真实签名；cpp完整定义（签名；体起）；h声明 | 直接候选证据及独立报告 |
|---|---|---|
| M01-F080-M073 | `HRESULT CWmpStateEngine::InternalCanSeek(void)`；3497–3536（3497–3501；3502）；523–526 | C BeginSeek761–817、ValidateSeek1055–1057、CanPause1079–1091；V OpenAsync108–128；[M073](../../reviews/m01-av/M01-B07-M073.md) |
| M01-F080-M074 | `HRESULT CWmpStateEngine::UpdateHasAudioForWmp11(void)`；3538–3606（3538–3542；3543）；528–531 | C AudioPresent1145–1178；V OpenAsync108–128；[M074](../../reviews/m01-av/M01-B07-M074.md) |
| M01-F080-M075 | `HRESULT CWmpStateEngine::DoVolumeArc(void)`；3618–3657（3618–3622；3623）；320–323 | C Volume/Balance/SetAudioTarget983–1007、ObserveAudioControlAsync467–489；A SetVolumeAsync/SetBalanceAsync/Enqueue99–125；[M075](../../reviews/m01-av/M01-B07-M075.md) |
| M01-F080-M076 | `HRESULT CWmpStateEngine::DoBalanceArc(void)`；3670–3709（3670–3674；3675）；325–328 | C Balance/SetAudioTarget985–1007、ObserveAudioControlAsync467–489；A SetBalanceAsync106–111、Enqueue113–125；[M076](../../reviews/m01-av/M01-B07-M076.md) |
| M01-F080-M077 | `HRESULT CWmpStateEngine::DoRateArc(void)`；3721–3761（3721–3725；3726）；330–333 | C Rate977–982、BeginPlay491–557、ObserveControlAsync638–662；V SetPlayingAsync187–195、SetRate173–185；[M077](../../reviews/m01-av/M01-B07-M077.md) |

C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`；V/A=同目录IndependentVideoPlaybackOwner.cs / IndependentAudioPlaybackOwner.cs。必要原支持SetHasAudio82–97及util.inl24–39仅按报告局部核读，不新增known/Reviewed；接收者、reader、设备、转换、clock及CandidateOnly闭包Unknown。

[checklist 008](../../checklists/m01-av/methods-b07-008.md)五个真实Reviewed子框已写为[x]并全文回读；方法验收主框全部为[ ]。[I017](../../issues/m01-av/M01-AV-I017.md)保留能力查询/条件音频发布、音量和平衡单位/三态提交、rate/action联动及特殊成功码/异步错误对应NeedsEvidence，不据局部候选认定等价或缺实现。

当前M01 Reviewed479/known515、B07 Reviewed77/known113，已知未审均36；008页Reviewed6/known10、未审4，007页13/13不变。基线474/72仅增加五项一次，known不增、支持不重计，Confirmed/NotImplemented新增0。M072既有Reviewed保留；M078–M081仍SourceLocated、NotReviewed/NotReviewed、候选Unknown，本批不领取。

- [ ] 五项验收/错误gate NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented；支持及所有父框未勾。
- [ ] 完整分母及宏/配置/继承/ABI/生成/隐式成员、CandidateOnly双向闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

x86/x64/托管NotRun；唯一串行，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。不新范围。以下全部旧状态/计数/下一项仅历史，不覆盖本节。

## 历史登记：M068–M072既有报告登记闭环

[五方法报告](../../reviews/m01-av/M01-B07-M068-M072.md)本次已分段全文读取，并与007/本页五个真实签名、定义/声明范围核对一致；不新审源码。

| methodId | 完整真实签名；cpp完整定义（签名；体起）；h声明 | source / source-review / candidate-review；mapping / finding |
|---|---|---|
| M01-F080-M072 | `HRESULT CWmpStateEngine::UpdateCanPause(void)`；3431–3484（3431–3435；3436）；498–501 | SourceLocated / Reviewed / Reviewed；NeedsEvidence / NeedsEvidence |

既有报告直接候选：`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs` CanPause:1079–1091、HasAvailableVideo:1051–1053/1094；同目录IndependentVideoPlaybackOwner.cs OpenAsync:108–129。原preroll缓存/WMP命令可用性与候选视频状态/Characteristics bit4查询尚不能等价；能力刷新/共享提交、音频与未知能力语义、COM/OOM/BSTR及候选指针/关闭/元数据错误对应NeedsEvidence。SetCanPause仅必要支持，接收者/reader下层Unknown，不新增known/Reviewed。

M073–M081仍SourceLocated、NotReviewed/NotReviewed、精确候选Unknown、mapping/finding=NeedsEvidence。当前本页Reviewed1/known10、未审9；007页13/13。M01 Reviewed474/known515、B07 Reviewed72/known113，已知未审均41。本批跨页仅Reviewed+5一次，known不增，支持不重计，Confirmed/NotImplemented新增0。checklist 007四个及008 M072一个Reviewed子框均已回读为[x]，验收主框均为[ ]。

- [ ] 五方法验收/错误gate NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented；支持、B07/M01及全局父门不勾。
- [ ] 完整分母、宏/继承/ABI/WPP/配置/生成/隐式成员及CandidateOnly双向闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] 全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

唯一下一M073仅读既有目录签名：`HRESULT CWmpStateEngine::InternalCanSeek(void)`；cpp签名3497–3501、body3502–3536；h523–526。未领取、未审。x86/x64/托管NotRun；无子委派、终端脚本、运行、源码修改或artifacts整理。下方全部旧状态/计数/下一项仅历史，不覆盖本节。

## 签名展开记录（历史）

E005-04仅方法枚举；按cpp实际顺序登记10个连续完整定义M072–M081，cpp:3431–4117，止于FinishSeekToArc；在seek-and-scrub子区前自然收页，不穷尽状态机。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F080=`wmpstateengine.cpp`，F081=`WmpStateEngine.h`；F082=`WmpStateEngine.inl`归B08。
各项source=SourceLocated；source-review/candidate-review=NotReviewed/NotReviewed；candidate精确入口/签名/位置Unknown；mapping/finding=NeedsEvidence；x86/x64/托管NotRun。

| methodId | 完整定义签名 | F080签名行 | F080精确body边界（含花括号） | F081声明 |
|---|---|---|---|---|
| M01-F080-M072 | HRESULT CWmpStateEngine::UpdateCanPause(void) | 3431–3435 | 3436–3484 | 498–501 |
| M01-F080-M073 | HRESULT CWmpStateEngine::InternalCanSeek(void) | 3497–3501 | 3502–3536 | 523–526 |
| M01-F080-M074 | HRESULT CWmpStateEngine::UpdateHasAudioForWmp11(void) | 3538–3542 | 3543–3606 | 528–531 |
| M01-F080-M075 | HRESULT CWmpStateEngine::DoVolumeArc(void) | 3618–3622 | 3623–3657 | 320–323 |
| M01-F080-M076 | HRESULT CWmpStateEngine::DoBalanceArc(void) | 3670–3674 | 3675–3709 | 325–328 |
| M01-F080-M077 | HRESULT CWmpStateEngine::DoRateArc(void) | 3721–3725 | 3726–3761 | 330–333 |
| M01-F080-M078 | HRESULT CWmpStateEngine::BeginUrlArc(void) | 3775–3779 | 3780–3859 | 344–347 |
| M01-F080-M079 | HRESULT CWmpStateEngine::ContinueUrlArc(void) | 3871–3875 | 3876–3911 | 349–352 |
| M01-F080-M080 | HRESULT CWmpStateEngine::BeginSeekToArc(void) | 3923–3927 | 3928–4038 | 354–357 |
| M01-F080-M081 | HRESULT CWmpStateEngine::FinishSeekToArc(void) | 4049–4053 | 4054–4117 | 369–372 |

完整定义范围为各行签名起至body末；已连续分段读取cpp:3419–4117，核实返回类型、参数及闭括号，不做合同/行为结论。头声明按owner F080 + 类型 + 方法名/参数类型/限定去重，不新增known；本页均HRESULT、显式void、非static、无const限定、无默认参数或SAL参数差异。h声明次序不替代cpp定义次序，PostSeek仅引用既有方法，不再登记。
F082完整1–98已读取，IsStatePartOfSet、EvrStateToIsEvrClockRunning、SecondsToTicks、AddItem四inline仍由B08唯一拥有，本页不重复。h:588–594另一IsStatePartOfSet重载仅声明，定义闭包Unknown，不凭声明加数。
本段未见显式#if定义变体；宏TRACEF/IFC/RRETURN等未展开，宏/继承/ABI/WPP/配置/生成/实例闭包仍Unknown。嵌套节点/栈、尾部回返、复制/赋值声明及其他未展开范围仍PendingExpansion / Unknown，自由函数/局部类型/闭包全集Unknown，不写零。
候选只沿用queue-b粗入口：`WpfGfxShape/Code/WpfGfxShape/Core/Av/`下IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs；未广查、未审候选，精确方法映射及CandidateOnly反向闭包NeedsEvidence，缺证不是NotImplemented。

本页known+10 / Reviewed+0 / NotReviewed10；B07 known71→81 / Reviewed0 / NotReviewed81；M01 known473→483 / Reviewed402不变。完整B07/M01及未枚举全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。Confirmed新增0、NotImplemented新增0。
唯一下一E005-05 / M01-F080-M082：`HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void)`；cpp签名4129–4133，body 4134–4148；h:364–367。仅定位续接、尚未登记，不计本页known；4118–4128为间隔/引导注释。下一页继续实际顺序最多20完整定义、优先自然子区。
[同号checklist](../../checklists/m01-av/methods-b07-008.md)；[展开队列](../../plans/m01-av/b07-expansion-queue.md)；[类型分区](types-b07.md)；[review索引](../../reviews/m01-av/index.md)。所有方法/父框未勾；全部13模块第二阶段全局完成且另获授权前Stage3GlobalLocked。无行为审查、修复、委派、终端/脚本/运行、构建测试发布、生产/测试源码修改或artifacts整理。
