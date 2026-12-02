# M02-S2-Q26：分区状态证据账

[签名与支持](../../checklists/m02-composition/methods-q26.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/B/Q26。

逐批签名及支持：[B01](../../checklists/m02-composition/methods-q26.md#q26-b01) · [B02](../../checklists/m02-composition/methods-q26.md#q26-b02) · [B03](../../checklists/m02-composition/methods-q26.md#q26-b03) · [B04](../../checklists/m02-composition/methods-q26.md#q26-b04) · [S01](../../checklists/m02-composition/methods-q26.md#q26-s01) · [S02](../../checklists/m02-composition/methods-q26.md#q26-s02)

<a id="q26-b01"></a>
## B01 · 分区构析

- **F047:M001**（132–138）清 Flink/Blink，置状态 Null 与 zombie 通知失败原因为 S_OK；本体不入队、不获得管理器引用、不返回失败状态。
- **F047:M002**（140）虚析构空体，不摘链、不冲刷批或通知；`partitionmanager.cpp:578–603` 的入/出队职责独立，析构不能代替摘链和释放。派生清理不归本组。

候选 `SameThreadChannel.cs:6–27` 初始化通道/目标注册表及可选视频调度，无侵入链或对应基类析构；设备 NoDevice 与调度 Null 非同域。待核初始/最后引用时列表未挂接、失败原因初值及外部持有寿命。

<a id="q26-b02"></a>
## B02 · 工作与呈现查询

F047 **M004**（174–177）查 BeingProcessed；**M005**（180–183）查 BatchProcessing；**M006**（186–189）查 CompositionPass；**M007**（192–195）查 Render；**M008**（198–201）查 Present。每项只测单比特，不改状态、无锁或错误返回。`partitionmanager.cpp:886–908` 先跳过正在处理者，再按 present、render、batch、deferred compose 选择；不能将 deferred 请求等同于已确认 render。候选 `PartitionScheduler.cs:8–29` 以 pending 队列、调度集合、Work.Compose 和锁表达请求，`SameThreadChannel.cs:29–45` 调用目标注册表渲染，未定位同构五个位门。待分别核空状态、组合置位、工作并发和渲染/呈现优先序。

<a id="q26-b03"></a>
## B03 · 失败、通知与队列查询

F047 **M003**（167–170）读 zombie，**M009**（204–207）单独读待通知，不自动检查 zombie；**M010**（210–213）读 attention 组合掩码，涵盖处理中/待通知而不含 zombie 或 enqueued 本身；**M011**（216–219）只读 enqueued 位，不验证指针；**M012**（222–225）任一交集为真，零掩码总是假。均不加锁或取得引用。`partitionmanager.cpp:578–603,637–640,665,914` 消费这些判断并维护列表引用/工作选择。候选 `SameThreadChannel.cs:16–45` 的 Failure 阻止 Compose，`PartitionScheduler.cs:17–29` 的集合与停止门不是侵入队列状态；未定位独立 zombie 待通知位。待核仅 zombie、zombie+待通知、列表成员与 attention 转换及组合查询。

<a id="q26-b04"></a>
## B04 · 状态位置位与清除

**F046:M001**（28–35）以 OR 置所选位；**F046:M002**（49–56）以 AND NOT 清所选位。二者无返回值、锁或位组合校验，零掩码不改状态；ENABLE_PARTITION_MANAGER_LOG 打开时各记录传入掩码而非最终状态，包含零掩码。`partitionmanager.cpp:575–576,582,595` 先清后置，再单独维护成员标志，不能把本体视作原子状态转换。候选 `PartitionScheduler.cs:17–29` 锁内操作集合并唤醒，不是位掩码或日志对应。待核零、重叠/组合掩码、调用者同步及日志开关下结果与载荷。

<a id="q26-s01"></a>
## S01 · F046 编译与日志支持

F046:15 含 PCH；`uce.vcxproj:78` 编译该单元，`precomp.hpp:87` 聚合 `uce.h:23,48–50` 的日志开关、分区/管理器声明。cpp:32–34,53–55 只有开关开启时传 SetFlags/ClearedFlags 和 DWORD 掩码给 `partitionmanager.cpp:53` 的日志入口，关闭仍修改状态。无第二定义；候选 `PartitionScheduler.cs:45–59` 是命令错误/异常诊断而非位事件。待证生效配置、提供器及事件载荷，不推定运行跟踪。

<a id="q26-s02"></a>
## S02 · F047 状态与纯虚合同

F047:24–118 定义八个独立位及 attention/render-clear/zombify-clear/zombify-set 组合；`partitionmanager.cpp:575–603` 是写位和列表引用生产者，查询消费见 B02/B03。h:126–140 的 IMILRefCount 与 LIST_ENTRY 基类解释管理器的入队 AddRef/摘链 Release；字段、组合及 friend 声明不加键。h:142–164 的 Compose、WaitForVBlank、Present、FlushChannels（默认 false）、NotifyPartitionIsZombie、EnqueueBatch、GetCompositionDeviceState 为七条纯虚声明，派生体留所属组；235/237 回连 F046。h:15 的 pragma 不形成定义，`uce.h:48–50` 是聚合边。候选 `SameThreadChannel.cs:6–45` 和 `PartitionScheduler.cs:8–29` 分开持有队列与失败状态，不证明侵入链或虚 ABI。后续核有效锁/引用次序、默认参数、zombie 停工及通知、双架构布局；静态支持不代替正式验收。

<a id="q26-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L9) ↔ [队列](../../plans/m02-composition/queue-002.md#L10) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q26-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q26.md) ↔ 本账。F046 两状态写入定义、F047 两构析及十个查询合计 14 个已勾定义；B01–B04 均有证据，S01/S02 不增键，声明、派生定义与日志分支不重计。本组无遗漏/重复/未分派。锁、引用、zombie 合同、日志与候选映射仍由 M02/B/Q26 持有并待证；父门不动，四格 NotRun，Stage3GlobalLocked。
