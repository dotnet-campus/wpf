# M02-S2-Q20：图遍历方法清单

[组](checklist-001.md#q20-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L31) · [物理登记](../../inventory/m02-composition/files-001.md#L47) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q20。

原生 `core/uce/graphwalker.cpp` 定义与 `graphwalker.h:1–154` 交叉去重：F035 八个类外定义；F036 六个显式类内方法、六个宏运算符（`MemUtils.h:221–227`）。`IGraphNode`/`IGraphIteratorSink` 纯虚声明不计定义；栈模板、枚举、计量、PCH 和局部宏作为支持边，不迁入定义。下列签名省略 SAL。

- [x] <a id="q20-b01"></a>B01 · **F035:M001** `CGraphWalker::CGraphWalker(Direction dir)` · 31–35。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b01)
- [x] **F035:M002** `VOID CGraphWalker::Initialize()` · 44–54，DBG 状态重置。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b01)
- [x] **F035:M003** `VOID CGraphWalker::BeginWalk(IGraphNode* pRoot)` · 63–81，DBG 状态设定。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b01)
- [x] **F035:M004** `VOID CGraphWalker::EndWalk()` · 91–96。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b01)
- [x] <a id="q20-b02"></a>B02 · **F035:M005** `HRESULT CGraphWalker::GotoFirstChild(IGraphNode** ppFirstChild)` · 105–162，独占，DBG 断言。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b02)
- [x] <a id="q20-b03"></a>B03 · **F035:M006** `HRESULT CGraphWalker::GotoSibling(IGraphNode** ppSibling)` · 174–218，DBG 断言。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b03)
- [x] **F035:M007** `VOID CGraphWalker::GotoParent(IGraphNode** ppParent)` · 226–260，DBG 守卫。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b03)
- [x] <a id="q20-b04"></a>B04 · **F035:M008** `HRESULT CGraphIterator::Walk(IGraphNode* pRoot, IGraphIteratorSink* pSink)` · 276–403，独占。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b04)
- [x] <a id="q20-b05"></a>B05 · **F036:M001** `IGraphNode* CGraphWalker::CurrentNode()` · h:76–82，DBG 断言。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b05)
- [x] **F036:M002** `IGraphNode* CGraphWalker::CurrentParent()` · h:84–90，DBG 断言。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b05)
- [x] **F036:M011** `IGraphNode* CGraphIterator::CurrentParent()` · h:148。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b05)
- [x] **F036:M012** `IGraphNode* CGraphIterator::CurrentNode()` · h:149。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b05)
- [x] <a id="q20-b06"></a>B06 · **F036:M003** `inline void* __cdecl CGraphIterator::operator new(size_t cb)` · h:143，宏。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b06)
- [x] **F036:M004** `inline void* __cdecl CGraphIterator::operator new[](size_t cb)` · h:143，宏。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b06)
- [x] **F036:M005** `inline void __cdecl CGraphIterator::operator delete(void* pv)` · h:143，宏。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b06)
- [x] **F036:M006** `inline void __cdecl CGraphIterator::operator delete[](void* pv)` · h:143，宏。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b06)
- [x] <a id="q20-b07"></a>B07 · **F036:M007** `inline void* __cdecl CGraphIterator::operator new(size_t cb, void* pv)` · h:143，宏。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b07)
- [x] **F036:M008** `inline void __cdecl CGraphIterator::operator delete(void* pv, void*)` · h:143，宏。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b07)
- [x] <a id="q20-b08"></a>B08 · **F036:M009** `CGraphIterator::CGraphIterator()` · h:144。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b08)
- [x] **F036:M010** `CGraphIterator::CGraphIterator(CGraphWalker::Direction dir)` · h:145。[证据](../../reviews/m02-composition/q20-graph-walker.md#q20-b08)
- [x] <a id="q20-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q20-graph-walker.md#q20-reconciliation)，不代替正式验收。

- [ ] 支持与映射正式处置：实际 PCH/DBG、计量堆、栈模板与节点/回调绑定、失败复用和 ABI；四格 NotRun，Stage3GlobalLocked。
