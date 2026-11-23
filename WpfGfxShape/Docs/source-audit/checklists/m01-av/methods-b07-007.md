# M01 B07 方法复选框第七页：pause/play出发arc及scrub

## 当前唯一有效登记：M068–M072跨页有限静态交付

[五独立段报告](../../reviews/m01-av/M01-B07-M068-M072.md)已写入并分三段全文回读；本页M068–M071 source-review/candidate-review=Reviewed/Reviewed，M072归008。source=SourceLocated，mapping/finding=NeedsEvidence。本页Reviewed13/known13；M01 Reviewed474/known515、B07 Reviewed72/known113，已知未审均41；008页1/10、未审9。仅本批+5，不增加known，不重计支持，Confirmed/NotImplemented新增0。

- [ ] 方法验收/错误gate保持NeedsEvidence，非Equivalent/Passed/Confirmed/NotImplemented。
- [ ] 支持及完整分母Unknown，MethodInventoryIncomplete / SupportClosureUnknown；B07/M01/全局父门不勾。
- [ ] 全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。

下一008既有M073 InternalCanSeek未领取。x86/x64/托管NotRun；唯一串行，无委派、终端脚本、运行、源码修改或artifacts整理。下方旧状态/计数及旧下一项仅历史，不覆盖本节；方法行下新增Reviewed子框为当前登记。

与[inventory 007](../../inventory/m01-av/methods-b07-007.md)同13个唯一methodId；完整签名、签名范围、体起及h声明见该页。
F080=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp`，F081同目录WmpStateEngine.h；F082四inline归B08，不重复计数。
[M063–M067报告](../../reviews/m01-av/M01-B07-M063-M067.md)本次已分段全文回读，与inventory 007真实签名清单逐项核对；仅既有报告登记，不读取源码、不新增行为审查。M059–M067 source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence；M068–M071仍NotReviewed/NotReviewed，candidate精确映射Unknown。主框是验收gate，不随Reviewed子框勾选。

- [ ] M01-F080-M059 `HRESULT CWmpStateEngine::BeginPauseToStopArc(void)` — cpp:2830–2866；h:392–395。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；真实/假暂停到Stop、归零、WMP等待与seek/flush及失败对应NeedsEvidence。
- [ ] M01-F080-M060 `HRESULT CWmpStateEngine::BeginPauseToPlayArc(void)` — cpp:2879–2899；h:397–400。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；能力分流、scrub缓存先失效、deferred及callee错误传播对应NeedsEvidence。
- [ ] M01-F080-M061 `HRESULT CWmpStateEngine::RealPauseToPlayArc_Play(void)` — cpp:2911–2948；h:439–442。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；scrub/freeze释放、play/clock/Buffer、帧时序及失败对应NeedsEvidence。
- [ ] M01-F080-M062 `HRESULT CWmpStateEngine::FakePauseToPlayArc_Done(void)` — cpp:2961–2998；h:444–447。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；音量mask/target部分提交、actual Play、freeze/flush及错误对应NeedsEvidence。
- [ ] M01-F080-M063 `HRESULT CWmpStateEngine::BeginScrubArc(void)` — cpp:3000–3073；h:469–472。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；缓存阈值、保存位置、静音临时play、freeze及合成帧完成与错误对应NeedsEvidence。
- [ ] M01-F080-M064 `HRESULT CWmpStateEngine::ScrubArc_Pause(void)` — cpp:3075–3135；h:474–477。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；Ended优先、样本/Buffer重等、CanPause分流及pause后seek与错误对应NeedsEvidence。
- [ ] M01-F080-M065 `HRESULT CWmpStateEngine::ScrubArc_Seek(void)` — cpp:3137–3176；h:479–482。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；非递归位置恢复、不可seek续接、位置事件/flush完成及部分提交与错误对应NeedsEvidence。
- [ ] M01-F080-M066 `HRESULT CWmpStateEngine::BeginPlayToStopArc(void)` — cpp:3188–3219；h:402–405。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；WMP stop/clock/Buffer/Ended等待与归零seek/flush、State完成及错误部分提交对应NeedsEvidence。
- [ ] M01-F080-M067 `HRESULT CWmpStateEngine::BeginPlayToPauseArc(void)` — cpp:3233–3247；h:407–410。
  - [x] Reviewed：既有报告完整原体/直接候选有限静态交付；真实/假暂停、actual/current、音量mask/冻结及callee错误传播对应NeedsEvidence。
- [ ] M01-F080-M068 `HRESULT CWmpStateEngine::PlayToRealPauseArc_Pause(void)` — cpp:3259–3289；h:423–426。
  - [x] Reviewed：完整原体/直接候选有限静态核读；pause/EVR clock/Buffer/Ended等待、命令及栈错误对应NeedsEvidence。
- [ ] M01-F080-M069 `HRESULT CWmpStateEngine::PlayToRealPauseArc_Done(void)` — cpp:3291–3319；h:428–431。
  - [x] Reviewed：完整原体/直接候选有限静态核读；暂停位置缓存、时间线、先缓存后完成及COM/续接失败对应NeedsEvidence。
- [ ] M01-F080-M070 `HRESULT CWmpStateEngine::PlayToFakePauseArc_Done(void)` — cpp:3332–3370；h:433–436。
  - [x] Reviewed：完整原体/直接候选有限静态核读；静音mask、scrub互斥、actual/current分离、冻结及部分提交错误对应NeedsEvidence。
- [ ] M01-F080-M071 `HRESULT CWmpStateEngine::Arc_ActionStateComplete(void)` — cpp:3383–3418；h:484–487。
  - [x] Reviewed：完整原体/直接候选有限静态核读；逻辑Play/Ended、先状态后续接、代次/Task及PopAndCall失败对应NeedsEvidence。

登记回读核验：本次仅核对既有报告与目录，不重新审源码；M068–M071四个Reviewed子框已逐项回读确认为[x]，四个方法验收主框均为[ ]。跨页M072见008；本批增量只登记一次。五个完整签名、cpp定义/签名/体起及h声明与报告一致。

## 前序计数及父门（历史，不覆盖页首当前登记）

本批M063–M067仅Reviewed+5：M01 Reviewed464→469/known515、B07 Reviewed62→67/known113，已知未审均46；006页11/11不变，本页4→9/13、未审4。本次同步inventory既有增量，不重复加5；known不增，支持不计数，Confirmed/NotImplemented新增0。关联[I017](../../issues/m01-av/M01-AV-I017.md)及[索引](../../reviews/m01-av/index.md)。

- [ ] 五方法验收/错误gate仍NeedsEvidence；非Equivalent/Passed/Confirmed/NotImplemented。
- [ ] 完整分母、宏/继承/ABI/WPP/配置/生成/隐式成员及CandidateOnly双向闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] B07全组目录完成：known113，完整分母Unknown，非Ready。
- [ ] B07第二阶段完成：Reviewed67/known113、已知未审46；支持、M01及全局父门均未勾。

全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。唯一下一M068仅从inventory 007既有清单读取：`HRESULT CWmpStateEngine::PlayToRealPauseArc_Pause(void)`，cpp:3259–3289（签名3259–3263；体起3264），h:423–426；未审、不自动领取。

## 签名展开历史（不覆盖当前状态）

- [ ] 历史PendingExpansion：E005-04/M072 `HRESULT CWmpStateEngine::UpdateCanPause(void)`，当时cpp签名3431–3435、体起3436，h:498–501；当时完整结束行待证、不计当时known；不是本次下一任务。
- [ ] 历史PendingExpansion：仅声明、嵌套节点/栈、尾部回返、自由函数/局部类型/闭包全集Unknown；声明和调用不加方法数。
- [ ] 历史PendingExpansion：候选当时仅queue-b三文件粗入口；精确映射及CandidateOnly反向闭包NeedsEvidence，不判NotImplemented。

历史签名展开本页known+13/Reviewed+0，B07 known58→71、M01 known460→473/Reviewed402；仅历史，不覆盖当前有效计数。[展开队列](../../plans/m01-av/b07-expansion-queue.md)。
