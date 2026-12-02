# M02-S2-Q23：从句柄表

[组](checklist-001.md#q23-expansion-next) · [队列](../../plans/m02-composition/queue-001.md#L34) · [物理登记](../../inventory/m02-composition/files-001.md#L53) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q23。

`core/uce/htslave.cpp:1–474` 有 12 个类外定义；`htslave.h:1–139` 有四个显式内联及 h:34 的六个分配运算符实例（共享模板不重计）。头中其余声明回连 cpp，布局/计量/包含另列支持片；两文件无本地条件定义。未单列 CandidateOnly：候选托管表与服务是比较边，不计入原定义；具体分支见证据。签名省略 SAL。

- [x] <a id="q23-b01"></a>B01 · **F041:M002** `CMilSlaveHandleTable::CMilSlaveHandleTable()` · 112–117。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b01)
- [x] **F041:M004** `MIL_RESOURCE_TYPE CMilSlaveHandleTable::GetObjectType(HMIL_OBJECT object)` · 151–154。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b01)
- [x] **F041:M011** `CMilSlaveHandleTable::HANDLE_ENTRY* CMilSlaveHandleTable::GetEntry(HMIL_RESOURCE hres)` · 407–417。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b01)
- [x] <a id="q23-b02"></a>B02 · **F041:M006** `HRESULT CMilSlaveHandleTable::AllocateEntryAtHandle(HMIL_RESOURCE hres, MIL_RESOURCE_TYPE type, HANDLE_ENTRY** ppEntry)` · 197–227。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b02)
- [x] <a id="q23-b03"></a>B03 · **F041:M007** `HRESULT CMilSlaveHandleTable::InitializeHandle(HMIL_RESOURCE hResource, CMilSlaveResource* pResource)` · 239–260。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b03)
- [x] <a id="q23-b04"></a>B04 · **F041:M001** `HRESULT CMilSlaveHandleTable::CreateEmptyResource(CComposition* pDevice, CMilServerChannel* pChannel, const MILCMD_CHANNEL_CREATERESOURCE* pCmd, CMilSlaveResource** ppResource)` · 33–104，独占。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b04)
- [x] <a id="q23-b05"></a>B05 · **F041:M005** `CMilSlaveResource* CMilSlaveHandleTable::GetResource(HMIL_RESOURCE hres, MIL_RESOURCE_TYPE type) const` · 167–185。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b05)
- [x] **F042:M007** `BOOL CMilSlaveHandleTable::IsValidResource(HMIL_RESOURCE hResource, MIL_RESOURCE_TYPE type, BOOL fHandleMustExist = TRUE) const` · h:57–67。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b05)
- [x] <a id="q23-b06"></a>B06 · **F041:M009** `HRESULT CMilSlaveHandleTable::DuplicateHandle(CMilServerChannel* pSourceChannel, HMIL_RESOURCE hOriginal, CMilServerChannel* pTargetChannel, HMIL_RESOURCE hDuplicate)` · 313–358，独占。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b06)
- [x] <a id="q23-b07"></a>B07 · **F041:M010** `HRESULT CMilSlaveHandleTable::DeleteHandle(HMIL_RESOURCE hResource)` · 371–394，独占。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b07)
- [x] <a id="q23-b08"></a>B08 · **F041:M012** `bool CMilSlaveHandleTable::ReleaseHandleTableEntries(const CComposition* pComposition)` · 429–472，独占。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b08)
- [x] <a id="q23-b09"></a>B09 · **F041:M008** `void CMilSlaveHandleTable::BreakLinksForCyclicResources()` · 278–298，独占。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b09)
- [x] <a id="q23-b10"></a>B10 · **F041:M003** `CMilSlaveHandleTable::~CMilSlaveHandleTable()` · 119–140，独占。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b10)
- [x] <a id="q23-b11"></a>B11 · **F042:M008** `void CMilSlaveHandleTable::SetComposition(CComposition* pComposition)` · h:78。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b11)
- [x] **F042:M009** `CComposition* CMilSlaveHandleTable::GetComposition()` · h:79。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b11)
- [x] **F042:M010** `void CMilSlaveHandleTable::RegisterCyclicResource(CMilCyclicResourceListEntry* cyclicResource)` · h:85–90。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b11)
- [x] <a id="q23-b12"></a>B12 · **F042:M001** `inline void* __cdecl CMilSlaveHandleTable::operator new(size_t cb)` · h:34。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b12)
- [x] **F042:M002** `inline void* __cdecl CMilSlaveHandleTable::operator new[](size_t cb)` · h:34。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b12)
- [x] **F042:M003** `inline void __cdecl CMilSlaveHandleTable::operator delete(void* pv)` · h:34。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b12)
- [x] **F042:M004** `inline void __cdecl CMilSlaveHandleTable::operator delete[](void* pv)` · h:34。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b12)
- [x] <a id="q23-b13"></a>B13 · **F042:M005** `inline void* __cdecl CMilSlaveHandleTable::operator new(size_t cb, void* pv)` · h:34。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b13)
- [x] **F042:M006** `inline void __cdecl CMilSlaveHandleTable::operator delete(void* pv, void*)` · h:34。[证据账](../../reviews/m02-composition/q23-slave-handles.md#q23-b13)

- [x] <a id="q23-s01"></a>S01 · F041 包含、计量、跟踪支持；不新增定义。[静态证据](../../reviews/m02-composition/q23-slave-handles.md#q23-s01)
- [x] <a id="q23-s02"></a>S02 · F042 配对声明、布局、包含和计量支持；不新增定义。[静态证据](../../reviews/m02-composition/q23-slave-handles.md#q23-s02)
- [x] <a id="q23-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q23-slave-handles.md#q23-reconciliation)，不代替正式验收。
- [ ] 正式支持与候选映射验收；`mapping=NeedsEvidence / finding=NeedsEvidence`，四格 NotRun，Stage3GlobalLocked。
