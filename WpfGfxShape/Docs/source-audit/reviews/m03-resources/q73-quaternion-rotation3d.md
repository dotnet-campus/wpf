# M03/T/Q73 · QuaternionRotation3D

[物理](../../inventory/m03-resources/files-002.md#L77) · [任务](../../checklists/m03-resources/checklist-004.md#q73-expansion)。核 F140 至 52、F141 至 58；以下均属 `CMilQuaternionRotation3DDuce`。

- [x] F140:M001 `~CMilQuaternionRotation3DDuce()`（25–28）：调用生成解绑。
- [x] F140:M002 `HRESULT GetRealization(__out_ecount(1) CMILMatrix *pRealization)`（30–51）：同步动画失败不写矩阵；成功按 X/Y/Z/W 构造 quaternion，再委派 make_rotation；本体不做归一化、有限值检查或零长度回落。
- [x] F141:M007 `CMilQuaternionRotation3DDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：仅转交 Rotation3D 基类。
- [x] F141:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类型或基类。
- [x] F141:M001 `void* operator new(size_t cb)`（28）：CLEAR 同堆零填充。
- [x] F141:M002 `void* operator new[](size_t cb)`（28）：同堆清零数组。
- [x] F141:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F141:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F141:M005 `void* operator new(size_t cb, void* pv)`（28）：清给定区间返原址。
- [x] F141:M006 `void operator delete(void* pv, void*)`（28）：定位失败匹配释放；六实例用基类计量标签，完整共享限定见 Q40。

S01/F140：PCH、dxlayer、计量。S02/F141：计量 extern、友元、声明与生成数据字段。回接 [Q51 F097:M007–M010](q51-rotation-members.md)，四键不重审/重计。候选沿该片路由及实际 3D 矩阵消费核动画错误、极端四元数、手性及组合，不由更新入口认定等价。10 手写定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
