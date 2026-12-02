# M03/D/Q38 · GeometryModel3D 类组账

[物理 F072/F073](../../inventory/m03-resources/files-002.md#L9) · [队列](../../plans/m03-resources/queue-002.md#L9) · [组任务](../../checklists/m03-resources/checklist-002.md#q38-expansion)。全读 `geometrymodel3d.cpp:1–101`、`geometrymodel3d.h:1–60`。

- [x] F072:M001 `CMilGeometryModel3DDuce::~CMilGeometryModel3DDuce()`（18–21）：调用生成解绑，不复计该定义。
- [x] F072:M002 `__out_ecount_opt(1) CMilTransform3DDuce *CMilGeometryModel3DDuce::GetTransform()`（23–26）：原样返回可能为空的借用 transform，不 AddRef 或计算矩阵。
- [x] F072:M003 `HRESULT CMilGeometryModel3DDuce::Render(__in_ecount(1) CModelRenderWalker *pRenderer)`（28–31）：把 this 借给 RenderGeometryModel3D，透传 HRESULT，本层不处理材质或设备状态。
- [x] F072:M004 `HRESULT CMilGeometryModel3DDuce::GetDepthSpan(__in_ecount(1) CMILMatrix *pTransform, __inout float &zmin, __inout float &zmax)`（33–100）：无几何/无 mesh 成功且不改区间；取得 mesh 及 box 后变换八角，按 `-z/w` 扩张已有区间，无显式 w/非有限保护。IFC 失败进入统一 mesh 释放；临时 vector 分配的异常翻译与资源清理不由该 HRESULT 路径证明。待核 w 为零、跨 near plane、空输入及失败引用余额。
- [x] F073:M007 `CMilGeometryModel3DDuce(__in_ecount(1) CComposition* pComposition)`（23–26）：转交 Model3D，空本体。
- [x] F073:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（42–45）：本类或基类。

F073:21 CLEAR 实例，`MemUtils.h:230–235` 共享本体不计，实际配置待证：

- [x] F073:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：计量堆零填充。
- [x] F073:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F073:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F073:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F073:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零调用方区间，返原址。
- [x] F073:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

- S01/F072：PCH、dxlayer using、计量和注释；S02/F073：计量 extern、友元、声明、生成字段，布局归 Q20/F038。原 WpfGfx 限域查类限定名，F073:47–53 另有 Q51/F097 `marshal_generated.cpp:1827 ProcessUpdate、1943 RegisterNotifiers、1957 UnRegisterNotifiers`；只回挂，整类部分。
- 候选复用 [Q35 的限域搜索](q35-geometry3d.md)：`Generated3DResources.cs:265` 登记 transform、mesh、前后材质依赖，未证 Render walker、深度区间或设备消费者。沿 Q35/Q57 追实际消费，保留投影边界和寿命待证，不判缺实现。
- 4 外置＋2 内联＋6 宏＝12 定义、2 支持片；正式门未勾，四格 NotRun，Stage3GlobalLocked。
