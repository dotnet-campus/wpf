# M03/B/Q14 缓存模式基类证据账

[签名与支持](../../checklists/m03-resources/methods-q14.md) · [队列](../../plans/m03-resources/queue-001.md#L24) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。

<a id="q14-b01"></a>
## B01 — 构造及类型（3 方法）

F027:M007（33–36）存组合借址不 AddRef；M008（38）空体，对字段没有赋值，Q05 两构造实际走此入口，不从空体推定存储初值。共享基状态见 `resslave.h:52–60`。M009（43–46）只接受 TYPE_CACHEMODE，请求具体类型由派生扩展，`node.cpp:551` 为实际查询。三体无 HRESULT、锁或设备操作。候选 `GeneratedVisualTargetResources.cs:109–124` 的具体标签不证明基类路由/对象 ABI。核两构造路径、组合期限及基类/不相关查询，静态 Reviewed，真实映射待证。

<a id="q14-b02"></a>
## B02 — 普通与数组清零分配（2 方法）

F027:M001/M002（31 → `MemUtils.h:230–231`）分别将普通及数组 `cb` 与本类计量标签送至 ProcessHeap 的 WPFAllocClear；清零、零长与 NULL 合同见 [Q01 B02](q01-affine-transform3d.md#q01-b02)。本层不构造、不改引用、不加锁或调用设备。WpfGfx 本类普通/定位 new 和限定 operator 搜索无命中；Q05 的具体工厂使用派生类自身宏，不能替代本类调用证据。候选托管模式构造不是同堆映射。若定位继承使用，核清零范围、OOM、数组及 ABI。静态 Reviewed。

<a id="q14-b03"></a>
## B03 — 普通与数组释放（2 方法）

F027:M003/M004（31 → `MemUtils.h:232–233`）将各自地址交回 ProcessHeap，NULL 不进入 HeapFree，见 [Q01 B03](q01-affine-transform3d.md#q01-b03)。无析构、数组地址调整、HRESULT、锁或设备。`milcom.cpp:43–60` 只证末次 Release 的普通删除入口，B02 未证本类重载实际选中；候选托管回收不是同一归堆。核动态类型、匹配堆、一次归还及数组发射；静态 Reviewed，实际 ABI 待证。

<a id="q14-b04"></a>
## B04 — 定位清零（独占）

F027:M005（31 → `MemUtils.h:234`）对有效对齐缓冲写零 `cb` 字节并返回原址，见 [Q01 B04](q01-affine-transform3d.md#q01-b04)。无分配或所有权转移，NULL/零长不作额外承诺；无 HRESULT、锁、设备。B02 未命中定位 new；候选托管构造不证该路径。核实际继承调用、构造前写范围及存储来源。静态 Reviewed。

<a id="q14-b05"></a>
## B05 — 匹配定位释放（独占）

F027:M006（31 → `MemUtils.h:235`）忽略第二地址，首址交 ProcessHeap；NULL 不归堆，不回滚清零，不提供 HRESULT、锁或设备动作。只有选中匹配释放且初始化抛出才可能由语言调用，B02 无实际定位边。候选资源最终回收不是这条边。核异常配置、存储归属及仅归还一次；静态 Reviewed，实际发射待证。

<a id="q14-s01"></a>
## S01 — F026 PCH 与计量（独占）

F026:1–16 只有注释、12 行 PCH、14 行初始化及空白；`resources.vcxproj:67` 登记，计量宏启用时向 MILRender 注册缓存模式标签，关闭时为空。F027:18 声明、31 分配消费；不计局部定义。候选 C10 不证相同计量。核 PCH/目标实际配置、绑定与归账。

<a id="q14-s02"></a>
## S02 — F027 布局及包含

F027:1–30,32,37,39–42,47–50 仅前置声明、注释、访问段、布局及空白。`resources.h:69–70` 先包含本头再含派生缓存模式；18 行配对 S01，26 行组合借址由 B01 区分两构造，不能与派生同名字段合并。无额外函数体、模板或本地条件；实际包含、存储布局及 ABI 待证。

<a id="q14-reconciliation"></a>
## 局部双向对账

[物理 F026/F027](../../inventory/m03-resources/files-001.md#L37) ↔ [队列](../../plans/m03-resources/queue-001.md#L24) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q14-expansion) ↔ [签名/支持](../../checklists/m03-resources/methods-q14.md)。F026 全归 S01；F027 三内联、六调用点宏成员及 S02 互斥覆盖。九方法独立勾证、两支持交付；宏体、派生与候选不计。无遗漏重复；正式消费、配置、ABI 待证，仅局部对账完成。
