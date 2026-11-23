# M01 B07 方法检查框 009：M082至EOF

## 当前有效登记：M096–M098三方法（下方旧计数/续接均为历史）
[三个独立shortreport段](../../reviews/m01-av/M01-B07-M096-M098.md)已全文写后读，随后登记下方三个真实Reviewed[x]。完整原体及直接候选、必要栈/回返调度/状态/错误局部均已核读；SourceLocated，source-review/candidate-review=Reviewed/Reviewed限报告范围，精确mapping Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。
M01 Reviewed497→500/known515；B07 Reviewed95→98/known113；009页17/17静态Reviewed。已知未审15，全部是010页宏；宏仍NotReviewed/NotReviewed。known不增，支持不重计，Confirmed/NotImplemented新增0。
- [ ] 三方法验收/错误gate、支持/CandidateOnly及全部父门；完整分母/闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。009页静态审完不等于B07验收完成。
下一仅签名清单：[010页15宏](../../inventory/m01-av/methods-b07-010.md)，首项M01-F081-M001 `__allocator inline __bcount(cb) void * __cdecl CWmpStateEngine::operator new(size_t cb)`；只清单不审宏。全13模块二阶段结束且另获授权前Stage3GlobalLocked。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 当前有效登记：第一小批M093–M095（覆盖下方历史）
[三个独立报告段](../../reviews/m01-av/M01-B07-M093-M095.md)已全文写后读，之后才写入下方三个真实Reviewed[x]。完整原体/头声明与直接候选栈/队列回返、节点生命周期、失败和重入局部已核读。M01 Reviewed497/known515，B07 Reviewed95/known113；009页14/17；已知未审18。M096–M098及15宏未审；known不增、支持不重计、Confirmed/NotImplemented新增0。
SourceLocated；source-review/candidate-review=Reviewed/Reviewed限报告范围，精确mapping Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。
- [ ] 验收/错误gate、支持及全部父门未勾；MethodInventoryIncomplete / SupportClosureUnknown；全13模块二阶段结束且另获授权前Stage3GlobalLocked。x86/x64/托管NotRun，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 当前有效登记：M088–M092五方法（覆盖下方全部历史状态与计数）
[五独立报告段](../../reviews/m01-av/M01-B07-M088-M092.md)已实际写入并全文回读后，才添加下方五个真实Reviewed[x]。原完整体/头声明及直接候选排队、引用、续接与失败必要局部均已静态核读。SourceLocated；source-review/candidate-review=Reviewed/Reviewed仅限报告范围；精确mapping Unknown，mapping/finding=NeedsEvidence，owner M01/B07/I017。
M01 Reviewed494/known515，B07 Reviewed92/known113，已知未审均21；009页11/17、未审6，008页10/10不变。仅五方法各新增Reviewed一次，known不增、支持不重计，Confirmed/NotImplemented新增0。M093–M098仍NotReviewed/NotReviewed。
- [ ] 五方法验收/错误gate、支持/CandidateOnly及全部父门未勾；MethodInventoryIncomplete / SupportClosureUnknown。未知不等价、不推缺实现；全13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。
下一仅目录M093 `HRESULT CWmpStateEngine::SubArcMethodStack::Push(SubArcMethod method)`，cpp4474–4492/h776–779，本次仅支持阅读不计审。唯一串行；x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 历史有效登记：M083–M087本批闭环
[完整签名/body/头声明及本批登记真源](../../inventory/m01-av/methods-b07-009.md)。M083–M085既有报告已全文回读；M086、M087两份新报告各已全文回读后才写下方真实Reviewed[x]并回读。source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed仅限各报告静态范围，mapping/finding=NeedsEvidence，精确mapping Unknown；M088–M098仍NotReviewed/NotReviewed、候选Unknown。
M01 Reviewed489/known515，B07 Reviewed87/known113，已知未审均26；本页Reviewed6/known17、未审11，008页10/10不变。本批五方法各新增Reviewed一次；known不增、支持不重计，Confirmed/NotImplemented新增0。
- [ ] M082–M087验收/错误gate仍NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented；支持/CandidateOnly闭包Unknown及全部父门未勾，MethodInventoryIncomplete / SupportClosureUnknown。
下一仅精确签名清单：M01-F080-M088 `HRESULT CWmpStateEngine::SignalSelf(void)`，cpp签名4375–4379、完整体4380–4405，h559–562；未读其体。全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复；x86/x64/托管NotRun。下方旧计数、入口与“全部未勾/仅目录/未审候选”结语为历史，不覆盖本节及真实Reviewed子框。

## 主类连续段 cpp:4129–4405
- [ ] M01-F080-M082 HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void)
  - [x] Reviewed：[独立shortreport](../../reviews/m01-av/M01-B07-M082.md)已全文回读；cpp4129–4148/h364–367与直接候选seek/scrub局部已核读；续接安装/同步完成、部分提交与异步错误对应NeedsEvidence，验收未勾。
- [ ] M01-F080-M083 HRESULT CWmpStateEngine::ContinueSeekToAndScrubArc(void)
  - [x] Reviewed：[独立shortreport](../../reviews/m01-av/M01-B07-M083.md)已全文回读；五态Pause/HasVideo/等待与候选seek/scrub局部静态核读，mapping/finding NeedsEvidence，验收未勾。
- [ ] M01-F080-M084 static Optional<ActionState::Enum> CWmpStateEngine::MapWmpStateEngine(__in WMPPlayState playerState)
  - [x] Reviewed：[独立shortreport](../../reviews/m01-av/M01-B07-M084.md)已全文回读；六对映射/未命中及候选状态提交局部静态核读，mapping/finding NeedsEvidence，验收未勾。
- [ ] M01-F080-M085 HRESULT CWmpStateEngine::MediaFinished()
  - [x] Reviewed：[独立shortreport](../../reviews/m01-av/M01-B07-M085.md)已全文回读；ended事实/目标Play通知及候选EOF/回调局部静态核读，mapping/finding NeedsEvidence，验收未勾。
- [ ] M01-F080-M086 HRESULT CWmpStateEngine::RaiseEvent(__in AVEvent event, __in HRESULT failureHr)
  - [x] Reviewed：[独立shortreport](../../reviews/m01-av/M01-B07-M086.md)已写入并全文回读；cpp4303–4325/h548–552与Notify77–88完整体及必要调用局部核读；关闭丢弃/送达及HRESULT与void/Failure对应NeedsEvidence，验收未勾。
- [ ] M01-F080-M087 void CWmpStateEngine::PlayerReachedActionStatePlay(void)
  - [x] Reviewed：[独立shortreport](../../reviews/m01-av/M01-B07-M087.md)已写入并全文回读；cpp4341–4364/h554–557、调用端及候选元数据/控制局部核读；七步刷新/首失败停止与候选提交时机、void/异常对应NeedsEvidence，验收未勾。
- [ ] M01-F080-M088 HRESULT CWmpStateEngine::SignalSelf(void)
  - [x] Reviewed：[五段报告/M088](../../reviews/m01-av/M01-B07-M088-M092.md#m088--signalself)已全文回读；cpp4375–4405/h559–562、原排队引用及候选Enqueue/Run关闭错误局部核读。shutdown/去重/引用/Task对应NeedsEvidence，验收未勾。

## 嵌套节点 cpp:4416–4434
- [ ] M01-F080-M089 static HRESULT CWmpStateEngine::SubArcMethodStack::SubArcMethodItem::Create(SubArcMethod method, SubArcMethodItem **ppItem)
  - [x] Reviewed：[五段报告M089](../../reviews/m01-av/M01-B07-M088-M092.md)已全文回读；cpp4416–4434/h750–755，节点分配/失败及候选命令封装核读；分配/部分提交/次序对应NeedsEvidence，验收未勾。

## 嵌套栈 cpp:4436–4569
- [ ] M01-F080-M090 CWmpStateEngine::SubArcMethodStack::SubArcMethodStack(UINT uiID)
  - [x] Reviewed：[五段报告M090](../../reviews/m01-av/M01-B07-M088-M092.md)已全文回读；cpp4436–4443含初始化列表/h763–765及候选初始化/构造核读；空栈/绑定/线程启动失败对应NeedsEvidence，验收未勾。
- [ ] M01-F080-M091 CWmpStateEngine::SubArcMethodStack::~SubArcMethodStack(void)
  - [x] Reviewed：[五段报告M091](../../reviews/m01-av/M01-B07-M088-M092.md)已全文回读；cpp4445–4453/h767–769及候选关闭/排空取消/引用局部核读；丢弃续接/清理/错误对应NeedsEvidence，验收未勾。
- [ ] M01-F080-M092 void CWmpStateEngine::SubArcMethodStack::SetStateEngine(CWmpStateEngine *pCWmpStateEngine)
  - [x] Reviewed：[五段报告M092](../../reviews/m01-av/M01-B07-M088-M092.md)已全文回读；cpp4455–4463/h771–774及绑定/栈推进、候选实例委托与引用局部核读；非计数owner/失败消耗对应NeedsEvidence，验收未勾。
- [ ] M01-F080-M093 HRESULT CWmpStateEngine::SubArcMethodStack::Push(SubArcMethod method)
  - [x] Reviewed：[独立报告段M093](../../reviews/m01-av/M01-B07-M093-M095.md)已全文写后读；完整原体4474–4492/h776–779与候选Enqueue/Run及节点/重压栈局部已核读，次序、分配与部分提交NeedsEvidence。
- [ ] M01-F080-M094 HRESULT CWmpStateEngine::SubArcMethodStack::PopAndCall(void)
  - [x] Reviewed：[独立报告段M094](../../reviews/m01-av/M01-B07-M093-M095.md)已全文写后读；完整原体4503–4525/h781–784与候选Enqueue/Run/Close已核读，先删除后调用、重入及失败消耗对应NeedsEvidence。
- [ ] M01-F080-M095 HRESULT CWmpStateEngine::SubArcMethodStack::Clear(void)
  - [x] Reviewed：[独立报告段M095](../../reviews/m01-av/M01-B07-M093-M095.md)已全文写后读；完整原体4536–4551/h786–789与候选关闭/排空/清理已核读，丢弃、取消、生命周期及错误对应NeedsEvidence。
- [ ] M01-F080-M096 bool CWmpStateEngine::SubArcMethodStack::IsEmpty(void) const
  - [x] Reviewed：[独立报告段M096](../../reviews/m01-av/M01-B07-M096-M098.md#m096--isempty)已全文写后读；cpp4562–4569/h791–794完整原体及直接候选Count/TryTake/等待、回返调度局部已读；空闲准入、异步在途及失败/关闭对应NeedsEvidence，验收未勾。

## 尾部回返 cpp:4580–4648；EOF4650
- [ ] M01-F080-M097 HRESULT CWmpStateEngine::SetSafeForScripting(__in IWMPPlayer *pIWMPMedia)
  - [x] Reviewed：[独立报告段M097](../../reviews/m01-av/M01-B07-M096-M098.md#m097--setsafeforscripting)已全文写后读；cpp4580–4619/h564–567完整原体、条件调用与候选OpenAsync/Create完整体已读；安全选项/来源信任策略及失败释放对应NeedsEvidence，验收未勾。
- [ ] M01-F080-M098 HRESULT CWmpStateEngine::RaisePrerolledIfNecessary(void)
  - [x] Reviewed：[独立报告段M098](../../reviews/m01-av/M01-B07-M096-M098.md#m098--raiseprerolledifnecessary)已全文写后读；cpp4621–4648/h569–572完整原体、重置/调度及候选PrerollAsync/ObserveOpenAsync与Pump错误局部已读；刷新/通知提交、重复重发及失败重试对应NeedsEvidence，验收未勾。

## 支持与父门
- [ ] E012 cpp:1–4650/h:1–817结构闭包复核；尾段未见自由函数不等于全cpp自由函数/局部类型/闭包零。cpp:4229–4242局部匿名struct/映射数组单列非方法，隐式支持Unknown。
- [ ] S001 宏/COM/分配/模板/基类/ABI与隐式成员闭包Unknown；h嵌套741–795八显式定义已列，不等于支持已审。
- [ ] S002 配置/WPP/生成/实例Unknown；h:259–266复制/赋值及588–594 WMPPlayState重载仅声明，定义闭包Unknown，不加known。
- [ ] X001 F082归B08；四inline IsStatePartOfSet(ActionState)、EvrStateToIsEvrClockRunning、SecondsToTicks、AddItem仅交叉引用，声明去重不重复计数。
- [ ] C001 三个粗候选入口及CandidateOnly反向闭包NeedsEvidence；未审候选。
- [ ] B07全组展开/审查/验收与M01父门，均未完成；完整分母Unknown，MethodInventoryIncomplete / PendingExpansion，非Ready。

本页known+17 / Reviewed+0；B07 known98 / Reviewed0 / NotReviewed98；M01 known500 / Reviewed402不变。cpp显式类外方法目录001–009已连续覆盖98项至EOF，但全部可执行体/配置支持闭包未完成，不声称行为审完。Confirmed新增0、NotImplemented新增0；x86/x64/托管NotRun。
唯一下一E012-01：cpp:1–519，h:44–99,234–266，对照001 M001–M012作结构/声明去重复核；余cpp:520–4650及h余段待分片对账，最多20完整定义，不进入审查。
全部13模块二阶段全审且另获授权前Stage3GlobalLocked；本页所有框未勾。无委派、终端脚本运行、构建测试、源码修改或artifacts整理。
