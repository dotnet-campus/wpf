# M03/T/Q95 · Transform3DGroup

[物理 F180/F181](../../inventory/m03-resources/files-003.md#L48) · [组任务](../../checklists/m03-resources/checklist-005.md#q95-expansion)。实现至 71、头至 64；均归 `CMilTransform3DGroupDuce`。

- [x] B01 F180:M001 `~CMilTransform3DGroupDuce()`（25–28）：委派生成解绑。
- [x] B01 F180:M002 `static void ClearRealization()`（30–32）：空实现。
- [x] B01 F181:M007 `CMilTransform3DGroupDuce(CComposition* pComposition, CMilSlaveHandleTable* pHTable)`（30–36）：分别初始化三维基类与循环资源项。
- [x] B01 F181:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（42–45）：本类型或三维基类识别。
- [x] B01 F180:M003 `HRESULT GetRealization(CMILMatrix* pRealization)`（34–45）：先写单位矩阵，再在该输出上 Append；子项失败返回错误但可留下组合前缀。
- [x] B02 F180:M004 `HRESULT Append(CMILMatrix* pMat)`（47–69，独占）：按存储顺序让子项原位追加，首个失败即退出、不回滚前缀。检测为循环时保持传入矩阵不变并返回成功。所有出口配对 Leave；`core/uce/resslave.h:197–208` 的 Enter 在给出 false 之前也增加访问计数，不能省略对应 Leave。

F181:28 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例：

- [x] B03 F181:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] B03 F181:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] B03 F181:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B03 F181:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B04 F181:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] B04 F181:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F180：PCH、dxlayer、计量；S02/F181：extern、友元、声明和生成字段。四条外置声明回连 [Q51/F097:M060–M063](q51-transform3d-members.md)，不重审重计；布局归 Q20。12 定义、2 支持片，显式本体完成。候选须核原位追加顺序、失败前缀与循环访问配对。正式门未勾，四格 NotRun，Stage3GlobalLocked。
