# R03/B03：SharedState 二十八定义有限既有文档对账

[唯一动态索引](index.md) · [阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [队列](../../plans/m01-av/queue-b.md)

## 范围、输入与边界

“Balance 优先”是错误，优先完成阶段二，修复属于阶段三；Stage3GlobalLocked保持。本次只核既有文档，不读原/候选源码补证、不重新审方法、不修复、不子委派。遵循Docs入口、workflow/review-rules及checklists/rules；Reviewed与待证验收正交，仅勾有限子门。

已全文读取[库存1](../../inventory/m01-av/methods-b03.md):1–23、[库存2](../../inventory/m01-av/methods-b03-002.md):1–23、[类型/配置](../../inventory/m01-av/types-b03.md):1–14、[真实框](../../checklists/m01-av/methods-b03.md):1–35、以下十一报告全文（27/41/47/52/9/9/9/9/11/37/23行），并经报告链接全文读取[I013](../../issues/m01-av/M01-AV-I013.md):1–159。已读B02有限账、当前入口与规则，不重做B02。长输出截断处已分段补读；真实框M019/M020为分立行，不将工具截断拼接当文件缺陷。

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。28键物理owner均M01-F058 / S+SharedState.cpp；M01-F059 / S+SharedState.h为配对声明/支持。下表位置与行为仅转录既有报告，不表示本次读源码。各键库存均SourceLocated / Reviewed / RelatedCandidate，mapping及finding NeedsEvidence；真实框均[x]。条件统一default：types记两文件无本地#if，不代表实际预处理、传递配置或生成闭包已证。M001待证留自身报告；M002–M028关联I013，不倒推M001原报告已有I013链接。

## 逐键正向核对及报告反查

表内methodId前缀M01-F058-；签名均限定SharedState；cpp/h列为定义/配对声明。库存页1为M001–M014，页2为M015–M028；末列给出真实框行号。每行专属段均有独立Source/Candidate/差异待证，不以十一文件替代28方法。

| 键 | 完整签名 | cpp / h | 专属报告、证据边界及待证责任 | 库存 / 框 |
|---|---|---|---|---|
| M001 | `SharedState::SharedState(void)` | 9–23 / 16–18 | [M001](M01-B03-M001.md):5–25；标量初值、Optional两配置；候选构造132–145仅identity资源责任；发布/ID/锁寿命未证 | 页1 Reviewed / 6 [x] |
| M002 | `HRESULT SharedState::Init(void)` | 25–32 / 20–23 | [M002–M006](M01-B03-M002-M006.md):7–11；RRETURN锁Init、Locks52–94；候选_gate/构造及StateThread17–72，失败交付未配对 | 页1 Reviewed / 7 [x] |
| M003 | `UINT SharedState::GetNaturalWidth(void)` | 34–43 / 25–28 | 同报告:13–17；锁内width缓存；候选Width1182/Dimension1183–1196双尺寸/状态门，失效值未证 | 页1 Reviewed / 8 [x] |
| M004 | `void SharedState::SetNaturalWidth(__in UINT width)` | 45–54 / 30–33 | 同报告:19–23；任意UINT单字段写；owner.OpenAsync108–128/CaptureMetadata294–303，发布同步未证 | 页1 Reviewed / 9 [x] |
| M005 | `UINT SharedState::GetNaturalHeight(void)` | 56–65 / 35–38 | 同报告:25–29；锁内height缓存；Height1180/Dimension状态门，零尺寸/关闭值未证 | 页1 Reviewed / 10 [x] |
| M006 | `void SharedState::SetNaturalHeight(__in UINT height)` | 67–76 / 40–43 | 同报告:31–35；任意UINT单字段写；owner.Height checked写点与失败部分更新/发布未证 | 页1 Reviewed / 11 [x] |
| M007 | `bool SharedState::GetIsBuffering(void)` | 78–87 / 45–48 | [M007–M011](M01-B03-M007-M011.md):7–13；bool缓存；Buffering1135–1143/LocalStatus1128–1133仅查询责任候选 | 页1 Reviewed / 12 [x] |
| M008 | `void SharedState::SetIsBuffering(__in bool isBuffering)` | 89–98 / 50–53 | 同报告:15–21；bool写；Buffering非setter，事件生产/更新交付未证 | 页1 Reviewed / 13 [x] |
| M009 | `bool SharedState::GetCanPause(void)` | 100–109 / 55–58 | 同报告:23–29；缓存读；CanPause1078–1091视频/特征位门，音频能力合同未证 | 页1 Reviewed / 14 [x] |
| M010 | `void SharedState::SetCanPause(__in bool canPause)` | 111–120 / 60–63 | 同报告:31–37；bool写；候选CanPause非setter，Characteristics生产/发布未证 | 页1 Reviewed / 15 [x] |
| M011 | `bool SharedState::GetHasVideo(void)` | 122–131 / 65–68 | 同报告:39–45；缓存读；Video1095–1110、发布/清源写点，写点闭包未证 | 页1 Reviewed / 16 [x] |
| M012 | `void SharedState::SetHasVideo(__in bool hasVideo)` | 133–142 / 70–73 | [M012–M016](M01-B03-M012-M016.md):9–15；bool写；PublishMetadata233–241及清源221–231联合更新，责任未配对 | 页1 Reviewed / 17 [x] |
| M013 | `bool SharedState::GetHasAudio(void)` | 144–153 / 75–78 | 同报告:17–23；缓存读；AudioPresent1145–1178按owner/状态/元数据查询，失败输出未证 | 页1 Reviewed / 18 [x] |
| M014 | `void SharedState::SetHasAudio(__in bool hasAudio)` | 155–164 / 80–83 | 同报告:25–31；bool写；PublishMetadata/清源及ObserveAudioOpenAsync385–408局部，非全异步审查 | 页1 Reviewed / 19 [x] |
| M015 | `LONGLONG SharedState::GetLength(void)` | 166–175 / 85–88 | 同报告:33–40；有符号缓存；Length1197–1217/QueryLength1059–1076、音频优先与负值门待证 | 页2 Reviewed / 20 [x] |
| M016 | `void SharedState::SetLength(__in LONGLONG length)` | 177–186 / 90–93 | 同报告:42–48；任意LONGLONG写；CaptureMetadata/OpenAsync、音频checked转换/退役，单位/完成同步未证 | 页2 Reviewed / 21 [x] |
| M017 | `double SharedState::GetDownloadProgress(void)` | 188–197 / 95–98 | [M017](M01-B03-M017.md):3–9；double缓存；Progress1112–1127/LocalStatus1129–1134、槽14/15仅相关入口 | 页2 Reviewed / 22 [x] |
| M018 | `void SharedState::SetDownloadProgress(__in double downloadProgress)` | 199–210 / 100–103 | [M018](M01-B03-M018.md):3–9；double写且对应超时位失效；候选0/1查询不是已定位setter | 页2 Reviewed / 23 [x] |
| M019 | `double SharedState::GetBufferingProgress(void)` | 212–221 / 105–108 | [M019](M01-B03-M019.md):3–9；独立buffering缓存；共用Progress不能证明双缓存同义 | 页2 Reviewed / 24 [x] |
| M020 | `void SharedState::SetBufferingProgress(__in double bufferingProgress)` | 223–234 / 110–113 | [M020](M01-B03-M020.md):3–9；buffering写/对应超时位失效；候选写入与失败保留待证 | 页2 Reviewed / 25 [x] |
| M021 | `LONGLONG SharedState::GetPosition(void)` | 236–245 / 115–118 | [M021](M01-B03-M021.md):3–11；缓存读；Position1022–1044及音视频owner位置/缩放局部，单位/嵌套锁待证 | 页2 Reviewed / 26 [x] |
| M022 | `void SharedState::SetPosition(__in LONGLONG position)` | 247–258 / 120–123 | [M022–M026](M01-B03-M022-M026.md):5–9；普通位置写/超时失效、SecondsToTicks支持；Seek966–970/BeginSeek761–817目标不等完成 | 页2 Reviewed / 27 [x] |
| M023 | `LONGLONG SharedState::GetTimedOutPosition(void)` | 260–276 / 125–128 | 同报告:11–15；有效位选覆盖/普通位置；WmpPlayer538–568调用支持，Position未证同层超时选择 | 页2 Reviewed / 28 [x] |
| M024 | `void SharedState::SetTimedOutPosition(__in LONGLONG position)` | 278–287 / 130–133 | 同报告:17–21；Optional赋值置有效；WmpPlayer500–529、候选Seek目标预发布/失败残留待证 | 页2 Reviewed / 29 [x] |
| M025 | `double SharedState::GetTimedOutDownloadProgress(void)` | 289–305 / 135–138 | 同报告:23–27；Optional选任意double；WmpPlayer693–721、Progress1112–1126/LocalStatus1128–1133，超时责任未证 | 页2 Reviewed / 30 [x] |
| M026 | `void SharedState::SetTimedOutDownloadProgress(__in double downloadProgress)` | 307–316 / 140–143 | 同报告:29–33；Optional载荷/有效位写；Progress只读投影，写入责任未知 | 页2 Reviewed / 31 [x] |
| M027 | `double SharedState::GetTimedOutBufferingProgress(void)` | 318–334 / 145–148 | [M027–M028](M01-B03-M027-M028.md):5–11；Optional选buffering覆盖/普通值；沿M025/M020候选，不重复审计数 | 页2 Reviewed / 32 [x] |
| M028 | `void SharedState::SetTimedOutBufferingProgress(__in double bufferingProgress)` | 336–345 / 150–153 | 同报告:13–19；Optional赋值置有效，不改普通缓存；沿M024/M020支持与候选，发布/消费未证 | 页2 Reviewed / 33 [x] |

反向核对：十一报告专属段依次1+5+5+5+1+1+1+1+1+5+2=28，每段回连同一F058键/完整签名及cpp定义。真实框6–33连续28项，逐项回连库存和报告专属段；M027为getter、M028为setter，没有把报告批号当methodId。候选和支持片段不额外计审。

## 声明、外部支持与条件去重

- F059的28声明逐项回连F058上表，不计新定义；types记零inline体、零本地方法生成宏、零显式析构，仅限既有文件边界，不把未见析构判缺实现。
- SharedState类声明、字段、CCriticalSection/CGuard、RRETURN、precomp.hpp、SharedState.tmh为支持；隐式特殊成员不造手写键。物理库存登记本次未重核，状态Pending，不从方法Reviewed推物理全覆盖。
- 三个Optional成员不改变模板owner：默认构造两配置与operator=仍F047 / playerstate.inl（B02），F046仅声明支持。M024/M026/M028调用或转引赋值不再计一个模板定义；消费者实例/可达性与实际配置Unknown。
- WmpPlayer、WmpStateEngine、UpdateState、锁实现及候选identity/owner/StateThread均为既有报告的有界支持，不转移owner、不增加本组28；候选新增体不挤入原分母。

## D/R/C双向差集（仅已读文档集合）

D=两页库存F058-M001–M028；R=十一报告28专属段归一键；C=真实Reviewed[x]28键。按owner+完整签名+所记default条件归一。

- D−R=∅，R−D=∅；D−C=∅，C−D=∅；R−C=∅，C−R=∅。
- 已读文档集合未见重复键、无owner报告或悬空[x]；F059声明、F047模板及外部消费者均不进入D/R/C。
- 空差集不证明原源码无遗漏、宏/生成/实际配置穷尽或候选覆盖。原→候选、候选→原差集Pending / NeedsEvidence，CandidateOnly全量Unknown，不能填0。

## 质量差异、I013与不足

| 登记 | 可验证事实 | 处置/下一最小证据 |
|---|---|---|
| Q01 | types-b03:14仍1/28、350/377、余27；两库存及真实框末摘要为28/28、377/377；各报告有350→377时点及旧下一 | 历史摘要不作当前调度；现行M01局部只认index 1026/1026，不重写旧文档 |
| Q02 | I013:123 owner仍M01/A10，:157仅M001–M010有界范围、:159旧302/330及余28，与:3–7 B03 28/28新段并存 | 按当前段及专属报告回连B03；尾文不足不删B03键，不修问题单，I013仍NeedsEvidence、验收待证 |
| Q03 | M017–M020记Progress1112–1127/LocalStatus1129–1134；M025记1112–1126/1128–1133；M027明记行界差异；清源支持另有220–231/221–231口径 | 原样保留可验证行域差异；签名/所录体关联可追溯，但版本/完整体行界需未来独立证据，不读源码裁决 |
| E01 | m_uiID未显式初始化、锁Init失败/重复Init、发布前置/销毁同步及Optional两配置初始化仍未闭合 | NeedsEvidence；后续需具体Init调用/失败交付/发布销毁边、实例与配置，未声称静态取证穷尽 |
| E02 | 任意尺寸/bool/有符号长度缓存与候选状态/双尺寸/特征位/元数据门未完成跨层配对 | NeedsEvidence；需逐生产者/清零/查询责任、音视频优先级与关闭/失败值，不以局部结构确认缺陷 |
| E03 | 普通/超时缓存失效、覆盖写入、双进度独立性、NaN/无穷/越界、位置单位/舍入/seek目标与完成不同 | NeedsEvidence；需超时调用责任、发布/撤销与失败保留、允许输入和转换边；有一个直接100ns写点不代表所有生产者 |
| E04 | owner写点与identity锁、队列完成/元数据发布/退役、嵌套锁、身份/引用寿命及候选新增资源路径未闭包 | Pending / NeedsEvidence；原→候选及候选→原逐项边与CandidateOnly台账Unknown，不虚填遗漏0 |
| E05 | precomp传递配置、tmh/WPP生成、RRETURN/SDK/锁宏实际生效、实例可达性与物理库存未核 | Pending / Unknown；只登记待证，不以本地无#if或known相等勾支持、组或全局父门 |

I013已全文读取，仅核关联及现行待证边界，不递归重审其A10报告。保持NeedsEvidence、验收待证、Confirmed0、NotImplemented0；M001自身未决保留。未新增或关闭问题，Source/Candidate段存在不等于Equivalent/Passed。

## 交付门、运行与下一唯一任务

- [x] R03/B03二十八库存键↔十一报告28专属段↔28真实Reviewed[x]有限既有文档账交付；落盘后全文回读。
- [ ] B03完整支持/生成/实际配置/实例/候选双向覆盖与I013验收：Pending / Unknown / NeedsEvidence。
- [ ] R03完整批、M01及全13模块第二阶段父门：未满足；Stage3GlobalLocked保持。

B03仍28/28；本次新增known0/Reviewed0，M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。有限账累计十三组230键（此前十二组202+本组28），51组余38组未核；85物理文件不宣称全覆盖。

| x86 managed | x64 managed | x86 native | x64 native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

源码读取/修改、重新方法审查、修复、构建/测试/发布/运行、终端/shell/脚本、沙箱、委派均0；不整理/清理/盘点artifacts，不改输出配置。

唯一下一有限任务R03/B04既有文档对账：F067 UpdateState.cpp M001–M016共16既有显式定义，F068 UpdateState.h配对声明/支持；DECLARE_COM_BASE与DECLARE_METERHEAP_CLEAR宏生成范围NeedsEvidence，不假定零或自动增加键。Optional模板owner仍F047。仅已核queue-b、types-b04及两页库存的键/链接和报告文件名，未核报告正文、真实框或I015。

精确输入（相对source-audit）：inventory/m01-av/methods-b04.md、methods-b04-002.md、types-b04.md；checklists/m01-av/methods-b04.md；reviews/m01-av/M01-B04-M001.md、M01-B04-M002.md、M01-B04-M003.md、M01-B04-M004-M005.md、M01-B04-M006-M009.md、M01-B04-M010.md、M01-B04-M011.md、M01-B04-M012.md、M01-B04-M013.md、M01-B04-M014-M016.md；经报告链接读取I015关联入口。交付reviews/m01-av/reconciliation-r03-b04.md，逐键核完整签名/条件/owner、库存、16专属段及16真实框，列D/R/C六向差集、宏支持与声明/外部模板去重、不足；全文回读并最小同步index、阶段二计划及current。只勾有限子门，不增known/Reviewed、不勾完整父门，四格NotRun，不转Balance/Rate或阶段三修复。
