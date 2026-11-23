# M01 B07 方法复选框第六页：action入口及stop出发arc

与[inventory 006](../../inventory/m01-av/methods-b07-006.md)同11个唯一methodId。F080=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp`，F081同目录WmpStateEngine.h；F082四inline归B08，不重复计数。
M048–M052保留[既有报告](../../reviews/m01-av/M01-B07-M048-M052.md)Reviewed；M053–M057的[本次五独立段报告](../../reviews/m01-av/M01-B07-M053-M057.md)已实际写入并全文回读，inventory新增五行已写后读。本次[M058–M062报告](../../reviews/m01-av/M01-B07-M058-M062.md)已写入并全文回读，inventory 006/007新增行已逐文件写后读。以下十一项source=SourceLocated，source-review/candidate-review=Reviewed/Reviewed，mapping/finding=NeedsEvidence；M058本次新增，其余十项不重计。主框是验收gate，不能用Reviewed子框代替。

- [ ] M01-F080-M048 `HRESULT CWmpStateEngine::BeginActionStateArc(void)` — cpp:2138–2229；h:339–342。
  - [x] Reviewed：既有有限静态交付；六转换及Ended目标对应NeedsEvidence。
- [ ] M01-F080-M049 `HRESULT CWmpStateEngine::Arc_WaitForActionState(void)` — cpp:2240–2329；h:489–492。
  - [x] Reviewed：既有有限静态交付；Buffer/EVR clock与Task/State对应NeedsEvidence。
- [ ] M01-F080-M050 `HRESULT CWmpStateEngine::PostSeek(void)` — cpp:2340–2381；h:359–362。
  - [x] Reviewed：既有有限静态交付；目标保留/清理及Ended复位NeedsEvidence。
- [ ] M01-F080-M051 `HRESULT CWmpStateEngine::BeginStopToPauseArc(void)` — cpp:2395–2427；h:382–385。
  - [x] Reviewed：既有有限静态交付；暂停入口scrub不自动等同seek scrub。
- [ ] M01-F080-M052 `HRESULT CWmpStateEngine::BeginNoScrubStopToPauseArc(void)` — cpp:2438–2482；h:454–457。
  - [x] Reviewed：既有有限静态交付；静音/冻结/内部play对应NeedsEvidence。
- [ ] M01-F080-M053 `HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Pause(void)` — cpp:2492–2556；h:459–462。
  - [x] Reviewed：本次原体/候选有限静态交付；Ended、不可pause、WMP特殊成功码与Task完成对应NeedsEvidence。
- [ ] M01-F080-M054 `HRESULT CWmpStateEngine::NoScrubStopToPauseArc_Seek(void)` — cpp:2566–2601；h:464–467。
  - [x] Reviewed：本次原体/候选有限静态交付；非scrub暂停续接seek、不可seek绕过及失败对应NeedsEvidence。
- [ ] M01-F080-M055 `HRESULT CWmpStateEngine::ContinueStopToPauseArc(void)` — cpp:2613–2634；h:449–452；按真实签名而非引导注释。
  - [x] Reviewed：本次原体/候选有限静态交付；scrub后current Stop分流与deferred续接NeedsEvidence。
- [ ] M01-F080-M056 `HRESULT CWmpStateEngine::StopToPauseArc_Done(void)` — cpp:2645–2722；h:412–415。
  - [x] Reviewed：本次原体/候选有限静态交付；fake pause、静音mask、freeze flush及preroll能力/事件完成对应NeedsEvidence。
- [ ] M01-F080-M057 `HRESULT CWmpStateEngine::BeginStopToPlayArc(void)` — cpp:2734–2777；h:387–390。
  - [x] Reviewed：本次原体/候选有限静态交付；Stop后play、缓存/冻结、clock等待与错误完成对应NeedsEvidence。
- [ ] M01-F080-M058 `HRESULT CWmpStateEngine::StopToPlayArc_Done(void)` — cpp:2789–2819；h:417–420。
  - [x] Reviewed：完整原体/直接候选有限静态交付；本次状态收尾已完整回读报告并核对真实签名、inventory及本子框，保留既有勾选不重复计数；逻辑Play/Ended、preroll能力/事件及错误对应NeedsEvidence。

## 当前有效计数及父门

仅本批M058–M062 Reviewed+5：M01 Reviewed459→464/known515、B07 Reviewed57→62/known113，已知未审均51；本页Reviewed11/known11、未审0，007页4/13、未审9。本页仅贡献+1。known不增，支持不重计，Confirmed/NotImplemented新增0；非Equivalent/Passed/Confirmed/NotImplemented。关联[I017](../../issues/m01-av/M01-AV-I017.md)及[review索引](../../reviews/m01-av/index.md)。

- [ ] 本批五方法验收/错误/支持gate仍NeedsEvidence；Reviewed不等于验收通过。
- [ ] 宏/继承/ABI/WPP/配置/生成/隐式成员及CandidateOnly双向闭包Unknown；完整分母/支持闭包Unknown，MethodInventoryIncomplete / SupportClosureUnknown。
- [ ] B07全组目录完成：known113，完整分母Unknown，非Ready。
- [ ] B07第二阶段完成：Reviewed62/known113、已知未审51；支持、M01及全局父门同样保持未勾。

全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked，禁止修复。x86/x64/托管NotRun；唯一串行，无委派、终端脚本、运行、构建测试、源码修改或artifacts整理。

## 签名展开历史（不覆盖当前状态）

- [ ] 历史PendingExpansion：E005-03/M059 `HRESULT CWmpStateEngine::BeginPauseToStopArc(void)`，当时cpp签名2830–2834、体起2835，h:392–395；结束行当时待证、不计当时known；当前展开进度见[展开队列](../../plans/m01-av/b07-expansion-queue.md)，不作为本次下一任务。
- [ ] 历史PendingExpansion：候选当时仅queue-b三文件粗入口；精确映射及CandidateOnly反向闭包NeedsEvidence，不判NotImplemented。

历史签名展开时本页known+11/Reviewed+0，B07 known47→58/Reviewed0，M01 known449→460/Reviewed402；仅历史，不覆盖当前有效计数。
