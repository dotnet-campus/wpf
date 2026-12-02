# M03/I/Q18 D3DImage 签名、支持及待证

[任务](checklist-001.md#q18-expansion) · [队列](../../plans/m03-resources/queue-001.md#L28) · [物理](../../inventory/m03-resources/files-001.md#L45) · [组账](../../reviews/m03-resources/q18-d3dimage.md)。全读 F034 `d3dimage.cpp:1–321`、F035 `d3dimage.h:1–81`。以下成员均归 `CMilD3DImageDuce`，外置与声明配对；无局部条件定义、自由函数、模板或匿名体。F035:67 六个 ALLOC 重载按调用点登记，共享本体与隐式成员不计。断言/诊断宏不增定义。

<a id="q18-class"></a>
## `CMilD3DImageDuce`（hand-written）

以下 18 条保留原签名、文件限定 methodId 与 B01–B12 报告链接。类批按职责聚合：B01–B03 初始化/类型/寿命与通知；B04–B06 元数据/来源与绘制；B07–B08 更新/Present；B09–B12 分配与释放。六个宏重载属于该类，不是生成类。

- [x] <a id="q18-b01"></a>B01 · F034:M001 `CMilD3DImageDuce(__in_ecount(1) CComposition* pComposition)` · 25–29，F035:69 protected。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b01)
- [x] B01 · F035:M001 `__override virtual bool HasContent() const` · 22–25。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b01)
- [x] B01 · F035:M002 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · 46–49。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b01)
- [x] <a id="q18-b02"></a>B02 · F034:M009 `HRESULT RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable* pHandleTable)` · 299–303，F035:62。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b02)
- [x] B02 · F034:M010 `void UnRegisterNotifiers()` · 316–319，F035:63 override。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b02)
- [x] <a id="q18-b03"></a>B03 · F034:M002 `~CMilD3DImageDuce()` · 38–44，F035:70 protected virtual；独占。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b03)
- [x] <a id="q18-b04"></a>B04 · F034:M003 `__override HRESULT GetResolution(__out_ecount(1) double* dDpiX, __out_ecount(1) double* dDpiY) const` · 56–76，F035:37–40 virtual。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b04)
- [x] B04 · F034:M005 `__override HRESULT GetBounds(__in_ecount_opt(1) CContentBounder* pBounder, __out_ecount(1) CMilRectF* prcBounds)` · 128–148，F035:32–35 virtual。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b04)
- [x] <a id="q18-b05"></a>B05 · F034:M004 `__override HRESULT GetBitmapSource(__deref_out_ecount_opt(1) IWGXBitmapSource** ppIWGXBitmapSource)` · 88–116，F035:42–44；独占。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b05)
- [x] <a id="q18-b06"></a>B06 · F034:M006 `__override HRESULT Draw(__in_ecount(1) CDrawingContext* pDC, MilBitmapWrapMode::Enum wrapMode)` · 159–167，F035:27–30 virtual；独占。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b06)
- [x] <a id="q18-b07"></a>B07 · F034:M007 `HRESULT ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_D3DIMAGE* pCmd)` · 179–236，F035:51–54；独占。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b07)
- [x] <a id="q18-b08"></a>B08 · F034:M008 `HRESULT ProcessPresent(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_D3DIMAGE_PRESENT* pCmd)` · 248–286，F035:56–59；独占。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b08)
- [x] <a id="q18-b09"></a>B09 · F035:M003 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)` · 67 → `MemUtils.h:222`。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b09)
- [x] B09 · F035:M004 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)` · 67 → 宏:223。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b09)
- [x] <a id="q18-b10"></a>B10 · F035:M005 `inline void __cdecl operator delete(void* pv)` · 67 → 宏:224。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b10)
- [x] B10 · F035:M006 `inline void __cdecl operator delete[](void* pv)` · 67 → 宏:225。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b10)
- [x] <a id="q18-b11"></a>B11 · F035:M007 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)` · 67 → 宏:226；独占。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b11)
- [x] <a id="q18-b12"></a>B12 · F035:M008 `inline void __cdecl operator delete(void* pv, void*)` · 67 → 宏:227；独占。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-b12)

## 非类支持（独立于类批）

无本地自由函数。S01/S02 是两个已有静态支持片，不计为类型或方法。

- [x] <a id="q18-s01"></a>S01 · F034 非定义段：PCH、计量、注释与空白。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-s01)
- [x] <a id="q18-s02"></a>S02 · F035 非定义段：配对声明、双槽持有关系与包含。候选 C6、原 Interop、渲染及包分派不迁入。[证据](../../reviews/m03-resources/q18-d3dimage.md#q18-f035-support)

<a id="q18-open-evidence"></a>

- [ ] B01 初始化、内容门与类型消费；[判据](../../reviews/m03-resources/q18-d3dimage.md#q18-b01)。
- [ ] B02–B08 双槽消费、引用、失败及事件；[判据](../../reviews/m03-resources/q18-d3dimage.md#q18-b02)。
- [ ] B09–B12 实际 allocator、数组与异常 ABI；[判据](../../reviews/m03-resources/q18-d3dimage.md#q18-b09)。
- [ ] S01/S02 实际包含、诊断计量与布局；[判据](../../reviews/m03-resources/q18-d3dimage.md#q18-s01)。
- [x] <a id="q18-reconciliation"></a>[组末局部对账](../../reviews/m03-resources/q18-d3dimage.md#q18-reconciliation)：F034:M001–M010 与 F035:M001–M008 各唯一、共 18 个既有 Reviewed；S01/S02 独立互斥，外部配对及候选不迁入。无审查或计数净增；不替代正式门。
