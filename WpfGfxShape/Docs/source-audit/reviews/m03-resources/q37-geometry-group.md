# M03/G/Q37 · GeometryGroup 类组账

[物理 F070/F071](../../inventory/m03-resources/files-001.md#L81) · [队列](../../plans/m03-resources/queue-001.md#L47) · [组任务](../../checklists/m03-resources/checklist-002.md#q37-expansion)。全读 `GeometryGroup.cpp:1–92`、`GeometryGroup.h:1–71`。

- [x] F070:M001 `CMilGeometryGroupDuce::~CMilGeometryGroupDuce()`（28–31）：调用生成解绑；基类和解绑不重计。
- [x] F070:M002 `HRESULT CMilGeometryGroupDuce::GetShapeDataCore(IShapeData **ppShapeData)`（41–89）：先清输出、重置成员形状，再进入循环保护；循环短路为 S_OK/空，所有出口 Leave（Enter false 仍加访问计数，见 [Q27](q27-drawing-group.md)）。正常取现值矩阵后按序取子形状，跳过空、用组矩阵聚合，最终设置填充规则并返回借用成员地址。矩阵/子形状/追加失败传错，输出仍空但不回滚形状；重入先 Reset 的影响及与 [Q34](q34-geometry.md) dirty/cache 的交互待证。
- [x] F071:M007 `CMilGeometryGroupDuce(__in_ecount(1) CComposition* pComposition, __in_ecount(1) CMilSlaveHandleTable *pHTable)`（31–38）：构造 Geometry 与循环登记基类，显式置 dirty。
- [x] F071:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（44–47）：本类型或 Geometry 基类。

F071:29 CLEAR 实例，`MemUtils.h:230–235` 共享定义不计，实际配置待证：

- [x] F071:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：计量堆零填充。
- [x] F071:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F071:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F071:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F071:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零调用方区间，返原址。
- [x] F071:M006 `inline void __cdecl operator delete(void* pv, void*)`：定位构造失败匹配释放。

- S01/F070：PCH、计量、注释；S02/F071：计量 extern、友元、字段与声明，布局归 Q20/F038。原 WpfGfx 类限定名搜索只见本地外置和 Q51/F097 `marshal_generated.cpp:5150 ProcessUpdate、5224 RegisterNotifiers、5236 UnRegisterNotifiers、5249 GetResource`，四条不计，整类部分。
- 候选限 `WpfGfxShape/Code` 搜 `GeneratedGeometryGroupResource`。`GeneratedGeometryBounds.cs:46–52` 组合父/局部矩阵后递归子项，任一 false 停止；`GeneratedGeometryResources.cs:297` 与 `SoftwareGroupStrokeContours.cs:40,51` 为资源/填充候选，不证明循环、缓存和聚合等价。待核空子项、互引用后缓存、填充规则、变换顺序和错误传播；不判缺实现。
- 2 外置＋2 内联＋6 宏＝10 定义、2 支持片。正式门未勾，四格 NotRun，Stage3GlobalLocked。
