# M02-S2-Q49：VisualCacheSet 证据账

[签名](../../checklists/m02-composition/methods-q49.md) · [续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/E/Q49。

<a id="q49-b01"></a>
## B01 · 缓存集合构造

F088:M001（27 起）保存借用 composition/visual，将无指定模式的刷数清零；不注册管理器，不建立节点/刷缓存，未显式赋值的指针初态依赖 F089:34 清零。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:46–55` 的设备字典不是拥有节点与多个刷 token 的同一集合。待核部分初始化、借用输入寿命及工厂登记前状态。

<a id="q49-b02"></a>
## B02 · 工厂（独占）

F088:M006（137–167）断言输出地址，分配成功后取得首引用，并经 Q48/B03 登记为设备通知对象，最后才写出/移交。OOM 与登记失败均不写输出；后者 Cleanup 释放并可能进 B03 析构，其注销断言不能代证登记曾成功。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:14–18,34–43` 按设备资源管理器注册与清理，不是视觉集合的首引用/弱登记。待核登记失败、输出哨兵和析构路径。

<a id="q49-b03"></a>
## B03 · 缓存集合析构（独占）

F088:M002（43–66）先从管理器注销，DBG 保存并断言结果；随后注销节点缓存，再依次注销每个刷缓存并 WPFFree token。没有删除借用 composition/visual 或为未登记路径另设分支。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:34–55` 摘设备映射后释放目标，不是节点/刷双层清理。待核先登记失败、空/多 token、最后引用和回调期间管理器存活。

<a id="q49-b04"></a>
## B04 · 类型、计数与变更

F088:M003（78 起）FreAssert 后恒 false；M004（94 起）计节点存在的 0/1 加 token 数，不计 token 引用总量；M005（118 起）忽略参数、标视觉待预计算并返 TRUE；M007（180 起）无节点返回 NULL，否则借出其模式，不增引用。候选 `GeneratedProtocol.cs:562–619` 的资源类型/通知计数及 `GeneratedBitmapCacheBrushResource.Hardware.cs:46–55` 的设备字典不是同一类型或集合门。待核子类分派、共享 token 计数、通知时点与借用寿命。

<a id="q49-b05"></a>
## B05 · 节点缓存模式切换（独占）

F088:M008（202–262）保存未指定模式的刷计数；节点缓存从有到无或反向跨越时，先从旧缓存移除计数。NULL 模式注销节点缓存；非空按需创建、先赋成员再注册通知，随后设模式；最后向新缓存补回无指定刷计数。失败仅释放 Create 临时引用，无恢复旧计数或槽；若注册失败要单独核已赋成员的寿命，不能套成功注释。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:46–73` 按设备/键复用，不见默认刷向节点缓存迁移。待核跨越、同态替换及各阶段失败的引用/计数。

<a id="q49-b06"></a>
## B06 · 有效性及膨胀查询

F088:M009 无节点返回 false，否则委托节点有效性；M011 无节点返回 1，否则委托 Q47/B07 的膨胀。M013 先断言集合非空，再合取节点和刷缓存状态；一旦为假，不再调用后续项的有效性方法，空集合在断言不阻断时返回 true。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:69–73` 按设备、键及目标有效性判命中，不是集合合取。待核空、混合状态与比例变化。

<a id="q49-b07"></a>
## B07 · 节点位图与绘制转发

F088:M010（296 起）断言节点存在后转发位图获取及 HRESULT；M012（341 起）同样转发绘制、opacity 和 HRESULT，各自保留 DBG_ANALYSIS 坐标。没有空节点回退、内层引用调整或独立清理。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:57–82` 按设备提供缓存租用，不是节点位图 ABI；待核无节点前提、失败输出和引用转移。

<a id="q49-b08"></a>
## B08 · 开始局部失效

F088:M014（398 起）以无限矩形和允许开销重置成员脏区累积器，借出其地址，无 HRESULT、引用转移或设备操作；Q30/B11 消费该借用。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:46–55` 的整体设备缓存失效不提供同类累积器。待核重复开始、嵌套与借用有效期。

<a id="q49-b09"></a>
## B09 · 结束局部失效（独占）

F088:M015（419 起）先要求累积器提取未膨胀区域以供计数；零区不做事，有区则对节点和全部刷缓存传 false 与局部范围，再向 Q48 排队。排队失败传播且不撤销已写失效；候选 B08 的整体设备缓存路径不证局部区门。待核空/非空、静态模式、排队失败与下一帧更新。

<a id="q49-b10"></a>
## B10 · 全量失效（独占）

F088:M016（469 起）不读脏区，先对存在的节点缓存、再逐刷缓存传 true 及局部范围，无条件请求 Q48 排队；排队错误不撤销前段状态。各缓存是否因静态模式跳过标记由 Q47/B06 决定。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:50–55` 是清设备字典再释放，不证延迟全量重绘。待核静态模式、空集合及排队失败。

<a id="q49-b11"></a>
## B11 · 设备失效广播（独占）

F088:M017（505 起）先标视觉待预计算，再通知节点及所有刷缓存丢设备；本体不摘 token、不排队或持引用。Q48 广播是上游，Q47 实际归还设备资源是下游。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:34–43` 在单设备释放时摘对应项，不证全视觉层序列。待核空/多缓存、重入及下一帧重建。

<a id="q49-b12"></a>
## B12 · 缓存集合更新（独占）

F088:M018（531 起）先更新存在的节点缓存，再按数组顺序更新各刷缓存，共用同一脏区与目标（DBG_ANALYSIS 传坐标）；首个失败传播，已完成项不回滚，不在本体清脏区或重排。Q48/B04 负责失败回报；候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:57–82` 是按设备获取，未定位同一共享脏区扇出。待核空、混合、首/中项失败与下帧重试。

<a id="q49-b13"></a>
## B13 · 刷缓存增减入口

F088:M019（571–576）以计数 1 转发 AddCacheInternal，传播 HRESULT；M021（679–684）以 1 转发 RemoveCacheInternal，返回命中布尔。两个入口不会拦截 NULL（默认/节点选择在下层），无局部引用变化。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:20–32,69–73` 的单次租用/归还不按模式选 token。待核重复、未命中及 NULL 的下层分派。

<a id="q49-b14"></a>
## B14 · 刷缓存添加与复用（独占）

F088:M020（588–668）NULL 模式先增未指定刷计数；有节点直接结束，否则惰性建默认模式。以模式指针查 token，命中只加使用数；未命中新建缓存、配置模式、分配并填 token、入表、注册通知，再标预计算。token 分配无显式检查，后续失败只释放临时缓存引用，未见计数/token 回滚。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:57–82` 按设备/键获取租用，不证默认模式与 token 失败合同。待核各阶段失败、计数和已发布项的寿命。

<a id="q49-b15"></a>
## B15 · 刷缓存移除与归零（独占）

F088:M022（697–753）NULL 模式先减未指定刷数，有节点直接成功，否则查默认模式；命中减 token 使用数，归零依次注销、摘表、归还内存。计数下界及命中仅断言；未命中返回 false，不恢复已减计数。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:20–43` 分离租用归零与设备移除，不证模式/默认分支。待核计数配对、未命中与最后引用重入。

<a id="q49-b16"></a>
## B16 · 获取刷缓存位图源（独占）

F088:M023（766–820）NULL 模式优先节点，缺节点才以默认模式查 token；指定模式直接查。命中转发到 Q47 位图源并传调试 PageInPixels；未命中只断言，未阻断时 S_OK 且不写输出。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:60–73` 先清输出且按设备/键获取，不证默认选择。待核未命中哨兵、默认路径及返回引用。

<a id="q49-b17"></a>
## B17 · 获取刷缓存目标位图（独占）

F088:M024（832–888）NULL 模式仍先节点、否则默认 token；命中向 Q47 转发目标、输出及调用者 DBG_ANALYSIS 坐标，不固定成 B16 的坐标。缺 token 只断言，返回 S_OK 且不写输出（若继续执行）；实际引用由下层移交。候选 B16 的设备租用非目标位图 ABI。待核两调用分支、缺项、设备切换和失败输出。

<a id="q49-b18"></a>
## B18 · 按模式查 token

F088:M025（899–913）线性查首个模式地址相等项，借出 token；空表/无匹配返回 NULL，不增引用或校验 mode，不比较值属性。B14–B17 消费。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:69–73` 先按设备再按值键/有效性，非指针匹配。待核地址相同/同值不同实例和删除后的借用寿命。

<a id="q49-b19"></a>
## B19 · 清零堆分配与归还

F089:34 / `MemUtils.h:229–233`：M001/M002 标量/数组均传 ProcessHeap、集合计量、尺寸给 WPFAllocClear；M003/M004 用同堆 WPFFree，不检查输入或转换 HRESULT。B02 是普通标量边，B14 的 token 为不同堆调用。候选 B02 托管边不证明堆域。待核配置、清零、数组绑定和匹配释放。

<a id="q49-b20"></a>
## B20 · 定位构造与删除

F089:M005/M006（34；`MemUtils.h:234–235`）定位 new 清 cb 字节且返回原地址；配对 delete 忽略第二参数，将首地址交 ProcessHeap WPFFree。B02 可见普通 new，B19 的托管近邻非此接口；待核实际绑定、容量及失败构造归属。

<a id="q49-s01"></a>
## S01 · F088 编译与静态默认模式

F088:12–19 引 PCH、定义三计量和初始空的静态默认模式；`uce.vcxproj:95` 编入，`uce.h:92` 聚合。默认模式由 B14 建立、B15–B17 消费，析构 B03 不删除该静态字段。DBG 断言与诊断形参只归相关体；外部 Q47/Q48 不计。候选 B14 的设备键不是同一全局默认模式；待核生效配置、默认模式生存期/线程及计量。

<a id="q49-s02"></a>
## S02 · F089 结构、声明与寿命

F089:20/34 回连计量及六堆实例，22–27 的 token 含借用模式、缓存和使用数，由 B14/B15 创建/清理。36–155 仅配对声明（DBG_ANALYSIS 坐标随调用）。159–178 的节点缓存、未指定刷计数、token 数组、借用输入、脏区和默认模式分别由 B05、B08–B12、B14–B18 读写。`uce.h:92` 聚合；候选每设备键不是布局/计数证明。待核实际 ABI、计数宽度、配置和关闭顺序。

<a id="q49-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L51) ↔ [队列](../../plans/m02-composition/queue-002.md#L33) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q49-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q49.md) ↔ 本账。F088 25 个类外定义、F089 六宏实例，共 31 个已勾签名；两支持片不增键。静态字段、结构、配对声明与 Q47/Q48 不重计，无漏项、重复或未分派。M02/E/Q49 保留模式迁移/失败、计数寿命、失效刷新、配置/ABI 及候选映射待证；父门未勾，四格 NotRun，Stage3GlobalLocked。
