# M02-S2-Q33：3D 渲染上下文

[组](checklist-002.md#q33-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L17) · [物理登记](../../inventory/m02-composition/files-002.md#L23) · [组账](../../reviews/m02-composition/q33-render3d.md) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q33。

F060 `core/uce/render3dcontext.cpp:1–228` 五个类外定义；F061 `Render3DContext.h:1–80` 一个内联与 h:69 六个清零堆实例（`MemUtils.h:229–235`）。签名属 `CRender3DContext`，省略 SAL。F060:125–131 DBG 属 Render；配对声明、模板、Q31 前置处理及外部 walker 不重计。

- [x] <a id="q33-b01"></a>B01 · F061:M001 `CRender3DContext()` · h:40。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b01)
- [x] B01 · F060:M002 `virtual ~CRender3DContext()` · 64–67。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b01)
- [x] <a id="q33-b02"></a>B02 · F060:M001 `static HRESULT Create(CRender3DContext** ppPrerender3DContext)` · 34–55，独占。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b02)
- [x] <a id="q33-b03"></a>B03 · F060:M003 `HRESULT Render(CMilVisual3D* pRoot, CDrawingContext* pDrawingContext, CContextState* pContextState, IRenderTargetInternal* pRenderTarget, float fWidth, float fHeight)` · 84–134，独占；DBG。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b03)
- [x] <a id="q33-b04"></a>B04 · F060:M004 `HRESULT PreSubgraph(BOOL* pfVisitChildren)` · 152–192，独占。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b04)
- [x] <a id="q33-b05"></a>B05 · F060:M005 `HRESULT PostSubgraph()` · 210–226。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b05)
- [x] <a id="q33-b06"></a>B06 · F061:M002 `inline void* __cdecl operator new(size_t cb)` · h:69。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b06)
- [x] B06 · F061:M003 `inline void* __cdecl operator new[](size_t cb)` · h:69。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b06)
- [x] B06 · F061:M004 `inline void __cdecl operator delete(void* pv)` · h:69。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b06)
- [x] B06 · F061:M005 `inline void __cdecl operator delete[](void* pv)` · h:69。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b06)
- [x] <a id="q33-b07"></a>B07 · F061:M006 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:69。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b07)
- [x] B07 · F061:M007 `inline void __cdecl operator delete(void* pv, void*)` · h:69。[证据](../../reviews/m02-composition/q33-render3d.md#q33-b07)

- [x] <a id="q33-s01"></a>S01 · F060 编译、计量及 3D 绘制分派支持。[证据](../../reviews/m02-composition/q33-render3d.md#q33-s01)
- [x] <a id="q33-s02"></a>S02 · F061 声明、布局及堆/包含支持。[证据](../../reviews/m02-composition/q33-render3d.md#q33-s02)
- [x] <a id="q33-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q33-render3d.md#q33-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收；四格 NotRun，Stage3GlobalLocked。
