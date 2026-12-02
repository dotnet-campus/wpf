# M02-S2-Q31：3D 预渲染上下文

[组](checklist-002.md#q31-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L15) · [物理登记](../../inventory/m02-composition/files-002.md#L19) · [组账](../../reviews/m02-composition/q31-prerender3d.md) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q31。

F056 `core/uce/Prerender3DContext.cpp:1–222` 五个类外定义；F057 `Prerender3DContext.h:1–121` 三个内联及 h:41 六个清零堆实例（`MemUtils.h:229–235`）。签名均属 `CPrerender3DContext`，省略 SAL；无本地预处理条件，配对声明与共享模板不计。Q20 walker、Q14 调用者、M03 模型遍历只引用。

- [x] <a id="q31-b01"></a>B01 · F057:M001 `CPrerender3DContext()` · h:39。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b01)
- [x] B01 · F056:M003 `virtual ~CPrerender3DContext()` · 110–113。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b01)
- [x] <a id="q31-b02"></a>B02 · F056:M001 `static HRESULT Create(CPrerender3DContext** ppPrerender3DContext)` · 33–54，独占。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b02)
- [x] <a id="q31-b03"></a>B03 · F056:M002 `HRESULT Compute(CMilVisual3D* pRoot, CMILMatrix* pViewTransform, CMILLightData* pLightData, bool fComputeClipPlanes, float& flNearPlane, float& flFarPlane, bool& fRenderRequired)` · 71–101，独占。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b03)
- [x] <a id="q31-b04"></a>B04 · F057:M008 `HRESULT Compute(CMilVisual3D* pRoot, CMILMatrix* pViewTransform, CMILLightData* pLightData, bool& fRenderRequired)` · h:50–68。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b04)
- [x] B04 · F057:M009 `HRESULT Compute(CMilVisual3D* pRoot, CMILMatrix* pViewTransform, CMILLightData* pLightData, float& flNearPlane, float& flFarPlane, bool& fRenderRequired)` · h:70–87。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b04)
- [x] <a id="q31-b05"></a>B05 · F056:M004 `HRESULT PreSubgraph(BOOL* pfVisitChildren)` · 131 起，独占。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b05)
- [x] <a id="q31-b06"></a>B06 · F056:M005 `HRESULT PostSubgraph()` · 205–220。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b06)
- [x] <a id="q31-b07"></a>B07 · F057:M002 `inline void* __cdecl operator new(size_t cb)` · h:41。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b07)
- [x] B07 · F057:M003 `inline void* __cdecl operator new[](size_t cb)` · h:41。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b07)
- [x] B07 · F057:M004 `inline void __cdecl operator delete(void* pv)` · h:41。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b07)
- [x] B07 · F057:M005 `inline void __cdecl operator delete[](void* pv)` · h:41。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b07)
- [x] <a id="q31-b08"></a>B08 · F057:M006 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:41。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b08)
- [x] B08 · F057:M007 `inline void __cdecl operator delete(void* pv, void*)` · h:41。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-b08)

- [x] <a id="q31-s01"></a>S01 · F056 编译、计量与遍历分派支持。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-s01)
- [x] <a id="q31-s02"></a>S02 · F057 布局、包含、声明与堆计量支持。[证据](../../reviews/m02-composition/q31-prerender3d.md#q31-s02)
- [x] <a id="q31-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q31-prerender3d.md#q31-reconciliation)，不代替正式验收。
- [ ] 正式支持/映射验收；四格 NotRun，Stage3GlobalLocked。
