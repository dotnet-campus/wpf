# R03/B04：UpdateState 十六显式定义有限既有文档对账

[唯一动态索引](index.md) · [阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [队列](../../plans/m01-av/queue-b.md)

## 范围、输入与证据边界

“Balance 优先”是错误，阶段二优先，修复属于阶段三；Stage3GlobalLocked保持。遵循Docs入口、workflow/review-rules.md及checklists/rules.md。本次仅既有文档对账，不读源码补证、不重审方法、不修复、不委派。

完整读取inventory/m01-av/methods-b04.md（25行）、methods-b04-002.md（25行）、types-b04.md（16行），checklists/m01-av/methods-b04.md（37行）；下表十报告全文分别29、35、25、33、53、35、46、36、40、47行。通过报告链接完整读取[问题I015](../../issues/m01-av/M01-AV-I015.md)45行及其回连的既有报告/库存/框，不递归扩审源码。适用规则、current两入口、index当前段、阶段二计划相关门及B03短账96行已读；截断输出分段补齐。

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。下列16键物理owner均M01-F067 / S+UpdateState.cpp，F068 / S+UpdateState.h为配对声明/支持。定义位置、候选行为仅转录既有报告，不代表本次读取源码。各键均SourceLocated / Reviewed / RelatedCandidate，mapping/finding NeedsEvidence。条件统一default：types及报告记无本地#if，不等于实际配置或宏生成闭包已证。

## 逐键正向核对与反查

methodId前缀M01-F067-；完整签名保留static、STDMETHODIMP、__override及注解。库存页1为M001–M008，页2为M009–M016；真实框行6–21逐项[x]。每个报告段有独立源/候选证据及待证结论，不以十文件数替代十六方法。

| 键 | 完整签名 | cpp / h | 专属报告段、证据边界与待证 | 库存 / 真实框 |
|---|---|---|---|---|
| M001 | `static HRESULT UpdateState::Create(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine, __in UpdateState **ppUpdateState)` | 9–37 / 23–29 | [M001](M01-B04-M001.md):3–29；成功输出/失败交接，Identity132–150及StateThread9–85仅相关工厂，引用/部分初始化未闭包 | 页1 Reviewed / 6 [x] |
| M002 | `void UpdateState::OpenHelper(__in LPCWSTR pwszURL)` | 46–80 / 31–34 | [M002](M01-B04-M002.md):3–35；URL目标与二次复制失败，候选BeginOpen152–219/Open950–956，NULL/空串/发布责任未证 | 页1 Reviewed / 7 [x] |
| M003 | `void UpdateState::SetRateHelper(__in double dRate)` | 89–108 / 36–39 | [M003](M01-B04-M003.md):3–25；零速率保留目标，Rate978–982/BeginPlay491–557，检查/提交/恢复责任未证 | 页1 Reviewed / 8 [x] |
| M004 | `void UpdateState::SetTargetActionState(__in ActionState::Enum targetActionState)` | 110–121 / 41–44 | [M004–M005](M01-B04-M004-M005.md):5–15；Optional动作覆盖，Stop971–976/BeginSeek761–817仅Stop调用边，任意枚举适配未证 | 页1 Reviewed / 9 [x] |
| M005 | `void UpdateState::SetTargetVolume(__in long targetVolume)` | 123–134 / 46–49 | 同报告:17–27；long百分制目标，Volume983–1007，double单位量化/检查/失败可见值未证 | 页1 Reviewed / 10 [x] |
| M006 | `void UpdateState::SetTargetBalance(__in long targetBalance)` | 136–147 / 51–54 | [M006–M009](M01-B04-M006-M009.md):5–15；long目标，Balance985–1007，负值量化/提交/异步失败未证，不转修复 | 页1 Reviewed / 11 [x] |
| M007 | `void UpdateState::SetTargetSeekTo(__in double targetSeekTo)` | 149–160 / 56–59 | 同报告:17–27；秒目标，Seek965–970/BeginSeek761–817及观察器663–759，单位/舍入/代次发布未证 | 页1 Reviewed / 12 [x] |
| M008 | `void UpdateState::SetTargetIsScrubbingEnabled(__in bool isScrubbingEnabled)` | 162–173 / 61–64 | 同报告:29–37；Optional bool，Scrub1008–1021及seek消费，byte归一/状态拒绝/消费时点未证 | 页1 Reviewed / 13 [x] |
| M009 | `void UpdateState::UpdateTransients(void)` | 175–186 / 66–69 | 同报告:39–49；bool合并请求，无自身票号/等待；Position1022–1043/Progress1111–1133仅相关查询，直接调用闭包未证 | 页2 Reviewed / 14 [x] |
| M010 | `void UpdateState::Close(void)` | 188–216 / 71–74 | [M010](M01-B04-M010.md):3–35；Close前后目标边界，BeginClose819–863/CompleteClose892–896，缓存/重入/清理完成未证 | 页2 Reviewed / 15 [x] |
| M011 | `HRESULT UpdateState::UpdateTransientsSync(__in DWORD timeOutInMilliseconds, __out bool *pDidTimeOut)` | 218–289 / 76–80 | [M011](M01-B04-M011.md):3–46；票号相等仍true、限时等待/独立错误通道；Position/Progress及owner位置仅相关，非全调用严格时限 | 页2 Reviewed / 16 [x] |
| M012 | `STDMETHODIMP UpdateState::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | 296–304 / 86–89 | [M012](M01-B04-M012.md):3–36；派生拒绝hook与基类公开QI分层；候选Query898–949/表1219–1247是公开身份，ABI/引用责任未证 | 页2 Reviewed / 17 [x] |
| M013 | `__override void UpdateState::Run(void)` | 311–452 / 94–98 | [M013](M01-B04-M013.md):3–40；锁内快照/锁外顺序消费、票号事件与失败尾部；候选命令/代次/Task及Enqueue91–108不证精确批次适配 | 页2 Reviewed / 18 [x] |
| M014 | `HRESULT UpdateState::Init(void)` | 454–480 / 110–113 | [M014–M016](M01-B04-M014-M016.md):5–15；锁和事件初始化，候选字段19–54/创建132–145，构造中失败不被登记catch覆盖，回收映射未证 | 页2 Reviewed / 19 [x] |
| M015 | `UpdateState::UpdateState(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine)` | 482–503 / 101–104 | 同报告:17–27；初值/接口保持，候选11–39/132–145/915–933，Optional默认/对象职责/发布未证 | 页2 Reviewed / 20 [x] |
| M016 | `UpdateState::~UpdateState(void)` | 505–525 / 106–108 | 同报告:29–41；接口/句柄/URL局部释放，候选819–863/892–896/921–948，消费者静止/重入/最终所有权未证 | 页2 Reviewed / 21 [x] |

反查十报告专属段为1+1+1+2+4+1+1+1+1+3=16，各段回连同一owner/签名/default键及定义；真实框6–21逐项回连两页库存和专属报告。报告批号没有冒充methodId，必要支持片段不另计Reviewed。

## 声明、宏、模板与外部支持去重

- F068十六配对声明均回连F067；STDMETHOD(HrFindInterface)与STDMETHODIMP为同一显式方法，不增键。types记无另行仅声明普通方法、显式inline、自由函数、lambda、嵌套/显式模板定义；不伪造隐式特殊成员。
- DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(UpdateState))可能生成可执行成员，集合/展开位置NeedsEvidence，不假定零、不自动增known；M012已读支持片段不等于生成全集完成。
- MtExtern/Mt、precomp.hpp、UpdateState.tmh/WPP、SDK ABI及IFC/IFCOOM/TRACE/EXPECT/RRETURN/RIP/IGNORE_HR为支持，实际配置/传递生成闭包Unknown。
- 八个Optional目标的默认构造/赋值不转移模板owner：仍F047 / playerstate.inl（B02）；F046声明支持。调用实例不是新增模板定义，条件构造实际适用仍待证。
- CStateThreadItem、CMILCOMBase、锁、引用工具、WmpPlayer/engine/线程及候选identity/owner等只作报告中有界支持；不扩大本组16，不将候选新增体挤入原分母。物理库存本次未重核，不认证全文件覆盖。

## D/R/C六向差集（仅已读文档集合）

D=两页库存F067-M001–M016；R=十报告十六专属段归一键；C=十六真实Reviewed[x]键。归一依据owner+完整签名+所记default条件。

- D−R=∅；R−D=∅。
- D−C=∅；C−D=∅。
- R−C=∅；C−R=∅。
- 未见重复键、无owner报告或悬空[x]，仅限这16既有显式键。F068声明、F047模板及宏生成未知集合不进入D/R/C；空差集不证明源码无遗漏。
- 原→候选、候选→原完整差集Pending / NeedsEvidence；CandidateOnly全集Unknown，不能填0。

## 质量差异、I015与缺证

| 项 | 已读事实 | 处置及下一最小证据 |
|---|---|---|
| Q01 | types:16初始377/393、16未审；两页库存现行393/393与历史10/16、11/16等并存；报告含各时点旧下一 | 只认动态index的M01局部1026/1026，历史摘要不调度；不重写原审查记录 |
| Q02 | I015:3现行owner M001–M016、16/16；:39“其他15方法继续各自排查”、:41下一M011仍NotReviewed为旧尾文 | 依据现行段/16专属报告回连，不删除已审键；标题“工厂”不限制现行16键关联；问题仍NeedsEvidence、验收待证 |
| Q03 | M010/M014–M016记CompleteCloseAsync892–896，M013及I015历史段记891–896；字段支持M00119–55与M01419–54、M01511–39边界不同 | 仅登记行域/上下文口径差异，不读源码裁决版本或完整体边界；不当签名或owner差集 |
| E01 | 输入有效性、复制/分配失败、部分Init回收、接口/URL/句柄与Optional初始化尚未闭包 | NeedsEvidence；需直接交接、引用/heap宏及实例/配置证据，不由局部无清理判泄漏 |
| E02 | action/rate/volume/balance/seek/scrub的单位量化、校验、覆盖、提交与异步失败可见值未配对 | NeedsEvidence；需逐producer/consumer和失败发布责任，不转Balance优先或阶段三修复 |
| E03 | bool刷新、票号相等、Reset/Set竞态、合并批次、超时缓存及错误独立通道未完成跨层配对 | NeedsEvidence；需具体等待/发布/调用适配，未声称静态穷尽，查询返回不等于刷新完成 |
| E04 | Run快照/Close后意图、失败截断、代次/TCS/Task完成、身份引用/重入/消费者静止未闭包 | Pending / NeedsEvidence；需实际调用与所有权/线程边及双向候选台账，Closed不等于资源已销毁 |
| E05 | 宏生成集合、传递配置/WPP、ABI、实例化/可达性、完整物理与CandidateOnly闭包Unknown | Pending / Unknown；支持、完整B04/R03/M01及全13模块父门不勾 |

I015全文已核，全部16键关联可追溯；保持NeedsEvidence、验收待证、Confirmed0、NotImplemented0。未新增或关闭问题，不认证Equivalent/Passed。

## 交付门与运行

- [x] R03/B04十六库存键↔十报告十六专属段↔十六真实Reviewed[x]有限文档账交付；写后全文分段回读。
- [ ] B04完整支持/生成/实际配置/实例/候选双向覆盖及I015验收：Pending / Unknown / NeedsEvidence。
- [ ] R03完整批、M01与全13模块第二阶段父门：未满足；Stage3GlobalLocked保持。

B04仍16/16。本次新增known0/Reviewed0，M01局部Reviewed1026/known1026不变；完整分母Unknown / MethodInventoryIncomplete。累计十四组246键（230+16），51组余37组未核；85物理文件不宣称全覆盖。

| x86 managed | x64 managed | x86 native | x64 native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

源码读取/修改、重审、修复、构建/测试/发布/运行、终端/shell/脚本、沙箱、委派均0。不整理/清理/盘点artifacts、不改输出配置。

## 下一唯一有限任务

R03/B05既有文档声明/支持对账：F083 WmpStateEngineProxy.cpp（既有分类为precomp/MtDefine支持，宏生成不能判零）、F084 WmpStateEngineProxy.h（七成员与两自由函数模板声明及包含支持），跨引用F085/B06 M001–M009九显式模板定义。九键唯一owner仍F085/B06；B05只是声明闭包入口，不新增或重复计known/Reviewed，不提前完成B06物理验收。

精确输入（相对source-audit）：inventory/m01-av/methods-b05.md、methods-b05-002.md、types-b05.md；checklists/m01-av/methods-b05.md；plans/m01-av/queue-b.md；reviews/m01-av/M01-B05-M001.md、M01-B05-M002.md、M01-B06-M003-M005.md、M01-B06-M006-M009.md；经报告链接完整读取I016关联文档。仅已核库存/类型/框入口和上述报告文件名，四报告正文/九专属证据段/I016尚未核，不借B04结论预勾。

交付reviews/m01-av/reconciliation-r03-b05.md：逐声明/支持与F085九键完整模板签名/条件/owner核对，四报告九专属段与九真实框反查，列D/R/C六向差集、B05/B06共享定义及宏/模板/实例去重、缺证和父门；全文回读并最小同步index/阶段二计划/current。只勾B05有限子门，不勾完整父门或B06门，不增known/Reviewed，四格NotRun，继续阶段二，不转修复。
