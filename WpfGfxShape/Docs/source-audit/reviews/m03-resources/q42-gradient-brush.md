# M03/B/Q42 · GradientBrush 类组账

[物理 F080/F081](../../inventory/m03-resources/files-002.md#L17) · [队列](../../plans/m03-resources/queue-002.md#L13) · [组任务](../../checklists/m03-resources/checklist-002.md#q42-expansion)。核 `gradientbrush.cpp:1–56`、`.h:1–228`。

- [x] F080:M001 `HRESULT CMilGradientBrushDuce::GetSolidColorRealization(__in_ecount(1) CGradientColorData *pGradientStops, __inout_ecount(1) CMILBrushSolid *pBrushRealization)`（36–54）：断言单色标和颜色有效，将其设入已有实色对象，固定 S_OK，不新分配画刷。
- [x] F081:M007 `CMilGradientBrushDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：仅转交 Brush 基类。
- [x] F081:M008 `override bool IsOfType(MIL_RESOURCE_TYPE type) const`（37–40）：本类型或基类。
- [x] F081:M009 `override bool RealizationMayNeedNonPow2Tiling(__in_ecount(1) const BrushContext *pBrushContext) const`（42–80，DBG）：委派基类并断言 false，非 DBG 无这个覆写；不推断实际表面能力。
- [x] F081:M010 `template <class T> bool CMilGradientBrushDuce::IsConstantOpaqueInternal(__in_ecount(1) T *pThis)`（116–163）：读当前 opacity 及逐色标 alpha，任一小于一或 GetOpacity 失败即 false；空列表可在 opacity 合格后得 true，非有限值与无内容语义不能由此保证。
- [x] F081:M011 `template <class T> HRESULT CMilGradientBrushDuce::GetGradientColorData(__in_ecount(1) T *pThis, __out_ecount(1) CGradientColorData *pColorData)`（178–224）：先清结果，取当前 opacity，再按字节数折算项数，借用颜色及窄化位置加入，最后 ApplyOpacity；失败传播，可能留部分结果。更新失败清零和布局依赖生成合同，不计此类定义。

F081:28 CLEAR，沿 Q40 共用实现，实例独立记键：

- [x] F081:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充。
- [x] F081:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F081:M003 `inline void __cdecl operator delete(void* pv)`：同堆释放。
- [x] F081:M004 `inline void __cdecl operator delete[](void* pv)`：同堆数组释放。
- [x] F081:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零给定区间，返原址。
- [x] F081:M006 `inline void __cdecl operator delete(void* pv, void*)`：定位构造失败匹配释放。

- S01/F080：PCH、计量；S02/F081：计量 extern、友元、声明与 DBG 分支支持。原 WpfGfx 搜类限定名及两个 helper 调用，只见本体和 linear/radial 派生消费；模板共享本体各计一次，调用不新增物理定义，无 Q51 待挂。
- 候选限 `WpfGfxShape/Code` 搜 `Generated(Linear|Radial)GradientBrushResource`，命中 `GeneratedBrushResources.cs:161,183` 及工厂。待沿实际消费者核单/空色标、动画 opacity、partial 输出、DBG 与非 DBG 配置；定位不证等价或缺实现。
- 1 外置＋3 内联（含 DBG）＋2 模板＋6 宏＝12 定义、2 支持片。显式本体已对账；正式门未勾，四格 NotRun，Stage3GlobalLocked。
