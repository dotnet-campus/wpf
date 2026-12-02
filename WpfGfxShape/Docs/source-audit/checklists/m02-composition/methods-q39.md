# M02-S2-Q39：同线程合成

[组](checklist-002.md#q39-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L23) · [物理登记](../../inventory/m02-composition/files-002.md#L35) · [组账](../../reviews/m02-composition/q39-same-thread.md)。owner M02/B/Q39。

F072 `samethreadcomposition.cpp:1–256` 十个类外定义；F073 `samethreadcomposition.h:1–87` 六个清零堆实例（h:40 / `MemUtils.h:229–235`）。日志条件归 SubmitBatch，配对声明及 Q08/Q26 基类不重计。签名均属 `CSameThreadComposition`，省略 SAL。

- [x] <a id="q39-b01"></a>B01 · F072:M001 `CSameThreadComposition(MilMarshalType::Enum marshalType)` · 35–40。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b01)
- [x] B01 · F072:M002 `virtual ~CSameThreadComposition()` · 50–52。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b01)
- [x] <a id="q39-b02"></a>B02 · F072:M003 `static HRESULT Create(MilMarshalType::Enum marshalType, CSameThreadComposition** ppSynchronousComposition)` · 67–88，独占。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b02)
- [x] <a id="q39-b03"></a>B03 · F072:M004 `HRESULT SubmitBatch(CMilCommandBatch* pBatch)` · 104–137，独占；ENABLE_PARTITION_MANAGER_LOG。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b03)
- [x] <a id="q39-b04"></a>B04 · F072:M005 `void EnqueueBatch(CMilCommandBatch* pBatch)` · 151–156。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b04)
- [x] B04 · F072:M006 `void ScheduleCompositionPass()` · 171–174。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b04)
- [x] <a id="q39-b05"></a>B05 · F072:M007 `HRESULT OnBeginComposition()` · 191–194。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b05)
- [x] B05 · F072:M008 `HRESULT OnEndComposition()` · 211–214。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b05)
- [x] B05 · F072:M009 `void OnShutdownComposition()` · 231–234。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b05)
- [x] B05 · F072:M010 `HRESULT OnZombieComposition()` · 251–254。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b05)
- [x] <a id="q39-b06"></a>B06 · F073:M001 `inline void* __cdecl operator new(size_t cb)` · h:40。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b06)
- [x] B06 · F073:M002 `inline void* __cdecl operator new[](size_t cb)` · h:40。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b06)
- [x] B06 · F073:M003 `inline void __cdecl operator delete(void* pv)` · h:40。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b06)
- [x] B06 · F073:M004 `inline void __cdecl operator delete[](void* pv)` · h:40。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b06)
- [x] <a id="q39-b07"></a>B07 · F073:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:40。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b07)
- [x] B07 · F073:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:40。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-b07)

- [x] <a id="q39-s01"></a>S01 · F072 编译、计量及日志条件支持。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-s01)
- [x] <a id="q39-s02"></a>S02 · F073 声明、包含及堆配置支持。[证据](../../reviews/m02-composition/q39-same-thread.md#q39-s02)
- [x] <a id="q39-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q39-same-thread.md#q39-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
