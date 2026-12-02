# M02-S2-Q28：分区工作线程

[组](checklist-002.md#q28-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L12) · [物理登记](../../inventory/m02-composition/files-002.md#L13) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/B/Q28。

F050 `partitionthread.cpp:1–250` 七个类外定义；F051 `partitionthread.h:1–108` 五个显式内联与 h:28 六个清零堆实例（`MemUtils.h:229–235`）。禁止复制的两条私有声明无体；其他声明配对 cpp，Q27 管理器方法不重计；签名省略 SAL。

- [x] <a id="q28-b01"></a>B01 · F050:M002 `CPartitionThread::CPartitionThread(CPartitionManager* pm, int nPriority)` · 63–71。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b01)
- [x] B01 · F051:M007 `virtual HRESULT CPartitionThread::Initialize()` · h:35–38。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b01)
- [x] <a id="q28-b02"></a>B02 · F050:M004 `HRESULT CPartitionThread::StartThread()` · 97–116，独占。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b02)
- [x] <a id="q28-b03"></a>B03 · F050:M001 `static DWORD WINAPI CPartitionThread::ThreadMain(VOID* pv)` · 27–54，独占。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b03)
- [x] <a id="q28-b04"></a>B04 · F050:M007 `virtual DWORD CPartitionThread::Run()` · 219–248，独占。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b04)
- [x] <a id="q28-b05"></a>B05 · F050:M005 `void CPartitionThread::RenderPartition(Partition* pPartition)` · 128，独占。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b05)
- [x] <a id="q28-b06"></a>B06 · F050:M006 `void CPartitionThread::PresentPartition(Partition* pPartition)` · 176，独占。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b06)
- [x] <a id="q28-b07"></a>B07 · F050:M003 `virtual CPartitionThread::~CPartitionThread()` · 79–85。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b07)
- [x] B07 · F051:M008 `virtual HRESULT CPartitionThread::GetComposedEventId(UINT* pcEventId)` · h:42–47。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b07)
- [x] B07 · F051:M009 `inline HANDLE CPartitionThread::GetHandle()` · h:52–55。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b07)
- [x] B07 · F051:M010 `DWORD CPartitionThread::GetThreadId() const` · h:57–60。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b07)
- [x] B07 · F051:M011 `inline CPartitionManager* CPartitionThread::GetPartitionManager()` · h:75–78。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b07)
- [x] <a id="q28-b08"></a>B08 · F051:M001 `inline void* __cdecl CPartitionThread::operator new(size_t cb)` · h:28。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b08)
- [x] B08 · F051:M002 `inline void* __cdecl CPartitionThread::operator new[](size_t cb)` · h:28。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b08)
- [x] B08 · F051:M003 `inline void __cdecl CPartitionThread::operator delete(void* pv)` · h:28。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b08)
- [x] B08 · F051:M004 `inline void __cdecl CPartitionThread::operator delete[](void* pv)` · h:28。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b08)
- [x] <a id="q28-b09"></a>B09 · F051:M005 `inline void* __cdecl CPartitionThread::operator new(size_t cb, void* pv)` · h:28。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b09)
- [x] B09 · F051:M006 `inline void __cdecl CPartitionThread::operator delete(void* pv, void*)` · h:28。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-b09)

- [x] <a id="q28-s01"></a>S01 · F050 编译、系统线程入口、FPU 与工作分派支持。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-s01)
- [x] <a id="q28-s02"></a>S02 · F051 声明、字段布局、包含、计量共享及句柄所有权支持。[证据](../../reviews/m02-composition/q28-partition-thread.md#q28-s02)
- [x] <a id="q28-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q28-partition-thread.md#q28-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收；四格 NotRun，Stage3GlobalLocked。
