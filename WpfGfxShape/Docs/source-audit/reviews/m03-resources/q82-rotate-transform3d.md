# M03/T/Q82 · RotateTransform3D

[物理 F154/F155](../../inventory/m03-resources/files-003.md#L22) · [任务](../../checklists/m03-resources/checklist-004.md#q82-expansion)。核实现至 82、头至 60；以下均属 `CMilRotateTransform3DDuce`。

- [x] F154:M001 `~CMilRotateTransform3DDuce()`（26–29）：委派生成解绑。
- [x] F154:M002 `static void ClearRealization()`（31–33）：空本体，无本地缓存复位。
- [x] F154:M003 `HRESULT GetRealization(__out_ecount(1) CMILMatrix *pRealization)`（35–65）：先同步中心，失败不调用旋转。旋转为空时写恒等；否则取旋转实现，非零中心才窄化并按 `center - R(center)` 写平移项。旋转实现失败透传，本层不承诺其未写输出。
- [x] F154:M004 `HRESULT Append(__inout_ecount(1) CMILMatrix *pMat)`（67–80）：先取局部矩阵，成功才 Multiply 到既有矩阵。
- [x] F155:M007 `CMilRotateTransform3DDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：仅转交仿射基类。
- [x] F155:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类或仿射基类。
- [x] F155:M001 `void* operator new(size_t cb)`（28）：CLEAR 同堆零填充。
- [x] F155:M002 `void* operator new[](size_t cb)`（28）：同堆零填充数组。
- [x] F155:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F155:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F155:M005 `void* operator new(size_t cb, void* pv)`（28）：清给定区间并返原址。
- [x] F155:M006 `void operator delete(void* pv, void*)`（28）：定位失败匹配释放；完整共享限定见 Q40。

S01/F154：PCH、dxlayer、计量；S02/F155：计量 extern、友元、声明、生成字段。复用 [Q51 F097:M072–M075](q51-transform3d-members.md)，不重审重计。候选沿该片及 Q94/Q95 消费核中心补偿、空旋转及矩阵组合，实际等价待证。12 手写定义、2 支持片，显式本体完成；正式门未勾，四格 NotRun，Stage3GlobalLocked。
