# M03/D/Q15 三维相机基类签名与支持

[任务](checklist-001.md#q15-expansion) · [队列](../../plans/m03-resources/queue-001.md#L25) · [物理](../../inventory/m03-resources/files-001.md#L39) · [组账](../../reviews/m03-resources/q15-camera.md)。全读 F028 `camera.cpp:1–74` 与 F029 `camera.h:1–65`。F028 一个定义；F029 两个显式内联、28 行六堆宏实例。四个纯虚及辅助声明不重计；无本地条件方法、自由函数、模板或匿名定义。以下成员均属 `CMilCameraDuce`；共享宏本体与派生定义不迁入。

- [x] <a id="q15-b01"></a>B01 · F029:M007 `CMilCameraDuce(__in_ecount(1) CComposition*)` · 30–32，protected。[证据](../../reviews/m03-resources/q15-camera.md#q15-b01)
- [x] B01 · F029:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · 53–56。[证据](../../reviews/m03-resources/q15-camera.md#q15-b01)
- [x] <a id="q15-b02"></a>B02 · F028:M001 `HRESULT CMilCameraDuce::PrependInverseTransform(__in_ecount_opt(1) CMilTransform3DDuce* pTransform, __inout_ecount(1) CMILMatrix* pViewMatrix)` · 47–73，F029:59–62 static；独占。[证据](../../reviews/m03-resources/q15-camera.md#q15-b02)
- [x] <a id="q15-b03"></a>B03 · F029:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)` · 28 → `MemUtils.h:230`。[证据](../../reviews/m03-resources/q15-camera.md#q15-b03)
- [x] B03 · F029:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)` · 28 → 宏:231。[证据](../../reviews/m03-resources/q15-camera.md#q15-b03)
- [x] <a id="q15-b04"></a>B04 · F029:M003 `inline void __cdecl operator delete(void* pv)` · 28 → 宏:232。[证据](../../reviews/m03-resources/q15-camera.md#q15-b04)
- [x] B04 · F029:M004 `inline void __cdecl operator delete[](void* pv)` · 28 → 宏:233。[证据](../../reviews/m03-resources/q15-camera.md#q15-b04)
- [x] <a id="q15-b05"></a>B05 · F029:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)` · 28 → 宏:234；独占。[证据](../../reviews/m03-resources/q15-camera.md#q15-b05)
- [x] <a id="q15-b06"></a>B06 · F029:M006 `inline void __cdecl operator delete(void* pv, void*)` · 28 → 宏:235；独占。[证据](../../reviews/m03-resources/q15-camera.md#q15-b06)

- [x] <a id="q15-s01"></a>S01 · F028:1–46,74 · PCH、计量、命名空间及逆变换合同。[证据](../../reviews/m03-resources/q15-camera.md#q15-s01)
- [x] <a id="q15-s02"></a>S02 · F029:1–27,29,33–52,57–65 · 配对声明、抽象接口、包含及计量。[证据](../../reviews/m03-resources/q15-camera.md#q15-s02)

<a id="q15-open-evidence"></a>

- [ ] B01 实际类型查询、基类绑定及 ABI；[判据](../../reviews/m03-resources/q15-camera.md#q15-b01)。
- [ ] B02 矩阵顺序、失败/奇异及消费；[判据](../../reviews/m03-resources/q15-camera.md#q15-b02)。
- [ ] B03–B06 重载、异常配置与实际堆映射；[判据](../../reviews/m03-resources/q15-camera.md#q15-b03)。
- [ ] S01/S02 计量、布局和实际包含；[判据](../../reviews/m03-resources/q15-camera.md#q15-s01)。
- [x] <a id="q15-reconciliation"></a>[局部对账](../../reviews/m03-resources/q15-camera.md#q15-reconciliation)（不替代正式门）。
