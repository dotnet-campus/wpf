# M02-S2-Q26：分区基类与状态位

[组](checklist-002.md#q26-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L10) · [物理登记](../../inventory/m02-composition/files-002.md#L9) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/B/Q26。

`core/uce/partition.cpp:1–59` 有两个定义，`partition.h:1–243` 有构析及十个内联查询。cpp 的 ENABLE_PARTITION_MANAGER_LOG 仅影响记录，不另立定义；枚举位组、七条纯虚声明、配对声明和包含归支持片；派生类及管理器不重计。

- [x] <a id="q26-b01"></a>B01 · F047:M001 `Partition::Partition()` · h:132–138。[证据](../../reviews/m02-composition/q26-partition.md#q26-b01)
- [x] B01 · F047:M002 `virtual Partition::~Partition()` · h:140。[证据](../../reviews/m02-composition/q26-partition.md#q26-b01)
- [x] <a id="q26-b02"></a>B02 · F047:M004 `bool Partition::IsBeingProcessed() const` · h:174–177。[证据](../../reviews/m02-composition/q26-partition.md#q26-b02)
- [x] B02 · F047:M005 `bool Partition::NeedsBatchProcessing() const` · h:180–183。[证据](../../reviews/m02-composition/q26-partition.md#q26-b02)
- [x] B02 · F047:M006 `bool Partition::NeedsCompositionPass() const` · h:186–189。[证据](../../reviews/m02-composition/q26-partition.md#q26-b02)
- [x] B02 · F047:M007 `bool Partition::NeedsRender() const` · h:192–195。[证据](../../reviews/m02-composition/q26-partition.md#q26-b02)
- [x] B02 · F047:M008 `bool Partition::NeedsPresent() const` · h:198–201。[证据](../../reviews/m02-composition/q26-partition.md#q26-b02)
- [x] <a id="q26-b03"></a>B03 · F047:M003 `bool Partition::IsZombie() const` · h:167–170。[证据](../../reviews/m02-composition/q26-partition.md#q26-b03)
- [x] B03 · F047:M009 `bool Partition::NeedsZombieNotification() const` · h:204–207。[证据](../../reviews/m02-composition/q26-partition.md#q26-b03)
- [x] B03 · F047:M010 `bool Partition::NeedsAttention() const` · h:210–213。[证据](../../reviews/m02-composition/q26-partition.md#q26-b03)
- [x] B03 · F047:M011 `bool Partition::IsEnqueued() const` · h:216–219。[证据](../../reviews/m02-composition/q26-partition.md#q26-b03)
- [x] B03 · F047:M012 `bool Partition::HasAnyFlag(PartitionState flags) const` · h:222–225。[证据](../../reviews/m02-composition/q26-partition.md#q26-b03)
- [x] <a id="q26-b04"></a>B04 · F046:M001 `void Partition::SetStateFlags(PartitionState flags)` · 28–35；日志条件 32–34。[证据](../../reviews/m02-composition/q26-partition.md#q26-b04)
- [x] B04 · F046:M002 `void Partition::ClearStateFlags(PartitionState flags)` · 49–56；日志条件 53–55。[证据](../../reviews/m02-composition/q26-partition.md#q26-b04)

- [x] <a id="q26-s01"></a>S01 · F046:1–59 PCH、编译与条件日志支持。[证据](../../reviews/m02-composition/q26-partition.md#q26-s01)
- [x] <a id="q26-s02"></a>S02 · F047:15–243 枚举位组、侵入链、纯虚分派及管理器所有权。[证据](../../reviews/m02-composition/q26-partition.md#q26-s02)
- [x] <a id="q26-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q26-partition.md#q26-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收：`mapping=NeedsEvidence / finding=NeedsEvidence`；四格 NotRun，Stage3GlobalLocked。
