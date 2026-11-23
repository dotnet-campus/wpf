# R03/B02：Optional 七模板键有限既有文档对账

[唯一动态索引](index.md) · [阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [物理队列](../../plans/m01-av/queue-b.md)

## 范围、输入与边界

“Balance 优先”是错误，优先完成阶段二，修复属于阶段三；Stage3GlobalLocked保持，全部13模块第二阶段全完且另获授权前不修复。本次只核既有文档，不读原/候选源码补证、不重审方法、不子委派。遵循Docs入口、workflow/review-rules及checklists/rules，状态正交、有限子门与完整父门分开。

已全文读取[库存1](../../inventory/m01-av/methods-b02.md):1–12、[库存2](../../inventory/m01-av/methods-b02-002.md):1–13、[类型/配置去重](../../inventory/m01-av/types-b02.md):1–31、[真实框](../../checklists/m01-av/methods-b02.md):1–22、下列三报告全文（29/36/40行），并经报告链接全文读取[I014](../../issues/m01-av/M01-AV-I014.md):1–42。已读前序[B01账](reconciliation-r03-b01.md)，不重做B01。下一B03只核队列、类型及库存入口/报告链接，不核报告正文或真实框。

原根S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；七键物理owner均M01-F047 / S+playerstate.inl。F046 / S+playerstate.h仅声明/包含支持，沿B01去重。以下位置及语义只转录既有报告，不代表本次读源码。七行均SourceLocated / Reviewed / RelatedCandidate，mapping及finding NeedsEvidence，关联I014；真实框均[x]。实际配置、实例和候选全量覆盖仍Unknown。

## 七键正向核对及专属报告反查

| methodId（前缀M01-F047-） | 完整签名 | inl定义 / F046声明；条件 | 专属报告与证据范围 | 库存 / 真实框 |
|---|---|---|---|---|
| M001 | `template<class T> inline Optional<T>::Optional()` | 28–33及37–42 / h:49–50；K与else两体 | [M001](M01-B02-M001.md):3–25；Source配置/有效位与payload初始化；Candidate字段28/31/33–35、构造/Create132–145及BeginOpen152–165有限上下文；初始化异常/直接观察边界独立列出 | 页1 Reviewed / 框:6 [x] |
| M002 | `template<class T> inline Optional<T>::Optional(T value)` | 48–55 / h:52–55；default，不在K分支内 | [合页1](M01-B02-M002-M004.md):6–14独立M002段；Source按值/先有效位再复制；Candidate28/31/33–35、191–198、307–324；实际实参/调用边未闭合 | 页1 Reviewed / 框:7 [x] |
| M003 | `template<class T> inline Optional<T>& Optional<T>::operator=(__in T value)` | 59–71 / h:57–61；default | [合页1](M01-B02-M002-M004.md):16–24独立M003段；Source先payload再valid、返回自身；Candidate191–198、312–313、331–334；UpdateState319–366与cpp211隐式Optional复制不是本T重载 | 页1 Reviewed / 框:8 [x] |
| M004 | `template<class T> bool Optional<T>::DoesMatch(T value) const` | 84–93 / h:63；default | [合页1](M01-B02-M002-M004.md):26–34独立M004段；Source无效通配/短路与按值参数；Candidate193、315–324、160–162只为责任关联，实际模板调用边待证 | 页2 Reviewed / 框:9 [x] |
| M005 | `template<class T> T Optional<T>::ApplyAsMask(T value) const` | 105–121 / h:65；default | [合页2](M01-B02-M005-M007.md):6–16独立M005段；Source有效payload优先、非消费式；WmpStateEngine.h688–717/cpp1915–1946音量调用；Candidate191–198、331–334、399不证明mask恢复闭包 | 页2 Reviewed / 框:10 [x] |
| M006 | `template<class T> bool operator==(__in Optional<T>& o1, __in Optional<T>& o2)` | 132–140 / h:97–101；default | [合页2](M01-B02-M005-M007.md):18–28独立M006段；Source双valid比较/NaN；playerstate.cpp252–264及PostSeek2340–2381；Candidate307–324、390–435非已证同层比较 | 页2 Reviewed / 框:11 [x] |
| M007 | `template<class T> bool operator!=(__in Optional<T>& o1, __in Optional<T>& o2)` | 151–158 / h:103–107；default | [合页2](M01-B02-M005-M007.md):30–38独立M007段；Source严格取反M006而非T的!=；Candidate407–419、331身份/存在性/时间戳判断不是模板不等映射 | 页2 Reviewed / 框:12 [x] |

K=`((defined(_PREFIX_)) || (defined(_PREFAST_))) && (_MSC_VER < 1400)`。M001的K体仅初始化m_isValid(false)，else体还m_value()；配置适用性Unknown。default表示既有types未列额外本地函数分支，不是实际预处理配置已证。

反向核对：首报告一个专属签名；合页1三个methodId标题和各自Source/Candidate/差异待证；合页2亦三个独立段，不能以三份文件算三方法。真实框:6–12恰七项，逐项回连完整签名、同一F047 owner及报告专属段；两个自由模板比较保留非const引用/SAL，不能漏计或改写签名。报告中的外部消费者和候选片段不额外计审。

## 两配置体、声明与B01边界

- 沿既有库存口径：七唯一模板方法键、八物理体。M001键承载K/else两互斥配置体，本次不新造第八methodId或增加known/Reviewed；八体不是八实例或已证八种运行配置。配置维度展开与实际适用性仍Unknown。
- M001–M003显式inline，M004–M007为头包含模板定义；不因无inline关键字排除。隐式特殊成员、模板实参实例及SAL不另造手写定义键。
- F046 h:49–65五成员声明、97–107两自由模板声明回连F047；h:177包含点不改变物理owner，也不因多消费者重复计数。ActionState枚举、Optional字段/类型沿B01支持记录，不新计类型或方法。
- F046 OptionalString四声明对应F045-M001–M004；PlayerState五公开成员声明及比较/AreStringsEqual对应F045-M005–M012，全部属于B01十二定义。Optional模板比较不与PlayerState自由比较合并。
- F046 h:149–156 private复制/赋值为DeclarationOnly / NonCopyableSupport，不造可执行定义或Reviewed框。UpdateState及playerstate.cpp211的Optional到Optional隐式复制不是M003的T重载；外部调用证据不扩大B02。

## 双向差集（仅已读文档集合）

D=两页库存定义键，R=三报告七专属段键，C=真实Reviewed[x]键；按物理owner、完整签名及所记条件体归一，methodId不是报告批号。

- D = R = C = {M01-F047-M001…M01-F047-M007}，每集合七唯一键。
- D−R=∅，R−D=∅；D−C=∅，C−D=∅；R−C=∅，C−R=∅。
- 已读集合未见重复键、无owner报告或悬空[x]。M001两体均在同一专属段和同一真实框显式记录；F046声明及B01定义不进入本组集合。
- 空差集不证明源码无遗漏、配置/生成完备、模板实例穷尽或候选覆盖。原→候选、候选→原差集Pending / NeedsEvidence；CandidateOnly全量Unknown，不能填0。

## 质量差异、I014与未满足子门

| 登记 | 可验证入口与不足 | 处置/下一最小证据 |
|---|---|---|
| Q01 | types:25为清单时点known349/Reviewed342；M001尾343/349、合页1尾346/349、合页2及库存/I014当前349/349，旧下一M002/M005/B03 | 历史时点摘要不作为现行调度；局部现行计数只认index 1026/1026，不重写旧报告 |
| Q02 | I014:26仍owner=M001的早期尾文，与:5当前owner=M001–M007并存 | 按当前段及七专属报告回连；旧owner非排除其余六键的依据，不修旧问题单或确认缺陷 |
| Q03 | 真实框:19“七方法全部静态交付及文档双向对账完成”仍空，:16–18支持/映射/初始化验收及:20完整组验收均空 | 既有七方法框确为[x]；本次仅在本账/阶段二计划勾有限对账子门，保留原复合父支持区未勾，不把有限文档账冒充完整闭包 |
| E01 | M001两配置初始化、公开payload直接读取与T初始化/复制/比较副作用/异常；实际实参调用闭包未知 | NeedsEvidence；I014未勾动作要求枚举实例/有效位保护与直接访问、核旧分析器/编译器/SAL适用，未声称静态取证穷尽 |
| E02 | M004无效通配、M005音量mask优先级/设置恢复、M006/M007 seek比较/NaN/时间单位和状态责任层未配对 | NeedsEvidence；后续独立授权需实际调用前后合同及候选创建/重置/消费配对，本轮不补证、不认定缺实现 |
| E03 | I014 CandidateOnly台账仅构造/Create132–145、BeginOpen150–210、ObserveOpenAsync295–345片段、音频390–435片段；部分完整体未审 | 候选双向闭包Pending / Unknown；不能将构造资源创建、锁/代际调度或身份比较整体映射模板，也不计入原分母 |
| E04 | types/框支持闭包未勾；预处理、SDK/SAL/PCH/生成、实例可达性及实际编译链接配置未证 | Pending / Unknown；无本地生成宏是既有有限文档结论，不足以填全域生成实体0；完整父门保留 |

I014保持NeedsEvidence、验收待证、Confirmed0、NotImplemented0；未新增或关闭问题。物理库存不在本次输入中，未重核F047物理登记状态，填Pending，不沿B01的F045/F046登记推断F047。报告的Source/Candidate段存在只证明既有交付可追溯，不升级Equivalent/Passed。

## 交付门、运行与唯一下一

- [x] R03/B02七库存键↔三报告七专属段↔七真实Reviewed[x]有限文档对账交付；落盘后全文回读。
- [ ] B02完整支持/实际配置/实例/候选双向覆盖及I014待证验收：Pending / Unknown / NeedsEvidence。
- [ ] R03完整批、M01及全13模块第二阶段父门：未满足；Stage3GlobalLocked保持。

B02仍7/7；本次新增known0/Reviewed0，M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。有限账累计十二组202键（此前十一组195+本组7），51组余39组未核；八物理体不作为第八键累加，85物理文件不宣称全覆盖。

| x86 managed | x64 managed | x86 native | x64 native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

本次源码读取/修改、构建/测试/发布/运行、终端/shell/脚本、沙箱、子委派均0；不整理/清理/盘点artifacts，不改输出配置。

唯一下一有限任务：R03/B03既有文档对账，F058 SharedState.cpp M001–M028共28定义，F059 SharedState.h的28配对声明/包含支持去重，Optional模板owner仍F047不转移。明确输入：inventory/m01-av/methods-b03.md、methods-b03-002.md、types-b03.md；checklists/m01-av/methods-b03.md；十一报告M01-B03-M001.md、M01-B03-M002-M006.md、M01-B03-M007-M011.md、M01-B03-M012-M016.md、M01-B03-M017.md、M01-B03-M018.md、M01-B03-M019.md、M01-B03-M020.md、M01-B03-M021.md、M01-B03-M022-M026.md、M01-B03-M027-M028.md；经报告链接定位I013关联入口。仅核库存/类型/队列入口及报告链接，报告正文、真实框与关联问题本批未核，不预判差集。

交付source-audit/reviews/m01-av/reconciliation-r03-b03.md：逐键核完整签名/条件/物理owner、库存、28专属报告段和28真实框，列D/R/C双向差集、声明/外部模板去重与不足；全文回读并最小同步index、阶段二计划及current导航。仅勾有限子门，不增加known/Reviewed、不解除完整父门；四格NotRun，继续阶段二，不转Balance/Rate或阶段三修复。
