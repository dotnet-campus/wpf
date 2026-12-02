# M02-S2-Q34：内容边界计算证据账

[签名与支持](../../checklists/m02-composition/methods-q34.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q34。

<a id="q34-b01"></a>
## B01 · 对象构析

F062:M001（30–42）显式清目标/绘制上下文，保存借用 composition，WHEN_DBG 清忙标记；不创建两资源。M002（51–55）按上下文、目标顺序 ReleaseInterfaceNoNULL，不释放 composition。候选 `GeneratedImageContentBounds.cs:5,108–130` 是静态记录遍历，与持久化两资源的对象不同。待核空态、部分初始化、递归与末次释放；不认定复刻。

<a id="q34-b02"></a>
## B02 · 工厂（独占）

F062:M003（66–96）断言输出可用后先写 NULL，再分配；空分配经 IFCOOM，成功发布对象并移交，局部 Cleanup 删除未移交对象。未调用 Initialize；Q30 工厂调用它不等于已建立 bounds target。候选 B01 静态边界入口没有此两阶段分配；待核 OOM 的输出哨兵、首次消费及释放责任。

<a id="q34-b03"></a>
## B03 · 惰性初始化（独占）

F062:M004（107–132）以断言要求两个成员为空，依次创建 bounds target 和 drawing context，任一步失败传播 HRESULT 并按上下文、目标顺序释放清空；成功保留两者。B04 只在非空内容且 context 为空时进此入口，没有局部锁。候选 `GeneratedVisualRenderer.cs:22–31` 在绘制中捕获后打开软件会话，不是可复用边界目标/上下文对。待核两处失败、首次成功后的复用及递归隔离。

<a id="q34-b04"></a>
## B04 · 内容边界分派（独占）

F062:M005（143–248）调试防重入，先清输出；非空内容惰性初始化并 BeginFrame，再按 RenderData/ Drawing/ Viewport3D 分派，其他 E_INVALIDARG。成功取累积界，非良序写无限界。Cleanup 按成员是否已分配执行 EndFrame/ResetBounds，即使本次无内容或 BeginFrame 失败也可执行，并复位调试标记。候选 `GeneratedImageContentBounds.cs:5–40` 递归累积、返回 bool 与 partial/default 输出，无三类重放及同清理门。待核异常数值、非法类、空内容、部分绘制失败和下次调用隔离。

<a id="q34-b05"></a>
## B05 · Visual 内边界（独占）

F062:M006（259–295）先重新取得本节点内容界，不使用其外边界缓存；成功后逐个并入子节点已在父坐标的缓存，最后写输出；内容失败不写调用者输出，无本地引用或锁。Q30/B12 把结果用于缓存失效。候选 `GeneratedImageContentBounds.cs:22–40` 对冻结子树递归求值并应用变换、裁剪、效果，不证明相同缓存读取或失败输出。待核空子树、父坐标、陈旧缓存和失败哨兵。

<a id="q34-b06"></a>
## B06 · 堆分配与归还

F063:43 展开 `MemUtils.h:221–225`：M001/M002 标量/数组把字节数、本类计量、ProcessHeap 传 WPFAlloc，直接返回且不清零；M003/M004 把地址传同堆 WPFFree，不加判空/HRESULT。B02 处理标量空结果；候选 `GeneratedImageContentBounds.cs:5–20` 不持有此原生对象或分配边。待核实际计量、数组调用、失败和归还匹配。

<a id="q34-b07"></a>
## B07 · 定位构造与删除

F063:M005/M006（43；`MemUtils.h:226–227`）定位 new 返回调用方地址、不清零；配对 delete 忽略第二参数，将首地址交 ProcessHeap 的 WPFFree。B02 普通 new 和 B06 候选静态路径均非此绑定。待核实际定位调用、地址同一性和构造失败时归还责任。

<a id="q34-s01"></a>
## S01 · F062 编译与边界分派支持

F062:19–21 引 PCH 并定义 Mem 计量；`uce.vcxproj:85` 编译该单元，`precomp.hpp:87` 经 `uce.h:72` 聚合。WHEN_DBG 的防重入和 DBG_ANALYSIS 坐标只归 B01/B04；三类内容分派的指令消费属于各自定义，不加 Q34 方法键。候选 B04 的记录遍历不证明 PCH、递归隔离或边界目标的重放合同；待核生效开关与跨组调用。

<a id="q34-s02"></a>
## S02 · F063 布局与声明支持

F063:16/43 配对计量、六个堆实例归 B06/B07；19–21 前置声明，45–70 的方法声明归 F062。74–76 的目标及 context 由 B03 取得、B01 释放，composition 为借用；82–84 的 DBG 字段仅提供递归诊断（同实例无运行时隔离）。`uce.h:72` 聚合；候选 B04/B05 的静态路径不证对象布局。待核双架构 ABI、递归实例边与有效堆/配置。

<a id="q34-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L25) ↔ [队列](../../plans/m02-composition/queue-002.md#L18) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q34-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q34.md) ↔ 本账。F062:M001–M006 与 F063:M001–M006 共 12 个已勾签名；S01/S02 不加键，配对声明、共享宏及绘制调用未重计。局部遗漏、重复和未分派均为 0。M02/C/Q34 保留异常数值、递归、布局/配置及候选映射正式待证；父门未勾，四格 NotRun，Stage3GlobalLocked。
