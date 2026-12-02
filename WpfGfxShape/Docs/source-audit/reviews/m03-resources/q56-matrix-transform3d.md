# M03/D/Q56 · MatrixTransform3D

[物理](../../inventory/m03-resources/files-002.md#L43) · [任务](../../checklists/m03-resources/checklist-003.md#q56-expansion)。核 `matrixtransform3d.cpp:17–52`、`.h:19–58`，下列均属 `CMilMatrixTransform3DDuce`。

- [x] F106:M001 `~CMilMatrixTransform3DDuce()`（25–28）：调用已审的空生成解绑。
- [x] F106:M002 `void ClearRealization()`（30–32）：空本体，不清矩阵或修改缓存。
- [x] F106:M003 `HRESULT GetRealization(__out_ecount(1) CMILMatrix *pRealization)`（34–41）：直接复制矩阵，固定 S_OK；有效输出是前提，无动画读取或矩阵校验。
- [x] F106:M004 `HRESULT Append(__inout_ecount(1) CMILMatrix *pMat)`（43–50）：对已有矩阵调用 `Multiply`，操作数为当前矩阵，不覆盖为单独实现；固定 S_OK。乘法方向和行列约定沿 Q94 消费核验。
- [x] F107:M007 `CMilMatrixTransform3DDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：仅转交基类。
- [x] F107:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类型或基类。
- [x] F107:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F107:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F107:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F107:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F107:M005 `void* operator new(size_t cb, void* pv)`：清指定区间返原址。
- [x] F107:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放。六实例 F107:28 CLEAR，共享限定见 Q40。

S01/F106：PCH/计量；S02/F107：计量 extern、声明及数据字段。F107:44–50 回接 [Q51/F097:M076–M078](q51-transform3d-members.md)，不重审或重计。候选沿 Q51 的 `Generated3DResources.cs` 及 Q94 组合消费核矩阵状态，不以候选固定载荷入口证明乘法顺序、奇异矩阵和实际 ABI 等价。12 本地定义、2 支持片；整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
