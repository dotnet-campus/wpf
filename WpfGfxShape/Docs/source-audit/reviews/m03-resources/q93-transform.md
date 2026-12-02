# M03/T/Q93 · Transform

[物理 F176/F177](../../inventory/m03-resources/files-003.md#L44) · [组任务](../../checklists/m03-resources/checklist-005.md#q93-expansion)。核实现至 59、头至 64，均属 `CMilTransformDuce`。

### 缓存及通知（B01–B02）

- [x] F177:M007 `CMilTransformDuce(CComposition*)`（30–33，B01）：参数未用，显式置 dirty。
- [x] F177:M008 `CMilTransformDuce()`（35，B01）：空本体，不显式置 dirty，不据此推断基类初态。
- [x] F177:M009 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42，B01）：只判 TYPE_TRANSFORM。
- [x] F177:M010 `BOOL OnChanged(CMilSlaveResource* pSender, NotificationEventArgs::Flags e)`（52–59，B01）：不区分通知来源/标记，置 dirty 并返回 TRUE。
- [x] F176:M001 `HRESULT GetMatrix(const CMILMatrix** ppMatrix)`（33–57，B02 独占）：先清输出，dirty 时委派派生核并仅在成功后清 dirty；失败保留空输出与 dirty，不承诺回滚成员矩阵；成功返借用缓存。不在此类采样动画。

### 分配宏（B03–B04）

F177:28 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例。

- [x] F177:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] F177:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F177:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] F177:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F177:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] F177:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F176：PCH、计量；S02/F177：计量 extern、友元、声明、矩阵字段。`GetMatrixCore` 为纯虚契约，派生/动画本体不计，无 Q51 回挂。11 定义、2 支持片，显式本体完成。候选仍须核通知触发、失败重求与缓存借用边界。正式门未勾，四格 NotRun，Stage3GlobalLocked。
