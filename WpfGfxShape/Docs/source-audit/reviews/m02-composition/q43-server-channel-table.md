# M02-S2-Q43：服务端通道表证据账

[签名](../../checklists/m02-composition/methods-q43.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q43。

<a id="q43-b01"></a>
## B01 · 表构析与槽分配

F079:M001（17–19）将 cbEntry 交 Q21 HANDLE_TABLE，派生空体；M002（21–23）空析构，不逐通道释放，基类存储清理不同于 B03 断链。M003（25–39）以 DEVICE_ENTRY 指定索引分配，返回 AssignEntry HRESULT，不构造通道。候选 `GeneratedProtocol.cs:786–798` 的通道注册表为托管键值，不是裸槽步长或独立保留。待核错误索引、扩容失败及销毁前持有边。

<a id="q43-b02"></a>
## B02 · 槽与通道查询

F079:M004/M007（41–57、97–113）各先 ValidEntry，失败 E_HANDLE 且不写输出；有效直接从 ENTRY_RECORD 借槽，无独立类型筛选或锁。M006（76–95）再拒绝空通道，只写借用指针，不 AddRef。候选 `GeneratedProtocol.cs:791–794` 直接字典查表并写 out，非先取裸槽；失败输出合同不同。待核占位槽、错误键、扩容后借用及关闭边界。

<a id="q43-b03"></a>
## B03 · 断链销毁（独占）

F079:M005（59–74）取有效槽后先 ReleaseInterface 清通道，再由基类销毁槽；无效槽经 IFC 结束，void 不回传 E_HANDLE。不在此释放 composition 字段。候选 `GeneratedProtocol.cs:786–789` 只移键，`SameThreadChannel.cs:670–686` 在通道层另清资源。待核空占位、无效/重复销毁以及最后引用回调时槽状态，不认定同序。

<a id="q43-s01"></a>
## S01 · F079 编译与分派支持

F079:15 引 PCH；`uce.vcxproj:58` 编入，`uce.h:33` 聚合 F080。`connectioncontext.cpp:125–130,403,478,556,604` 是分配后查询/关闭及关联消费；ENTRY_RECORD/ValidEntry 的物理定义或宏留 Q21。本文件无其他本地体或条件定义。候选托管键值未证明对应 ABI、持有或编译配置。待核实际槽步长、跨调用借用/同步及构建属性（不运行）。

<a id="q43-s02"></a>
## S02 · F080 槽布局与零定义支持

F080:15–17 三个对象宏，DEVICE_ENTRY 是 B01 的类型输入；不推定另两值在本组消费。19–22 前置声明，24–30 四字段槽（类型在首位，含源通道号、通道及 composition 指针），32–61 仅配对声明，无独立可执行体；`uce.h:33` 聚合。候选 B02 字典无这种字段布局。待核两架构步长、对齐、关闭时 composition/通道持有责任。

<a id="q43-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L42) ↔ [队列](../../plans/m02-composition/queue-002.md#L27) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q43-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q43.md) ↔ 本账。F079 七类外定义均勾，F080 零本地定义，两支持片不增键。配对声明、对象宏、Q21/Q42 定义不重计；本组无遗漏、重复及未分派。M02/A/Q43 保留借用、断链、布局/配置及候选映射待证；父门未勾、四格 NotRun、Stage3GlobalLocked。
