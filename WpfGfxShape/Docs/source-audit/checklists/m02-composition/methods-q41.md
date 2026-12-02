# M02-S2-Q41：资源唤醒调度

[组](checklist-002.md#q41-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L25) · [物理登记](../../inventory/m02-composition/files-002.md#L38) · [组账](../../reviews/m02-composition/q41-schedule-manager.md)。owner M02/B/Q41。

F075 `schedulemanager.cpp:1–332` 十一个类外定义及 `CMilScheduleRecord` 的六个分配宏实例（30）；F076 `schedulemanager.h:1–110` 两内联及 `CMilScheduleManager` 的六个独立实例（65）。无本地条件编译；配对声明、隐式成员、共享宏模板不另计。以下未注明类名的签名属于 `CMilScheduleManager`，省略 SAL。

- [x] <a id="q41-b01"></a>B01 · F075:M007 `CMilScheduleManager()` · 47–53。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b01)
- [x] <a id="q41-b02"></a>B02 · F075:M008 `~CMilScheduleManager()` · 62–73，独占。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b02)
- [x] <a id="q41-b03"></a>B03 · F075:M009 `HRESULT Schedule(CMilSlaveResource* pResource, CMilScheduleRecord** pAnchor, DWORD dwTimeToWake)` · 84–122，独占。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b03)
- [x] <a id="q41-b04"></a>B04 · F076:M007 `HRESULT ScheduleRelative(CMilSlaveResource* pResource, CMilScheduleRecord** ppRecord, DWORD dwTimeDelta)` · h:73 起。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b04)
- [x] B04 · F076:M008 `DWORD GetCurrentTime() const` · h:79 附近。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b04)
- [x] B04 · F075:M012 `DWORD GetNextActivityTimeout() const` · 219–222。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b04)
- [x] <a id="q41-b05"></a>B05 · F075:M010 `void Unschedule(CMilScheduleRecord** pAnchor)` · 132–148。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b05)
- [x] <a id="q41-b06"></a>B06 · F075:M011 `void Tick()` · 159–206，独占。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b06)
- [x] <a id="q41-b07"></a>B07 · F075:M013 `MIL_FORCEINLINE void HookupRecord(CMilScheduleRecord* pRecord, CMilScheduleRecord** pAnchor)` · 232–250，独占。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b07)
- [x] <a id="q41-b08"></a>B08 · F075:M014 `static MIL_FORCEINLINE CMilScheduleRecord* UnhookRecord(CMilScheduleRecord* pRecord)` · 261–277，独占。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b08)
- [x] <a id="q41-b09"></a>B09 · F075:M015 `MIL_FORCEINLINE CMilScheduleRecord* GetFreeRecord()` · 287–298。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b09)
- [x] B09 · F075:M016 `MIL_FORCEINLINE void RecycleRecord(CMilScheduleRecord* pRecord)` · 307–314。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b09)
- [x] B09 · F075:M017 `MIL_FORCEINLINE CMilScheduleRecord* FetchRecycledRecord()` · 323–330。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b09)
- [x] <a id="q41-b10"></a>B10 · F075:M001 `inline void* __cdecl CMilScheduleRecord::operator new(size_t cb)` · 30。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b10)
- [x] B10 · F075:M002 `inline void* __cdecl CMilScheduleRecord::operator new[](size_t cb)` · 30。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b10)
- [x] B10 · F075:M003 `inline void __cdecl CMilScheduleRecord::operator delete(void* pv)` · 30。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b10)
- [x] B10 · F075:M004 `inline void __cdecl CMilScheduleRecord::operator delete[](void* pv)` · 30。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b10)
- [x] <a id="q41-b11"></a>B11 · F075:M005 `inline void* __cdecl CMilScheduleRecord::operator new(size_t cb, void* pv)` · 30。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b11)
- [x] B11 · F075:M006 `inline void __cdecl CMilScheduleRecord::operator delete(void* pv, void*)` · 30。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b11)
- [x] <a id="q41-b12"></a>B12 · F076:M001 `inline void* __cdecl operator new(size_t cb)` · h:65。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b12)
- [x] B12 · F076:M002 `inline void* __cdecl operator new[](size_t cb)` · h:65。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b12)
- [x] B12 · F076:M003 `inline void __cdecl operator delete(void* pv)` · h:65。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b12)
- [x] B12 · F076:M004 `inline void __cdecl operator delete[](void* pv)` · h:65。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b12)
- [x] <a id="q41-b13"></a>B13 · F076:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:65。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b13)
- [x] B13 · F076:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:65。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-b13)

- [x] <a id="q41-s01"></a>S01 · F075 PCH、计量、记录布局支持。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-s01)
- [x] <a id="q41-s02"></a>S02 · F076 声明、锚与资源寿命/线程合同。[证据](../../reviews/m02-composition/q41-schedule-manager.md#q41-s02)
- [x] <a id="q41-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q41-schedule-manager.md#q41-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
