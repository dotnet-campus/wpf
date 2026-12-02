# M03/T/Q54 · MatrixTransform

[物理](../../inventory/m03-resources/files-002.md#L39) · [任务](../../checklists/m03-resources/checklist-003.md#q54-expansion)。核 `matrix.cpp:19–84`、`matrix.h:19–58`。以下均属 `CMilMatrixTransformDuce`。

- [x] F102:M001 `~CMilMatrixTransformDuce()`（25–28）：调用生成解绑，不重计。
- [x] F102:M002 `HRESULT GetMatrixCore(CMILMatrix *pmat)`（39–82）：断言输出，存在动画则取局部现值，否则借用基值。动画失败先退出，不写目标；成功将 3×2 的六分量窄化为 float，补齐 4×4 的零和单位轴，不做逆矩阵/有限值检查。
- [x] F103:M007 `CMilMatrixTransformDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：只转交 Transform 基类。
- [x] F103:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类型或基类。
- [x] F103:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F103:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F103:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F103:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F103:M005 `void* operator new(size_t cb, void* pv)`：清给定区间返原址。
- [x] F103:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放；均属 F103:28 CLEAR，共享限定见 Q40。

S01/F102：PCH、计量；S02/F103：计量 extern、友元、声明、生成字段。F103:44–50 复用 [Q51/F097:M117–M119](q51-transform2d-members.md)，无生成同步定义。候选沿该片 `GeneratedImageTransform` 和几何消费核动画状态、失败不写、行列布局及窄化，定位不证等价。10 本地定义、2 支持片，整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
