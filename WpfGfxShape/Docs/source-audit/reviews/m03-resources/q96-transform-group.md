# M03/T/Q96 · TransformGroup

[物理 F182/F183](../../inventory/m03-resources/files-003.md#L50) · [组任务](../../checklists/m03-resources/checklist-005.md#q96-expansion)。实现至 76、头至 63；全部归 `CMilTransformGroupDuce`。

- [x] B01 F182:M001 `~CMilTransformGroupDuce()`（25–28）：委派生成解绑。
- [x] B01 F183:M007 `CMilTransformGroupDuce(CComposition* pComposition, CMilSlaveHandleTable* pHTable)`（30–37）：初始化二维变换和循环资源项基类，置 dirty。
- [x] B01 F183:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（43–46）：本类型或二维基类识别。
- [x] B02 F182:M002 `HRESULT GetMatrixCore(CMILMatrix* pmat)`（38–74，独占）：先将目的矩阵置单位，若循环则直接成功退出；否则依子项存储顺序获取当前矩阵并相乘，空子项返回 E_INVALIDARG；其他失败传播，不回滚目的矩阵的前缀。包括循环与失败在内均配对 Leave，沿 [Q95 的计数契约](q95-transform3d-group.md)。与 Q95 的 Append 不同，本核先重置输入；外层 Q93 仅成功后清 dirty。

F183:28 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例：

- [x] B03 F183:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] B03 F183:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] B03 F183:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B03 F183:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B04 F183:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] B04 F183:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F182：PCH 与计量；S02/F183：extern、友元、声明和生成字段。四条外置声明回连 [Q51/F097:M097–M100](q51-shader-image-transform-group.md)，不重审重计；布局留 Q20。10 定义、2 支持片，显式本体完成。候选的非交换乘序、空子项、循环退化与失败重求待证。正式门未勾，四格 NotRun，Stage3GlobalLocked。
