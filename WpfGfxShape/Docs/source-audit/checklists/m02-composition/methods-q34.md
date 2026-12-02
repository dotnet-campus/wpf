# M02-S2-Q34：内容边界计算

[组](checklist-002.md#q34-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L18) · [物理登记](../../inventory/m02-composition/files-002.md#L25) · [组账](../../reviews/m02-composition/q34-content-bounds.md)。owner M02/C/Q34。

F062 `RenderDataBounder.cpp:1–297` 六个类外定义；F063 `RenderDataBounder.h:1–87` 只在 h:43 实例化六个 `DECLARE_METERHEAP_ALLOC` 运算符，另有配对声明与 DBG 字段。签名均属 `CContentBounder`，省略 SAL。WHEN_DBG、DBG_ANALYSIS 与绘图指令分派归调用定义，不单立键；Q14/Q30 不重计。

- [x] <a id="q34-b01"></a>B01 · F062:M001 `CContentBounder(CComposition* pComposition)` · 30–42；WHEN_DBG。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b01)
- [x] B01 · F062:M002 `~CContentBounder()` · 51–55。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b01)
- [x] <a id="q34-b02"></a>B02 · F062:M003 `static HRESULT Create(CComposition* pComposition, CContentBounder** ppContentBounder)` · 66–96，独占。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b02)
- [x] <a id="q34-b03"></a>B03 · F062:M004 `HRESULT Initialize(CComposition* pComposition)` · 107–132，独占。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b03)
- [x] <a id="q34-b04"></a>B04 · F062:M005 `HRESULT GetContentBounds(CMilSlaveResource* pContent, CMilRectF* prcBounds)` · 143–248，独占；WHEN_DBG/DBG_ANALYSIS。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b04)
- [x] <a id="q34-b05"></a>B05 · F062:M006 `HRESULT GetVisualInnerBounds(CMilVisual* pNode, CMilRectF* prcBounds)` · 259–295，独占。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b05)
- [x] <a id="q34-b06"></a>B06 · F063:M001 `inline void* __cdecl operator new(size_t cb)` · h:43。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b06)
- [x] B06 · F063:M002 `inline void* __cdecl operator new[](size_t cb)` · h:43。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b06)
- [x] B06 · F063:M003 `inline void __cdecl operator delete(void* pv)` · h:43。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b06)
- [x] B06 · F063:M004 `inline void __cdecl operator delete[](void* pv)` · h:43。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b06)
- [x] <a id="q34-b07"></a>B07 · F063:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:43。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b07)
- [x] B07 · F063:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:43。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-b07)

- [x] <a id="q34-s01"></a>S01 · F062 编译、计量及边界绘制分派支持。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-s01)
- [x] <a id="q34-s02"></a>S02 · F063 布局、配对声明、DBG/堆与包含支持。[证据](../../reviews/m02-composition/q34-content-bounds.md#q34-s02)
- [x] <a id="q34-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q34-content-bounds.md#q34-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
