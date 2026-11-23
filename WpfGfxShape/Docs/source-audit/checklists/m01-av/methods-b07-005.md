# M01 B07 方法复选框第五页（逐方法交付）

## 当前M047有效登记（覆盖下方历史）

[M047独立报告](../../reviews/m01-av/M01-B07-M047.md)已全文回读，并按本页真实签名登记M01-F080-M047局部source-review/candidate-review=Reviewed/Reviewed；仅本项Reviewed+1。M01 Reviewed449/known515、B07 Reviewed47/known113，已知未审66；本页10/10。mapping/finding=NeedsEvidence，关联[I017](../../issues/m01-av/M01-AV-I017.md)；非Equivalent/Passed/Confirmed/NotImplemented，known不增，支持不重计。验收、支持及B07/M01/全局父门全部未勾，完整分母/闭包Unknown；Stage3GlobalLocked至全部13模块二阶段完成且另获授权。x86/x64/托管NotRun；仅文档登记，无新源码读取、委派、终端脚本、运行或修复。

## 前序M045/M046有效交付（历史）

[M045独立报告](../../reviews/m01-av/M01-B07-M045.md)及[M046独立报告](../../reviews/m01-av/M01-B07-M046.md)已实际写入并各自分段全文回读，之后勾选下列两项局部Reviewed。原完整体cpp:1870–1965、1978–2035及h:301–309实读；候选C BeginOpen:152–219、ObserveOpenAsync:255–373、OnFailed:624–637、ObserveControlAsync:638–662、BeginClose:819–863；V构造/队列/Open:81–128、关闭/Run:305–387完整实读，Epoch/Pump:79、221–242仅支持局部。

本次唯一增量+2：M01 Reviewed448/known515、B07 Reviewed46/known113，已知未审67；本页9/10。M038–M046 Reviewed/Reviewed；M047未审，不自动扩审。mapping/finding=NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented；known不增，支持不重计。验收/支持及B07/M01/全局父门全部不勾；完整分母/闭包Unknown，Stage3GlobalLocked至13模块二阶段全部结束且另获授权。x86/x64/托管NotRun；无委派、终端脚本、运行或源码修改。下方旧累计/未审措辞仅历史。

## 前序唯一有效登记（历史）

监督者转交非用户确认。M043/M044完整报告及源码证据已逐项核实，补记后全文回读，保留原有两框不重复新增；M038–M044 Reviewed/Reviewed，本页7/10，M01 446/known515、B07 44/known113，未审69。M045–M047未审。以下旧的仅M042范围及445/446过程数不覆盖本节。所有验收/父门未勾；NeedsEvidence，Stage3GlobalLocked。


当前监督范围仅M042：本次实际重写[M042报告](../../reviews/m01-av/M01-B07-M042.md)并分段全文回读后，确认下列M042局部Reviewed勾选；本页本次监督范围5/10，B07 Reviewed42/known113，M01 Reviewed444/known515，已知未审均71。基线443及41，本次+1，known不增。下方M043/M044框及445/446等是未纳入本次核验的前序残留，不据此扩大本次交付；本次不撤销其历史记录。全部验收及父门保持未勾；I017保留NeedsEvidence。M042实际核读/候选边界以本次报告和inventory顶部为准，以下旧的M042未审措辞均为历史，不覆盖本登记。下一仅待另派M043，不自动扩审。

与[inventory 005](../../inventory/m01-av/methods-b07-005.md)同10个唯一methodId；F080=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp`，F081同目录WmpStateEngine.h；F082归B08，声明去重。
全部source=SourceLocated；M038–M041 source-review/candidate-review=Reviewed/Reviewed仅限已写且全文回读的[四方法短报告](../../reviews/m01-av/M01-B07-M037-M040.md)及[M041独页](../../reviews/m01-av/M01-B07-M041.md)；候选精确签名/位置及监督者转交前序核读来源见报告/inventory。M042本次Reviewed/Reviewed，候选有界清理入口及未证合同见独立报告；M043/M044为未纳入本次核验的残留登记，M045–M047仍NotReviewed/NotReviewed、candidate精确映射Unknown。mapping/finding=NeedsEvidence，I017；x86/x64/托管NotRun。非Equivalent/Passed/Confirmed/NotImplemented。

- [x] M01-F080-M038 `CWmpStateEngine::CWmpStateEngine(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __in SharedState *pSharedState)` — cpp:1295–1338；h:241–245；[报告M038](../../reviews/m01-av/M01-B07-M037-M040.md#m038--构造)。
  - [ ] 验收gate：参数/引用、策略传递、默认值、identity登记与后续MTA owner构造边界NeedsEvidence。
- [x] M01-F080-M039 `CWmpStateEngine::~CWmpStateEngine()` — cpp:1340–1371（/*virtual*/）；h:247–249 virtual；[报告M039](../../reviews/m01-av/M01-B07-M037-M040.md#m039--析构)。
  - [ ] 验收gate：原两处state thread释放宏、GC非阻塞与候选最终引用/异步清理/Join的寿命对应NeedsEvidence，不判双释放或无泄漏。
- [x] M01-F080-M040 `HRESULT CWmpStateEngine::Init(void)` — cpp:1386–1437；h:251–254；[报告M040](../../reviews/m01-av/M01-B07-M037-M040.md#m040--init)。
  - [ ] 验收gate：SignalSelf可排队而非ready，STA/MTA、dummy、默认音量、失败通知与候选identity/owner/OpenAsync对应NeedsEvidence。
- [x] M01-F080-M041 `HRESULT CWmpStateEngine::InitializeOcx(void)` — cpp:1451–1645；h:268–271；[独页报告](../../reviews/m01-av/M01-B07-M041.md)。
  - [ ] 验收gate：pending失败恢复、WMP错误归一、render config、安全设置、连接点回退/Advise与发布、候选异步ready及关闭引用对应NeedsEvidence。
- [x] M01-F080-M042 `HRESULT CWmpStateEngine::DiscardOcx(void)` — cpp:1659–1677；h:273–276；[独立报告](../../reviews/m01-av/M01-B07-M042.md)本次已实际重写且全文回读后确认勾选；source-review/candidate-review=Reviewed/Reviewed，仅有限静态交付，关联[I017](../../issues/m01-av/M01-AV-I017.md)。
  - [ ] 验收gate：关闭准入、清理错误与异步完成/事件寿命对应NeedsEvidence。
- [x] M01-F080-M043 `HRESULT CWmpStateEngine::RemoveOcx(void)` — cpp:1689–1804；h:278–281；[报告](../../reviews/m01-av/M01-B07-M043.md)重新写后全文回读，Reviewed/Reviewed。本页6/10，B07 43/113，M01 445/515。
  - [ ] 验收gate：清理顺序、引用/事件在途及错误观察NeedsEvidence。
- [x] M01-F080-M044 `HRESULT CWmpStateEngine::CheckPlayerVersion(__in IWMPPlayer *pIWmpPlayer)` — cpp:1816–1854；h:296–299；[报告](../../reviews/m01-av/M01-B07-M044.md)写后全文回读，Reviewed/Reviewed；本页7/10，B07 44/113，M01 446/515。
  - [ ] 验收gate：版本/能力准入及错误外部合同NeedsEvidence，精确候选入口Unknown。
- [x] M01-F080-M045 `void CWmpStateEngine::HandleStateChange(void)` — cpp:1870–1965；h:301–304；[独立报告](../../reviews/m01-av/M01-B07-M045.md)全文回读后勾选，Reviewed/Reviewed。
  - [ ] 验收gate：重复状态通知、preroll/栈续接与候选直接State/owner/代次/错误准入对应NeedsEvidence。
- [x] M01-F080-M046 `HRESULT CWmpStateEngine::DoPreemptiveTransitions(void)` — cpp:1978–2035；h:306–309；[独立报告](../../reviews/m01-av/M01-B07-M046.md)全文回读后勾选，Reviewed/Reviewed。
  - [ ] 验收gate：OCX/URL抢占优先级、替代owner/关闭准入及同步/异步错误完成对应NeedsEvidence。
- [x] M01-F080-M047 `HRESULT CWmpStateEngine::BeginNewTransition(void)` — cpp:2049–2125；h:311–314；[独立报告](../../reviews/m01-av/M01-B07-M047.md)全文回读后登记，source-review/candidate-review=Reviewed/Reviewed，仅局部静态核读。
  - [ ] 验收gate：volume/balance/seek/action/rate优先级、pending/deferred意图与错误/异步完成观察对应NeedsEvidence，见[I017](../../issues/m01-av/M01-AV-I017.md)。

本页Reviewed4/known10、未审6；本批M037–M041仅Reviewed+5：M01 438→443/known515、已知未审72；B07 36→41/known113、未审72。known不增，支持不重复计数；Confirmed新增0、NotImplemented新增0。

- [ ] 复制/赋值仅声明、隐式成员/嵌套/宏/继承/ABI/配置/生成及实例支持闭包Unknown。
- [ ] 精确候选映射及CandidateOnly双向闭包NeedsEvidence，非NotImplemented。
- [ ] B07全组目录完成：known113，完整分母Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] B07第二阶段完成：本次监督范围Reviewed42/known113；所有验收及B07/M01/全局父门未满足。

[展开队列](../../plans/m01-av/b07-expansion-queue.md)为历史签名展开，不是当前行为审查续接。Stage3GlobalLocked至全部13模块第二阶段全局完成且另获修复授权。无子委派、终端脚本、运行、构建测试、源码修改或修复。
