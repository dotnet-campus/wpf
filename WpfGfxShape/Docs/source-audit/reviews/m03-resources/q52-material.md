# M03/D/Q52 · Material

[物理 F098/F099](../../inventory/m03-resources/files-002.md#L35) · [队列](../../plans/m03-resources/queue-002.md#L23) · [组任务](../../checklists/m03-resources/checklist-003.md#q52-expansion)。读完 `material.cpp:1–24`、`material.h:1–60`。以下均属 `CMilMaterialDuce`。

- [x] F099:M007 `CMilMaterialDuce(__in_ecount(1) CComposition*)`（30–32）：空本体，不保存 composition，也不建材质状态。
- [x] F099:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（34–37）：仅匹配 TYPE_MATERIAL；派生另判其自身类型。
- [x] F099:M001 `void* operator new(size_t cb)`（28）：CLEAR 同堆零填充。
- [x] F099:M002 `void* operator new[](size_t cb)`（28）：同堆零填充数组。
- [x] F099:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F099:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F099:M005 `void* operator new(size_t cb, void* pv)`（28）：清给定区间返原址。
- [x] F099:M006 `void operator delete(void* pv, void*)`（28）：匹配定位失败释放；六实例完整共享限定见 [Q40](q40-glyph-run-geometry-sink.md)。

S01/F098：PCH 和计量定义，无执行本体。S02/F099：计量 extern、友元、ShouldRender/Realize/Flatten 三个纯虚声明；派生本体、生成更新各回原组及 Q51，不计。原 WpfGfx 搜类限定名只命中派生类型调用，无生成成员回挂。候选复用 [Q51 表面材质片](q51-surface-materials.md) 的 `Generated3DResources.cs:266–268`，只证依赖类型入口，实际材质遍历、混合、寿命与 ABI 待证。

8 定义、2 支持片，整类显式本体完成；正式门未勾，四格 NotRun，Stage3GlobalLocked。
