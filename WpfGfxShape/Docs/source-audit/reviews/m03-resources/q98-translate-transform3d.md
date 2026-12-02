# M03/T/Q98 · TranslateTransform3D

[物理 F186/F187](../../inventory/m03-resources/files-003.md#L54) · [组任务](../../checklists/m03-resources/checklist-005.md#q98-expansion)。实现至 76、头至 60；均归 `CMilTranslateTransform3DDuce`。

- [x] B01 F186:M001 `~CMilTranslateTransform3DDuce()`（24–27）：委派生成解绑。
- [x] B01 F186:M002 `static void ClearRealization()`（29–31）：空实现。
- [x] B01 F187:M007 `CMilTranslateTransform3DDuce(CComposition* pComposition)`（30–33）：仅转发给仿射基类。
- [x] B01 F187:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类型或仿射基类识别。
- [x] B02 F186:M003 `HRESULT GetRealization(CMILMatrix* pRealization)`（33–53，独占）：先同步；失败不写目标矩阵。成功置单位矩阵的非平移分量，第四行前三列依次写窄化的 X/Y/Z。
- [x] B03 F186:M004 `HRESULT Append(CMILMatrix* pMat)`（55–74，独占）：先同步，失败不写输入矩阵；成功将每行第四列分别乘三个偏移后加到该行前三列，第四列不改。等价于后乘平移矩阵，不只是为最后一行加偏移。

F187:28 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例：

- [x] B04 F187:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] B04 F187:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] B04 F187:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B04 F187:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B05 F187:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] B05 F187:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F186：PCH 与计量；S02/F187：extern、友元、声明和生成字段。四条外置声明回连 [Q51/F097:M064–M067](q51-transform3d-members.md)，不重审重计；布局仍归 Q20。12 定义、2 支持片，显式本体完成。候选仍须核带非平凡第四列的乘序、三轴窄化和动画失败边界。正式门未勾，四格 NotRun，Stage3GlobalLocked。
