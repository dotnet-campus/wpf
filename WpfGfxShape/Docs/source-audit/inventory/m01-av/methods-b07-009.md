# M01 B07 方法目录 009：seek-and-scrub至EOF

## 当前有效登记：M096–M098三方法（覆盖下方历史计数/续接）
[三个独立shortreport段](../../reviews/m01-av/M01-B07-M096-M098.md)已全文写后读，之后才写checklist三个真实Reviewed[x]。M096 `bool CWmpStateEngine::SubArcMethodStack::IsEmpty(void) const` cpp4562–4569/h791–794；M097 `HRESULT CWmpStateEngine::SetSafeForScripting(__in IWMPPlayer *pIWMPMedia)` cpp4580–4619/h564–567；M098 `HRESULT CWmpStateEngine::RaisePrerolledIfNecessary(void)` cpp4621–4648/h569–572，三者完整体均已核读。
直接候选：IndependentVideoPlaybackOwner.cs Enqueue90–106/OpenAsync108–128/PrerollAsync130–140/Run327–387完整体、Pump221–273局部；MediaFoundationSample.cs Create284–366完整体；IndependentMediaIdentity.cs PublishMetadata233–241/TryCommitOpen243–253/ObserveOpenAsync255–373完整体及Notify77–88。必要栈/回返调度、条件安全设置、preroll重置/提交局部见报告，不扩系统、不重计支持。
SourceLocated；source-review/candidate-review=Reviewed/Reviewed仅限报告静态范围；精确mapping Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。M01 Reviewed497→500/known515；B07 Reviewed95→98/known113；009页17/17静态Reviewed；已知未审15，均为010页宏NotReviewed/NotReviewed。known不增，Confirmed/NotImplemented新增0。
- [ ] 验收/错误gate、支持/CandidateOnly及全部父门；完整分母和闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。非Equivalent/Passed/Confirmed/NotImplemented；全13模块二阶段结束且另获授权前Stage3GlobalLocked。
下一宏签名仅清单：[010页](methods-b07-010.md)，首项M01-F081-M001 `__allocator inline __bcount(cb) void * __cdecl CWmpStateEngine::operator new(size_t cb)`；本批不审宏、不勾宏。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 当前有效登记：第一小批M093–M095（覆盖下方历史）
[三个独立报告段](../../reviews/m01-av/M01-B07-M093-M095.md)已全文写后读，随后实际写入三个Reviewed[x]。M093 Push cpp4474–4492/h776–779；M094 PopAndCall cpp4503–4525/h781–784；M095 Clear cpp4536–4551/h786–789。完整签名及完整体见报告与下方目录；直接候选VideoOwner Enqueue90–106/Run327–387/Close305–325，以及节点分配、续接重入和错误恢复必要局部已读。SourceLocated；source-review/candidate-review=Reviewed/Reviewed限报告范围；精确mapping Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。
M01 Reviewed494→497/known515；B07 Reviewed92→95/known113；已知未审18；009页14/17。M096–M098及15宏仍未审。known不增，支持不重计，Confirmed/NotImplemented新增0。
- [ ] 验收/错误gate、支持/CandidateOnly及所有父门未勾，闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。全13模块二阶段结束且另获授权前Stage3GlobalLocked。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 当前有效登记：M088–M092五方法（覆盖下方全部历史状态/计数）
[五独立报告段](../../reviews/m01-av/M01-B07-M088-M092.md)已写入并全文回读，之后才写checklist五个真实Reviewed[x]并回读。SourceLocated；source-review/candidate-review=Reviewed/Reviewed仅限报告静态范围；精确mapping Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。
| 方法与真实完整签名 | cpp完整定义（签名；完整体）/h | 直接候选及待证 |
|---|---|---|
| M088 `HRESULT CWmpStateEngine::SignalSelf(void)` | 4375–4405（4375–4379；4380–4405）/559–562 | VideoOwner Enqueue90–106/Run327–387/Close305–325；shutdown、去重、排队引用/完成/失败对应NeedsEvidence |
| M089 `static HRESULT CWmpStateEngine::SubArcMethodStack::SubArcMethodItem::Create(SubArcMethod method, SubArcMethodItem **ppItem)` | 4416–4434（4416–4422；4423–4434）/750–755 | VideoOwner Enqueue/Run；节点与闭包分配失败、部分提交/次序/释放对应NeedsEvidence |
| M090 `CWmpStateEngine::SubArcMethodStack::SubArcMethodStack(UINT uiID)` | 4436–4443（4436–4439；初始化列表4439–4440；体4441–4443）/763–765 | VideoOwner字段9–15/构造81–88；空栈/绑定/线程启动失败对应NeedsEvidence |
| M091 `CWmpStateEngine::SubArcMethodStack::~SubArcMethodStack(void)` | 4445–4453（4445–4448；4449–4453）/767–769 | VideoOwner Close/WaitForExit/Run；Identity AddRef915–918/Release921–933；丢弃续接与排空取消/清理错误/引用对应NeedsEvidence |
| M092 `void CWmpStateEngine::SubArcMethodStack::SetStateEngine(CWmpStateEngine *pCWmpStateEngine)` | 4455–4463（4455–4459；4460–4463）/771–774 | VideoOwner构造/Enqueue/Run及Identity引用局部；单次断言/非计数owner/接收者及先出栈后执行失败对应NeedsEvidence |
候选路径为WpfGfxShape/Code/WpfGfxShape/Core/Av/，VideoOwner=IndependentVideoPlaybackOwner.cs，Identity=IndependentMediaIdentity.cs。原必要支持WmpStateEngine.inl83–95、StateThread.cpp398–440、cpp1332–1338/Push4474–4492/PopAndCall4503–4525/Clear4536–4551仅局部支撑，不重计；分配宏/List/隐式成员及支持/CandidateOnly闭包Unknown。
M01 Reviewed489→494/known515，B07 Reviewed87→92/known113，已知未审均21；009页11/17、未审6，008页10/10不变。五方法各新增Reviewed一次，known不增，Confirmed/NotImplemented新增0。M093–M098仍NotReviewed/NotReviewed，精确候选mapping Unknown，支持核读不计审。
- [ ] 五方法验收/错误gate、支持及全部父门未勾；未知不等价、不推缺实现，非Equivalent/Passed/Confirmed/NotImplemented。MethodInventoryIncomplete / SupportClosureUnknown；全13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。
下一仅目录M093 `HRESULT CWmpStateEngine::SubArcMethodStack::Push(SubArcMethod method)`，cpp4474–4492/h776–779，本次仅支持阅读。唯一串行；x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 历史有效登记：M083–M087本批闭环
M083–M085三份既有报告已全文回读并补实际Reviewed[x]；M086、M087各独立shortreport已写入、全文回读后才写checklist真实Reviewed[x]并回读。五方法source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限各报告静态范围；mapping/finding=NeedsEvidence，精确mapping Unknown，owner M01/B07/I017。
| 方法 / 报告 | 原cpp完整定义（签名；完整体）；h声明 | 有限候选及待证 |
|---|---|---|
| [M083](../../reviews/m01-av/M01-B07-M083.md) | 4159–4210（4159–4163；4164–4210）；374–377 | Identity BeginSeek/ObserveSeekAsync、VideoOwner SeekAsync/Pump；五态Pause/HasVideo/等待与scrub时序/错误NeedsEvidence |
| [M084](../../reviews/m01-av/M01-B07-M084.md) | 4222–4256（4222–4227；4228–4256）；596–600 | Identity状态枚举/ObserveControlAsync/ObserveSeekAsync/OnEnded/OnFailed；六对映射/未命中/重复Play对应NeedsEvidence |
| [M085](../../reviews/m01-av/M01-B07-M085.md) | 4267–4290（4267–4269；4270–4290）；288–289 | VideoOwner FinishPlayback/Pump、Identity OnEnded/Notify/OnFailed；ended事实/目标Play通知/EOF/回调错误NeedsEvidence |
| [M086](../../reviews/m01-av/M01-B07-M086.md) | 4303–4325（4303–4308；4309–4325）；548–552 | Identity Notify77–88、OnEnded613–623/OnFailed624–637；shutdown/owner准入/送达及HRESULT与void/Failure对应NeedsEvidence |
| [M087](../../reviews/m01-av/M01-B07-M087.md) | 4341–4364（4341–4345；4346–4364）；554–557 | Identity PublishMetadata233–241/TryCommitOpen243–253/ObserveControlAsync638–662、VideoOwner CaptureMetadata294–303；七步刷新/首失败停止/重复Play及部分提交错误NeedsEvidence |
M01 Reviewed484→487→489/known515，B07 Reviewed82→85→87/known113，已知未审均26；本页Reviewed6/known17、未审11，008页10/10不变。本批仅五方法各新增Reviewed一次，known不增、支持不重计，Confirmed/NotImplemented新增0。M088–M098仍NotReviewed/NotReviewed、候选Unknown。
- [ ] 验收/错误gate、支持/CandidateOnly及全部父门未勾，闭包Unknown；非Equivalent/Passed/Confirmed/NotImplemented。MethodInventoryIncomplete / SupportClosureUnknown；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。
下一仅精确签名清单：M01-F080-M088 `HRESULT CWmpStateEngine::SignalSelf(void)`；cpp签名4375–4379、完整体4380–4405，h559–562。仅取既有目录，不读其体、不新增Reviewed。唯一串行；x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 历史有效登记：M082
M01-F080-M082 `HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void)`：cpp4129–4148（签名4129–4133；完整体4134–4148），h364–367已核读；[独立shortreport](../../reviews/m01-av/M01-B07-M082.md)已写入并全文回读，[checklist 009](../../checklists/m01-av/methods-b07-009.md)真实Reviewed[x]已写后读。
直接候选IndependentMediaIdentity.cs BeginSeek761–817、ObserveSeekAsync663–695，以及IndependentVideoPlaybackOwner.cs SeekAsync197–219/Pump221–293局部。原必要支持BeginSeekToArc3923–4038、Push4474–4492不新增计数。先安装续接再启动seek（含同步完成）与scrub标志/异步帧完成、HRESULT/部分提交/Task错误对应NeedsEvidence；owner M01/B07/I017，精确一对一mapping Unknown。
SourceLocated；source-review/candidate-review=Reviewed/Reviewed仅限报告有限静态范围，mapping/finding=NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented。M083–M098仍NotReviewed/NotReviewed、候选Unknown；支持和CandidateOnly闭包Unknown。
M01 Reviewed484/known515，B07 Reviewed82/known113，已知未审均31；本页Reviewed1/known17、未审16，008页10/10不变。仅M082 Reviewed+1，known不增、支持不重计，Confirmed/NotImplemented新增0。
- [ ] 验收/错误gate、支持及全部父门未勾；MethodInventoryIncomplete / SupportClosureUnknown。全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复；x86/x64/托管NotRun。
下一仅清单：M083 `HRESULT CWmpStateEngine::ContinueSeekToAndScrubArc(void)`，cpp4159–4210（签名4159–4163、体4164–4210），h374–377；未审其体。唯一串行，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 历史目录展开（不覆盖当前登记）
E005-05及尾部E009–E011；按cpp顺序登记17完整定义M082–M098，分四个自然区块，止于EOF4650，不截定义。当时仅目录，不做行为审查。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F080=`wmpstateengine.cpp`、F081=`WmpStateEngine.h`归B07；F082=`WmpStateEngine.inl`归B08。
source=SourceLocated；source-review/candidate-review=NotReviewed/NotReviewed；candidate精确入口/签名/位置Unknown；mapping/finding=NeedsEvidence；x86/x64/托管NotRun。

| methodId（M01-F080-） | 完整定义签名（static见注） | cpp签名行 | body含花括号 | h声明 |
|---|---|---|---|---|
| M082 | HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void) | 4129–4133 | 4134–4148 | 364–367 |
| M083 | HRESULT CWmpStateEngine::ContinueSeekToAndScrubArc(void) | 4159–4163 | 4164–4210 | 374–377 |
| M084 | Optional<ActionState::Enum> CWmpStateEngine::MapWmpStateEngine(__in WMPPlayState playerState) | 4222–4227 | 4228–4256 | 596–600；static |
| M085 | HRESULT CWmpStateEngine::MediaFinished() | 4267–4269 | 4270–4290 | 288–289 |
| M086 | HRESULT CWmpStateEngine::RaiseEvent(__in AVEvent event, __in HRESULT failureHr) | 4303–4308 | 4309–4325 | 548–552 |
| M087 | void CWmpStateEngine::PlayerReachedActionStatePlay(void) | 4341–4345 | 4346–4364 | 554–557 |
| M088 | HRESULT CWmpStateEngine::SignalSelf(void) | 4375–4379 | 4380–4405 | 559–562 |

## 嵌套节点（独立分类，不并入主类方法框）

| methodId（M01-F080-） | 完整定义签名 | cpp签名行 | body含花括号 | h声明 |
|---|---|---|---|---|
| M089 | HRESULT CWmpStateEngine::SubArcMethodStack::SubArcMethodItem::Create(SubArcMethod method, SubArcMethodItem **ppItem) | 4416–4422 | 4423–4434 | 750–755；static |

## 嵌套栈（独立分类）

| methodId（M01-F080-） | 完整定义签名 | cpp签名行 | body含花括号 | h声明 |
|---|---|---|---|---|
| M090 | CWmpStateEngine::SubArcMethodStack::SubArcMethodStack(UINT uiID) | 4436–4439；初始化列表4439–4440 | 4441–4443 | 763–765 |
| M091 | CWmpStateEngine::SubArcMethodStack::~SubArcMethodStack(void) | 4445–4448 | 4449–4453 | 767–769 |
| M092 | void CWmpStateEngine::SubArcMethodStack::SetStateEngine(CWmpStateEngine *pCWmpStateEngine) | 4455–4459 | 4460–4463 | 771–774 |
| M093 | HRESULT CWmpStateEngine::SubArcMethodStack::Push(SubArcMethod method) | 4474–4478 | 4479–4492 | 776–779 |
| M094 | HRESULT CWmpStateEngine::SubArcMethodStack::PopAndCall(void) | 4503–4507 | 4508–4525 | 781–784 |
| M095 | HRESULT CWmpStateEngine::SubArcMethodStack::Clear(void) | 4536–4540 | 4541–4551 | 786–789 |
| M096 | bool CWmpStateEngine::SubArcMethodStack::IsEmpty(void) const | 4562–4566 | 4567–4569 | 791–794 |

## 尾部回返主类

| methodId（M01-F080-） | 完整定义签名 | cpp签名行 | body含花括号 | h声明 |
|---|---|---|---|---|
| M097 | HRESULT CWmpStateEngine::SetSafeForScripting(__in IWMPPlayer *pIWMPMedia) | 4580–4584 | 4585–4619 | 564–567 |
| M098 | HRESULT CWmpStateEngine::RaisePrerolledIfNecessary(void) | 4621–4625 | 4626–4648 | 569–572 |

声明按owner+限定类型+方法名/参数类型/const去重；M084/M089定义保留/*static*/，头为static；M086仅头有failureHr=S_OK，不拆重载；M093头参数next、定义method，类型一致；M096保留const；构造初始化列表不是额外方法。
本轮连续分段读取cpp:4118–4650；主类7、节点1、栈7、尾部主类2，共17。结合001–008的81项，cpp显式类外方法目录已连续覆盖M001–M098至EOF（主类90、嵌套8）；这不是全配置/宏展开或全部可执行体闭包完成。E006–E008头声明区域只作已登记定义交叉引用，不再加数。
尾部自由函数：4118–4650未见独立自由函数定义，不增加方法；全cpp自由函数/局部类型/闭包独立排除仍待E012逐段对账，数量Unknown。M084内cpp:4229–4242为局部匿名struct及静态映射数组（字段WMPPlayState wmpState、ActionState::Enum ourState），无显式成员方法，不计known；隐式生成支持Unknown，不能写全局零。
EOF后仍需枚举：E012 cpp:1–4650与h:1–817全签名/局部类型/自由函数复核；h嵌套741–795已显式列8定义但隐式/模板/继承支持未知；h:259–266复制/赋值仅声明；h:588–594 WMPPlayState版IsStatePartOfSet仅声明、定义闭包Unknown。F082:1–98四inline（ActionState版IsStatePartOfSet、EvrStateToIsEvrClockRunning、SecondsToTicks、AddItem）归B08，h:67–71,574–594,602–606,816只交叉引用，B07不重复。
S001宏/模板/COM/分配/ABI：h:24–25,49,52,746与cpp:27–28，List/ListNodeT、基类及隐式构造/析构闭包待证；S002 h:27–39,811–813、cpp:23,25,1329–1331及TRACEF/IFC/RRETURN等宏、WPP/生成/配置/实例支持仍Unknown，不填0。本段未见显式#if变体不代表配置闭包完成。
候选仅queue-b三个粗文件入口IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs；未审/未广查，精确mapping及CandidateOnly反向闭包NeedsEvidence，不判NotImplemented。
本页known+17 / Reviewed+0 / NotReviewed17；B07 known81→98 / Reviewed0 / NotReviewed98；M01 known483→500 / Reviewed402不变（known未审98）。完整B07/M01及全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。Confirmed新增0、NotImplemented新增0。
唯一下一E012-01：先核对cpp:1–519与h:44–99,234–266，对照001的M001–M012，逐段核对自由函数/局部类型/声明遗漏及宏入口；重复定义不加数，最多20完整定义；其余cpp:520–4650及h余段仍待分片结构闭包对账。S001/S002/X001/C001仍未关闭，不进入行为审查。
[同号checklist](../../checklists/m01-av/methods-b07-009.md) · [queue](../../plans/m01-av/b07-expansion-queue.md) · [types](types-b07.md) · [index](../../reviews/m01-av/index.md)。所有方法/父框未勾；全部13模块二阶段全审且另获授权前Stage3GlobalLocked。无行为审查、委派、终端脚本运行、构建测试、源码修改或artifacts整理。
