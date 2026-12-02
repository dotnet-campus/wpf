# M03/G/Q50 · LineGeometry

[物理 F095/F096](../../inventory/m03-resources/files-002.md#L32) · [队列](../../plans/m03-resources/queue-002.md#L21) · [任务](../../checklists/m03-resources/checklist-003.md#q50-expansion)。核执行定义至 `linegeometry.cpp:97`、`linegeometry.h:68`。

- [x] F095:M001 `CMilLineGeometryDuce::~CMilLineGeometryDuce()`（40–43）：生成解绑，不重计。
- [x] F095:M002 `HRESULT CMilLineGeometryDuce::GetShapeDataCore(__deref_out_ecount(1) IShapeData **ppShapeData)`（55–94）：先清输出，按基值与动画写成员线段，再取可空矩阵；成功按需变换并借出成员地址。失败输出仍为空，不复原成员；无本地长度/重合端点判定，继续沿 Q17/Q34。
- [x] F096:M007 `CMilLineGeometryDuce(__in_ecount(1) CComposition* pComposition)`（36–39）：仅转交 Geometry 基类。
- [x] F096:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（45–48）：本类型或几何基类。
- [x] F096:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F096:M002 `void* operator new[](size_t cb)`：同堆零填充数组。
- [x] F096:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F096:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F096:M005 `void* operator new(size_t cb, void* pv)`：清给定区间返原址。
- [x] F096:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放。六实例均 F096:34 CLEAR，完整共享签名见 Q40。

S01/F095：PCH、两项计量；S02/F096：计量 extern、友元、声明、线段成员和生成布局占位，布局归 Q20。类限定名搜索定位 Q51/F097 `marshal_generated.cpp:4758 ProcessUpdate、4854 RegisterNotifiers、4867 UnRegisterNotifiers`，不计。沿 Q34 的候选几何/边界入口对照相同端点、非有限值、变换及描边消费，不能据此判等价或缺实现。

2 外置＋2 内联＋6 宏＝10 定义、2 支持片；整类部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
