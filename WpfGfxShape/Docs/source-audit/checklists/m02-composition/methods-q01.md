# M02-S2-Q01：Alpha Mask 包装器

[组](checklist-001.md#q01-expansion-next) · [队列](../../plans/m02-composition/queue-001.md#L12) · [物理登记](../../inventory/m02-composition/files-001.md#L13) · [证据账](../../reviews/m02-composition/q01-alpha-mask.md)。owner M02/C/Q01。

F001 `alphamaskwrapper.cpp:1–168` 八个类外定义；F002 `alphamaskwrapper.h:1–83` 六个清零堆实例（22）及一个内联。签名均属 `CMilAlphaMaskWrapper`，省略 SAL；配对声明、计量、共享模板不重计。

- [x] <a id="q01-b01"></a>B01 · F001:M001 `CMilAlphaMaskWrapper()` · 27。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b01)
- [x] B01 · F001:M002 `~CMilAlphaMaskWrapper()` · 42。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b01)
- [x] <a id="q01-b02"></a>B02 · F001:M003 `static HRESULT Create(CMilAlphaMaskWrapper** ppAlphaMask)` · 56。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b02)
- [x] <a id="q01-b03"></a>B03 · F001:M008 `void SetAlphaMask(CMilBrushDuce* pAlphaMask)` · 152，独占。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b03)
- [x] <a id="q01-b04"></a>B04 · F002:M007 `CMilBrushDuce* GetAlphaMask()` · h:56–59。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b04)
- [x] B04 · F001:M004 `void GetVisualPreviousInnerBounds(CMilRectF* prcBounds) const` · 92。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b04)
- [x] B04 · F001:M005 `void SetVisualPreviousInnerBounds(const CMilRectF& prcBounds)` · 107。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b04)
- [x] B04 · F001:M006 `void GetVisualPreviousOuterBounds(CMilRectF* prcBounds) const` · 122。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b04)
- [x] B04 · F001:M007 `void SetVisualPreviousOuterBounds(const CMilRectF& prcBounds)` · 137。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b04)
- [x] <a id="q01-b05"></a>B05 · F002:M001 `inline void* __cdecl operator new(size_t cb)` · h:22。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b05)
- [x] B05 · F002:M002 `inline void* __cdecl operator new[](size_t cb)` · h:22。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b05)
- [x] B05 · F002:M003 `inline void __cdecl operator delete(void* pv)` · h:22。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b05)
- [x] B05 · F002:M004 `inline void __cdecl operator delete[](void* pv)` · h:22。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b05)
- [x] <a id="q01-b06"></a>B06 · F002:M005 `inline void* __cdecl operator new(size_t cb, void* pv)` · h:22。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b06)
- [x] B06 · F002:M006 `inline void __cdecl operator delete(void* pv, void*)` · h:22。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-b06)

- [x] <a id="q01-s01"></a>S01 · F001 编译与计量支持。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-s01)
- [x] <a id="q01-s02"></a>S02 · F002 声明、布局与堆支持。[证据](../../reviews/m02-composition/q01-alpha-mask.md#q01-s02)
- [x] <a id="q01-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q01-alpha-mask.md#q01-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
