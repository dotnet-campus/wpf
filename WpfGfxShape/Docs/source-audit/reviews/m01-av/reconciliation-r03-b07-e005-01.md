# R03/B07 E005-01：F080 第五片有限既有文档定义对账

## 所属与逐键核对

仅 [B07](../../plans/m01-av/queue-b.md) / [E005-01](../../plans/m01-av/b07-expansion-queue.md) 的 F080 `wmpstateengine.cpp` cpp:1295–2125，private 标记 cpp:1293 不计键。[物理库存](../../inventory/m01-av/files-002.md#L44-L45) 中 F080/B07 为下列 `CWmpStateEngine` 定义唯一 owner；F081 `WmpStateEngine.h` 的配对声明只作支持，不增键；不核 F081 定义/宏或 B08。

D=[库存005](../../inventory/m01-av/methods-b07-005.md#L54) 的唯一定义行及该页有效状态；R=既有报告专属段；C=[复选页005](../../checklists/m01-av/methods-b07-005.md#L23) 的真实 Reviewed[x]，不是验收框。键均带 `M01-F080-` 前缀。

| 键 / 完整定义签名 | F080 定义（签名）／F081 配对声明 | D / R / C |
|---|---|---|
| M038 `CWmpStateEngine::CWmpStateEngine(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __in SharedState *pSharedState)` | cpp:1295–1338（1295–1300，1300 起初始化列表）／h:241–245 | 56 / [M038](M01-B07-M037-M040.md#m038--构造) 16–21 / 23 |
| M039 `CWmpStateEngine::~CWmpStateEngine()` | cpp:1340–1371（1340–1343，含 `/*virtual*/`）／h:247–249 `virtual` | 57 / [M039](M01-B07-M037-M040.md#m039--析构) 23–28 / 25 |
| M040 `HRESULT CWmpStateEngine::Init(void)` | cpp:1386–1437（1386–1390）／h:251–254 | 58 / [M040](M01-B07-M037-M040.md#m040--init) 30–35 / 27 |
| M041 `HRESULT CWmpStateEngine::InitializeOcx(void)` | cpp:1451–1645（1451–1455）／h:268–271 | 59 / [M041](M01-B07-M041.md) / 29 |
| M042 `HRESULT CWmpStateEngine::DiscardOcx(void)` | cpp:1659–1677（1659–1663）／h:273–276 | 60 / [M042](M01-B07-M042.md) / 31 |
| M043 `HRESULT CWmpStateEngine::RemoveOcx(void)` | cpp:1689–1804（1689–1693）／h:278–281 | 61 / [M043](M01-B07-M043.md) / 33 |
| M044 `HRESULT CWmpStateEngine::CheckPlayerVersion(__in IWMPPlayer *pIWmpPlayer)` | cpp:1816–1854（1816–1820）／h:296–299 | 62 / [M044](M01-B07-M044.md) / 35 |
| M045 `void CWmpStateEngine::HandleStateChange(void)` | cpp:1870–1965（1870–1874）／h:301–304 | 63 / [M045](M01-B07-M045.md) / 37 |
| M046 `HRESULT CWmpStateEngine::DoPreemptiveTransitions(void)` | cpp:1978–2035（1978–1982）／h:306–309 | 64 / [M046](M01-B07-M046.md) / 39 |
| M047 `HRESULT CWmpStateEngine::BeginNewTransition(void)` | cpp:2049–2125（2049–2053）／h:311–314 | 65 / [M047](M01-B07-M047.md) / 41 |

反查八份报告的十个专属段及十个真实勾框均回到同一库存签名、定义范围与 owner。D=R=C={M038–M047}，D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限本片已读文档。共享报告 M037 属 E004；M042 中的 RemoveOcx 支持段不替代 M043 专属报告；其他调用及候选锚点不计。十键为 SourceLocated / Reviewed / Reviewed，限各报告证据窗口。保留 SAL、`void` 和析构声明差异；无 static、const 方法限定或参数默认值。构造初始化列表中的 `#if DBG` cpp:1329–1331 不是第二定义，实际配置待证。

## 局部证据与双向缺口

只转记报告既有范围。C=IndependentMediaIdentity.cs，V=IndependentVideoPlaybackOwner.cs，E=MediaEventProxy.cs；以下为报告给出的定位，未读这些源码。[I017 本片关联](../../issues/m01-av/M01-AV-I017.md#L207)及复选页十个配对验收框仍待证、未勾。

| 键 | 报告所列原行为及候选范围 | 原→候选待证 | 候选→原待证 |
|---|---|---|---|
| M038 | 借用 SharedState、持有 MediaInstance、保存策略；C:132–145 登记 identity，V:81–88 构造线程 owner | 原参数、所有权、默认值和策略如何传递 | 登记失败回收及线程启动分别回连原构造或后续初始化 |
| M039 | 原析构有两次 state thread 释放调用；C:921–948 最终引用和异步释放，V:305–325 关闭与等候退出 | 宏清空、GC 非阻塞与全局线程寿命；不判双释放 | registry 移除、异步清理和 Join 的完成合同回连原析构/关闭职责 |
| M040 | 原建立线程、dummy、事件后 SignalSelf；C:139–145、V:81–88/108–128 分别是登记、线程与 reader 准备 | 默认音量、事件、失败通知、STA/MTA 与排队/ready 边界 | 候选各成功阶段与原 Init、后续 OCX 装配责任的分界 |
| M041 | 原先写 pending，装配 client site 与 Advise 后发布；C:132–145/921–948、V:81–128/305–387 仅登记、打开和关闭局部 | WMP 错误归一、策略、连接点回退、安全/呈现及 pending 恢复 | reader 异步 ready、关闭竞态、回调持有及清理回连原发布/解除订阅责任 |
| M042 | 原直接调用 RemoveOcx；C:819–863/892–896、V:305–387 为逻辑关闭和异步清理 | 状态线程与 target/pending 准入、HRESULT 和回调寿命 | 重复/terminal 关闭、完成绑定、异常/取消的原观察点 |
| M043 | 原先断 presenter/handler、保留 target、再 stop/Unadvise，字面 S_OK；C:819–863/892–896/921–948、V:305–387、E:16–19/46–71/83–108 | 通知、cookie、在途事件及错误忽略与候选释放次序 | 事件代理在途完成、Task 错误聚合与最终引用回连原清理责任 |
| M044 | 原版本主号小于 10 拒绝；V:81–128 仅平台及 reader 准入 | 原 BSTR 合同及版本失败码如何映射；精确入口 Unknown | 平台/能力门及 Task 异常回连原版本/工厂责任，不判缺实现 |
| M045 | 原抢占后处理 preroll/栈续接；C:152–219/255–373/624–662、V:90–106/327–387，V:79/221–242 仅 seek Epoch 局部 | 重复通知、栈与 preroll、ErrorInTransition 的外部对应 | owner/源与控制代次、提交和错误过滤、命令/Pump 错误回连原责任；Epoch 不混算 |
| M046 | 原 OCX 创建/拆除先于 URL 抢占；C:152–219/819–863、V:81–128/305–387；错误观察复用 M045 局部 | OCX 优先级、URL 比较及同步错误边界 | Ordinal path、替代 owner、关闭门、旧 owner 错误与异步完成回连原调度责任 |
| M047 | 原按 volume/balance/seek/action/rate 选单一 arc；C:491–557/624–695/761–817/983–1007、V:90–106/173–219/327–387 为控制、队列与完成局部 | 同时更新、Play/非 Play 顺序及宏错误语义如何映射 | pending/deferred、队列动作与独立完成观察回连原优先级和返回合同 |

仅声明：复制/赋值 h:259–266 为 DeclarationOnly / Unknown；ErrorInTransition h:283–286 与既有目录去重，MediaFinished h:288–289 与 SetPauseTimeOnPresenter h:291–294 仅交叉定位，不从声明增/减定义。物理库存 `NE/P/待建`、005 展开表 NotReviewed 及各前序累计是历史/登记差异，不能覆盖本片有效 Reviewed 记录；不修订其历史。宏/生成、实际配置/SDK/PCH/继承/ABI 与支持闭包 Unknown，双向全量映射和 CandidateOnly Pending / NeedsEvidence，不能填零。最小补证限直接准入/状态提交、错误观察、事件及释放责任，须另获授权；当前不补证。I017 保持 NeedsEvidence；Confirmed、NotImplemented 均新增 0，非 Equivalent 或 Passed。

## 交付与唯一续接

独立片 +1、组 +0、known +0 / Reviewed +0。B07 E001–E005-01 五片 47 键（12+20+3+2+10）；16/51 组原有 255 键，累计 302 键；余 35 组含 B07，不宣称 85 物理文件均已核。M01 局部 Reviewed1026/known1026 不变；完整分母 Unknown / MethodInventoryIncomplete。仅同步 E005-01 有限子门；方法验收、B07 整组、R03、M01 及全 13 模块阶段二父门不勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked，严格合同不变。未读改源码、未执行终端/脚本、未委派、未构建、未测试、未处理 artifacts。

唯一下一待监督者单独分派：**R03/B07 E005-02，F080 cpp:2138–2819、M01-F080-M048–M058**，仅做[计划](../../plans/m01-av/stage2-reconciliation.md)与[展开队列](../../plans/m01-av/b07-expansion-queue.md)限定的既有文档定义对账。当前计划只开放单片，后续片不自动开放；本次不领取 E005-02，不进行有限组汇总，不触及 F081 定义/宏、B08 或 Balance/Rate。
