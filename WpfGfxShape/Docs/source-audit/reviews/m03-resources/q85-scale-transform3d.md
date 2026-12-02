# M03/T/Q85 · ScaleTransform3D

[物理 F160/F161](../../inventory/m03-resources/files-003.md#L28) · [组任务](../../checklists/m03-resources/checklist-005.md#q85-expansion)。F160 核至 135、F161 至 60；成员均属 `CMilScaleTransform3DDuce`。

- [x] F160:M001 `~CMilScaleTransform3DDuce()`（25–28）：生成解绑。
- [x] F160:M002 `static void ClearRealization()`（30–33）：空本体，不清状态。
- [x] F160:M003 `HRESULT GetRealization(__out_ecount(1) CMILMatrix *pRealization)`（35–75）：同步动画失败不写输出；成功构造 XYZ 对角缩放、齐次项为一；非零中心按轴写 `c - s*c`，全零只写零平移。不限制零/负缩放。
- [x] F160:M004 `HRESULT Append(__inout_ecount(1) CMILMatrix *pMat)`（77–133）：同步成功才写。零中心逐列乘 XYZ；非零中心逐行用第四列权重乘中心，按 `tmp + s*(value-tmp)` 更新前三列，第四列不改。与先构矩阵再通用乘法的浮点舍入不必相同。
- [x] F161:M007 `CMilScaleTransform3DDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：仅转交仿射基类。
- [x] F161:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类型或仿射基类。
- [x] F161:M001 `void* operator new(size_t cb)`（28）：同堆零填充。
- [x] F161:M002 `void* operator new[](size_t cb)`（28）：同堆零填充数组。
- [x] F161:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F161:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F161:M005 `void* operator new(size_t cb, void* pv)`（28）：清指定区间返址。
- [x] F161:M006 `void operator delete(void* pv, void*)`（28）：定位失败匹配释放；CLEAR 完整共享限定见 Q40。

S01/F160：PCH、计量；S02/F161：计量 extern、友元、声明及数据字段。回接 [Q51 M068–M071](q51-transform3d-members.md)，不重审重计。候选沿 Q51 三维资源入口及 Q94/Q95 消费核中心补偿、齐次矩阵、精度与同步失败；实际等价待证。12 手写定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
