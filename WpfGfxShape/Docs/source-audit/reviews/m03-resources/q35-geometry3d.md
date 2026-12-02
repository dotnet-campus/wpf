# M03/D/Q35 · Geometry3D 类组账

[物理 F066/F067](../../inventory/m03-resources/files-001.md#L77) · [原队列](../../plans/m03-resources/queue-001.md#L45) · [组任务](../../checklists/m03-resources/checklist-002.md#q35-expansion)。全读 `geometry3d.cpp:1–23`、`geometry3d.h:1–43`。

- [x] F067:M007 `CMilGeometry3DDuce(__in_ecount(1) CComposition*)`（30–32）：空本体，不保存 composition 或建立 mesh；基类构造不计。
- [x] F067:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（36–39）：仅匹配 TYPE_GEOMETRY3D；派生资源追加其自身类型判断。

F067:28 CLEAR 实例，共享 `MemUtils.h:230–235` 不重计：

- [x] F067:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：计量堆零填充。
- [x] F067:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F067:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F067:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F067:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零调用者区间，返原址。
- [x] F067:M006 `inline void __cdecl operator delete(void* pv, void*)`：定位构造失败释放路径。

S01/F066：仅 PCH 和两项计量，无可执行定义；S02/F067：计量 extern、友元、纯虚 `GetRealization(__deref_out_ecount(1) CMILMesh3D **ppRealization)` 宣告；实际分配配置待证。原 WpfGfx 类限定名搜索仅见 mesh 派生引用，无额外本体或 Q51 待挂。

候选限 `WpfGfxShape/Code` 搜 `GeneratedMeshGeometry3DResource|GeneratedGeometryModel3DResource`，`Generated3DResources.cs:265,291–293` 和工厂是定位，不证明原生 realization 所有权、失败和消费。沿 Q57 与实际 3D 消费方核资源类型、输出引用及设备状态，不判缺实现。

整类显式本体已完成：2 内联＋6 宏＝8 定义、2 支持片。正式门未勾，四格 NotRun，Stage3GlobalLocked。
