# M02-S2-Q01：Alpha Mask 包装器证据账

[签名与支持](../../checklists/m02-composition/methods-q01.md) · [续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q01。

<a id="q01-b01"></a>
## B01 · 构析

F001:M001 从 27 行起把上一轮内/外界都设为 `sc_rcEmpty` 并清 brush 指针；不准备设备资源。M002 从 42 行起只释放持有的 mask 引用。候选 `Direct3D9SurfaceRenderTarget.cs:2503–2553` 在图层入口持有并在失败时释放蒙版，未定位相同跨帧包装器。待核无刷、已有刷析构和历史矩形初态，不认定复刻。

<a id="q01-b02"></a>
## B02 · 工厂

F001:M003（56 起）断言输出地址，普通 new，经 IFCOOM；成功才写输出并放弃局部删除，OOM 不写，Cleanup 删除未转移对象。没有 COM 首引用步骤；调用方持包装器寿命。候选 B01 图层资源取得非同一工厂。待核输出哨兵、包装器与刷引用分层及 OOM。

<a id="q01-b03"></a>
## B03 · 替换遮罩（独占）

F001:M008（152 起）先 Release 旧值，再存新值并在非空时 AddRef；没有同指针短路、HRESULT 或锁。NULL 解除持有，不能从本体推定同一对象在释放期间仍有外部引用。候选 `Direct3D9SurfaceRenderTarget.cs:2503–2553` 是图层临时取得/归还，不是跨帧替换。待核 NULL、同对象、唯一旧引用和回调可见状态。

<a id="q01-b04"></a>
## B04 · 遮罩与跨帧边界访问

F002:M007（56–59）借出 brush，不 AddRef；F001:M004/M006（92、122 起）按值写内/外历史矩形到输出，M005/M007（107、137 起）分别复制输入到对应成员。五体无锁、无校验或通知；内外界不互换，Q30/B08 比较旧内界而用旧外界收脏。候选 `GeneratedImageContentBounds.cs:108–120` 的 mask 记录栈未证明此历史对。待核跨帧内变/外不变、初态及更换刷后的借用。

<a id="q01-b05"></a>
## B05 · 清零堆分配与归还

F002:22 / `MemUtils.h:229–233`：M001/M002 标量/数组把 ProcessHeap、本类计量和 cb 交 WPFAllocClear；M003/M004 按地址交同堆 WPFFree，无本地判空或 HRESULT。B02 只证标量/OOM，候选 B01 图层临时资源不是包装器堆。待核清零、计量、实际数组和匹配释放。

<a id="q01-b06"></a>
## B06 · 定位构造与删除

F002:M005/M006（22；`MemUtils.h:234–235`）定位 new 清输入地址 cb 字节并返同址；配对 delete 忽略第二参数并归还首址到 ProcessHeap。无容量/地址检查；B02 是普通 new，B05 候选是图层引用而非堆。待核实际绑定和失败构造责任。

<a id="q01-s01"></a>
## S01 · F001 编译与计量支持

F001:16–18 引 PCH、定义 Mem 计量，`uce.vcxproj:55` 编入；F002:16/22 声明与消费，`uce.h:73` 聚合。外部 Q30/B08 用历史边界，定义仍归本组；候选 B01/B04 图层与历史范围近邻不证同配置。待核生效包含、计量和 ABI，不执行构建。

<a id="q01-s02"></a>
## S02 · F002 声明、布局与堆支持

F002:16/22 为计量声明与六堆实例，24–69 非内联签名配对 F001；唯一显式有体 accessor 归 B04。77–80 为两历史 CMilRectF 和持有刷指针，B01/B03/B04 生产消费。`uce.h:73` 聚合。候选 B04 的记录/栈不证持有布局；待核双架构字段、刷寿命和堆计量绑定。

<a id="q01-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-001.md#L13) ↔ [队列](../../plans/m02-composition/queue-001.md#L12) ↔ [组门](../../checklists/m02-composition/checklist-001.md#q01-expansion-next) ↔ [签名及支持](../../checklists/m02-composition/methods-q01.md) ↔ 本账：F001 八个类外、F002 一个内联与六个宏实例，共 15 个已勾签名；两支持片不增键，声明、共享模板与 Q30 外部消费不重计。局部无遗漏、重复或未分派。M02/C/Q01 保留跨帧矩形/引用、堆/ABI 与候选映射待证；父门不勾、四格 NotRun，Stage3GlobalLocked。
