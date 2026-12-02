# M02-S2-Q21：通用句柄表

[组](checklist-001.md#q21-expansion-next) · [队列](../../plans/m02-composition/queue-001.md#L32) · [物理登记](../../inventory/m02-composition/files-001.md#L49) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q21。

`core/uce/handletable.cpp` 十个类外定义；`handletable.h:1–214` 一个显式类内构造及六个 `DECLARE_METERHEAP_ALLOC` 实例（h:211，`MemUtils.h:221–227`）。配对声明、计量、步长/空槽宏及 DBG 常量是支持项，不重计。以下省略 SAL。

- [x] <a id="q21-b01"></a>B01 · **F037:M001** `HANDLE_TABLE::HANDLE_TABLE(UINT cbEntry)` · 43–66。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b01)
- [x] **F037:M002** `virtual HANDLE_TABLE::~HANDLE_TABLE()` · 78–116，DBG/NEVER。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b01)
- [x] **F038:M001** `CMILHandleTable::CMILHandleTable()` · h:207–209。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b01)
- [x] <a id="q21-b02"></a>B02 · **F037:M003** `HRESULT HANDLE_TABLE::ResizeToFit(HMIL_OBJECT hObject)` · 131–189，独占。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b02)
- [x] <a id="q21-b03"></a>B03 · **F037:M004** `HRESULT HANDLE_TABLE::Resize(UINT cTableSize)` · 209–252，独占。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b03)
- [x] <a id="q21-b04"></a>B04 · **F037:M005** `HRESULT HANDLE_TABLE::GetNewEntry(DWORD type, HMIL_OBJECT* phObject)` · 273–366，独占。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b04)
- [x] <a id="q21-b05"></a>B05 · **F037:M006** `HRESULT HANDLE_TABLE::AssignEntry(HMIL_OBJECT object, DWORD type)` · 390–438，独占。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b05)
- [x] <a id="q21-b06"></a>B06 · **F037:M007** `BOOL HANDLE_TABLE::ValidEntry(DWORD type, HMIL_OBJECT object) const` · 459–487。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b06)
- [x] **F037:M008** `BOOL HANDLE_TABLE::ValidEntry(HMIL_OBJECT object) const` · 507–528。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b06)
- [x] **F037:M009** `DWORD HANDLE_TABLE::GetObjectType(HMIL_OBJECT object)` · 538–548。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b06)
- [x] <a id="q21-b07"></a>B07 · **F037:M010** `VOID HANDLE_TABLE::DestroyHandle(HMIL_OBJECT object)` · 560–578。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b07)
- [x] <a id="q21-b08"></a>B08 · **F038:M002** `inline void* __cdecl CMILHandleTable::operator new(size_t cb)` · h:211。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b08)
- [x] **F038:M003** `inline void* __cdecl CMILHandleTable::operator new[](size_t cb)` · h:211。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b08)
- [x] **F038:M004** `inline void __cdecl CMILHandleTable::operator delete(void* pv)` · h:211。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b08)
- [x] **F038:M005** `inline void __cdecl CMILHandleTable::operator delete[](void* pv)` · h:211。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b08)
- [x] <a id="q21-b09"></a>B09 · **F038:M006** `inline void* __cdecl CMILHandleTable::operator new(size_t cb, void* pv)` · h:211。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b09)
- [x] **F038:M007** `inline void __cdecl CMILHandleTable::operator delete(void* pv, void*)` · h:211。[证据](../../reviews/m02-composition/q21-handle-table.md#q21-b09)
- [x] <a id="q21-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q21-handle-table.md#q21-reconciliation)，不代替正式验收。

- [ ] 支持/映射正式处置：实际 DBG/NEVER、项目和计量堆、条目跨度/类型字段 ABI、调用者生命周期与候选绑定待证。四格 NotRun，Stage3GlobalLocked。
