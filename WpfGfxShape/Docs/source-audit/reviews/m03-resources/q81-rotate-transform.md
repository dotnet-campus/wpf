# M03/T/Q81 · RotateTransform

[物理 F152/F153](../../inventory/m03-resources/files-003.md#L20) · [任务](../../checklists/m03-resources/checklist-004.md#q81-expansion)。核实现至 85、头至 59；均属 `CMilRotateTransformDuce`。

- [x] F152:M001 `~CMilRotateTransformDuce()`（26–29）：调用生成解绑。
- [x] F152:M002 `HRESULT GetMatrixCore(CMILMatrix *pmat)`（39–83）：先同步动画，失败不写矩阵；角度先 double fmod 360 再窄化，中心转换为 float，按负中心平移→Z 旋转→正中心平移合成。非有限输入无本地排除，不将窄化等同精确旋转。
- [x] F153:M007 `CMilRotateTransformDuce(__in_ecount(1) CComposition* pComposition)`（30–34）：转基类并置 dirty。
- [x] F153:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（40–43）：本类型或基类。
- [x] F153:M001 `void* operator new(size_t cb)`（28）：同堆零填充。
- [x] F153:M002 `void* operator new[](size_t cb)`（28）：同堆零填充数组。
- [x] F153:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F153:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F153:M005 `void* operator new(size_t cb, void* pv)`（28）：清给定区间返址。
- [x] F153:M006 `void operator delete(void* pv, void*)`（28）：定位失败匹配释放；CLEAR 完整共享限定见 Q40。

S01/F152：PCH、dxlayer、计量；S02/F153：声明、计量 extern、友元和数据字段。复用 [Q51 M113–M116](q51-transform2d-members.md)，不重审重计。候选沿该片 `GeneratedImageTransform` 与几何消费核中心、角度量化与组合方向，实际等价待证。10 手写定义、2 支持片，显式本体完成；正式门未勾，四格 NotRun，Stage3GlobalLocked。
