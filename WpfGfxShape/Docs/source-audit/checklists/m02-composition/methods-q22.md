# M02-S2-Q22：主句柄表

[组](checklist-001.md#q22-expansion-next) · [队列](../../plans/m02-composition/queue-001.md#L33) · [物理登记](../../inventory/m02-composition/files-001.md#L51) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q22。

`core/uce/htmaster.cpp:1–455` 七个类外定义；`htmaster.h:1–104` 六个 `DECLARE_METERHEAP_ALLOC` 运算符（h:36，模板 `MemUtils.h:221–227`）。配对声明、`HANDLE_ENTRY` 首字段类型及 idxFree 链、PCH/计量标记均不重计；无显式析构或文件内条件定义。签名省略 SAL。

- [x] <a id="q22-b01"></a>B01 · **F039:M001** `CMilMasterHandleTable::CMilMasterHandleTable()` · 22–25。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b01)
- [x] **F039:M002** `CMilMasterHandleTable::HANDLE_ENTRY* CMilMasterHandleTable::GetEntry(HMIL_RESOURCE hResource) const` · 28–47。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b01)
- [x] <a id="q22-b02"></a>B02 · **F039:M003** `HRESULT CMilMasterHandleTable::CreateOrAddRefOnChannel(CMilChannel* pChannel, MIL_RESOURCE_TYPE type, HMIL_RESOURCE* ph)` · 66–149，独占。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b02)
- [x] <a id="q22-b03"></a>B03 · **F039:M004** `HRESULT CMilMasterHandleTable::DuplicateHandle(CMilChannel* pSourceChannel, HMIL_RESOURCE hOriginal, CMilChannel* pTargetChannel, HMIL_RESOURCE* phDuplicate)` · 165–245，独占。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b03)
- [x] <a id="q22-b04"></a>B04 · **F039:M005** `HRESULT CMilMasterHandleTable::ReleaseOnChannel(CMilChannel* pChannel, HMIL_RESOURCE h, BOOL* pfDeleted)` · 264–355，独占。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b04)
- [x] <a id="q22-b05"></a>B05 · **F039:M006** `HRESULT CMilMasterHandleTable::GetRefCountOnChannel(CMilChannel* pChannel, HMIL_RESOURCE h, UINT* pcRefs)` · 370–407。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b05)
- [x] <a id="q22-b06"></a>B06 · **F039:M007** `VOID CMilMasterHandleTable::FlushChannelHandles(UINT idxFree)` · 424–453，独占。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b06)
- [x] <a id="q22-b07"></a>B07 · **F040:M001** `inline void* __cdecl CMilMasterHandleTable::operator new(size_t cb)` · h:36。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b07)
- [x] **F040:M002** `inline void* __cdecl CMilMasterHandleTable::operator new[](size_t cb)` · h:36。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b07)
- [x] **F040:M003** `inline void __cdecl CMilMasterHandleTable::operator delete(void* pv)` · h:36。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b07)
- [x] **F040:M004** `inline void __cdecl CMilMasterHandleTable::operator delete[](void* pv)` · h:36。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b07)
- [x] <a id="q22-b08"></a>B08 · **F040:M005** `inline void* __cdecl CMilMasterHandleTable::operator new(size_t cb, void* pv)` · h:36。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b08)
- [x] **F040:M006** `inline void __cdecl CMilMasterHandleTable::operator delete(void* pv, void*)` · h:36。[证据](../../reviews/m02-composition/q22-master-handles.md#q22-b08)
- [x] <a id="q22-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q22-master-handles.md#q22-reconciliation)，不代替正式验收。

- [ ] 支持/映射正式处置：锁与借用条目、主从表与提交顺序、诊断、实际 PCH/计量堆和双架构 ABI。四格 NotRun，Stage3GlobalLocked。
