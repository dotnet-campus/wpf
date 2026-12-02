# M03/G/Q34 · Geometry 类组账

[物理 F064/F065](../../inventory/m03-resources/files-001.md#L75) · [原队列](../../plans/m03-resources/queue-001.md#L44) · [组任务](../../checklists/m03-resources/checklist-002.md#q34-expansion)。全读 `geometry.cpp:1–154`、`geometry.h:1–75`，键前缀 M03。

## 边界、缓存和路径

- [x] F064:M001 `HRESULT CMilGeometryDuce::GetBounds(CMilRectF *pRect)`（32–44）：借用形状求 tight bounds，GetShapeData 或求界限失败均传错，不改写为无限。
- [x] F064:M002 `HRESULT CMilGeometryDuce::GetBoundsSafe(CMilRectF *pRect)`（56–74）：同一计算，但两处任何一处返回 WGXERR_BADNUMBER 都写无限矩形并转 S_OK；其他失败透传，不保证失败时矩形值。
- [x] F064:M003 `HRESULT CMilGeometryDuce::GetShapeData(OUT IShapeData **ppShapeData)`（84–107）：先置空输出；dirty 才清缓存并虚调派生构建，成功才清 dirty。失败时输出空、留 dirty 待重试；未 dirty 时复用借用指针，不 AddRef，不证明所有派生成功都会返回非空。
- [x] F064:M004 `HRESULT CMilGeometryDuce::GetPointAtLengthFraction(DOUBLE rFraction, OUT MilPoint2D &pt, OUT MilPoint2D *pvecTangent)`（117–151）：借用形状建局部 `CAnimationPath`，取值前传播构造错误，rFraction 窄化 REAL，位置和切向从 float 写回 double；无本层钳位或空切向检查。
- [x] F065:M007 `CMilGeometryDuce(__in_ecount(1) CComposition*)`（30–33）：未保存 composition，显式置 dirty 供首次构建。
- [x] F065:M008 `CMilGeometryDuce()`（35）：空本体，不显式置 dirty 或缓存；须核实际派生使用和初始化前置条件，不等同前一重载。
- [x] F065:M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：仅匹配 TYPE_GEOMETRY。
- [x] F065:M010 `override BOOL OnChanged(CMilSlaveResource *pSender, NotificationEventArgs::Flags e)`（49–56）：忽略通知来源及标志，置 dirty 并返回 TRUE；复算推迟到下次取形状。

F065:28 CLEAR 实例；`MemUtils.h:230–235` 共享本体不重计，实际配置待证：

- [x] F065:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：计量堆零填充。
- [x] F065:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F065:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F065:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F065:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零给定区间并返原地址。
- [x] F065:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

## 支持与待证

- S01/F064：PCH、计量及注释；S02/F065：计量 extern、友元、借用缓存字段、声明。F065:59 是纯虚，派生实现各归其组。原 WpfGfx 限域查 `CMilGeometryDuce::` 仅本批外置及基类调用，无 Q51 待挂。
- 候选限 `WpfGfxShape/Code` 搜 `GetBoundsSafe|GetPointAtLengthFraction|class GeneratedGeometryResource|class GeneratedGeometryBounds`：资源、bounds 类型及 `GeometryExports.cs:247–262` 的独立 ABI 入口。后者从封包重读路径、有显式空输出检查并调用 SoftwareAnimationPath，不能当作此资源类缓存、safe fallback 或路径采样等价证据。沿 M04 及实际消费方核数字异常、通知后的重算失败、边界 sentinel 和端点/切向转换，不判缺实现。
- 4 外置＋4 内联＋6 宏＝14 定义、2 支持片。显式本体静态对账闭合；所有正式门未勾，四格 NotRun，Stage3GlobalLocked。
