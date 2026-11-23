# R03/B05：WmpStateEngineProxy 声明与支持有限文档对账

[唯一动态索引](index.md) · [阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [队列](../../plans/m01-av/queue-b.md) · [B04基线](reconciliation-r03-b04.md)

## 范围与证据

仅核既有文档，不重审源码或候选。已全文核读[库存1](../../inventory/m01-av/methods-b05.md)15行、[库存2](../../inventory/m01-av/methods-b05-002.md)12行、[类型与去重](../../inventory/m01-av/types-b05.md)19行、[真实签名框](../../checklists/m01-av/methods-b05.md)25行、[队列B](../../plans/m01-av/queue-b.md)20行、下表四报告（31、19、43、51行）及经报告关联的[I016](../../issues/m01-av/M01-AV-I016.md)38行。另核物理库存47–49、动态基线和适用流程/清单规则。以下源码与候选行域仅为既有文档记载，不是本次源码读取或运行证据。

- **F083/B05 · WmpStateEngineProxy.cpp**：类型页记1–23为`precomp.hpp`和`MtDefine(WmpStateEngineProxyItem, Mem, "WmpStateEngineProxyItem")`支持，无手写函数体；无手写体不等于生成体为零。实际预编译头、计量定义/链接与消费范围仍Unknown。
- **F084/B05 · WmpStateEngineProxy.h**：类型页记1–127，类模板七成员声明、命名空间两自由函数模板声明（逐项见下表），126包含inl；包含者、声明及`Method`别名不是定义。`STDMETHOD`/`STDMETHODIMP`合为同一M007。其余声明宏、基类与引用支持不冒充定义。
- **F085/B06 · WmpStateEngineProxy.inl**：九个显式模板定义均只归此物理owner；B05为声明转引，历史B05报告名及清单名不改变归属。九键不进入B05累计，不代替B06的有限对账或完整验收。

## 九声明回连与反查（全部为F085/B06转引键）

每行键前缀`M01-F085-`。`T=WmpStateEngineProxyItem<Class, Datatype>`；M001–M007的完整模板前缀均为`template <typename Class, typename Datatype>`，`Method=HRESULT (Class::*)(Datatype)`。M008/M009的`Method`是各自模板参数，不套用成员别名。两页库存记无本地条件分支，归一以无本地#if记载为限；实际配置/实例Unknown。原文件均在`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`，候选行域简写Identity=`IndependentMediaIdentity.cs`、Thread=`StateThread.cs`。九键库存均SourceLocated / Reviewed、RelatedCandidate，mapping/finding均NeedsEvidence。

| 键 | 签名（成员前缀见上） | F084 h / F085 inl | 报告专属段及证据边界 | 库存 / 真实框行 |
|---|---|---|---|---|
| M001 | `T::WmpStateEngineProxyItem(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)` | 42–49 / 30–49 | [构造](M01-B05-M001.md):3–27；值与三处持有，Identity132–145/915–948、Thread74–107只是相关责任；别名、复制及失败交接未证 | 页1 / 5 [x] |
| M002 | `T::~WmpStateEngineProxyItem(void)` | 51–54 / 60–74 | [析构](M01-B05-M002.md):3–17；释放两槽与非空句柄，Identity915–948、Thread74–107不等同本析构；最终线程和数据所有权未证 | 页1 / 6 [x] |
| M003 | `void T::Run(void)`（override） | 72–76 / 86–110 | [三方法](M01-B06-M003-M005.md):5–15；先写结果再通知，Thread143–168的Run/Dispose及Identity关闭任务未映射每调用结果槽 | 页1 / 7 [x] |
| M004 | `void T::Cancel(void)`（override） | 78–82 / 121–147 | 同三方法:17–27；shutdown结果、两槽释放再通知，原队列505–557摘链/取消；候选关闭/残项Dispose不证明取消结果及唤醒 | 页1 / 8 [x] |
| M005 | `bool T::IsAnOwner(__in IUnknown *pIUnknown)`（override） | 84–88 / 158–183 | 同三方法:29–39；规范IUnknown/取消筛选，Identity898–912公开QI不证明owner键和选择集合 | 页1 / 9 [x] |
| M006 | `HRESULT T::CallMethod(__in bool waitForCompletion)` | 56–60 / 194–260 | [四方法](M01-B06-M006-M009.md):5–15；事件/入队失败、同步INFINITE、异步读结果，Thread74–86/143–168和Identity关闭任务不是精确等待对应 | 页2 / 12 [x] |
| M007 | `HRESULT T::HrFindInterface(__in REFIID riid, __deref_out void **ppv)` | 67–70 / 271–280 | 同四方法:17–23；派生hook拒绝接口，Identity898–912是公开QI，基类分工及ABI需证 | 页2 / 13 [x] |
| M008 | `template <typename Class, typename Method, typename Datatype> HRESULT WmpStateEngineProxy::CallMethod(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)` | 104–113 / 291–321 | 同四方法:25–35；同步工厂及Shutdown别名双槽，Identity819–862/892–895/920–948不证明返回执行HRESULT及最终释放 | 页2 / 14 [x] |
| M009 | `template <typename Class, typename Method, typename Datatype> HRESULT WmpStateEngineProxy::AsyncCallMethod(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)` | 115–123 / 332–362 | 同四方法:37–47；异步工厂与两状态调用实例，Thread74–86/143–168及Identity关闭/最终释放不证明相同结果或完成边界 | 页2 / 15 [x] |

D=两页库存九键，R=四报告1+1+3+4个专属段的九键，C=真实签名框5–9及12–15的九键；以物理owner、限定完整签名及所记条件归一。正向逐声明回连，反向逐报告段与逐勾选回连，均为`M01-F085-M001–M009`，无重复项或悬空报告/框。D−R=∅、R−D=∅、D−C=∅、C−D=∅、R−C=∅、C−R=∅；仅对这组转引文档成立。F083支持、F084声明及生成/实例未知项不进D/R/C；不据此宣称B05物理范围零方法或B06全量完成。

## 差异、支持去重与缺证

| 项 | 证据与处置 |
|---|---|
| Q01 报告指向 | 真实框11行把M003–M005与末四方法报告并列；反查前三段实际在三方法报告，后四段在四方法报告。I016中段正确链接前三段。登记链接表述差异，未发现缺键或错误owner，不改原记录。 |
| Q02 状态时点 | 类型页393/402与九未审、报告逐批历史计数、I016:30的398/402及5/9不是当前计数或调度；两页库存和I016置顶末四阶段确认该局部清单9/9。402是历史登记口径，M01当前局部统计以动态索引1026/1026为准。历史“下一B07”不覆盖当前覆盖对账续接。 |
| Q03 物理/注释 | [物理库存](../../inventory/m01-av/files-002.md):47–49仍NE/P/待建，与既有详细分类进度不同；本次不改登记。M005专属报告指出inl152注释误称Cancel，以签名和定义键为准，不读改源码。 |
| E01 生成与实际配置 | `DECLARE_COM_BASE`、`DECLARE_METERHEAP_CLEAR`、`MtExtern`/`MtDefine`、precomp、CMILCOMBase/CStateThreadItem、SDK ABI与THR/IFC/IFCOOM/EXPECT/RRETURN/RIP/ReleaseInterface是支持；需逐生成实体、precomp/实际编译链接、诊断分支及基类公开QI到hook证据。集合Unknown，不判零或自动加键。 |
| E02 实例与持有 | Shutdown、EvrReachedState、ScrubSampleComposited是有限消费者，不是新增定义；两槽可别名但引用不折叠。需实际实例/配置、Datatype复制及隐式销毁、工具清零合同、分配/投递失败与最终释放线程配对。实例全集、隐式体及可达性Unknown，不重复计模板/实例。 |
| E03 等待、结果与取消 | 需配对完成事件发布、等待失败分支、同步结果/异步返回、取消筛选和未来投递、队列引用与释放；D线程证据只转引，不新增owner。不以候选队列信号、Join、关闭任务或Dispose充作同一逐调用合同。 |
| E04 候选双向覆盖 | 原→候选的代理/规范owner/QI hook与执行结果/完成映射未建立；候选→原及CandidateOnly全集Unknown，不能填零。需逐实际调用、实例与候选反向键补证；不由现有两个文件入口判等价、不等价或NotImplemented。 |

I016全文已核，M001初次关联、M002报告关联、M003–M005中段及M006–M009当前段均可追溯；I016仍NeedsEvidence、验收待证，Confirmed0、NotImplemented0。不新增或关闭问题，不把历史当本次证据。

## 门禁、统计与唯一续接

- [x] R03/B05有限既有文档声明/支持账：F083/F084分类及F085九键转引核对；仅本子门完成。
- [ ] B05完整支持/生成/配置/实例/候选双向覆盖及I016验收：Pending / Unknown / NeedsEvidence。
- [ ] B06、R03完整批、M01及全13模块阶段二父门：未完成；Stage3GlobalLocked保持。Balance/Rate不在本批。

累计有限账14组→15组，计入方法/配置键246→246（B05新增计入0，九键保留F085/B06），51组余37→36；85物理文件不宣称全部核完。M01局部Reviewed1026/known1026不变（新增Reviewed0/known0），完整分母Unknown / MethodInventoryIncomplete。九键既有静态9/9不变。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

不读改源码、不构建/测试/发布/运行、不使用终端/脚本/沙箱、不委派、不处理artifacts或输出配置。严格合同不变：父零gfx，各业务独立进程唯一gfx，冻结程序/runtime/输入/配置/调用顺序相同，角色只区分DLL与证据目录，无fallback或候选补偿；本次不运行对照。

唯一下一 **R03/B06 · F085 WmpStateEngineProxy.inl 有限既有文档定义对账**。以后续独立B06短账按物理owner承接同九键、四报告及真实框，见[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)；复用既有登记，不新增known/Reviewed，不把本页转引当B06交付。本次不执行B06、不提前勾其门。
