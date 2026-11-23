# R03/B07 E005-05/E009–E011：F080 第九片有限既有文档定义对账

## 所属与逐键核对

仅 [B07](../../plans/m01-av/queue-b.md#L16) / [E005-05/E009–E011](../../plans/m01-av/b07-expansion-queue.md#L17) 的 F080 `wmpstateengine.cpp` cpp:4129–4648（EOF 4650）。[物理库存](../../inventory/m01-av/files-002.md#L44-L45)与队列定位 F080 为定义唯一 owner。D=[库存009](../../inventory/m01-av/methods-b07-009.md#L55) 定义行结合各段有效登记；R=报告专属段；C=[复选页009](../../checklists/m01-av/methods-b07-009.md#L26) 的真实 Reviewed[x] 子框，不是验收框。键的前缀均为 `M01-F080-`。

| 键 / 完整定义签名 | F080 cpp 签名；完整体 ／ F081 h 声明 | D / R / C |
|---|---|---|
| M082 `HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void)` | 4129–4133；4134–4148 ／ 364–367 | 57 / [M082](M01-B07-M082.md) / 28 |
| M083 `HRESULT CWmpStateEngine::ContinueSeekToAndScrubArc(void)` | 4159–4163；4164–4210 ／ 374–377 | 58 / [M083](M01-B07-M083.md) / 30 |
| M084 `Optional<ActionState::Enum> CWmpStateEngine::MapWmpStateEngine(__in WMPPlayState playerState)` | 4222–4227；4228–4256 ／ 596–600，static | 59 / [M084](M01-B07-M084.md) / 32 |
| M085 `HRESULT CWmpStateEngine::MediaFinished()` | 4267–4269；4270–4290 ／ 288–289 | 60 / [M085](M01-B07-M085.md) / 34 |
| M086 `HRESULT CWmpStateEngine::RaiseEvent(__in AVEvent event, __in HRESULT failureHr)` | 4303–4308；4309–4325 ／ 548–552，`failureHr=S_OK` | 61 / [M086](M01-B07-M086.md) / 36 |
| M087 `void CWmpStateEngine::PlayerReachedActionStatePlay(void)` | 4341–4345；4346–4364 ／ 554–557 | 62 / [M087](M01-B07-M087.md) / 38 |
| M088 `HRESULT CWmpStateEngine::SignalSelf(void)` | 4375–4379；4380–4405 ／ 559–562 | 63 / [M088](M01-B07-M088-M092.md#m088--signalself) / 40 |
| M089 `HRESULT CWmpStateEngine::SubArcMethodStack::SubArcMethodItem::Create(SubArcMethod method, SubArcMethodItem **ppItem)` | 4416–4422；4423–4434 ／ 750–755，static | 69 / [M089](M01-B07-M088-M092.md#m089--subarcmethoditemcreate) / 44 |
| M090 `CWmpStateEngine::SubArcMethodStack::SubArcMethodStack(UINT uiID)` | 4436–4439；初始化列表4439–4440；4441–4443 ／ 763–765 | 75 / [M090](M01-B07-M088-M092.md#m090--subarcmethodstack构造) / 48 |
| M091 `CWmpStateEngine::SubArcMethodStack::~SubArcMethodStack(void)` | 4445–4448；4449–4453 ／ 767–769 | 76 / [M091](M01-B07-M088-M092.md#m091--subarcmethodstack析构) / 50 |
| M092 `void CWmpStateEngine::SubArcMethodStack::SetStateEngine(CWmpStateEngine *pCWmpStateEngine)` | 4455–4459；4460–4463 ／ 771–774 | 77 / [M092](M01-B07-M088-M092.md#m092--subarcmethodstacksetstateengine) / 52 |
| M093 `HRESULT CWmpStateEngine::SubArcMethodStack::Push(SubArcMethod method)` | 4474–4478；4479–4492 ／ 776–779，形参 `next` | 78 / [M093](M01-B07-M093-M095.md#m093--push) / 54 |
| M094 `HRESULT CWmpStateEngine::SubArcMethodStack::PopAndCall(void)` | 4503–4507；4508–4525 ／ 781–784 | 79 / [M094](M01-B07-M093-M095.md#m094--popandcall) / 56 |
| M095 `HRESULT CWmpStateEngine::SubArcMethodStack::Clear(void)` | 4536–4540；4541–4551 ／ 786–789 | 80 / [M095](M01-B07-M093-M095.md#m095--clear) / 58 |
| M096 `bool CWmpStateEngine::SubArcMethodStack::IsEmpty(void) const` | 4562–4566；4567–4569 ／ 791–794 | 81 / [M096](M01-B07-M096-M098.md#m096--isempty) / 60 |
| M097 `HRESULT CWmpStateEngine::SetSafeForScripting(__in IWMPPlayer *pIWMPMedia)` | 4580–4584；4585–4619 ／ 564–567 | 87 / [M097](M01-B07-M096-M098.md#m097--setsafeforscripting) / 64 |
| M098 `HRESULT CWmpStateEngine::RaisePrerolledIfNecessary(void)` | 4621–4625；4626–4648 ／ 569–572 | 88 / [M098](M01-B07-M096-M098.md#m098--raiseprerolledifnecessary) / 66 |

反查九份报告（六份单方法、三份分别含5/3/3个专属段）及17个真实子框：均回到同一 F080 键、限定类型、签名与定义边界。主类7、节点1、栈7、尾部主类2。D=R=C={M082–M098}；D−R、R−D、D−C、C−D、R−C、C−R 均为空，仅限本片既有文档。17键均为 SourceLocated / Reviewed / Reviewed；精确一对一映射 Unknown，mapping/finding=NeedsEvidence。所有方法验收主框保持未勾。

## 报告范围与双向缺口

仅转记既有报告。I/V/MF 分别是 `Core/Av/` 下 `IndependentMediaIdentity.cs`、`IndependentVideoPlaybackOwner.cs`、`MediaFoundationSample.cs`。适用 [I017](../../issues/m01-av/M01-AV-I017.md#L42-L89) 补证关联覆盖17键，问题与错误验收均未关闭。表中列直接候选证据窗口，必要原/候选支持详见各报告，不重计。

| 键 | 直接候选报告范围 | 原→候选待证 | 候选→原待证 |
|---|---|---|---|
| M082 | I:761–817/663–695；V:197–219/221–293局部 | 先装续接、同步完成、失败无本地回滚 | 立即受理、合并 seek、等帧、超时/EOF 与原 HRESULT 的关系 |
| M083 | I:761–817/663–695；V:197–219/221–292，位置钟和错误局部 | 五态 Pause、HasVideo、等待后 scrub、部分提交 | 意图/playing、flush 和帧完成如何对应原等待与出栈 |
| M084 | I:6/638–662/613–637/663–695 | 六对映射、未命中 Optional、buffering 与 action 分离 | 命令/代次状态提交如何对应原输入域与重复 Play |
| M085 | V:422–430/221–292；I:613–637/77–88 | ended 先提交、仅目标 Play 通知与 HRESULT | playing、EOF/scrub 错误及 Task→回调→状态时序如何对应原事实和通知 |
| M086 | I:77–88/613–637 | shutdown 丢弃、默认错误参数、HRESULT | closing/旧 owner、无 proxy、void/Failure 与送达/返回合同 |
| M087 | I:233–253/638–662；V:294–303 | actual 提交后重复 Play 七步刷新，首错停止 | 打开快照、代次、部分字段与异常如何对应刷新观察点 |
| M088 | V:90–106/305–325/327–387 | shutdown、同一工作项合并与引用持有 | 闭包准入、唤醒和 Task 结算/取消对应原排队失败与完成边界 |
| M089 | V:90–106/327–387 | 先写 out、分配失败及节点生命周期 | 闭包/集合分配、部分提交及命令顺序对应原 LIFO 节点 |
| M090 | V:9–15/81–88；90–106/327–387支持 | 空栈、未绑 owner、诊断 ID/忽略 Clear 结果 | 线程启动、等待与初始命令集合如何对应栈初始化 |
| M091 | V:305–325/327–387；I:915–918/921–933 | 清非计数 owner 后丢弃续接，不等待 | 排空取消、退出等待、清理错误与独立 identity 引用边界 |
| M092 | V:81–106/327–387；I:915–933引用局部 | 单次绑定断言、非计数接收者、失败消耗 | 委托/闭包可达性与命令完成如何对应原绑定和有效期 |
| M093 | V:9–15/90–106/327–387 | 头插 LIFO、第二次 Push 失败保留第一次 | 唤醒前后部分提交、重新排队与 Task 错误对应原续接 |
| M094 | V:90–106/305–325/327–387 | 空栈成功、删除后调用、重入及失败不恢复 | 取命令后执行、Task 异常与关闭交错如何对应同步回返 |
| M095 | V:90–106/305–325/327–387 | 逐节点丢弃不执行，显式 S_OK | 取消完成、清理聚合与线程退出如何对应原丢弃和错误观察 |
| M096 | V:9–20/90–106/327–387 | 不消费的空栈判定与新转换准入 | Count/TryTake、异步在途、关闭/失败与空闲合同 |
| M097 | V:90–106/108–128；MF:284–366 | 条件安全选项、失败退出与临时引用释放 | 来源/协议信任及 reader 错误/部分元数据如何对应原安全合同 |
| M098 | V:130–140/221–273局部/327–387；I:77–88/233–373 | 条件跳过、七步刷新、事件成功才置位及失败重试 | Task/Opened、两个通知、过期 owner 与重发时序；直接事件不冒充 Notify |

## 去重与仍待证的边界

F081 17条配对声明只作支持：M084/M089 的 cpp `/*static*/` 与头 `static` 是同键；M086 默认值只在头，M093 参数名差异不拆键，M096 保留 `const`，M090 初始化列表不另算。M084 局部匿名结构/数组 cpp:4229–4242 不是显式方法。F081 四个仅声明项（复制构造、复制赋值、WMPPlayState 版 `IsStatePartOfSet`、`SetPauseTimeOnPresenter`）不计、不判无实现。F082/B08 四个 inline 与跨片栈/续接引用不重计。F080/F081 物理页仍 `NE/P/待建`，009 历史目录的 NotReviewed/旧计数与现行 17/17 分开，不改原登记。

库存记本段未见显式 `#if` 定义变体，不推实际配置；尾段的自由函数观察不推出整个 cpp 的自由函数/局部类型/闭包为零。E012、S001/S002、WPP/生成实体、SDK/PCH/ABI、宏与实际编译链接、继承/COM/模板/隐式成员及候选全量双向/CandidateOnly 闭包均 Unknown / Pending / NeedsEvidence。F081 定义/宏不在本片。若另获授权，I017 最小补证为定向对应续接/队列时序及 owner、来源信任与 preroll 通知的错误和可见性合同；本次不补证，不判 Equivalent、Passed、Confirmed 或 NotImplemented。

## 交付与唯一续接

独立片 +1、组 +0、known +0 / Reviewed +0；Confirmed、NotImplemented 均新增0。B07 F080 九片98键（12+20+3+2+10+11+13+10+17），与已交付16/51组的255键合计353键；余35组含B07，85物理文件尚未全核。M01 局部 Reviewed1026/known1026 不变，完整分母 Unknown / MethodInventoryIncomplete。仅同步 E005-05/E009–E011 有限子门；不汇总 B07 整组完成，方法验收、B07、R03、M01 和全13模块阶段二父门均不勾。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked，严格合同保持。未读改源码、未用终端或脚本、未委派、未构建测试或执行、未处理 artifacts。

唯一下一单元待监督者单独分派：**R03/B07 S001，F081 `WmpStateEngine.h` h:49、52、746，M01-F081-M001–M015**，仅 [010页](../../inventory/m01-av/methods-b07-010.md) 15 个既有本地宏实例的有限文档对账；本次未领取。不自动开放 E012/支持闭包验收、B08 或 Balance/Rate。