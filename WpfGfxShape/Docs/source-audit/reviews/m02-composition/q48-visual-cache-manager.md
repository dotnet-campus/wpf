# M02-S2-Q48：VisualCacheManager 证据账

[签名](../../checklists/m02-composition/methods-q48.md) · [续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/E/Q48。

<a id="q48-b01"></a>
## B01 · 缓存管理器构析

F086:M001（26 起）只保存借用 composition/factory；软件目标零初态依赖 F087 的清零堆，数组为成员构造。M002（42 起）只释放所持软件接口，不逐项释放非持有缓存，也不 Release 借用输入。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:7–43` 的设备缓存拥有 Target，非该管理器。待核部分创建、两列表外部持有及最后软件引用。

<a id="q48-b02"></a>
## B02 · 工厂（独占）

F086:M003（58 起）分配管理器，IFCOOM 后才经 SetInterface 发布并加引用；失败不写输出，Cleanup 释放局部指针。软件目标不在此实现，`composition.cpp:124` 为所有者取得边。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:14–33` 创建并持有具体设备目标，不证管理器工厂或首引用合同。待核 OOM 输出哨兵、首次持有与关闭清理。

<a id="q48-b03"></a>
## B03 · 排队与注册

F086:M004（89 起）向本帧待更新列表追加，M006（178 起）向全部设备缓存列表追加，均传播 Add 的 HRESULT，不显式去重或增引用。M007（201 起）仅从后者移除并返回是否命中，不清本帧队列或释放对象。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:34–55` 按设备删除并释放缓存，非同一双列表合同。待核重复、OOM、注销后仍待更新和外部寿命。

<a id="q48-b04"></a>
## B04 · 批量更新缓存（独占）

F086:M005（110 起）捕获初始项数，非空才取基接口，按序更新到首个失败；取接口失败从索引零开始，更新失败从失败项开始，对未完成尾部调用 OnChanged(NULL,None)，不重排留待下帧。所有出口重置待更新列表并释放接口。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:57–82` 按设备请求获取或创建，无同一帧尾部重标。待核重入追加、前缀成功、尾部失败及借用生命周期。

<a id="q48-b05"></a>
## B05 · 设备丢失广播（独占）

F086:M008（221 起）按实时 GetCount/索引逐项调用全部缓存列表的 NotifyDeviceLost；不清列表、待更新队列或软件目标，无本地 AddRef、锁或状态返回。Q47 单缓存释放设备资源与此广播分层。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:34–43` 在具体设备资源释放时摘对应缓存并 Dispose，不是管理器全表广播。待核空表、多缓存、回调注销和设备重建时寿命。

<a id="q48-b06"></a>
## B06 · 获取基渲染接口（独占）

F086:M009（240–289）先查 Q36/B23 硬件接口，失败直接传播；有硬件即转移引用并在 DBG_ANALYSIS 写 PageInPixels。成功但无硬件才惰性创建 1×1 PBGRA32/96 DPI 软件目标、查询内接口并缓存；对输出另加引用，诊断坐标为 Device。失败不发布输出，Cleanup 释放临时位图。候选硬件缓存按传入设备创建纹理（`GeneratedBitmapCacheBrushResource.Hardware.cs:69–82`），非同一接口选择。待核 QI 失败、复用、模式切换及双架构引用配对。

<a id="q48-b07"></a>
## B07 · 清零堆分配与归还

F087:30 展开 `MemUtils.h:229–233`，M001/M002 标量/数组走 WPFAllocClear（ProcessHeap、管理器计量、cb），M003/M004 标量/数组走同堆 WPFFree；无本地判空/HRESULT 分支。B02 见标量空结果，候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:14–33` 不证该原生堆。待核实际计量、清零与配对释放。

<a id="q48-b08"></a>
## B08 · 定位构造与删除

F087:M005/M006（30；`MemUtils.h:234–235`）定位 new 清 cb 字节并回同址；配对 delete 忽略第二参数、把首地址交 ProcessHeap 的 WPFFree。B02 普通分配、B07 托管近邻均不证此绑定。待核实际定位调用、缓冲容量及失败构造后的释放域。

<a id="q48-s01"></a>
## S01 · F086 编译与调用边

F086:15–17 引 PCH 并定义 MILRender 计量；`uce.vcxproj:94` 编入，`uce.h:93` 聚合。`composition.cpp:124` 是管理器工厂消费，Q47/B12 查基接口；DBG_ANALYSIS 只在相应调用和签名传坐标，不增加键。候选 B04/B06 是设备缓存入口，未定位相同编译/PCH 路径。待核生效配置、诊断坐标与计量绑定，不运行。

<a id="q48-s02"></a>
## S02 · F087 布局与借用支持

F087:20–57 普通声明回连 F086，30 展开六清零堆运算符，54–57 的 DBG_ANALYSIS 宏只影响坐标形参；60–73 是 composition/factory 借用、持有软件接口和两非持有数组，分别由 B01/B03–B06 消费。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:34–55` 是持有的设备缓存映射，不证该布局/回调寿命。待核有效宏、双架构 ABI、关闭时待更新项及实际堆绑定。

<a id="q48-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L49) ↔ [队列](../../plans/m02-composition/queue-002.md#L32) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q48-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q48.md) ↔ 本账。F086 九类外定义、F087 六堆实例共 15 已勾；两支持片不增键，声明、共享模板及 Q47/Q49 调用不重计。本组无遗漏、重复、未分派。M02/E/Q48 保留非持有列表、失败尾部重标、设备寿命/回退、ABI 与映射待证；父门未勾，四格 NotRun，Stage3GlobalLocked。
