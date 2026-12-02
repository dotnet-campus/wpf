# M02-S2-Q27：分区管理器

[组](checklist-002.md#q27-expansion-next) · [原队列](../../plans/m02-composition/queue-002.md#L11) · [物理登记](../../inventory/m02-composition/files-002.md#L11) · [组账](../../reviews/m02-composition/q27-partition-manager.md) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/B/Q27。

F048 `partitionmanager.cpp:1–1075` 有 24 个类外定义；F049 `partitionmanager.h:1–426` 有六内联和 h:192 的六个 `DECLARE_METERHEAP_ALLOC` 实例（`MemUtils.h:221–227`）。下列成员均归 `CPartitionManager`，省略 SAL；数字为定义首行。条件体见行注与支持片；枚举宏/常量/日志数据及配对声明不另计，Q26/Q28 不重计。

- [x] <a id="q27-b01"></a>B01 · F048:M002 `CPartitionManager()` · 93；日志 95–97。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b01)
- [x] <a id="q27-b02"></a>B02 · F048:M004 `static HRESULT Create(int nPriority, CPartitionManager** ppm)` · 138，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b02)
- [x] <a id="q27-b03"></a>B03 · F048:M006 `HRESULT Initialize(int nPriority)` · 195，独占；`DBG==1` 计量。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b03)
- [x] <a id="q27-b04"></a>B04 · F048:M024 `HRESULT UpdateSchedulerSettings(int nPriority)` · 1032，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b04)
- [x] <a id="q27-b05"></a>B05 · F048:M008 `HRESULT CreateWorkerThread(int nPriority)` · 302，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b05)
- [x] <a id="q27-b06"></a>B06 · F048:M005 `HRESULT GetComposedEventId(UINT* pcEventId)` · 165。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b06)
- [x] B06 · F049:M007 `int GetWorkerThreadPriority() const` · h:242。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b06)
- [x] B06 · F049:M008 `UINT GetWorkerThreadCount() const` · h:281。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b06)
- [x] B06 · F049:M009 `inline CCompatSettings& GetCompatSettings()` · h:283。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b06)
- [x] <a id="q27-b07"></a>B07 · F048:M009 `bool ScheduleBatchProcessing(Partition* pPartition, CMilCommandBatch* pBatch)` · 356，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b07)
- [x] <a id="q27-b08"></a>B08 · F048:M010 `void ScheduleCompositionPass(Partition* pPartition)` · 412。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b08)
- [x] B08 · F048:M011 `void ScheduleRenderingPass(Partition* pPartition)` · 437。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b08)
- [x] <a id="q27-b09"></a>B09 · F048:M012 `void SchedulePresentAndCompleteProcessing(Partition* pPartition)` · 463。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b09)
- [x] B09 · F048:M013 `void CompleteProcessing(Partition* pPartition)` · 487。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b09)
- [x] <a id="q27-b10"></a>B10 · F048:M015 `void SetPartitionState(Partition* pPartition, PartitionState flagsToClear, PartitionState flagsToSet)` · 563，独占；条件日志改变临时持有。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b10)
- [x] <a id="q27-b11"></a>B11 · F048:M016 `void ActivateDeferredPartitions(PartitionState flags)` · 627，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b11)
- [x] <a id="q27-b12"></a>B12 · F048:M022 `WorkType GetWork(Partition** ppPartition)` · 849，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b12)
- [x] <a id="q27-b13"></a>B13 · F048:M014 `void ZombifyPartitionAndCompleteProcessing(Partition* pPartition, HRESULT hrFailureCode)` · 508，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b13)
- [x] <a id="q27-b14"></a>B14 · F048:M017 `void HandleZombiePartition(Partition* pPartition)` · 661，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b14)
- [x] <a id="q27-b15"></a>B15 · F048:M021 `void Shutdown()` · 827，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b15)
- [x] <a id="q27-b16"></a>B16 · F048:M020 `void StopWorkerThreads()` · 748，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b16)
- [x] <a id="q27-b17"></a>B17 · F048:M023 `void ThreadStopped(CPartitionThread* pThread)` · 1009，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b17)
- [x] <a id="q27-b18"></a>B18 · F048:M018 `VOID ReleasePartitions()` · 692，独占。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b18)
- [x] <a id="q27-b19"></a>B19 · F048:M003 `~CPartitionManager()` · 116；条件日志。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b19)
- [x] B19 · F048:M007 `void ReleaseSchedulerResources()` · 275。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b19)
- [x] <a id="q27-b20"></a>B20 · F048:M001 `static void LogEvent(PartitionManagerEvent::FlagsEnum event, DWORD value)` · 53，独占；`ENABLE_PARTITION_MANAGER_LOG`。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b20)
- [x] <a id="q27-b21"></a>B21 · F048:M019 `bool CurrentThreadIsWorkerThread()` · 716；`DBG_ANALYSIS`。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b21)
- [x] <a id="q27-b22"></a>B22 · F049:M010 `inline void Lock()` · h:391。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b22)
- [x] B22 · F049:M011 `inline void Unlock()` · h:396。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b22)
- [x] B22 · F049:M012 `inline BOOL Locked()` · h:402；`DBG`。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b22)
- [x] <a id="q27-b23"></a>B23 · F049:M001 `inline void* __cdecl operator new(size_t cb)` · h:192。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b23)
- [x] B23 · F049:M002 `inline void* __cdecl operator new[](size_t cb)` · h:192。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b23)
- [x] B23 · F049:M003 `inline void __cdecl operator delete(void* pv)` · h:192。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b23)
- [x] B23 · F049:M004 `inline void __cdecl operator delete[](void* pv)` · h:192。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b23)
- [x] <a id="q27-b24"></a>B24 · F049:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:192。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b24)
- [x] B24 · F049:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:192。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-b24)

- [x] <a id="q27-s01"></a>S01 · F048 PCH、全局/日志计量、调试控制与配置。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-s01)
- [x] <a id="q27-s02"></a>S02 · F049 常量、枚举、布局及配对声明。[证据](../../reviews/m02-composition/q27-partition-manager.md#q27-s02)
- [x] <a id="q27-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q27-partition-manager.md#q27-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收；四格 NotRun，Stage3GlobalLocked。
