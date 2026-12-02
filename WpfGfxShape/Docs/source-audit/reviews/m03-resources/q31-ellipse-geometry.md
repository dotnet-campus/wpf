# M03/G/Q31 · EllipseGeometry 类组账

[物理 F058/F059](../../inventory/m03-resources/files-001.md#L69) · [原队列](../../plans/m03-resources/queue-001.md#L41) · [组任务](../../checklists/m03-resources/checklist-002.md#q31-expansion)。全读 `ellipsegeometry.cpp:1–101`、`ellipsegeometry.h:1–71`。键前缀 M03。

## 形状和生命周期

- [x] F058:M001 `CMilEllipseGeometryDuce::~CMilEllipseGeometryDuce()`（39–42；F059:41）：调用生成解绑，不重计解绑或成员析构。
- [x] F058:M002 `HRESULT CMilEllipseGeometryDuce::GetShapeDataCore(__deref_out_ecount(1) IShapeData **ppShapeData)`（54–98；F059:64）：断言输出有效，先置空、重置成员形状；调用 [Q17 现值桥](q17-current-value.md)组装中心与两轴半径，再取当前矩阵，有矩阵才变换。任一 IFC 失败保持空输出，但不承诺复原内部形状；成功返回借用成员地址，不是可跨下一次重建保存的快照。半径退化与边界属于下游合同。
- [x] F059:M007 `CMilEllipseGeometryDuce(__in_ecount(1) CComposition* pComposition)`（36–39）：转发 Geometry 基类，无额外显式赋值。
- [x] F059:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（45–48）：本类型或基类。

F059:34 CLEAR 实例；`MemUtils.h:230–235` 共享定义不重计，实际分配配置待证：

- [x] F059:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：计量堆零填充。
- [x] F059:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F059:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F059:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F059:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零给定区间，返原址。
- [x] F059:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

## 归属、支持和待证

- S01/F058：PCH、计量、注释；S02/F059：计量 extern、友元、成员及声明。布局归 Q20/F038；无其他本地执行定义，构建和生成布局待证。
- 原 WpfGfx 搜 `CMilEllipseGeometryDuce::`，三条生成本体 `ProcessUpdate`、`RegisterNotifiers`、`UnRegisterNotifiers` 在 Q51/F097 `marshal_generated.cpp:5012,5128,5142`，回接 F059:50–56，不计；本类部分。
- 候选限 `WpfGfxShape/Code` 搜 `GeneratedEllipseGeometryResource`：`GeneratedGeometryResources.cs:257–278` 可见动画优先和独立变换引用；`GeneratedGeometryBounds.cs:82–99` 使用绝对半径、零轴不累计、非有限轴拒绝，并计算变换后曲线边界；不是原生借用 `IShapeData` 的等价证明。沿 Q34/M04 核对负/零半径、非有限值、非轴对齐变换及描边/填充各消费方，保留 NeedsEvidence。
- 2 外置＋2 内联＋6 宏＝10 定义，2 支持片；正式门未勾，四格 NotRun，Stage3GlobalLocked。
