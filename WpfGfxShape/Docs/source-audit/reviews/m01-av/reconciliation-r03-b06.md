# R03/B06：F085 WmpStateEngineProxy.inl 有限既有文档定义对账

[唯一动态账](index.md) · [阶段二计划](../../plans/m01-av/stage2-reconciliation.md) · [B05声明与支持账](reconciliation-r03-b05.md)

## 物理归属与输入

本次只核既有文档，不重新读取原版或候选源码。按[队列B](../../plans/m01-av/queue-b.md)B06行、[物理库存](../../inventory/m01-av/files-002.md)49行和[类型页](../../inventory/m01-av/types-b05.md)核实：`core/av/WmpStateEngineProxy.inl`唯一fileId为M01-F085，定义owner为F085/B06；类型页记前序实读1–363行。F083/B05是precomp和MtDefine支持，F084/B05是七成员及两自由函数模板声明、126行包含inl。B05短账对它们的转引不计定义，不代替本次物理owner对账。

全文核读两页库存、类型页、真实签名框、队列B、下列四报告及其关联[I016](../../issues/m01-av/M01-AV-I016.md)，并核B05短账和物理库存F085行。下列行域是既有文档记录，不是本次源码取证。

## 从定义到库存、报告、真实框及反查

键前缀`M01-F085-`。`T=WmpStateEngineProxyItem<Class, Datatype>`；M001–M007均有`template <typename Class, typename Datatype>`，成员`Method=HRESULT (Class::*)(Datatype)`；M008/M009的`Method`是独立模板参数。库存记无本地条件分支，实际配置仍Unknown。M003–M005的override为声明属性；M007的STDMETHOD/STDMETHODIMP归一到同一键。九键均SourceLocated / Reviewed / RelatedCandidate，mapping/finding仍NeedsEvidence。

[库存1](../../inventory/m01-av/methods-b05.md) · [库存2](../../inventory/m01-av/methods-b05-002.md) · [真实框](../../checklists/m01-av/methods-b05.md)。候选锚点简写：Identity=`IndependentMediaIdentity.cs`，Thread=`StateThread.cs`，仅为报告中的相关入口。

| 键 | 签名（成员模板前缀见上） | F085定义 / F084声明 | 报告专属段及证据边界 | 库存页:行 / 框行 |
|---|---|---|---|---|
| M001 | `T::WmpStateEngineProxyItem(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)` | 30–49 / 42–49 | [构造](M01-B05-M001.md) 3–27：数据副本、自持有和两个目标引用；Identity132–145/915–948、Thread74–107仅为相关职责。 | 1:9 / 5 [x] |
| M002 | `T::~WmpStateEngineProxyItem(void)` | 60–74 / 51–54 | [析构](M01-B05-M002.md) 3–17：释放两槽、关非空句柄；Identity915–948、Thread74–107不证明析构或最终释放线程对应。 | 1:10 / 6 [x] |
| M003 | `void T::Run(void)` | 86–110 / 72–76 | [三方法](M01-B06-M003-M005.md) 5–15：先写结果再通知；Thread143–168的Run/Dispose和Identity关闭任务不证明每调用结果槽。 | 1:11 / 7 [x] |
| M004 | `void T::Cancel(void)` | 121–147 / 78–82 | 同三方法17–27：写shutdown结果、释放两槽再通知；原队列505–557锁内摘链、锁外取消；候选残项Dispose不证明结果和唤醒。 | 1:12 / 8 [x] |
| M005 | `bool T::IsAnOwner(__in IUnknown *pIUnknown)` | 158–183 / 84–88 | 同三方法29–39：规范IUnknown和取消筛选；Identity898–912公开QI不能证明owner键及选择集合对应。 | 1:13 / 9 [x] |
| M006 | `HRESULT T::CallMethod(__in bool waitForCompletion)` | 194–260 / 56–60 | [四方法](M01-B06-M006-M009.md) 5–15：事件/入队失败、同步INFINITE、异步读结果；Thread74–86/143–168及Identity关闭任务非逐调用等待。 | 2:7 / 12 [x] |
| M007 | `HRESULT T::HrFindInterface(__in REFIID riid, __deref_out void **ppv)` | 271–280 / 67–70 | 同四方法17–23：派生hook拒绝接口；Identity898–912是公开QI，不能替代基类到hook合同。 | 2:8 / 13 [x] |
| M008 | `template <typename Class, typename Method, typename Datatype> HRESULT WmpStateEngineProxy::CallMethod(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)` | 291–321 / 104–113 | 同四方法25–35：同步工厂及Shutdown别名两槽；Identity819–862/892–895/920–948不证明同步执行HRESULT和最终释放对应。 | 2:9 / 14 [x] |
| M009 | `template <typename Class, typename Method, typename Datatype> HRESULT WmpStateEngineProxy::AsyncCallMethod(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)` | 332–362 / 115–123 | 同四方法37–47：异步工厂与两个通知实例；Thread74–86/143–168及Identity关闭/释放不证明相同结果或完成。 | 2:10 / 15 [x] |

以F085物理owner、定义键、完整限定签名及记载的条件归一。D是两页库存定义键，R是四报告1+1+3+4个专属段，C是真实Reviewed框5–9、12–15行。逐定义核报告和框，反向逐报告段、逐勾选回连定义：D=R=C={M01-F085-M001–M009}，各九项、无重复或悬空。D−R=∅、R−D=∅、D−C=∅、C−D=∅、R−C=∅、C−R=∅，仅限已读文档；不是完整定义或候选覆盖证明。报告内必要上下文和D线程交接仅转引，不改变owner或增加键。

## 去重、文档差异与验收缺口

- 支持边界：七成员和两自由函数模板合计九显式定义，声明、包含者、成员函数指针别名、STDMETHOD/IMP配对不再加键。类型页未列本地#if、lambda或显式实例化；隐式特殊成员、实际实例/可达范围、宏生成和实际配置均Unknown，不据此判零。
- 文档差异：物理库存49行的NE/P/待建不覆盖详细定义库存；真实框11行把M003–M005与末四报告并列，实际专属段见三方法报告；M005报告指出inl152注释误称Cancel，以定义/签名为准。类型页393/402、报告批次计数、I016:30的5/9及库存402/402均为历史口径，当前M01数字以唯一动态账为准。以上只记差异，不改原记录。
- 生成与条件：待证DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR、MtExtern/MtDefine、precomp与实际编译/链接、CMILCOMBase/CStateThreadItem、SDK ABI、引用工具清零及THR/IFC/IFCOOM/EXPECT/RRETURN/RIP各配置。需对应生成实体和基类公开QI→派生hook，不增假键。
- 实例与时序：Shutdown、EvrReachedState、ScrubSampleComposited是有限消费者证据，不是额外定义。按实际实例追Datatype复制/隐式销毁、两槽别名引用配对、分配/投递/等待失败、结果先于通知、取消筛选/未来投递及最终释放线程；异步返回不视为最终执行结果。实际实例、配置与可达范围仍待证。
- 双向候选：原→候选未建立精确代理、owner/QI hook、结果/通知和最终释放映射；候选→原及CandidateOnly全集Unknown。下一取证需按真实调用实例追精确锚点并逐候选反查；不拿队列信号、Join、关闭任务或Dispose替代逐调用合同。I016全文核读，仍NeedsEvidence、验收待证、Confirmed0、NotImplemented0；不判等价、不等价或缺实现，不补证、不修复。

## 有限门与续接

- [x] B06有限既有文档定义账：以F085物理owner计入九个既有键一次；B05转引仍计入0。
- [ ] B06完整覆盖/支持及I016验收：Pending / Unknown / NeedsEvidence；B05完整验收、R03、M01与全13模块阶段二父门保持未勾。

累计有限账15→16组、246→255方法/配置键、51组余36→35，85物理文件不宣称全覆盖。F085既有9/9及M01局部Reviewed1026/known1026不变，新增known0/Reviewed0，完整分母Unknown / MethodInventoryIncomplete。

| x86 Managed | x64 Managed | x86 Native | x64 Native |
|---|---|---|---|
| NotRun | NotRun | NotRun | NotRun |

Stage3GlobalLocked、严格对照合同不变；Balance/Rate不在本批。不读改源码、不构建/测试/发布/运行、不使用终端或脚本、不委派、不盘点整理artifacts。

唯一下一：**R03/B07首片，F080 `wmpstateengine.cpp` E001（M001–M012）有限既有文档定义对账**；只为该片交付独立短账，精确输入见[阶段二计划](../../plans/m01-av/stage2-reconciliation.md)。本次不执行；F080其余键、F081和B08不自动打开，不以首片勾B07整组。
