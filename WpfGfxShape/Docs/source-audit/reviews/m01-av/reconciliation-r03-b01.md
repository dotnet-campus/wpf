# R03/B01：playerstate 十二定义有限既有文档对账

[唯一动态索引](index.md) · [阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [物理队列](../../plans/m01-av/queue-b.md)

## 范围、输入与判定边界

用户纠正：“Balance 优先”是错误，优先完成阶段二，修复是阶段三的事情。本次仅既有文档对账，不重审方法，不读原/候选源码，不补证或修复；不子委派。Stage3GlobalLocked保持，全部13模块第二阶段全完且另获授权前不修复。

已完整读取[库存1](../../inventory/m01-av/methods-b01.md)、[库存2](../../inventory/m01-av/methods-b01-002.md)、[类型/去重](../../inventory/m01-av/types-b01.md)、[真实框1](../../checklists/m01-av/methods-b01.md)、[真实框2](../../checklists/m01-av/methods-b01-002.md)，及下列8份完整报告（合页按段补读至51行末）。物理登记另只核[files-002](../../inventory/m01-av/files-002.md):1–16；不宣称全页或全85文件重核。文档编辑遵循Docs入口、workflow/review-rules及checklists/rules：有限页、正交状态、父门不随子项勾、落盘回读。

原根S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。以下12键物理owner均M01-F045 / S+playerstate.cpp，条件均default；types记F045/F046无本地#if函数分支。实际预处理、WPP、SDK/PCH/编译链接配置仍Unknown，此处不是源码全配置证明。F046 / S+playerstate.h仅配对声明/支持；F047 / S+playerstate.inl归B02。

全部12行库存均SourceLocated / Reviewed / RelatedCandidate，mapping/finding NeedsEvidence；两页均为真实Reviewed[x]。表中报告链接逐一回连同一methodId、完整签名、定义与声明位置；报告中的上下文方法不额外计审。候选行号仅转录既有报告证据范围，不代表本次核读候选。

## 十二键正向核对及报告反查

| methodId（前缀M01-F045-） | 完整签名 | cpp定义 / F046声明 | 专属报告及证据段 | 库存 / 真实框 |
|---|---|---|---|---|
| M001 | `OptionalString::OptionalString(void)` | 42–47 / 81 | [M001](M01-B01-M001.md)“原体局部明确”“候选局部与跨层待证分开”：invalid/NULL初值；候选字段25/28/31–39、构造/Create132–145仅责任关联 | Reviewed / [x]页1 |
| M002 | `OptionalString::~OptionalString()` | 59–64 / 83 | [M002](M01-B01-M002.md)“原方法及必要上下文”“候选定位与有界映射”：数组释放；候选1–65、132–225、819–942，明确FreeIdentityAsync未读全 | Reviewed / [x]页1 |
| M003 | `bool OptionalString::DoesMatch(PCWSTR value) const` | 77–85 / 85–88 | [M003](M01-B01-M003.md)“原体与源局部精确事实”“候选实际字符串、缓存与错误”：invalid短路、字符串规则；候选19–39、152–219 | Reviewed / [x]页1 |
| M004 | `HRESULT OptionalString::ApplyAsMask(__in PCWSTR uri, __deref_out PWSTR *pRet) const` | 98–119 / 90–94 | [M004](M01-B01-M004.md)“原体及精确源事实”“候选实际字符串、缓存、错误与待证”：mask与分配失败/别名边界；候选19–39、152–219 | Reviewed / [x]页1 |
| M005 | `PlayerState::PlayerState(void)` | 135–141 / 125 | [M005](M01-B01-M005.md)“原体及生命周期”“候选事实与NeedsEvidence”：NULL后Clear、seek构造分支；候选6–55、132–145、152–219 | Reviewed / [x]页1 |
| M006 | `PlayerState::~PlayerState(void)` | 152–159 / 126 | [M006](M01-B01-M006.md)“完整原体与所有权边界”“候选完整退役路径及差异”：URL释放；候选19–55、132–145、152–219、819–863、892–896、920–948 | Reviewed / [x]页1 |
| M007 | `void PlayerState::Clear(void)` | 170–185 / 128–131 | [M007](M01-B01-M007.md)“完整原体与必要调用上下文”“候选完整清理路径”：seek未写/音量覆盖边界；候选19–55、152–231、819–863、892–896 | Reviewed / [x]页2 |
| M008 | `HRESULT PlayerState::Copy(__out PlayerState *dst) const` | 197–217 / 133–136（声明无参数名） | [合页](M01-B01-M008-M012.md)独立M01-F045-M008段：Source/Candidate/语义差异与未知；URL深复制及部分更新，候选19–55、152–219、819–863 | Reviewed / [x]页2 |
| M009 | `void PlayerState::DumpPlayerState(__in UINT uiID, __in char *description) const` | 220–242 / 138–142 | [合页](M01-B01-M008-M012.md)独立M01-F045-M009段：Source/Candidate/语义差异与未知；日志字段与宏配置，候选115–130仅诊断关联 | Reviewed / [x]页2 |
| M010 | `bool operator==(__in PlayerState &ps1, __in PlayerState &ps2)` | 252–264 / 161–164 | [合页](M01-B01-M008-M012.md)独立M01-F045-M010段：Source/Candidate/语义差异与未知；全状态精确比较，候选19–55、152–219、819–863不证明整体映射 | Reviewed / [x]页2 |
| M011 | `bool operator!=(__in PlayerState &ps1, __in PlayerState &ps2)` | 274–280 / 166–169 | [合页](M01-B01-M008-M012.md)独立M01-F045-M011段：Source/Candidate/语义差异与未知；M010取反，候选BeginOpen/BeginClose及221–231非全状态取反映射 | Reviewed / [x]页2 |
| M012 | `bool AreStringsEqual(__in_opt const wchar_t *s1, __in_opt const wchar_t *s2)` | 290–308 / 171–175 | [合页](M01-B01-M008-M012.md)独立M01-F045-M012段：Source/Candidate/语义差异与未知；NULL/wcscmp边界，候选152–219中160–162仅比较切面 | Reviewed / [x]页2 |

反向实际检查：M001–M007七份报告各有一个对应唯一实体与专属证据段；合页有M008–M012五个完整签名标题及各自Source/Candidate/未知段，不将一合页当一方法。页1六个[x]、页2六个[x]逐键均能回连库存和上述专属段；M010/M011/M012是自由函数，不能因无类owner被排除。

## F046声明/支持与跨组去重

- F046配对声明12处仅交叉引用F045的12定义，不新增known或Reviewed。M008声明无参数名不是另一个重载；保留定义签名中的dst。SAL、const、指针/引用及自由函数限定均按既有库存保留。
- F046 h:149–151 `PlayerState::PlayerState(__in PlayerState&)`、153–156 `PlayerState& PlayerState::operator=(__in PlayerState&)`：private DeclarationOnly / NonCopyableSupport；h:145–147要求使用Copy。不是定义，不造Reviewed框，不计入12。
- h:26–36 ActionState::Enum、43–66 Optional、76–95 OptionalString、115–159 PlayerState以及h:158常量/字段作为类型/数据支持；不是额外函数。types称F046本地函数体0、方法生成宏实例0，此为既有文档结论，不是本次源码证明。
- h:177包含F047；七模板签名归B02：Optional默认构造、有参构造、赋值、DoesMatch、ApplyAsMask及Optional的两个自由比较模板。与F045的OptionalString/PlayerState签名不同，不因名称相同合并，也不因包含者多次计数。
- F047默认构造条件`((defined(_PREFIX_)) || (defined(_PREFAST_))) && (_MSC_VER < 1400)`与else是同签名配置体；七键/八物理体沿B02现有口径，配置适用性Unknown。本次不审B02报告、不核其真实框，不增加B01定义数。
- CopyHeapString、AreStringsEqual调用上下文、WMP状态线程调用片段及候选构造/关闭/释放仅按报告原有边界支持，不在B01重复造上下文方法键。M012作为本组真实定义仍独立保留。

## 双向差集（仅限已读文档键集合）

令D为两页库存定义集合、R为8报告的专属方法段集合、C为两页真实Reviewed[x]键集合；归一键包含物理owner、限定类型/自由函数、完整签名及default条件，沿既有methodId回连，不拿批号代替methodId。

- D = R = C = {M01-F045-M001…M01-F045-M012}，每个集合12唯一键。
- D−R = ∅，R−D = ∅；D−C = ∅，C−D = ∅；R−C = ∅，C−R = ∅。
- 已读集合内重复键、无owner报告、悬空[x]均未见；12个F046配对声明不进入D/R/C，两个private仅声明、F047七键均不混入本组。
- 这些空差集不证明源码无遗漏、实际配置/生成实体完备或候选全量覆盖；未调查集合不能填0。原→候选与候选→原差集仍Pending / NeedsEvidence，CandidateOnly全量Unknown。

## 质量差异与未满足子门（只登记，不修复）

| 登记 | 可验证既有文档差异/不足 | 处置与下一最小证据 |
|---|---|---|
| Q01 | files-002:9–10仍F045/F046 NE、P、待建；与两页12 Reviewed及types已展开登记不一致 | 物理登记质量待处理；本次不改库存原页，不把NE/P当作十二方法未审或完整物理验收通过 |
| Q02 | types-b01“初始全部NotReviewed、Reviewed仍330”；库存尾部342/342，早期M001/M002/M007报告331/332/337及旧下一方法 | 历史时点摘要，非现行调度；现行只认index局部1026/1026。本次新增known0/Reviewed0，不重写历史报告 |
| Q03 | M002上下文CopyHeapString为96–140，M004/M006为96–135，合页M008为96–136；M010的Optional比较上下文为inl132–143，而types-b01/B02定义定位132–140 | 支持“完整体”与上下文口径未统一，精确证据范围NeedsEvidence；不读源码裁决，不影响本组定义键对账，留后续授权处理 |
| Q04 | 合页M009记录日志格式含特殊#文本并明确未编译；LogAVDataX宏展开及有效seek格式化未知 | 实际配置/生成/编译有效性Unknown；不解释为已确认语法缺陷，不修复、不运行 |
| E01 | M001–M004实例可达性、valid-null、输出初始化/别名、OOM及所有权闭包未证；M002候选释放上下文刻意未读全 | NeedsEvidence；后续独立授权先核实际消费者/寿命合同，不能从候选无同名方法推缺实现 |
| E02 | M005–M008状态层、音量单位/覆盖、seek持久性、复制部分失败及终结时序未配对 | NeedsEvidence；缺实际调用前后合同与候选跨层配对，不由字段名/数值推等价或违约 |
| E03 | M009诊断合同、M010–M012整体状态比较/浮点与NUL输入域、异步早退关系未闭合 | NeedsEvidence；诊断和输入域/调用切面需后续取证，本轮仅登记 |
| E04 | precomp.hpp、playerstate.tmh/WPP、SAL、IFC/RRETURN、日志、分配器/字符串库支持与SDK/PCH/实际配置、生成及模板实例闭包未证 | Pending / Unknown；未读支持与消费者不能凭本地无分支填0；B01完整验收保持未勾 |

没有从上述缺口新增Confirmed或NotImplemented，也不关闭已有问题。报告Source/Candidate段的存在只证明既有静态交付可追溯，不证明所有支持体或映射证据充分。

## 交付门、运行与唯一下一有限任务

- [x] R03/B01十二定义的既有库存↔8报告12专属段↔12真实Reviewed[x]有限文档对账完成；本报告落盘后全文回读。
- [ ] B01完整支持/实际配置/生成/候选双向覆盖及待证验收：Pending / Unknown / NeedsEvidence。
- [ ] R03完整批、M01及全13模块第二阶段父门：未满足，不勾；Stage3GlobalLocked。

B01仍12/12；M01局部Reviewed1026/known1026不变，不代表全项目。有限账累计十一组195键（此前十组183+本组12），51组余40组未核；不等于85物理文件全覆盖，完整分母Unknown / MethodInventoryIncomplete。

| x86 managed | x64 managed | x86 native | x64 native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

本次源码读取/修改、构建/测试/发布/运行、终端/shell/脚本、沙箱、子委派均0；不整理/清理/盘点artifacts，不改输出配置。本任务无需沙箱；后续若另获授权，回传仅显式Results或TestResults，禁止全目录回拉。

唯一下一：R03/B02有限既有文档对账，F047 playerstate.inl M001–M007七模板键/八物理体（默认构造两配置体），F046仅声明/包含支持。输入为inventory/m01-av/[methods-b02.md](../../inventory/m01-av/methods-b02.md)、[methods-b02-002.md](../../inventory/m01-av/methods-b02-002.md)、[types-b02.md](../../inventory/m01-av/types-b02.md)，checklists/m01-av/methods-b02.md，以及三份既有报告M01-B02-M001.md、M01-B02-M002-M004.md、M01-B02-M005-M007.md和I014关联入口（由报告链接定位）。仅本次核了库存/类型入口及报告文件名，报告正文/真实框/I014尚未核。

交付reconciliation-r03-b02.md：逐键核完整签名、条件体、owner、库存、七专属证据段与七真实框并双向差集；七键与八物理体、F046声明及B01比较算符分别去重，I014及未知只登记、不补证或修复。落盘全文回读并同步唯一index/本计划，仅勾有限子门，known/Reviewed不增，四运行格NotRun。继续阶段二，不转Balance/Rate核实或阶段三修复。
