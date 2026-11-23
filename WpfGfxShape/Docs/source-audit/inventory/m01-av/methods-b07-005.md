# M01 B07 方法目录 005：private首片（第四片交付）

## 当前M047唯一有效登记

[M047独立报告](../../reviews/m01-av/M01-B07-M047.md)已全文回读，按下表真实签名及[同号checklist](../../checklists/m01-av/methods-b07-005.md)实际勾选M047局部Reviewed。source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed；mapping/finding=NeedsEvidence，关联[I017](../../issues/m01-av/M01-AV-I017.md)。候选有限核读范围仅以报告为准，不新增源码审查或精确等价断言。

基线M01 448/known515、B07 46/known113仅Reviewed+1：**M01 Reviewed449/known515、B07 Reviewed47/known113，已知未审66；005页10/10**。known不增，支持不重计，Confirmed/NotImplemented新增0；所有验收/支持/父门未勾，完整分母及支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块二阶段完成且另获授权。仅四文档状态登记，无委派、终端脚本、运行、源码修改或修复；下方旧状态/计数均历史，不覆盖本节。

## 前序M045/M046有效交付（历史）

[M045 HandleStateChange](../../reviews/m01-av/M01-B07-M045.md)、[M046 DoPreemptiveTransitions](../../reviews/m01-av/M01-B07-M046.md)两个独立有限报告已实际创建且分别全文回读，然后勾对应Reviewed框。source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed；mapping/finding=NeedsEvidence，I017；非Equivalent/Passed/Confirmed/NotImplemented。

原完整体/头声明实读：M045 cpp:1870–1965/h:301–304；M046 cpp:1978–2035/h:306–309。候选C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`：完整`private int BeginOpen(string? path)`152–219、`private async Task ObserveOpenAsync(IndependentVideoPlaybackOwner owner, string path)`255–373、`private void OnFailed(IndependentVideoPlaybackOwner owner, int failure)`624–637、`private async Task ObserveControlAsync(IndependentVideoPlaybackOwner owner, Task command, IndependentMediaState state)`638–662、`private int BeginClose(bool terminal = false)`819–863。V=同目录IndependentVideoPlaybackOwner.cs：完整构造81–88、`private Task Enqueue(Action action)`90–106、`internal Task OpenAsync(string path)`108–128、`internal Task CloseAsync()`305–319、`private async Task WaitForExitAsync()`321–325、`private void Run()`327–387。V:79、221–242仅seek Epoch支持局部，不宣称完整Pump审查。

原栈续接/OCX及URL抢占与候选State直接提交、owner/源控制代次/关闭准入及分离错误通路仅有限对照；精确映射和验收待证，不推断缺实现，不扩审全状态机。支持不重计；基线446/515、B07 44/113仅+2至**M01 Reviewed448/known515、B07 Reviewed46/known113、已知未审67；005页9/10**。M038–M046 Reviewed，M047未审。Confirmed/NotImplemented新增0；所有验收/支持/父门未勾，完整分母/支持闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。x86/x64/托管NotRun，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。无委派、终端脚本、运行或源码修改。下方旧计数/状态均历史，不覆盖本节。

## 前序串行核验状态（历史）

监督者转交，非用户确认。M043/M044既有完整独立报告及所列源码证据均已重新核实、补记且全文回读；保留既有Reviewed不重复新增methodId。当前M038–M044 Reviewed/Reviewed，005页7/10；M01 446/known515、B07 44/known113，已知未审69。M045–M047未审。监督444/42基线恢复两项有效登记，不叠加旧445/446。下方均历史快照，不作为当前计数。mapping/finding=NeedsEvidence，I017；全部验收/父门未勾，Stage3GlobalLocked。


## 本次监督范围有效登记：仅M042

以监督确认443/known515、B07 41/known113为基线，本次仅M01-F080-M042 +1：**M01 Reviewed444/known515、已知未审71；B07 Reviewed42/known113、已知未审71；005页本次监督范围5/10**。known不增，支持不重计。下方M043/M044及445/446等为先前残留登记，本次未核验、不纳入本次计数，不据此扩大交付，也不删除其历史证据。

M042 `HRESULT CWmpStateEngine::DiscardOcx(void)`：cpp:1659–1677、h:273–276本次实读；直接RemoveOcx cpp:1689–1804仅支持上下文，不新增方法。候选完整BeginClose C:819–863、CompleteCloseAsync C:892–896、CloseAsync/WaitForExitAsync/Run V:305–387本次实读。[M042报告](../../reviews/m01-av/M01-B07-M042.md)已实际重写且分段全文回读，source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence；[I017](../../issues/m01-av/M01-AV-I017.md)。关闭准入、错误观察、异步完成及事件/资源寿命待证，所有验收及支持/B07/M01/全局父门未勾。Confirmed新增0、NotImplemented新增0，非Equivalent/Passed。

完整分母及支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown；x86/x64/托管NotRun，Stage3GlobalLocked至全部13模块二阶段结束且另获授权。下一仅待另派M043，本次不扩审、不运行、不修改源码。

## 前序残留局部审查登记（不覆盖本次监督范围）

M044：[报告](../../reviews/m01-av/M01-B07-M044.md)已写且全文回读；完整cpp:1816–1854、h:296–299；候选V构造81–88、Enqueue90–106、OpenAsync108–128已读，精确版本门映射Unknown，准入/错误对应NeedsEvidence。source-review/candidate-review=Reviewed/Reviewed；本页7/10，B07 44/113，M01 446/515。下方逐方法计数为历史快照。

本轮逐方法交付进度：M042、M043已重新写报告并全文回读；本页Reviewed6/known10，B07 Reviewed43/known113，M01 Reviewed445/known515。以下443/41及下一M042文字为前批历史，不能覆盖本登记。

M043：[独立报告](../../reviews/m01-av/M01-B07-M043.md)，完整cpp:1689–1804、h:278–281；候选BeginClose C:819–863、CompleteCloseAsync C:892–896、Release/FreeIdentityAsync/FreeIdentity C:921–948，V:305–387及MediaEventProxy.Invalidate/Enqueue/Dispose E:16–19、46–71、83–108。source-review/candidate-review=Reviewed/Reviewed；清理顺序、事件在途、错误观察NeedsEvidence；支持不重计。

M042：完整定义cpp:1659–1677及候选BeginClose C:819–863、CompleteCloseAsync C:892–896、CloseAsync/WaitForExitAsync/Run V:305–387已核读；[独立报告](../../reviews/m01-av/M01-B07-M042.md)已写且全文回读后登记source-review/candidate-review=Reviewed/Reviewed。关闭准入、错误传播及事件/资源完成边界NeedsEvidence；I017，非等价或缺实现结论。

[四方法短报告M038–M040](../../reviews/m01-av/M01-B07-M037-M040.md)与[复杂M041独页](../../reviews/m01-av/M01-B07-M041.md)已实际创建且全文回读。M038–M041 source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence，关联I017；x86/x64/托管NotRun。原完整签名/体范围/头声明见下表，不重复计数。

候选C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`；V=同目录IndependentVideoPlaybackOwner.cs。M038：完整`private unsafe IndependentMediaIdentity()` C:132–137、`internal static unsafe IndependentMediaIdentity Create()` C:139–145及`internal IndependentVideoPlaybackOwner()` V:81–88，identity登记与后续owner线程启动分层，参数/所有权/默认值对应NeedsEvidence。M039：完整`private static unsafe uint Release(nint self)` C:921–933、`private async Task FreeIdentityAsync()` C:935–946、`private unsafe void FreeIdentity()` C:948，及`internal Task CloseAsync()` V:305–319、`private async Task WaitForExitAsync()` V:321–325，最终引用异步清理不直接等同原GC析构；两次ReleaseInterface state thread保留源码事实，宏语义待证。M040/M041：上述identity/owner构造、完整`private Task Enqueue(Action action)` V:90–106、`internal Task OpenAsync(string path)` V:108–128及`private void Run()` V:327–387，仅证明排队、reader准备、局部失败/关闭边界；原Init排队与InitializeOcx装配/发布不强配为同一入口。前序必要证据来源明确为监督者转交前序审查核读记录，本轮仅报告所列定向复核，非全系统闭包。

本页Reviewed4/known10、未审6；本批M037–M041仅Reviewed+5：M01 438→443/known515、已知未审72；B07 36→41/known113、未审72；known不增。Confirmed新增0、NotImplemented新增0；非Equivalent/Passed。所有验收gate及支持/父门未勾；完整分母、宏/继承/ABI/配置/生成/隐式成员及CandidateOnly双向闭包Unknown/NeedsEvidence，MethodInventoryIncomplete / SupportClosureUnknown，Stage3GlobalLocked。

下一M042仅签名仅读清单：`HRESULT CWmpStateEngine::DiscardOcx(void)`，cpp签名1659–1663（既有定义登记1659–1677）、h:273–276；NotReviewed/NotReviewed，candidate精确映射Unknown，不读行为、不勾、不增known。M043–M047同样未审。以下为历史签名展开，不覆盖当前状态/计数。

## E005-01历史签名展开

E005-01仅签名展开；从private标记cpp:1293及M038构造开始，按实际定义顺序登记10个完整定义M038–M047，止于2125；不深审，不跨入action-state arc凑数。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F080=`wmpstateengine.cpp`，F081=`WmpStateEngine.h`；F082 inline归B08，不重复计数。
逐项source=SourceLocated；source-review/candidate-review=NotReviewed/NotReviewed；candidate精确入口/签名/位置Unknown；mapping/finding=NeedsEvidence；x86/x64/托管NotRun。

| methodId | 完整定义签名 | F080完整定义范围（签名范围） | F081声明 |
|---|---|---|---|
| M01-F080-M038 | CWmpStateEngine::CWmpStateEngine(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __in SharedState *pSharedState) | 1295–1338（1295–1300；1300起初始化列表） | 241–245 |
| M01-F080-M039 | CWmpStateEngine::~CWmpStateEngine() | 1340–1371（1340–1343，含/*virtual*/） | 247–249，virtual |
| M01-F080-M040 | HRESULT CWmpStateEngine::Init(void) | 1386–1437（1386–1390） | 251–254 |
| M01-F080-M041 | HRESULT CWmpStateEngine::InitializeOcx(void) | 1451–1645（1451–1455） | 268–271 |
| M01-F080-M042 | HRESULT CWmpStateEngine::DiscardOcx(void) | 1659–1677（1659–1663） | 273–276 |
| M01-F080-M043 | HRESULT CWmpStateEngine::RemoveOcx(void) | 1689–1804（1689–1693） | 278–281 |
| M01-F080-M044 | HRESULT CWmpStateEngine::CheckPlayerVersion(__in IWMPPlayer *pIWmpPlayer) | 1816–1854（1816–1820） | 296–299 |
| M01-F080-M045 | void CWmpStateEngine::HandleStateChange(void) | 1870–1965（1870–1874） | 301–304 |
| M01-F080-M046 | HRESULT CWmpStateEngine::DoPreemptiveTransitions(void) | 1978–2035（1978–1982） | 306–309 |
| M01-F080-M047 | HRESULT CWmpStateEngine::BeginNewTransition(void) | 2049–2125（2049–2053） | 311–314；source-review/candidate-review=Reviewed/Reviewed（仅报告有限范围）；mapping/finding=NeedsEvidence；[M047报告](../../reviews/m01-av/M01-B07-M047.md)；[I017](../../issues/m01-av/M01-AV-I017.md) |

头声明与定义按owner F080 + 类型 + 方法名/参数类型/限定唯一键合并；保留SAL、void及析构virtual声明差异；本页无static方法、const方法限定或默认参数。F081声明顺序不替代cpp实际顺序。
ErrorInTransition的private声明h:283–286不新增计数，既有目录去重；MediaFinished h:288–289及SetPauseTimeOnPresenter h:291–294仅交叉定位，未在本页实际定义段出现，不凭声明登记新定义。
支持待证：构造初始化列表的#if DBG cpp:1329–1331仅配置差异，不拆为额外方法；TRACE/IFC/THR/释放等宏、继承/ABI/WPP/生成及全配置闭包Unknown。复制/赋值h:259–266为DeclarationOnly / Unknown，不计known。
嵌套节点cpp:4416–4434、嵌套栈4436–4569、尾部主类回返4580–4648仍按E009–E011待展开；自由函数/局部类型/闭包全集Unknown，不宣称零。
候选仅queue-b粗入口：`WpfGfxShape/Code/WpfGfxShape/Core/Av/`下IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs；未审候选，精确映射及CandidateOnly反向闭包NeedsEvidence；缺证不是NotImplemented。

本页known+10 / Reviewed+0 / NotReviewed10；B07 known37→47 / Reviewed0 / NotReviewed47；M01 known439→449，Reviewed402不增。完整B07、M01及未枚举全局分母Unknown；MethodInventoryIncomplete / PendingExpansion，非Ready。Confirmed新增0、NotImplemented新增0。
唯一下一E005-02 / M01-F080-M048：HRESULT CWmpStateEngine::BeginActionStateArc(void)，cpp签名2138–2142，函数体起2143，完整结束行待下一页核实；h:339–342。2126–2137为间隔/引导注释；不把待证定义计入known。下一页按实际顺序10–20个完整定义，单页最多20。
[同号checklist](../../checklists/m01-av/methods-b07-005.md)；[展开队列](../../plans/m01-av/b07-expansion-queue.md)。所有方法及父框未勾；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，不修复。无委派、终端/脚本/运行、构建测试、源码修改或artifacts整理。
