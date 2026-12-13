# 阶段二剩余探索收尾方案与 M01 历史对账

<a id="stage2-revised-closeout"></a>
## 修订方案：阶段二剩余探索与移交

**执行结论：修订范围阶段二探索完成。** [统一阶段三移交表（待授权）](../../stage3-revised-handoff.md)逐项对照，未移交差集为 0；[唯一动态结转](../../reviews/m01-av/index.md#stage2-revised-handoff-current)记录状态。以下是原方案条款及其登记时状态，不作新的领取授权。

最终目标是让 **WpfGfxShape 正确、完整地替换 `wpfgfx.dll`**。阶段二只做既有剩余探索，为阶段三交付可实施的差异和具体验证任务；不在本阶段实施修复，也不以探索交付代替最终替换验收。本节仅登记已确定的方案，未领取批次、未开始审查、未宣告完成。

<a id="stage2-scope-and-resume"></a>
### 范围与续接

- 只处理既有交接明确的 **M10–M13 少量剩余项**，从交接已登记的下一批直接接续。沿用原有编号、交接及证据落点，不发明批次或续接项，不重排历史。
- 若现有动态索引或旧导航与本范围不符，仍以已交接的 M10–M13 剩余范围接续，只对发生冲突的具体边界或批次指针定向确认；不能据此领取范围外任务。不重新清点 13 模块，不重审既有结论，不另建流水账。只有具体矛盾才定向回查既有证据。

<a id="stage2-batch-delivery"></a>
### 串行批次与交付

- 按完整职责合批，不按方法或单条证据机械拆批。一次只执行一批，无并行或再委派；监督者只读文档，不探索源码、不代写。执行者只处理已交接批次；禁止终端（包括 ExecuteCommand）、脚本、执行程序、构建、测试、发布和沙盒。
- 执行者先将本批完整交付落盘并全文回读，再一次性在既有交接位置结转本批交付及已登记的下一批，随后回读结转内容。未实际交付不结转，不反复同步，不改写历史证据、审查结论或验收勾选。
- 静态已明确的差异逐项写明：**原版合同、候选现状、差异与影响、实施入口、验证方式与判据**；链接既有证据，让阶段三能直接实施和核验。
- 不能静态确认的事项保留待证，写成阶段三具体验证任务：注明待验证合同、缺失材料、验证对象与条件、需取得的证据、判据和结果分支。证实差异则进入对应实施与复验；证据支持无差异则按证据处置；证据仍不足则继续待证，不得记为通过。

<a id="stage2-handoff-and-stop"></a>
### 完成判定与轮次限制

- 缺构建、生成、有效绑定或运行材料不阻塞阶段二探索收尾；将缺口转入上述具体任务，不伪造通过，不改既有待证或 NotRun 状态。最终替换验收仍按[严格对照合同](../../../current/current-comparison-contract.md)和[验收矩阵](../../../current/current-validation-matrix.md)另行执行，不降低标准。
- **仅当既有交接列明的余项全部以可实施差异或具体验证任务移交，并完成落盘及结转回读，才完成本轮探索。** 这不是原覆盖/验收父门完成，不自动解锁或授权阶段三；阶段三实施与最终替换验收另行安排。
- 目标 3–6 轮，100 轮硬上限。发现迭代不再产出有效交付时，立即缩到能推动替换的具体实施问题或验证任务，不得启动重新盘点。到硬上限即停止；如仍有未移交项，在既有交接保留未完成状态，不宣告完成、不继续开轮。

<a id="stage2-historical-reconciliation"></a>
## 历史：M01 第二阶段覆盖对账门（不作当前调度）

以下保留当时的证据、勾选、待证、续接指针与正式验收门。其“当前”“下一批”“本次”等措辞仅属历史上下文，不启动调度，也不是本轮探索完成条件。

[原唯一计数与登记](../../reviews/m01-av/index.md) · [51组/85物理文件](stage2-remaining.md) · [独立待证门](stage2-remaining-evidence.md)

## 本次交付边界

- [x] 依据既有F08报告、库存、真实分类框同步收尾入口；不新增方法审查，不读取源码。
- [x] 将覆盖对账拆为下列4–8组小任务；本框仅表示计划建立，不表示任一批已核。
- [ ] 85物理文件/51组逐项正式覆盖对账；当前有限组账、组外片及续接只见[唯一动态索引](../../reviews/m01-av/index.md)。有限文档覆盖不等于整组验收或完整分母。

## 每批交付门

只读既有文档，每完成一批即落盘独立短账页并回读，不等待全模块核完才交付。每组列fileId→真实定义methodId（完整签名/条件/物理owner）→唯一库存状态→报告及证据范围→实际Reviewed子框；反查每个报告/勾选是否有真实方法键和owner。声明/纯虚/支持ID另列，不冒充定义；宏模板与展开实例、跨组转引去重。报告中未调查的内容不得视为已核。

每页至少列：组/fileId、定义ID集合与差集、库存/报告/框链接及一致性、仅声明支持、生成/实际配置Unknown、原→候选与候选→原缺口、结论/下一最小证据。未能核实的格填Pending / NeedsEvidence，不填0；发现遗漏真实体先登记精确NotReviewed，再另派1–5方法有限批，不自动重审既有方法。本次不读取源码、候选正文或执行程序。

## 分批复选框（有限文档与正式验收分列）

- [ ] R01完整对账父门：A01–A05（5组；F001–002、F006–007、F039–040、F041、F042–043）。五组有限文档账均交付；完整支持/配置/候选子门仍未满足，整批`stage2-reconciliation-r01.md`尚未交付，父项不勾。
  - [x] R01有限文档对账汇总门：仅以下A01–A05五项“有限文档对账”均实际交付并全文回读；不是整批完整验收或M01阶段二完成。
  - [x] R01/A01有限既有文档对账：[独立证据账](../../reviews/m01-av/reconciliation-r01-a01.md)已实际落盘并完整回读。19个methodId逐项核唯一库存、14份方法报告的专属段/source与candidate边界及19个真实Reviewed[x]；反向差集为空仅限此文档集合。4个仅声明支持分类单列，不计定义Reviewed/known，不认证等价。
  - [ ] R01/A01完整覆盖与支持验收：Pending。F001/F002物理库存仍P/待建，与方法库存登记不一致，已列质量待补不修复；宏/生成、实际配置/SDK/PCH、继承/COM/M10及原→候选/候选→原闭包仍Unknown / NeedsEvidence，不能由有限账完成勾父门。
  - [x] R01/A02有限文档对账：[独立证据账](../../reviews/m01-av/reconciliation-r01-a02.md)已实际落盘并全文回读。F006唯一27定义逐methodId核库存、21份报告专属段/source与candidate证据边界及27个真实Reviewed[x]；反向差集为空仅限已读文档集合。F007匹配声明、前向声明与F006四typedef按支持去重，不增计数。
  - [ ] R01/A02完整覆盖与支持验收：Pending / NeedsEvidence。物理库存F006/F007仍NE/P/待建，记录质量差异不修实质；宏生成/实际配置、外部生命周期合同、原→候选与候选→原全量闭包仍待证，不以有限对账勾完整验收或R01父门。
  - [x] R01/A03有限文档对账：[独立短账](../../reviews/m01-av/reconciliation-r01-a03.md)已实际落盘并全文回读；F039六定义逐键核六份报告专属段与六真实Reviewed[x]，F040四支持分类另核，跨A04声明去重；source/candidate质量缺口和physical inventory陈旧项单列。
  - [ ] R01/A03完整覆盖与支持验收：Unknown / Pending / NeedsEvidence；宏生成、实际配置、共享寿命与候选双向闭包未证，不勾。
  - [x] R01/A04有限文档对账：[独立短账](../../reviews/m01-av/reconciliation-r01-a04.md)已落盘并全文回读；F041两个inline逐键核两完整报告及两真实Reviewed[x]，与A03声明/包含者去重，质量及双向候选Pending另列。
  - [ ] R01/A04完整覆盖与支持验收：Unknown / Pending / NeedsEvidence；传递宏配置、消费者寿命与候选全量闭包未证，不勾。
  - [x] R01/A05有限文档对账：[独立短账](../../reviews/m01-av/reconciliation-r01-a05.md)已落盘并全文回读；F042四显式定义/五配置键逐项核五完整报告专属段及五真实Reviewed[x]；R/D互斥、F043声明/A06 owner去重，source/candidate不足与物理库存陈旧另列。
  - [ ] R01/A05完整覆盖与支持验收：Unknown / Pending / NeedsEvidence；支持S01–S06及配置/双向候选闭包仍未证，不勾。

本次新增A03/A04/A05三个独立短账（6+2+5=13方法/配置键）并各自全文回读，保留既有A01/A02有限账，不新增已审方法；M01 Reviewed1026/known1026不变，A01仍19/19、A02仍27/27、A03仍6/6、A04仍2/2、A05仍5/5配置键。完整分母Unknown / MethodInventoryIncomplete，I006/I007/I008/I009仍NeedsEvidence。有限静态账完成不关闭问题、支持配置Unknown或完整父验收；唯一下一为R02/A06–A10既有文档对账，不展开源码。
- [ ] R02：A06–A10（5组）。完整批验收及`stage2-reconciliation-r02.md`仍未交付，父门不勾。
  - [x] R02/A06有限既有文档对账：[独立短账](../../reviews/m01-av/reconciliation-r02-a06.md)实际写入并全文回读；F044十四定义逐键核四份报告专属段、source/candidate证据边界及十四真实Reviewed[x]，F043声明跨A05去重，物理库存与types历史摘要陈旧另列，不增加计数。
  - [ ] R02/A06完整覆盖与支持验收：Pending / Unknown；声明/模板实例、实际配置与候选双向闭包未证，完整验收不勾。
  - [x] R02/A07有限既有文档对账：[独立短账](../../reviews/m01-av/reconciliation-r02-a07.md)已写入并回读；F074十三显式定义与F075十三宏实例逐键核两页库存、11报告26独立段及26真实Reviewed[x]并反查；声明/宏模板支持去重，不增加known/Reviewed。物理登记陈旧、历史摘要及报告行域冲突记Q01–Q03待处理。
  - [ ] R02/A07完整覆盖与支持验收：Pending / Unknown / NeedsEvidence；支持/SDK/PCH/宏生成/实际配置及候选双向闭包未证，I010不关闭，R02父门不勾。
  - [x] R02/A08有限既有文档对账：[独立短账](../../reviews/m01-av/reconciliation-r02-a08.md)已落盘并回读；F072九显式定义与F073十五宏实例，逐键核两页库存、12报告24独立段及24真实Reviewed[x]并反查。报告批号与methodId分开，A07/A08仅共享模板去重、不同类实例不合并；新增known0/Reviewed0。Q01–Q04质量差异留第三阶段处理。
  - [ ] R02/A08完整覆盖与支持验收：Pending / Unknown / NeedsEvidence；S01–S05、实际配置/生成/候选双向闭包未证，I011不关闭，R02父门不勾。
  - [x] R02/A09有限既有文档对账：[独立短账](../../reviews/m01-av/reconciliation-r02-a09.md)已落盘并全文回读；F015十三显式定义与F016九宏实例，逐键核两页库存、16报告22独立段及22真实Reviewed[x]并反查owner/签名。ALLOC非CLEAR，声明/模板支持去重；新增known0/Reviewed0。Q01–Q04（物理登记、历史尾文冲突、Create摘要证据不足、显式键质量）精确登记留第三阶段，不重审A07/A08。
  - [ ] R02/A09完整覆盖与支持验收：Pending / Unknown / NeedsEvidence；S01–S05、Create失败输出/引用及候选锚点、实际配置/生成/候选双向闭包未证，I012不关闭，R02父门不勾。
  - [x] R02/A10有限既有文档对账：[独立短账](../../reviews/m01-av/reconciliation-r02-a10.md)已落盘并全文回读；CWmpPlayer，F078 M001–M029及F079 M001–M009，共38既有键，逐键核三页库存、24报告38独立段及38真实Reviewed[x]并反查owner/完整签名。报告M030–M038回连F079九键，声明/模板与实例去重；新增known0/Reviewed0。Q01–Q04（物理登记陈旧、历史摘要/I013尾文冲突、刷新支持行域冲突、Open定位口径）登记留第三阶段，不修复。
  - [ ] R02/A10完整覆盖与支持验收：Pending / Unknown / NeedsEvidence；S01–S05、实际配置/生成/寿命/候选双向闭包及I013问题验收未证，不以38/38勾A10或R02完整父门。

用户明确纠正：“Balance 优先”是错误，优先完成阶段二，修复是阶段三的事情；Balance/Rate核实与修复授权路线不抢占。唯一串行执行者不子委派，监督者只读文档；Stage3GlobalLocked保持。B07 E001–E005-03有限文档短账已交付并全文回读。累计十六组255键另加七个独立片71键，共326键；51组余35组（含B07）；R02五组有限账124键仍不等于完整批验收。M01局部Reviewed1026/known1026不变，新增known0/Reviewed0；完整分母Unknown / MethodInventoryIncomplete，不代表全项目。

已交付R03/B07首片有限既有文档定义对账：只核F080 `wmpstateengine.cpp` E001（cpp46–518，M01-F080-M001–M012），未领新审查。输入（相对source-audit）：plans/m01-av/queue-b.md、b07-expansion-queue.md的E001；inventory/m01-av/files-002.md的F080/F081行、methods-b07-001.md；checklists/m01-av/methods-b07-001.md；reviews/m01-av/M01-B07-M001.md、M01-B07-M002-M006.md、M01-B07-M007-M011.md、M01-B07-M012-M016.md（最后一份只计M012专属段）及关联issues/m01-av/M01-AV-I017.md。[E001短账](../../reviews/m01-av/reconciliation-r03-b07-e001.md)已落盘并全文回读，按F080物理owner核签名/专属段/真实框及六向差集，F081对应声明不计定义，配置/生成/候选双向缺口仍待证。Stage3GlobalLocked，四运行格NotRun；未读改源码、未运行、未修复、未委派或处理artifacts。

已交付R03/B07 **E002**，[F080 cpp520–1150，M01-F080-M013–M032短账](../../reviews/m01-av/reconciliation-r03-b07-e002.md)已落盘并全文回读；目录/报告/勾选六向反查仅限既有文档。只同步E002有限子门，未新增审查。

已交付R03/B07 **E003**，[F080 cpp1164–1249，M01-F080-M033–M035短账](../../reviews/m01-av/reconciliation-r03-b07-e003.md)已落盘并全文回读。只同步E003有限子门，未新增审查。

已交付R03/B07 **E004**，[F080 cpp1255–1290，M01-F080-M036–M037短账](../../reviews/m01-av/reconciliation-r03-b07-e004.md)已落盘并全文回读。只同步E004有限子门，未新增审查；四运行格NotRun，Stage3GlobalLocked保持。

已交付R03/B07 **E005-01**，[F080 cpp1295–2125，M01-F080-M038–M047短账](../../reviews/m01-av/reconciliation-r03-b07-e005-01.md)已落盘并全文回读。只同步该片有限子门，未新增审查。

已交付R03/B07 **E005-02**，[F080 cpp2138–2819，M01-F080-M048–M058短账](../../reviews/m01-av/reconciliation-r03-b07-e005-02.md)已落盘并全文回读。只同步该片有限子门，未新增审查；四运行格NotRun，Stage3GlobalLocked保持。

已交付R03/B07 **E005-03**，[F080 cpp2830–3418，M01-F080-M059–M071短账](../../reviews/m01-av/reconciliation-r03-b07-e005-03.md)已落盘并全文回读。只同步该片有限子门，未新增审查；四运行格NotRun，Stage3GlobalLocked保持。

已交付R03/B07 **E005-04**，[F080 cpp3431–4117，M01-F080-M072–M081短账](../../reviews/m01-av/reconciliation-r03-b07-e005-04.md)已落盘并全文回读。只同步该片有限子门，未新增审查；四运行格NotRun，Stage3GlobalLocked保持。

已交付R03/B07 **E005-05/E009–E011**，[F080 cpp4129–4648（EOF 4650），M01-F080-M082–M098短账](../../reviews/m01-av/reconciliation-r03-b07-e005-05.md)已落盘并全文回读。只同步该片有限子门，未新增审查；四运行格NotRun，Stage3GlobalLocked保持。

已交付R03/B07 **S001**：[F081 h:49、52、746，M01-F081-M001–M015短账](../../reviews/m01-av/reconciliation-r03-b07-s001.md)已落盘并全文回读，仅同步本片有限子门。

已交付R03/B07 **E006–E008/E012**：[F081头声明与配对去重短账](../../reviews/m01-av/reconciliation-r03-b07-e006-e008-e012.md)已落盘并全文回读，仅同步有限文档子门。

已交付R03/B07 **S002**：[DBG/WPP与生成/配置待证项分类短账](../../reviews/m01-av/reconciliation-r03-b07-s002.md)已落盘并全文回读，仅同步有限文档子门。

前序已交付R03/B08：[F082四个inline定义对账短账](../../reviews/m01-av/reconciliation-r03-b08.md)已落盘并全文回读，仅同步B08有限文档子门；当时的C01候选已由下方R04条目接续。
<a id="r03-limited-summary"></a>

- [ ] R03 正式父门：B01–B08（8组）；B05/B06共享定义保持唯一owner。正式覆盖与支持验收仍待证，父门不勾。
  - [x] R03 有限批级文档汇总：[八组汇总](../../reviews/m01-av/stage2-reconciliation-r03.md)已落盘并全文回读：8/8 有限组、13 个互异物理 fileId、189 个既有定义键；F085/B06 只计一次，F047 与 F082 不重复计入转引组。覆盖键净增 0；不勾正式父门。支持、配置、I017 与候选双向闭包仍待证。
  - [x] R03/B01有限既有文档对账：[十二定义短账](../../reviews/m01-av/reconciliation-r03-b01.md)已落盘并全文回读；F045 M001–M012完整签名/default/owner逐键核两页库存Reviewed、8报告12专属段及12真实Reviewed[x]并反查，D/R/C六向差集为空仅限文档集合。F046十二配对声明、两个private仅声明及F047七模板键/八物理体分别去重；不增known/Reviewed。Q01–Q04及E01–E04仅登记不修复。
  - [ ] R03/B01完整覆盖与支持验收：Pending / Unknown / NeedsEvidence；物理登记、实际配置/生成、所有权/状态层/诊断与比较输入域及候选双向闭包未证，不以12/12勾完整B01或R03父门。
  - [x] R03/B02有限既有文档对账：[七模板键有限账](../../reviews/m01-av/reconciliation-r03-b02.md)已落盘并全文回读；F047 M001–M007逐键核两页库存、三报告七专属段及七真实Reviewed[x]，D/R/C六向差集为空仅限文档集合；默认构造两配置体、七键/八物理体及F046/B01声明支持去重，不增加known/Reviewed。I014仍NeedsEvidence，Q01–Q03及E01–E04只登记。
  - [ ] R03/B02完整覆盖与支持验收：Pending / Unknown / NeedsEvidence；初始化/实参调用/配置/状态层及候选双向闭包与I014验收未证，不勾B02或R03完整父门。
  - [x] R03/B03有限既有文档对账：[二十八定义有限账](../../reviews/m01-av/reconciliation-r03-b03.md)已落盘并全文回读；F058 M001–M028完整签名/default/owner逐键核两页库存Reviewed、十一报告28专属段及28真实Reviewed[x]，D/R/C六向差集为空仅限文档集合。F059声明与F047 Optional模板去重，不增加known/Reviewed；I013仍NeedsEvidence，Q01–Q03及E01–E05只登记不补证不修复。
  - [ ] R03/B03完整覆盖与支持验收：Pending / Unknown / NeedsEvidence；初始化/缓存与超时责任、配置/生成/寿命/候选双向闭包及I013验收未证，不勾B03或R03完整父门。
  - [x] R03/B04有限既有文档对账：[十六显式定义有限账](../../reviews/m01-av/reconciliation-r03-b04.md)已落盘并全文回读；F067 M001–M016完整签名/default/owner逐键核两页库存、十报告十六专属段及十六真实Reviewed[x]，六向差集为空仅限已读文档。F068声明/F047 Optional模板去重，COM/heap生成范围NeedsEvidence不判零不增键；I015全文已核仍待证。新增known0/Reviewed0。
  - [ ] R03/B04完整覆盖与支持验收：Pending / Unknown / NeedsEvidence；Q01–Q03及E01–E05详见短账，输入/失败交接、量化/刷新票号、所有权、配置/生成/ABI与候选双向闭包及I015验收未证，不勾B04或R03完整父门。
  - [x] R03/B05有限既有文档声明/支持对账：[独立短账](../../reviews/m01-av/reconciliation-r03-b05.md)已落盘并全文回读；F083支持、F084七成员及两自由模板声明，与F085/B06九键、四报告九专属段及九真实Reviewed[x]逐项回连；六向差集为空仅限已读文档。九键唯一owner F085/B06，B05新增计入0，新增known0/Reviewed0。
  - [ ] R03/B05完整覆盖与支持验收：生成、实际配置、实例、候选双向闭包与I016验收仍Pending / Unknown / NeedsEvidence，不勾。
  - [x] R03/B06有限既有文档定义对账：[F085九键短账](../../reviews/m01-av/reconciliation-r03-b06.md)已落盘并全文回读；逐键核两页库存、四报告九专属段及九真实Reviewed[x]并反查；六向差集仅限文档为空。物理owner F085/B06计入九个既有键一次，B05转引计入0；新增known0/Reviewed0。
  - [ ] R03/B06完整覆盖与支持验收：宏/生成/实际配置、实例、持有/等待/取消与候选双向闭包及I016验收仍Pending / Unknown / NeedsEvidence，不勾。
  - [x] R03/B07 E001有限既有文档定义对账：[F080首片短账](../../reviews/m01-av/reconciliation-r03-b07-e001.md)已落盘并全文回读；M001–M012逐键核四报告12专属段和12真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E002有限既有文档定义对账：[F080第二片短账](../../reviews/m01-av/reconciliation-r03-b07-e002.md)已落盘并全文回读；M013–M032逐键核唯一库存、五报告20专属段与20真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E003有限既有文档定义对账：[F080第三片短账](../../reviews/m01-av/reconciliation-r03-b07-e003.md)已落盘并全文回读；M033–M035逐键核唯一库存、一报告三专属段与三个真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E004有限既有文档定义对账：[F080第四片短账](../../reviews/m01-av/reconciliation-r03-b07-e004.md)已落盘并全文回读；M036–M037逐键核唯一库存、两份报告各一专属段与两个真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E005-01有限既有文档定义对账：[F080第五片短账](../../reviews/m01-av/reconciliation-r03-b07-e005-01.md)已落盘并全文回读；M038–M047逐键核唯一库存、八报告十专属段与十个真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E005-02有限既有文档定义对账：[F080第六片短账](../../reviews/m01-av/reconciliation-r03-b07-e005-02.md)已落盘并全文回读；M048–M058逐键核唯一库存、三报告十一专属段与十一个真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E005-03有限既有文档定义对账：[F080第七片短账](../../reviews/m01-av/reconciliation-r03-b07-e005-03.md)已落盘并全文回读；M059–M071逐键核唯一库存、三份报告十三专属段与十三个真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E005-04有限既有文档定义对账：[F080第八片短账](../../reviews/m01-av/reconciliation-r03-b07-e005-04.md)已落盘并全文回读；M072–M081逐键核唯一库存、十份报告十专属段及十个真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E005-05/E009–E011有限既有文档定义对账：[F080第九片短账](../../reviews/m01-av/reconciliation-r03-b07-e005-05.md)已落盘并全文回读；M082–M098逐键核唯一库存、九份报告十七专属段及十七个真实Reviewed[x]并反查，六向差集仅限本片文档为空。F081配对声明不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 S001有限既有文档宏实例对账：[F081 010短账](../../reviews/m01-av/reconciliation-r03-b07-s001.md)已落盘并全文回读；M001–M015逐键反查唯一库存、三份报告15专属段、15行source/candidate双勾与I017关联，六向差集仅限本片文档为空。实例15，模板与支持不重计；独立片+1，组+0，known+0/Reviewed+0。
  - [x] R03/B07 E006–E008/E012有限头声明与配对去重：[F081短账](../../reviews/m01-av/reconciliation-r03-b07-e006-e008-e012.md)已落盘并全文回读；98条声明回连F080，15个宏实例沿S001，4项仅声明与4项F082转引单列。独立片+1，组+0，覆盖键+0，known+0/Reviewed+0；仅文档子门。
  - [x] R03/B07 S002有限既有文档分类对账：[DBG/WPP与生成/配置短账](../../reviews/m01-av/reconciliation-r03-b07-s002.md)已落盘并全文回读；宏、条件字段/初始化、包含与生成入口按支持分类，不建定义键。独立片+1，组+0，覆盖键+0，known+0/Reviewed+0；仅文档子门。
  - [ ] R03/B07整组覆盖与支持验收：有限组账不代替正式验收；E012/S002支持闭包验收、配置/生成、I017及候选双向闭包仍待证，不勾。
  - [x] R03/B08有限既有文档定义对账：[F082四定义短账](../../reviews/m01-av/reconciliation-r03-b08.md)已落盘并全文回读；M001–M004逐键核唯一库存、一份报告四专属段、四行真实source/candidate Reviewed双勾并反查，六向差集仅限文档为空。F081四条声明及包含只转引，WMPPlayState重载仅声明。有限文档组+1、覆盖键+4、组外片+0、known+0/Reviewed+0。
  - [ ] R03/B08整组覆盖与支持验收：四方法验收、实际配置/生成、I017及候选双向闭包仍Pending / Unknown / NeedsEvidence，不勾。
<a id="r04-limited-summary"></a>

- [ ] R04 正式父门：C01–C07（7 组）；整组支持/配置及候选双向闭包未验收，父门不勾。
  - [x] R04 有限批级文档汇总：[七组汇总](../../reviews/m01-av/stage2-reconciliation-r04.md)已落盘并全文回读：7/7 有限组、13 个互异物理 fileId、254 个既有定义键；F025 八个 inline 只计 C07，F023:M077 留 C06，宏实例按物理调用点计且共享模板不重计。覆盖键净增 0；不勾正式父门。[当前续接与卡点](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [x] R04/C01 有限既有文档定义与声明对账：[F010/F011短账](../../reviews/m01-av/reconciliation-r04-c01.md)已落盘并全文回读；F010 M001–M028 逐键核三页库存、12份报告28专属段与28真实Reviewed[x]，六向差集仅限文档为空。F011 28配对声明、基类纯虚与D001–D004不增键；组+1、覆盖键+28、组外片+0、known/Reviewed+0。
  - [ ] R04/C01 整组覆盖与支持验收：声明/消费者全树闭包、实际配置/生成、I001及候选双向闭包仍 Pending / Unknown / NeedsEvidence，不勾。
  - [x] R04/C02 有限既有文档定义、配对声明与宏实例对账：[F021/F022短账](../../reviews/m01-av/reconciliation-r04-c02.md)已落盘并全文回读；F021 M001–M025、F022 M001–M006/H001–H006 逐键核四页库存、七份报告31专属段、四页31个真实Reviewed[x]；六向差集仅限既有文档为空。F022 25配对声明回连F021，F022:28六实例只计一次，共享模板不重计；组+1、覆盖键+31、组外片+0、known/Reviewed+0。
  - [ ] R04/C02 整组覆盖与支持验收：[组父框](../../checklists/m01-av/checklist-002.md#L10)未勾；树级声明/消费者、EVR聚合与IMediaSeeking合同、实际配置/生成/heap及候选双向闭包和各报告N项仍 Pending / Unknown / NeedsEvidence。
  - [x] R04/C03 有限既有文档定义、配对声明与宏实例对账：[F026/F027组账](../../reviews/m01-av/reconciliation-r04-c03.md)及其S01–S04四片按15＋15＋13＋14顺序落盘、各自全文回读。四页库存、57份专属报告及57个真实Reviewed[x]逐键反查，六向差集仅限既有文档为空。F026 43显式体、F027 5手写inline＋3 COM宏＋6分配宏；43个F027配对声明回连F026，共享模板不重计。组+1、覆盖键+57、组外片+0、known/Reviewed+0。
  - [ ] R04/C03 整组覆盖与支持验收：[组父框](../../checklists/m01-av/checklist-002.md#L14)未勾；实际DBG/生成/SDK/PCH、COM与heap/ABI支持、消费者与候选双向闭包及各N01仍 Pending / Unknown / NeedsEvidence。
  - [x] R04/C04 有限既有文档定义与配对声明对账：[F050/F051短账](../../reviews/m01-av/reconciliation-r04-c04.md)已落盘并全文回读；F050 M001–M013 逐键核两页库存、13份独立报告及两页13个真实Reviewed[x]，六向差集仅限既有文档为空。F051 13配对声明只回连F050；组+1、覆盖键+13、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。
  - [ ] R04/C04 整组覆盖与支持验收：[组父框](../../checklists/m01-av/checklist-002.md#L18)未勾；实际 `PresenterWrapper.tmh`/PCH、生成、包含配置、设备支持、候选双向闭包与13项N01仍 Pending / Unknown / NeedsEvidence，不扩入E。
  - [x] R04/C05 有限既有文档定义、配对声明与仅声明支持对账：[F056/F057短账](../../reviews/m01-av/reconciliation-r04-c05.md)已落盘并全文回读；F056 M001–M023 逐键核三页库存、23份专属报告及三页23个真实Reviewed[x]，六向差集仅限既有文档为空。F057 23配对声明回连F056，F057 M024/M025仅声明另列，均不增定义键。组+1、覆盖键+23、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0。
  - [ ] R04/C05 整组覆盖与支持验收：[组父框](../../checklists/m01-av/checklist-002.md#L22)未勾；实际 `SampleScheduler.tmh`、PCH、生成/配置、SampleQueue/消费者支持、候选双向闭包及N01仍 Pending / Unknown / NeedsEvidence。
  - [x] R04/C06 有限既有文档定义、宏实例和头声明分类对账：[F023/F024组账及S01–S07](../../reviews/m01-av/reconciliation-r04-c06.md)已依次落盘并全文回读。F023 M001–M083、F024 M001–M011逐键核七页库存、86份报告94个专属证据单元及94个真实Reviewed[x]；六向差集仅限既有文档为空。83个配对声明、2项普通仅声明、4项禁复制、8项F025交叉声明及共享模板均不重复计数。组+1、覆盖键+94、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0；累计只见[唯一动态索引](../../reviews/m01-av/index.md)。
  - [ ] R04/C06 整组覆盖与支持验收：[组父框](../../checklists/m01-av/checklist-002.md#L26)未勾；M080–M083候选精确文件/行、实际生成/配置、SDK/PCH/ABI、支持消费者和候选双向闭包仍 Pending / Unknown / NeedsEvidence。
    - [ ] N80 正式映射验收：[静态补证](../../reviews/m01-av/reconciliation-r04-c06-m080-n80.md)已落盘回读；只定位候选绘制目标矩形属性写入，同职责入口、归一化源持有及分别重置仍待证，不重计。
    - [ ] N81 正式映射验收：[静态补证](../../reviews/m01-av/reconciliation-r04-c06-m081-n81.md)已落盘回读；原版可选源、必需目标与字段来源已核；候选绘制取用不算读回，同职责入口、双字段连边和空输出行为仍 NeedsEvidence，Confirmed0，不重计。
    - [ ] N82 正式映射验收：[静态补证](../../reviews/m01-av/reconciliation-r04-c06-m082-n82.md)已落盘回读；原版直接返回 `E_NOTIMPL`，静态接口暴露不证明实际调用；调用方处理、同职责候选入口及实际配置可达性仍待证。CandidateOnly / NeedsEvidence，Confirmed0，不重计。
    - [ ] N83 正式映射验收：[静态补证](../../reviews/m01-av/reconciliation-r04-c06-m083-n83.md)已落盘回读；原版 `E_NOTIMPL` 原值返回且不写输出，同职责候选 getter、调用方 HRESULT 传播及输出成功门、实际配置可达性均待证。CandidateOnly / NeedsEvidence，Confirmed0，不重计。无新证据不重搜，下一建议只见[唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [x] R04/C07 有限既有文档定义与配对声明对账：[F025短账](../../reviews/m01-av/reconciliation-r04-c07.md)已落盘并全文回读；M001–M008逐键核一页库存、八份报告和八个真实Reviewed[x]，六向差集仅限既有文档为空。F024八声明仅回连F025，F023 `ProcessSamplesData` 不迁入。组+1、覆盖键+8、组外片+0，known/Reviewed/Confirmed/NotImplemented均+0；累计见[唯一动态索引](../../reviews/m01-av/index.md)。
  - [ ] R04/C07 整组覆盖与支持验收：[组父框](../../checklists/m01-av/checklist-002.md#L30)未勾。[M006-N06 静态补证](../../reviews/m01-av/reconciliation-r04-c07-m006-n06.md)已落盘回读，原版调用与返回已定位；候选目标分支配置、外部槽位绑定与回退/返回责任仍 NeedsEvidence。[M007-N07 静态补证](../../reviews/m01-av/reconciliation-r04-c07-m007-n07.md)已落盘回读；原版瞬态分类及各层返回已定位，候选目标媒体分支、外部槽位（如适用）及返回合同仍 NeedsEvidence。N06/N07 不重开。[M008-N08 静态补证](../../reviews/m01-av/reconciliation-r04-c07-m008-n08.md)已落盘回读；原版硬件 buffer 转换与 `NOMEDIATYPE` 旁路已定位，候选仅证槽 4 向取帧调用方的负值传播，硬件生产端及目标配置仍 NeedsEvidence。N06/N07/N08 不重开。窄门不勾，不阻塞独立有限静态小批；声明/消费者、生成/配置和候选双向闭包仍 Pending / Unknown / NeedsEvidence。E012/支持闭包与Balance/Rate不开放。四格NotRun，Stage3GlobalLocked。
    - [ ] N04 正式映射验收：[静态补证](../../reviews/m01-av/reconciliation-r04-c07-m004-n04.md)已落盘回读；原版查询拒绝、候选 Close 同步返回、owner 接纳及异步清理分列，缺同职责候选查询入口及关闭状态、输出、HRESULT 的绑定，CandidateOnly / NeedsEvidence、Confirmed0，不重计。N04 后续须另获同职责候选证据。
    - [ ] N03 正式映射验收：[静态补证](../../reviews/m01-av/reconciliation-r04-c07-m003-n03.md)已落盘回读；原版暂停 seek 到调度器、候选本地 seek 到发布和 owner 持有已核，仍缺目标接入调用顺序与通知后的持帧/完成合同。CandidateOnly / NeedsEvidence、Confirmed0，不重计；现行续接见动态索引。
    - [ ] N05 正式映射验收：[静态补证](../../reviews/m01-av/reconciliation-r04-c07-m005-n05.md)已落盘回读；同字段原版消费已核，不当作 getter 直接调用；候选仅证指针转发，缺生产调用/接收实现及目标设备身份、持有期和线程绑定。CandidateOnly / NeedsEvidence、Confirmed0，不重计。
- [ ] R05 完整对账父门：D01–D05（5组）。WPP/声明消费者、实际配置及候选双向闭包独立 Pending，有限汇总不替代正式验收。
  - [x] R05 有限文档汇总门：[五组汇总](../../reviews/m01-av/stage2-reconciliation-r05.md)已落盘并全文回读，五组十文件 ID、147 个既有键；不勾完整父门。
  - [x] R05/D01 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r05-d01.md)已落盘并全文回读；F012 M001–M008 对八报告与八真实 Reviewed 框，F013 声明去重，I001 及完整验收仍待证。
  - [x] R05/D02 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r05-d02.md)已落盘并全文回读；F019 十二实体及 F020 六宏实例对应十八专属报告和真实框，I002 与配置/候选闭包独立待证。
  - [x] R05/D03 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r05-d03.md)已落盘并全文回读；24显式定义、12宏实例对应36专属报告及真实框；五声明分类不计方法，S001–S005及I003仍待证。
  - [x] R05/D04 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r05-d04.md)已落盘并全文回读；12显式及9宏实体对应21专属单元和真实框，四仅声明单列；S001–S005及I004仍待证。
  - [x] R05/D05 有限既有文档对账：[F076/F077 短账](../../reviews/m01-av/reconciliation-r05-d05.md)已落盘并全文回读；52 cpp 定义、3 头 inline、9 宏实例对应 64 库存行、64 个专属报告单元和 64 个真实 Reviewed[x]，52 配对声明去重；六向差集仅限文档为空。本次组 +1、键 +64、组外片及 known/Reviewed/Confirmed/NotImplemented 均 +0。
  - [ ] R05/D05 整组覆盖与支持验收：[组父框](../../checklists/m01-av/checklist-002.md#L51)未勾；I005、S001–S005、实际生成/配置及候选双向闭包仍待证，不阻塞下一有限组。
- [ ] R06 完整对账父门：E01–E08（8组）；宏/inline 沿原键，整组支持、实际配置与候选双向闭包仍待证，不勾。
  - [x] R06 有限文档汇总门：[八组汇总](../../reviews/m01-av/stage2-reconciliation-r06.md)已落盘并全文回读，8 组 13 个唯一物理 fileId、225 个既有键；调度只见[动态索引](../../reviews/m01-av/index.md)。
  - [x] R06/E01 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r06-e01.md)已落盘并全文回读；五页库存、26份报告128专属段、六页128真实框正反对应；20仅声明、M08/M11支持不重计。
  - [ ] R06/E01 整组覆盖与支持验收：实际配置、声明定义 owner 与候选双向闭包仍 Unknown / NeedsEvidence，不勾。
  - [x] R06/E02 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r06-e02.md)已落盘并全文回读；两页库存、15份报告21专属单元、21真实框正反对应；12配对声明去重。
  - [ ] R06/E02 整组覆盖与支持验收：I001、S001–S004、实际配置及候选双向闭包仍待证，不勾。
  - [x] R06/E03 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r06-e03.md)已落盘并全文回读；16 键与 7 报告/16 专属段和真实框正反对应；F036 留 E04，声明不重计。
  - [ ] R06/E03 整组覆盖与支持验收：I001、S001–S004、实际配置及候选双向闭包仍待证，不勾。
  - [x] R06/E04 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r06-e04.md)已落盘并全文回读；F036 唯一签名、报告段与真实框对应，F035 声明与 E03 宏不重计。
  - [ ] R06/E04 整组覆盖与支持验收：实际配置、I001、连续性生产消费及候选 generation 身份仍待证，不勾。
  - [x] R06/E05 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r06-e05.md)已落盘并全文回读；F031 九显式、F032 六宏逐键对应库存、报告和真实框；配对/禁复制声明与模板不重计。
  - [ ] R06/E05 整组覆盖与支持验收：I001、S001–S004、实际配置与候选双向闭包仍待证，不勾。
  - [x] R06/E06 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r06-e06.md)已落盘并全文回读；F062 七显式、F063 六宏逐键对应库存、报告和真实框。
  - [ ] R06/E06 整组覆盖与支持验收：I001、S001–S004、实际配置与候选双向闭包仍待证，不勾。
  - [x] R06/E07 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r06-e07.md)已落盘并全文回读；F053 25 键对应 25 专属报告单元及真实框，F054 声明不重计，F055 留 E08。
  - [ ] R06/E07 整组覆盖与支持验收：I001、实际配置及候选双向闭包仍待证，不勾。
  - [x] R06/E08 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r06-e08.md)已落盘并全文回读；F055 六 inline 对应库存、报告和真实框，F054 声明不重计。
  - [ ] R06/E08 整组覆盖与支持验收：I001、实际配置及候选双向闭包仍待证，不勾。
- [ ] R07 正式父门：F01–F08（8组）；支持/定义/配置与候选双向闭包未验收。
  - [x] R07 有限文档汇总门：[八组汇总](../../reviews/m01-av/stage2-reconciliation-r07.md)已落盘并全文回读；8 组、11 个唯一物理 fileId、2 个既有定义键，不勾正式父门。
  - [x] R07/F01 有限既有文档对账：[F004 短账](../../reviews/m01-av/reconciliation-r07-f01.md)已落盘并全文回读；S01–S06 正反对应，0 既有定义键，生成实体 Unknown。
  - [ ] R07/F01 正式覆盖与支持验收：实际工具、配置、生成/消费者与候选双向闭包待证。
  - [x] R07/F02 有限既有文档对账：[F005 短账](../../reviews/m01-av/reconciliation-r07-f02.md)已落盘并全文回读；S01–S06 正反对应，0 既有定义键。
  - [ ] R07/F02 正式覆盖与支持验收：实际 SDK/导入/六配置、PCH/生成消费者及双向闭包待证。
  - [x] R07/F03 有限既有文档对账：[F028 短账](../../reviews/m01-av/reconciliation-r07-f03.md)已落盘并全文回读；四分类对应，0 既有定义键，生成 Unknown。
  - [ ] R07/F03 正式覆盖与支持验收：实际 WPP 配置、工具/生成及候选双向闭包待证。
  - [x] R07/F04 有限既有文档对账：[F008–F009 短账](../../reviews/m01-av/reconciliation-r07-f04.md)已落盘并全文回读；两个 DBG 定义与库存、专属报告、真实框正反对应，F009 声明去重。
  - [ ] R07/F04 正式覆盖与支持验收：实际 DBG/WPP/SDK、生成/消费者和诊断双向闭包待证。
  - [x] R07/F05 有限既有文档对账：[F029–F030 短账](../../reviews/m01-av/reconciliation-r07-f05.md)已落盘并全文回读；五数据支持 ID 与四分类框正反对应，0 既有定义键。
  - [ ] R07/F05 正式覆盖与支持验收：实际 PCH/宏/SDK、链接消费者及候选双向闭包待证。
  - [x] R07/F06 有限既有文档对账：[F033 短账](../../reviews/m01-av/reconciliation-r07-f06.md)已落盘并全文回读；14 声明及类型汇总框正反对应，0 既有定义键。
  - [ ] R07/F06 正式覆盖与支持验收：实际 SDK/PCH/ABI、全实现/消费者及候选双向闭包待证。
  - [x] R07/F07 有限既有文档对账：[F003 短账](../../reviews/m01-av/reconciliation-r07-f07.md)已落盘并全文回读；13 条直接包含、七支持 ID 与六分类框正反对应，0 既有定义键。
  - [ ] R07/F07 正式覆盖与支持验收：实际包含/SDK/ABI/PCH、编译链接/消费者及候选双向闭包待证。
  - [x] R07/F08 有限既有文档对账：[F048–F049 短账](../../reviews/m01-av/reconciliation-r07-f08.md)已落盘并全文回读；S01–S09/D01 与六分类框正反对应，宏模板与原使用者实例去重，0 既有定义键。
  - [ ] R07/F08 正式覆盖与支持验收：实际 PCH/包含、INITGUID/.c 实体、宏/链接及 D01 定义 owner/消费者与候选双向闭包待证。
- [ ] R08 正式父门：F09–F13（5组）；F13 独立 Opaque，不填方法 0。各正式覆盖与支持验收未满足。
  - [x] R08 有限文档对账汇总门：[有限汇总](../../reviews/m01-av/stage2-reconciliation-r08.md)及 F09–F13 五份短账均已落盘并回读；5/5 有限组、7 个物理 fileId、26 既有定义键，新增组外片 0。
  - [x] R08/F09 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r08-f09.md)已落盘并全文回读；6 个既有宏实例键、七配对声明不重计。
  - [ ] R08/F09 正式覆盖与支持验收：实际分配配置、模板实例、消费者及候选双向闭包待证。
  - [x] R08/F10 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r08-f10.md)已落盘并全文回读；7 模板定义与 7 独立报告和真实框正反对应。
  - [ ] R08/F10 正式覆盖与支持验收：配置/模板实例、节点与通知对象所有权及候选双向闭包待证。
  - [x] R08/F11 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r08-f11.md)已落盘并全文回读；9 既有定义键与专属报告、真实框正反对应，九声明不重计。
  - [ ] R08/F11 正式覆盖与支持验收：共享宏/SDK/WPP、设备与输出所有权、消费者及候选双向闭包待证。
  - [x] R08/F12 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r08-f12.md)已落盘并全文回读；4 既有定义键与专属报告、真实框正反对应。
  - [ ] R08/F12 正式覆盖与支持验收：SDK/实际配置、模板实例、调用合同及候选双向闭包待证。
  - [x] R08/F13 有限既有文档对账：[短账](../../reviews/m01-av/reconciliation-r08-f13.md)已落盘并全文回读；只核 F052 物理身份、既有分类及 S01 真实框，不填方法 0。
  - [ ] R08/F13 正式覆盖与支持验收：图内容、嵌入/可执行性保持 Opaque / NeedsEvidence，来源、真实消费者及候选双向闭包待证。

<a id="b07-summary-prepared"></a>
- [x] R03/B07 有限整组既有文档汇总（R08 之外）：[组账](../../reviews/m01-av/reconciliation-r03-b07.md)已落盘并全文回读，核十二片 fileId、边界及唯一键并反查。F080 九片 98 键、F081 S001 15 键、声明配对与支持分类两片不增键。十二片 113 键归入 B07，组 +1、组外片 −12、覆盖键净增 0。B07/R03 和更高正式父门、E012/S002 支持闭包、I017、Balance/Rate 均不因此开放。[并入已交付的 R03 有限批级汇总](../../reviews/m01-av/stage2-reconciliation-r03.md)。

合计51组；物理85文件以总览和原inventory唯一fileId双向核对，不凭本计划宣布已核。

## 完成与Pending分离

- 静态Reviewed且mapping/finding为NeedsEvidence的方法：真实键、报告、Reviewed框和去重证据一致时，可列“既有静态交付账完成”；不等于问题验收关闭，不改成Passed/Equivalent/Confirmed。
- 仅声明/纯虚及支持分类：有报告和真实分类框可列“分类账完成”，不增加定义known/Reviewed；实现owner/消费者仍可Pending。
- 未读报告、未调查定义/配置分支、生成实体、候选新增或反向闭包：保持未核/Pending，不能勾本批完整对账门或组父验收；可先交付有限短账及差集。
- [ ] 声明定义owner与消费者支持闭包验收：Pending。
- [ ] 宏/生成实体、SDK/实际编译链接/PCH配置及完整分母：Pending / Unknown。
- [ ] 原→候选、候选→原逐项双向覆盖验收：Pending / NeedsEvidence。
- [ ] F13图内容/嵌入可执行性/来源与消费者：Opaque / NeedsEvidence。
- [ ] M01第二阶段父验收：仅全部实际子门满足后可勾；静态账完成不能替代上述Pending门。
- [ ] 全13模块第二阶段全完且另获授权后方可解锁第三阶段；此前Stage3GlobalLocked，不修复。

完整分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun。本次仅文档，不委派、不运行终端脚本、不改源码。
