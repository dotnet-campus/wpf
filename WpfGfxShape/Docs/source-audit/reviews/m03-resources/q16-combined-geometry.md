# M03/G/Q16 组合几何静态组账

[签名与支持](../../checklists/m03-resources/methods-q16.md) · [队列](../../plans/m03-resources/queue-001.md#L26) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/G/Q16。

<a id="q16-b01"></a>
## B01 — 构造与循环链表（独占）

F031:M007（31–38）组合指针在 `geometry.h:30–33` 不保留，基类置 dirty，派生再次置位。句柄表传 `resslave.cpp:208–214 → htslave.h:85–90`，将对象加入循环链表，不 AddRef；断环及析构移除与 [Q04 B02](q04-bitmap-cache-brush.md#q04-b02) 共用合同。内嵌形状不由调用者持有。本体无 HRESULT、本地锁或设备调用。候选 `GeneratedGeometryResources.cs:326–344` 建具体标签并依赖提交，不证原循环链表；验收核有效表、初始 dirty 和断环后的引用期限。静态 Reviewed，真实绑定与 ABI 待证。

<a id="q16-b02"></a>
## B02 — 类型查询

F031:M008（44–47）接受 TYPE_COMBINEDGEOMETRY；其他请求转 `geometry.h:39–42`，仅几何基类为真，其余包括未知值拒绝。`htslave.cpp:167–185` 的虚查询借出通过的资源。本体无写入、引用迁移、错误码或设备。候选 `GeneratedGeometryResources.cs:326–344` 用具体标签、几何谓词判断依赖，不证同一请求域。核基类及错误资源的实际句柄消费；静态 Reviewed，映射待证。

<a id="q16-b03"></a>
## B03 — 析构与通知解绑（独占）

F030:M001（28–31）调用 F097:5364–5369 依次解除 transform、geometry1、geometry2 的订阅。`resslave.h:94–108` / `resslave.cpp:67–78` 证空槽跳过、移除后 Release、槽置空；有同一子对象时按已登记边计，不按不同指针计。基链表摘除见 [Q04 B02](q04-bitmap-cache-brush.md#q04-b02)。本体无错误返回、锁或设备行为。候选 `GeneratedGeometryResources.cs:343–344` 提交依赖，`GeneratedTransformResources.cs:170–178` 最终解除；未证循环关闭或析构 ABI。核空/双边、部分更新失败及实际引用期限。静态 Reviewed。

<a id="q16-b04"></a>
## B04 — 形状组合与递归保护（独占）

F030:M002（41–132）先清输出；`resslave.h:197–208` 说明 Enter 即使拒绝也增加访问计数，Cleanup 总 Leave 才配平。递归拒绝为 S_OK/NULL，不重置形状。正常重置本地形状，取两个子形状，NULL 则各建空形状并标自有；取矩阵后以同矩阵处理双输入，Combine 请求取回曲线。任何 IFC/OOM 不发布输出，已分配的空形状均释放，但不回滚已改的缓存；成功借出内嵌形状，无 AddRef 或本地锁。候选 `FrozenGeometry.cs:31,58` 循环拒绝、`GeneratedGeometryBounds.cs:103–129` 在矩形域计算并有深度/变换限制，不是原 S_OK/NULL 及任意曲线合同。核空双边、环、失败后输出与访问计数、四组合模式与变换；实际渲染及 ABI 待证。静态 Reviewed。

<a id="q16-b05"></a>
## B05 — 普通及数组分配（2 方法）

F031:M001/M002（29 → `MemUtils.h:230–231`）分别以本类 tag 和 cb 转 ProcessHeap 清零；NULL/零长共用 [Q01 B02](q01-affine-transform3d.md#q01-b02)，不在本体构造、持引用、加锁或访问设备。原搜索仅得 `generated_resource_factory.cpp:253` 普通 new，341–345 查 OOM 后发布；数组未证。C2 托管构造不是同堆映射。核清零范围、失败不交付及数组实际选中；静态 Reviewed。

<a id="q16-b06"></a>
## B06 — 普通及数组释放（2 方法）

F031:M003/M004（29 → `MemUtils.h:232–233`）分别将地址送 ProcessHeap，空值不进 HeapFree，见 [Q01 B03](q01-affine-transform3d.md#q01-b03)。本层无析构、数组地址调整、锁、HRESULT 或设备。`milcom.cpp:43–60` 是普通删除上游，B03 为对象解绑；B05 只定位普通 new，不证数组发射。候选依赖最终释放不等同原归堆；核重载、正确堆和一次归还，静态 Reviewed。

<a id="q16-b07"></a>
## B07 — 定位清零（独占）

F031:M005（29 → `MemUtils.h:234`）对有效对齐地址写 `cb` 字节零，返回同址；零长不写，不据此允许空址构造。不分配、转移所有权、加锁或调用设备，无 HRESULT。B05 搜索只见工厂普通 new，候选构造非同址证明。核实际定位调用、写范围与缓冲归属；静态 Reviewed，ABI 待证。

<a id="q16-b08"></a>
## B08 — 匹配定位释放（独占）

F031:M006（29 → `MemUtils.h:235`）忽略第二地址，将首地址交 ProcessHeap；空值不归堆，不回滚清零，无 HRESULT、锁或设备。只有匹配清理被选中且初始化抛出才可能执行，B05 未证该调用，候选依赖 Release 不是此边。核异常配置、同堆来源与唯一归还。静态 Reviewed。

<a id="q16-s01"></a>
## S01 — F030 PCH 与计量

F030:1–27,32–40,133–135 无额外定义，22 行含 PCH，24/26 行注册计量父子。`resources.vcxproj:69` 登记源；`AvalonDebugP.h:192,214–235` 计量开启时挂 MILRender→CombinedGeometryResource→本类，关闭为空。F031:20 声明、29 堆宏消费，候选工厂不证相同计量。实际 PCH、归账及配置待验。

<a id="q16-s02"></a>
## S02 — F031 声明及形状布局

F031:1–28,30,39–43,48–69 为注释、声明、成员及分隔，`resources.h:82` 包含本头。40、64 声明对应 F030，49–56 四声明外置 F097/Q51。F031:60 形状由 B04 重置并借出，66 生成数据见 `data_generated.h:398`，F097 构建更新并维护通知。计量声明回 S01，候选 C2 托管快照不证本地布局或循环绑定，无额外本地定义。

<a id="q16-reconciliation"></a>
## 局部双向对账

[物理 F030/F031](../../inventory/m03-resources/files-001.md#L41) ↔ [原队列](../../plans/m03-resources/queue-001.md#L26) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q16-expansion) ↔ [签名、支持及待证](../../checklists/m03-resources/methods-q16.md)。F030 两定义及 S01；F031 两内联、六堆宏键及 S02 互斥覆盖。十定义全有勾证，两个支持已交付，无遗漏重复。本组未迁入 F097 四定义、几何算法或候选。正式循环生命周期、数值、设备与 ABI 待证；按队列转 Q17。
