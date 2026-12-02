# M02-S2-Q37：从端资源通知证据账

[签名](../../checklists/m02-composition/methods-q37.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/E/Q37。

<a id="q37-b01"></a>
## B01 · 资源构析与默认初始化

F069:M001（33）私有空构造，无运行时初始化；M002（55–58）只显式清零旗标存储；M003（65）默认 S_OK，无资源操作，Q23/B04 在绑定前调用。F068:M001（23–25）空虚析构，不在此注销依赖，不能代证派生清理。候选 `GeneratedProtocol.cs:555–580,622` 初始化托管监听列表、类型和首引用，归零走可覆盖 OnFinalRelease；无原旗标布局或相同初始化阶段。待核默认/派生初始化、初态、失败清理和末次引用。

<a id="q37-b02"></a>
## B02 · 单项注册（独占）

F068:M002（36–50）NULL 无操作；非空先把 this 加入 notifier 的监听多重集，成功后仅 AddRef notifier；Add 失败直接传播，未额外增引用。候选 `GeneratedProtocol.cs:582–586` 由被监听对象添加列表再增自身引用，调用方向相反、分配失败也不经 HRESULT。待核重复登记、分配失败和监听方/被监听方各自引用时点。

<a id="q37-b03"></a>
## B03 · 单项注销（独占）

F068:M003（67–80）先以非空为门，再从 notifier 的多重集移除 this，只有命中才 Release notifier。参数按值，不清调用者槽；无 HRESULT。候选 `GeneratedProtocol.cs:588–594` 也是按命中释放，入口由被监听对象持列表；待核重复项、未登记、末次引用析构与 B04 清槽次序。

<a id="q37-b04"></a>
## B04 · 注销模板与默认虚钩子

F069:M008（94–108）静态转换用来约束资源类型，先调用 B03 再无条件清引用槽；未登记也清槽，不由清槽反推 Release。M009（115–117）默认无动作，派生覆盖才释放各自依赖，Q23/B09 断环时虚调；默认体不证明一般断环。候选 `GeneratedProtocol.cs:588–594,622` 有移监听与末次释放钩子，不负责清原 C++ 引用槽；待核重复/未登记、析构回调期间的槽可见性和派生虚分派。

<a id="q37-b05"></a>
## B05 · 批量注册（独占）

F068:M006（131–162）按序注册，首个负 HRESULT 停止并注销已成功前缀；注销会把该前缀清为 NULL，失败项与后缀未由本体写。零计数成功，NULL 槽由 B02 忽略。候选 `GeneratedTransformResources.cs:146–168` 按新依赖列表加监听再换旧列表，不见此 HRESULT 回滚及原地清前缀。待核首项/中段失败、重复项和输出槽。

<a id="q37-b06"></a>
## B06 · 批量注销（独占）

F068:M007（173–184）按顺序对 n 项调用 B03，逐项在调用之后置 NULL；没命中或原本空也清，n=0 不触碰数组，无返回或额外锁。B05 用于失败前缀。候选 `GeneratedTransformResources.cs:170–178` 整体更换依赖数组，不同于调用者数组逐项清。待核空槽、重复引用、释放重入时的可见顺序。

<a id="q37-b07"></a>
## B07 · 批量通知模板

F069:M010/M011（124–150）以 static_cast 作编译期基类约束，再 reinterpret_cast 整个数组，分别转发 B05 的 HRESULT 或 B06 的 void。没有逐元素指针调整或复制，注册失败亦可由 B05 改写原数组。候选 `GeneratedTransformResources.cs:146–178` 操作托管对象和替换数组，不证该 ABI。待核实际模板实例、基类偏移前提、失败前缀和调用方所有权。

<a id="q37-b08"></a>
## B08 · 变更通知分派（独占）

F068:M005（105–120）Enter 成功且虚 OnChanged 为真才枚举多重集；逐个以 this 为 sender 传播同一 flags。正常路径始终 Leave，包括循环阻断和 OnChanged 拒绝；本体不持快照或加锁。候选 `GeneratedProtocol.cs:596–619` 用布尔防重入、快照与 finally，无 sender/flags 或虚 veto。待核环、重复边、veto、回调期间列表变化及标志传递。

<a id="q37-b09"></a>
## B09 · 默认通知与脏标志

F068:M004（91–96）默认返回 TRUE、忽略 sender/flags，不置脏；F069:M012（157–160）用 None 转发，效果取决于 B08 虚分派。M013/M014（166–174）将非 FALSE 规范化为 Dirty 位并原样读回，不发通知。候选 `GeneratedProtocol.cs:596–619` 累计 ChangeCount 并传播，未见同位置的 flags、默认 veto 钩子或独立脏位。待核派生拒绝、标志回传与置脏后是否有独立通知。

<a id="q37-b10"></a>
## B10 · 循环访问计数

F069:M015（197–202）先增两位 cVisited，再断言不大于 2，仅值 1 返回真；返回 false 仍须配对。M016（204–208）断言非零再减，M017（210–213）只读零值，不预留访问。B08 正常路径无论 Enter 结果均 Leave。候选 `GeneratedProtocol.cs:596–619` 是布尔短路，重入直接返回，外层 finally 复位。待核嵌套、误配对和回调退出后的可进入性，断言不代证运行时保护。

<a id="q37-b11"></a>
## B11 · 句柄替换模板（独占）

F069:M018（242–283）零句柄不改；非零经 Q23 类型查询，注册通知后追加资源（数组不另持有），允许重复。追加成功才把非对齐包字段改为索引；追加失败注销刚注册项，原字段不写。候选 `GeneratedTransformResources.cs:126–166` 解出资源并提交依赖，不在此改包字段；待核零/无效、重复、指针/字段宽度及追加失败后的引用与索引。

<a id="q37-b12"></a>
## B12 · 循环节点生命周期

F068:M008（208–214）先置自环哨兵，再把 this 注册给从表；M009（227–231）析构直接 RemoveEntryList。F069:M019（342–347）令前后指针均指向自身，M020（349–353）摘链后恢复哨兵。四体无显式 AddRef/锁，Q23/B09 才负责断链通知中的临时持有；候选 `GeneratedTransformResources.cs:146–178` 仅依赖监听与末次清理，非侵入链。待核提前摘链、析构以及表关闭时的引用与节点寿命。

<a id="q37-b13"></a>
## B13 · COM 转发与默认接口查询

F069:70 展开 `milcom.h:53–57`：M004/M005 转发原子计数增加/减少，归零销毁；M006 转发 InternalQueryInterface，空输出地址 E_INVALIDARG，IUnknown 或虚查询成功取引用，失败清输出（`milcom.cpp:29–103`，复用 Q24/B22）。M007（72–75）默认 E_NOTIMPL，本体不写；不能用它替代外层清理。候选 `GeneratedProtocol.cs:562–580` 托管计数与虚清理，不证同一 COM ABI。待核派生 IID、失败哨兵、线程计数及最后引用。

<a id="q37-s01"></a>
## S01 · F068 编译与通知分派支持

F068:14 引 PCH；`uce.vcxproj:88` 编入，`precomp.hpp:87` 经 `uce.h:40` 聚合声明。F068 没有本类 MtDefine，F069:16 有 MtExtern；UCE 范围同名检索未见对应 MtDefine，不认定缺定义或实际绑定。B02–B08 的多重集与 Q23 的断环分派属于既有定义；候选托管列表并非编译/计量证明。待核有效包含、计量声明的实际消费及 ABI。

<a id="q37-s02"></a>
## S02 · F069 布局、声明与模板支持

F069:14–18 的包含保护、计量声明与从表前置类型，36–43 的事件 flags，77/356 的纯虚声明均无执行体。70 宏实例及模板归各批；291–315 的监听多重集及一位 Dirty、两位 cVisited 由 B02/B03/B08–B10 读写，330–356 链表基类由 B12/Q23 消费。候选 `GeneratedProtocol.cs:555–619` 的列表、计数/防重入与标签布局不等同。待核双架构 ABI、模板实例化、递归和多重集重复行为。

<a id="q37-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L31) ↔ [队列](../../plans/m02-composition/queue-002.md#L21) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q37-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q37.md) ↔ 本账。F068 九类外定义、F069 十七显式定义与三 COM 宏实例共 29；B01–B13 均有勾选与证据，S01/S02 不增键，配对声明、纯虚及共享模板不重计。本组无遗漏、重复、未分派。M02/E/Q37 保留递归、注册失败、断环、计量/ABI 与候选映射待证；父门未勾，四格 NotRun，Stage3GlobalLocked。
