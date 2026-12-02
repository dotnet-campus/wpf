# M02-S2-Q42：服务端通道证据账

[签名](../../checklists/m02-composition/methods-q42.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q42。

<a id="q42-b01"></a>
## B01 · 服务端通道构析

F077:M002（69–88）SetInterface 持 transport，保存借用 device 和通道号，显式清从表及 flush 事件；诊断记录联系边。M003（90–94）先释放从表再释放 transport，不释放 device 或关闭事件。候选 `SameThreadChannel.cs:340,670–686` 构建托管协议表，关闭清批/资源，不是这组独立原生对象。待核未建从表时清理、借用设备/事件寿命与末次引用顺序。

<a id="q42-b02"></a>
## B02 · 通道工厂（独占）

F077:M001（29–65）断言设备非空；先分配并 AddRef 通道，再分配并 AddRef 从表，随后移交表及输出通道。任一步 OOM 不写输出，Cleanup 释放局部引用；第一步成功时 transport 已被构造持有，由析构归还。候选 `SameThreadChannel.cs:340` 创建托管表，`PartitionScheduler.cs:151–156,178–188` 另行登记/失败清理。待核两分配点失败的输出哨兵、引用和登记时点。

<a id="q42-b03"></a>
## B03 · 提交批（独占）

F077:M004（99–103）先 `SetChannelPtr(this)` 标记批，再经借用 device 分派并传播 HRESULT；本体不回滚通道关联或承担下层释放。Q39 同线程处理和跨线程队列为不同分派。候选 `PartitionScheduler.cs:90–112` 以 Work 持通道且在门内分离队列，未见原地原生批标记。待核下层拒绝时批所有权、通道引用和同步路径。

<a id="q42-b04"></a>
## B04 · 完成 flush（独占）

F077:M005（108–137）事件存在时 SetEvent 后清槽，即使信号失败也不回退发送消息；不关闭借用句柄，也不传 hrReported。否则构造 SyncFlushReply，载入 hrReported 经 transport 转发；两个路径的操作错误仅诊断，不由 void 返回。候选 `UceChannelExports.cs:464–476` 与 `PartitionScheduler.cs:189–196` 用 barrier 工作和完成结果，未定位相同一次性事件/回包二分。待核强制关闭、信号失败、普通回包及结果可见时序。

<a id="q42-b05"></a>
## B05 · 设置事件与通知转发

F077:M006（142–145）直接覆盖句柄槽，不验证、关闭或发信号，B04 消费。M009（180–185）用现有 transport、原消息指针及通道号转发并返回其 HRESULT，无额外持有。候选 B04 的 barrier 和 `SameThreadChannel.cs:85–101` 的通知近邻非这组 transport 边。待证装入/覆盖、事件持有期、路由目标与投递失败。

<a id="q42-b06"></a>
## B06 · 通道访问器

F077:M007（157–160）借出从表指针，M008（164–167）以 DYNCAST 从借用设备取 composition；不增引用。F078:M009（52–55）按值返回原通道号，不做查验。Q23 使用这些边；候选 `SameThreadChannel.cs:340,670–686` 的资源表和分区是托管关系。待证空/部分构造、设备类型要求及跨关闭借用寿命。

<a id="q42-b07"></a>
## B07 · 引用计数覆盖

F078:M007/M008（35；`RefCountBase.h:74–76`）分别转发 CMILRefCountBase 的 AddRef/Release 并原样返回 ULONG，本体无计数或错误分支。该基类从零开始且非 IUnknown（同头 34–42），B02 显式取得首引用；不重计基类定义。候选 `GeneratedProtocol.cs:562–580` 是协议资源计数，非独立服务端通道。待核最后引用、调用约定和并发下所有权交接。

<a id="q42-b08"></a>
## B08 · 清零堆分配与归还

F078:34 / `MemUtils.h:229–233`：M001/M002 标量/数组走 WPFAllocClear，固定 ProcessHeap、通道计量并传尺寸，直接返回；M003/M004 对应归还 WPFFree，无本地判空或 HRESULT。B02 有标量/OOM 边；候选 `SameThreadChannel.cs:340` 不是原生堆。待核配置、数组调用和匹配释放。

<a id="q42-b09"></a>
## B09 · 定位构造与删除

F078:M005/M006（34；`MemUtils.h:234–235`）定位 new 在输入地址清 cb 字节并回同址；配对 delete 忽略第二指针并将首址交 ProcessHeap。B02 普通 new 与 B08 候选托管分配非定位入口。待核实际绑定、容量及失败构造时释放域。

<a id="q42-s01"></a>
## S01 · F077 编译与协议分派

F077:12–16 引 PCH、定义 MILRender 计量并声明诊断 tag；`uce.vcxproj:92` 编入，`uce.h:38` 聚合 F078。`connectioncontext.cpp:426` 装入强制 flush 事件，B04 消费；同步回包是 MIL_MESSAGE 值，不增定义键。候选 B03/B04 的托管 barrier 不是配置或协议 ABI 证明。待核实际诊断、堆绑定、事件与回包布局和层间寿命。

<a id="q42-s02"></a>
## S02 · F078 布局、声明及引用支持

F078:15–19 计量与前置声明，21–22 引用基类；34/35 两宏实例分别归 B07–B09，普通配对声明回连 F077，`uce.h:38` 聚合。66–78 的通道号、借用 device/事件、持有从表/transport 由 B01–B06 读写，不能从字段指针大小推断两架构布局。候选 `SameThreadChannel.cs:340,670–686` 的托管关系非 ABI 证据。待核实际 vtable、计量与关闭归属。

<a id="q42-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L40) ↔ [队列](../../plans/m02-composition/queue-002.md#L26) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q42-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q42.md) ↔ 本账。F077 九类外定义；F078 一个显式内联、六堆实例、两引用覆盖；共 18 个签名勾选，S01/S02 不增键。声明、共享模板、从表与基类定义不重计；本组无遗漏、重复、未分派。M02/A/Q42 保留事件/同步回包、批所有权、借用、配置/ABI 及候选映射待证；父门未勾、四格 NotRun、Stage3GlobalLocked。
