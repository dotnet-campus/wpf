# M03/E/Q47 · ImplicitInputBrush

[物理 F089/F090](../../inventory/m03-resources/files-002.md#L26) · [队列](../../plans/m03-resources/queue-002.md#L18) · [组任务](../../checklists/m03-resources/checklist-003.md#q47-expansion)。全读 `ImplicitInputBrush.cpp:1–60`、`.h:1–67`。

- [x] F089:M001 `CMilImplicitInputBrushDuce::~CMilImplicitInputBrushDuce()`（21–24）：调用生成解绑，不在这里释放 effect 输入或重复登记解绑。
- [x] F089:M002 `HRESULT CMilImplicitInputBrushDuce::GetBrushRealizationInternal(__in_ecount(1) const BrushContext *pBrushContext, __deref_inout_ecount_opt(1) CMILBrush **ppBrushRealizationNoRef)`（38–57）：忽略上下文，将固定粉色置入成员实色对象，返借用地址和 S_OK。是脱离 effect 特判时的占位回落，不采样真正隐式输入，不转让引用。
- [x] F090:M007 `CMilImplicitInputBrushDuce(__in_ecount(1) CComposition* pComposition)`（27–31）：转发 Brush 基类并显式置 dirty。
- [x] F090:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（37–40）：本类型或基类。
- [x] F090:M009 `override virtual bool NeedsBounds(__in_ecount(1) const BrushContext *pBrushContext) const`（51–56）：固定 false，不读上下文。

F090:25 CLEAR，共享合同见 Q40：

- [x] F090:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充。
- [x] F090:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F090:M003 `inline void __cdecl operator delete(void* pv)`：同堆释放。
- [x] F090:M004 `inline void __cdecl operator delete[](void* pv)`：同堆数组释放。
- [x] F090:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清给定区间返原址。
- [x] F090:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

S01/F089：PCH、计量；S02/F090：计量 extern、友元、生成数据和本地实色成员声明，布局归 Q20。原 WpfGfx 类限定名/类型键定位生成 `marshal_generated.cpp:3212 ProcessUpdate、3308 RegisterNotifiers、3321 UnRegisterNotifiers`，留 Q51/F097；`ShaderEffect.cpp:366,571,1242` 是真实 effect 特判入口但不属于本类定义。

候选限 `WpfGfxShape/Code` 搜 `GeneratedImplicitInputBrushResource|MilResourceType.ImplicitInputBrush`，命中资源声明及 SW/HW sampler 特判（`GeneratedSoftwareShaderEffect.cs:45`、`GeneratedHardwareShaderEffect.cs:61,79,108`）。须沿 Q30 及 shader 消费核隐式输入绑定、非 effect 回落、错误和设备释放，定位不证等价。

2 外置＋3 内联＋6 宏＝11 定义、2 支持片；整类部分，正式门未勾，四格 NotRun，Stage3GlobalLocked。
