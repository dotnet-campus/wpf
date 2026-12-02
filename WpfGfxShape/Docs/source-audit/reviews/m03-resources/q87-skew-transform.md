# M03/T/Q87 · SkewTransform

[物理 F164/F165](../../inventory/m03-resources/files-003.md#L32) · [任务](../../checklists/m03-resources/checklist-005.md#q87-expansion)。核实现至 88、头至 59；以下均属 `CMilSkewTransformDuce`。

- [x] F164:M001 `~CMilSkewTransformDuce()`（26–29）：委派生成解绑。
- [x] F164:M002 `HRESULT GetMatrixCore(CMILMatrix *pmat)`（39–86）：先同步，失败不写矩阵。角度先 double fmod 360 后窄化转弧度取正切；Y 进 _12、X 进 _21，按负中心平移→倾斜→正中心平移。未本地拒绝非有限输入或角度奇点附近值。
- [x] F165:M007 `CMilSkewTransformDuce(__in_ecount(1) CComposition* pComposition)`：转基类并置 dirty。
- [x] F165:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`：本类型或基类。
- [x] F165:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F165:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F165:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F165:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F165:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] F165:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放；完整 CLEAR 限定见 Q40。

S01/F164：PCH、dxlayer、计量；S02/F165：计量 extern、友元、声明和生成字段。复用 [Q51 M109–M112](q51-transform2d-members.md)，不重审重计。候选沿该片与 Q93 几何消费核角度、轴对应、中心及失败；不由同名结论证明等价。10 手写定义、2 支持片，整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
