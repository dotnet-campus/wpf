# M03/T/Q94 · Transform3D

[物理 F178/F179](../../inventory/m03-resources/files-003.md#L46) · [组任务](../../checklists/m03-resources/checklist-005.md#q94-expansion)。实现至 24、头至 44；全部可执行本体归 `CMilTransform3DDuce`，均在头内。

### 基类本体（B01）

- [x] F179:M007 `CMilTransform3DDuce(CComposition*)`（30–32）：空本体，不消费 composition 参数，也不主动设置缓存或 dirty。
- [x] F179:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（36–39）：仅识别 TYPE_TRANSFORM3D。

### 分配宏（B02–B03）

F179:28 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例。

- [x] F179:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] F179:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F179:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] F179:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] F179:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] F179:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F178：PCH 与两项计量，不含方法；S02/F179：extern、友元及 `GetRealization(CMILMatrix*)`、`Append(CMILMatrix*)` 两条纯虚契约。基类不执行动画或矩阵组合，派生本体留原组；无 Q51 回挂。8 定义、2 支持片，显式本体完成；候选及派生调用的失败与组合行为仍待证。正式门未勾，四格 NotRun，Stage3GlobalLocked。
