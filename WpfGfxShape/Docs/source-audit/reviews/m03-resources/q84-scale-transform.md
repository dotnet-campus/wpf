# M03/T/Q84 · ScaleTransform

[物理 F158/F159](../../inventory/m03-resources/files-003.md#L26) · [任务](../../checklists/m03-resources/checklist-004.md#q84-expansion)。核实现至 87、头至 59；以下均属 `CMilScaleTransformDuce`。

- [x] F158:M001 `~CMilScaleTransformDuce()`（27–30）：调用生成解绑。
- [x] F158:M002 `HRESULT GetMatrixCore(CMILMatrix *pmat)`（40–85）：同步动画失败不写矩阵；各现值窄化 float，负中心平移→XY 缩放（Z=1）→正中心平移并发布。本体不拒零/负轴或非有限输入。
- [x] F159:M007 `CMilScaleTransformDuce(__in_ecount(1) CComposition* pComposition)`（30–34）：转交基类，并置 dirty。
- [x] F159:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（40–43）：本类或基类。
- [x] F159:M001 `void* operator new(size_t cb)`（28）：同堆零填充。
- [x] F159:M002 `void* operator new[](size_t cb)`（28）：同堆数组零填充。
- [x] F159:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F159:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F159:M005 `void* operator new(size_t cb, void* pv)`（28）：清区间返址。
- [x] F159:M006 `void operator delete(void* pv, void*)`（28）：定位失败匹配释放，共享 CLEAR 限定见 Q40。

S01/F158：PCH、dxlayer、计量。S02/F159：计量 extern、友元、声明与生成字段。复用 [Q51 F097:M105–M108](q51-transform2d-members.md)，不重审重计。候选沿该片 `GeneratedImageTransform` 与 Q93 几何消费核中心、精度、失败及方向，不从入口定位推断等价。10 手写定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
