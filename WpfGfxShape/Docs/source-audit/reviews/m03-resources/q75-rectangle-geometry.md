# M03/G/Q75 · RectangleGeometry

[物理 F144/F145](../../inventory/m03-resources/files-003.md#L12) · [任务](../../checklists/m03-resources/checklist-004.md#q75-expansion)。核 F144 至 144、F145 至 69；下列均属 `CMilRectangleGeometryDuce`。

- [x] F144:M001 `~CMilRectangleGeometryDuce()`（40–44）：先生成解绑，再删除自有形状。
- [x] F144:M002 `HRESULT GetShapeDataCore(__deref_out_ecount(1) IShapeData **ppShapeData)`（56–141）：先清输出，求矩形/半径动画现值及变换。空/无效矩形建空 CShape；半径相等且无/恒等变换用 CRectangle；其余建 rounded CShape 并按需变换。成功才删旧并借出新形状；失败销毁局部对象、旧成员保留、输出空，与 Q34 dirty/cache 重试对接。
- [x] F145:M007 `CMilRectangleGeometryDuce(__in_ecount(1) CComposition* pComposition)`（36–41）：转交基类，置 dirty、形状空。
- [x] F145:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（47–50）：本类型或基类。
- [x] F145:M001 `void* operator new(size_t cb)`（34）：同堆零填充。
- [x] F145:M002 `void* operator new[](size_t cb)`（34）：同堆零填充数组。
- [x] F145:M003 `void operator delete(void* pv)`（34）：同堆释放。
- [x] F145:M004 `void operator delete[](void* pv)`（34）：同堆数组释放。
- [x] F145:M005 `void* operator new(size_t cb, void* pv)`（34）：清给定区间返址。
- [x] F145:M006 `void operator delete(void* pv, void*)`（34）：定位失败匹配释放，完整共享限定见 Q40。

S01/F144：PCH、计量；S02/F145：计量 extern、声明和字段。复用 [Q51 M123–M125](q51-basic-geometries.md)，不重计。候选沿 Q31/Q37 已定位 bounds/几何访问入口核角半径、非法矩形、非均匀变换及失败后旧形状寿命，不据同名推定等价。10 本地定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
