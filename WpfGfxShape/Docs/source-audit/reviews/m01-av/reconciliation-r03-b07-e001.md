# R03/B07 E001：F080 cpp 46–518 有限既有文档定义对账

[唯一动态账](index.md) · [阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [队列B](../../plans/m01-av/queue-b.md) · [B07展开队列 E001](../../plans/m01-av/b07-expansion-queue.md#已交付目录)

## 物理归属与核对范围

队列B的B07行与[物理库存](../../inventory/m01-av/files-002.md#L44-L45)确认 `core/av/wmpstateengine.cpp` 为 M01-F080，`core/av/WmpStateEngine.h` 为 M01-F081。本片的唯一物理定义 owner 是 F080/B07；F081 仅核下列配对声明，不计定义，不扩展其宏或其他定义。F082 归 B08；报告引用其 `SecondsToTicks` 仅为支持，不重复计键。只读既有文档，以下原版与候选行域均转记报告，不是本次源码取证。

[方法库存 001](../../inventory/m01-av/methods-b07-001.md) · [真实方法框 001](../../checklists/m01-av/methods-b07-001.md) · [I017 本片关联证据](../../issues/m01-av/M01-AV-I017.md#历史m001m031证据)。逐项按完整限定签名、物理 owner、定义/声明行域对账。库存未列外层显式 `#if`；M001 和 M002–M006 报告明确该有限条件边界，其余键无已登记的配置分体，不据此排除配置变体。所有十二键均为 `SourceLocated`、source/candidate `Reviewed/Reviewed`，mapping/finding `NeedsEvidence`，验收子框均未勾。

## 定义 → 库存、报告专属段与真实框

键前缀 `M01-F080-`。候选行域简写 `Identity` = `IndependentMediaIdentity.cs`，`VideoOwner` = `IndependentVideoPlaybackOwner.cs`，`AudioOwner` = `IndependentAudioPlaybackOwner.cs`。报告列的行号指报告 Markdown；cpp/h 和候选行号是报告所记证据位置。

| 键 | 完整定义签名 | F080 cpp / F081 h | 报告专属段及证据边界 | 库存 / Reviewed 框行 |
|---|---|---|---|---|
| M001 | `static HRESULT CWmpStateEngine::Create(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __in SharedState *pSharedState, __deref_out CWmpStateEngine **ppPlayerState)` | 46–80 / 54–61 | [Create](M01-B07-M001.md) 5–30：原初始化/排队、引用转移与失败出口；候选 MediaExports 1–42 → SystemMediaSource 1–59 → Identity 1–85、118–189、900–960，VideoOwner 55–116 / AudioOwner 110–162 为局部支持，不证初始化、策略或借用寿命等价。 | 9 / 5 [x] |
| M002 | `void CWmpStateEngine::SetHasAudio(__in bool hasAudio)` | 82–97 / 76–79 | [M002](M01-B07-M002-M006.md#m002--sethasaudio) 7–13：原 graph bool 到共享状态；Identity 233–253、1145–1178 的元数据提交/查询及槽17，只见局部缓存与错误门。 | 10 / 7 [x] |
| M003 | `void CWmpStateEngine::SetHasVideo(__in bool hasVideo)` | 99–114 / 81–84 | [M003](M01-B07-M002-M006.md#m003--sethasvideo) 15–21：原 graph bool 到共享状态；Identity 233–253、1095–1110、1051–1053 记录尺寸推导与状态门，不证发布时机或保留规则。 | 11 / 9 [x] |
| M004 | `HRESULT CWmpStateEngine::UpdatePosition(void)` | 126–199 / 172–175 | [M004](M01-B07-M002-M006.md#m004--updateposition) 23–29：原两级 seek、ended 与共享快照；Identity 1022–1043、VideoOwner 45–78、AudioOwner 20–61 仅局部查询和时钟，不证顺序或失败保留。 | 12 / 11 [x] |
| M005 | `HRESULT CWmpStateEngine::UpdateDownloadProgress(void)` | 210–254 / 187–190 | [M005](M01-B07-M002-M006.md#m005--updatedownloadprogress) 31–37：原 URL 门、下载百分比和失败不发布；Identity 1111–1126、1128–1133 与 1237 仅本地状态的 0/1 查询。 | 13 / 13 [x] |
| M006 | `HRESULT CWmpStateEngine::UpdateBufferingProgress(void)` | 265–309 / 192–195 | [M006](M01-B07-M002-M006.md#m006--updatebufferingprogress) 39–45：原独立缓冲进度；候选同 M005 共享槽14/15，非 1135–1143 的 byte Buffering；不证两个进度合同相同。 | 14 / 15 [x] |
| M007 | `HRESULT CWmpStateEngine::UpdateMediaLength(void)` | 321–355 / 538–541 | [M007](M01-B07-M007-M011.md#m007--updatemedialength) 13–17：原刷新 duration 后才发布；Identity 1198–1217、1059–1076 是状态化 Length/QueryLength，不证失败保留与清零对应。 | 15 / 17 [x] |
| M008 | `void CWmpStateEngine::SetMediaLength(__in double length)` | 367–390 / 543–546（声明参数名 `mediaLength`） | [M008](M01-B07-M007-M011.md#m008--setmedialength) 19–23：原 double 秒缓存及整数 tick 发布；Identity Length/QueryLength 与 VideoOwner 117–120 只证局部整数元数据消费，不是同名 setter。 | 16 / 19 [x] |
| M009 | `HRESULT CWmpStateEngine::UpdateNaturalHeight(void)` | 404–426 / 177–180 | [M009](M01-B07-M007-M011.md#m009--updatenaturalheight) 25–29：presenter 高度快照；Identity 1180 → 1183–1196（false）、1051–1053，槽18；不证动态高度和零值对应。 | 17 / 21 [x] |
| M010 | `HRESULT CWmpStateEngine::UpdateNaturalWidth(void)` | 440–462 / 182–185 | [M010](M01-B07-M007-M011.md#m010--updatenaturalwidth) 31–35：presenter 宽度快照；Identity 1182 → 1183–1196（true），槽19；VideoOwner 117–118 不证更新链或宽高原子性。 | 18 / 23 [x] |
| M011 | `void CWmpStateEngine::SetIsBuffering(__in bool isBuffering)` | 473–489 / 508–511 | [M011](M01-B07-M007-M011.md#m011--setisbuffering) 37–41：原可写 true/false；Identity 1136–1143、1128–1133 的零输出/LocalStatus 和错误仅为局部查询证据，槽12。 | 19 / 25 [x] |
| M012 | `void CWmpStateEngine::SetCanPause(__in bool canPause)` | 500–518 / 503–506 | [M012](M01-B07-M012-M016.md#m012--setcanpause) 7–9：原显式 bool 双缓存；Identity 1079–1091、1051–1053、槽13:1236 与 VideoOwner 113–127 仅证局部状态/能力位读取，不证能力更新或关闭保留。 | 20 / 27 [x] |

D 为库存 001 定义键，R 为四报告的 1+5+5+1 个专属段，C 为真实 Reviewed 框的十二键。逐定义核报告/框，并逐报告段和逐勾选反查唯一完整签名及 F080 owner：D=R=C={M01-F080-M001–M012}，各12且无重复。D−R=∅、R−D=∅、D−C=∅、C−D=∅、R−C=∅、C−R=∅，仅限 E001 已读文档集合。第四份报告 M013–M016 段、其他报告引用的片外定义/依赖均不计；共享候选入口不合并原键。

## 证据差异、去重与待证门

- F081 十二项配对仅声明，M008 参数名不同不另立键；本片不调查其他仅声明/纯虚/支持或 F081 宏实例。基类/COM、分配及释放宏、诊断/WPP、SDK ABI/PCH、生成与实际编译/链接配置、继承/隐式成员、自由函数/局部闭包仍 Unknown / NeedsEvidence，不填零。
- 物理库存 F080/F081 的 `NE/P/待建` 是较粗的旧登记，不否定上述方法库存/报告/框；展开队列的旧 `NotReviewed` 摘要以及库存/框/报告、I017 的旧计数与旧续接不作为当前调度。本账仅记录差异，不回写历史材料。
- 原→候选仍缺跨层证据：Create 的初始化/排队成功边界、借用寿命/失败清理及策略；graph/Opened 发布、seek/时序与 URL/进度/错误保留；时长/舍入、动态尺寸、buffering、CanPause 能力/关闭行为。I017:279–298 相关验收项保持 NeedsEvidence；局部 `NotImplemented` 返回常量不等同缺实现判定。
- 候选→原仍缺精确 owner/状态/ABI 入口的反查及 CandidateOnly 全量闭包；共享槽、查询门控与候选附加行为未作全量归属。后续验收需逐合同补生产方→发布/消费方和候选入口→原合同两向证据，另查实际配置；本片不补证、不改变 finding。Confirmed0、NotImplemented0。

## 交付、计数与下一步

本片 12/12 个既有键对账完成，新增 known0 / Reviewed0；M01 局部 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。独立片 +1：已交付组仍 16/51，余 35 组含 B07（其中 E001 已对账）；有限账键 255+12=267，其中 255 为既有 16 组、12 为 B07 E001。只勾 E001 有限子门，不勾 B07 整组、R03、M01 或全13模块阶段二父门，不宣称 85 物理文件已覆盖。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked、严格对照合同不变。不读改源码、不运行或构建测试、不用终端/脚本、不委派、不处理 artifacts。

唯一下一待单独领取：R03/B07 **E002**，F080 cpp 520–1150、M01-F080-M013–M032，仍只做有限既有文档定义对账，精确续接见阶段二计划；本次未执行，不自动开放 F080 其他片、F081 定义/宏、B08 或 Balance/Rate。
