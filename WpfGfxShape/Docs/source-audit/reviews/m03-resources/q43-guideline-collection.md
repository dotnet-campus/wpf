# M03/G/Q43 · GuidelineCollection 类组账

[物理 F082/F083](../../inventory/m03-resources/files-002.md#L19) · [队列](../../plans/m03-resources/queue-002.md#L14) · [组任务](../../checklists/m03-resources/checklist-003.md#q43-expansion)。全读 `guidelinecollectionresource.cpp:1–236` 与 `GuidelineCollectionResource.h:1–120`。

- [x] F082:M001 `CMilGuidelineSetDuce::CMilGuidelineSetDuce(CComposition *pComposition)`（35–46）：记录 composition，显式清调度、缓存、两轴缓冲/尺寸及动态标志；不是 CLEAR 分配。
- [x] F082:M002 `CMilGuidelineSetDuce::~CMilGuidelineSetDuce()`（58–70）：先生成解绑，有调度记录才取消，再删除缓存集合；composition 寿命是前提。
- [x] F082:M003 `HRESULT CMilGuidelineSetDuce::ScheduleRender()`（82–92）：委派 schedule manager、传 this 和记录槽及动态时间量，原样传 HRESULT。
- [x] F082:M004 `bool DoublePair::operator > (DoublePair const & other) const`（119–122，类内）：比较两轴数据项各自的 coordinate+shift，供动态排序；不作有限值或相等顺序保证。该 struct 是独立手写执行类型，不归资源类方法。
- [x] F082:M005 `HRESULT CMilGuidelineSetDuce::UpdateGuidelineCollection(__deref_out_ecount(1) CGuidelineCollection **ppGuidelineCollection)`（135–234）：DBG 断言尚未转换；先删旧缓存，字节数换 double 项数，超 UINT16 成功退化无 snapping。静态按值、动态按 pair 求和排序，空数据不建集合；只有 MALFORMED_GUIDELINE_DATA 转 S_OK。统一解绑释放数据、置 X 尺寸 sentinel 1 并写缓存输出（含其他失败）；下次查询可命中成功/空，真实错误重试语义待证。
- [x] F083:M007 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（42–45）：仅 TYPE_GUIDELINESET。
- [x] F083:M008 `MIL_FORCEINLINE HRESULT CMilGuidelineSetDuce::GetGuidelineCollection(__deref_out_ecount(1) CGuidelineCollection **ppGuidelineCollection)`（88–117）：X 指针为空且 X 大小非零才视为已转换，返借用缓存及 S_OK，否则转调用更新。

F083:32 `DECLARE_METERHEAP_ALLOC`（`MemUtils.h:221–227`），共享体不重计：

- [x] F083:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：WPFAlloc，不保证零填充。
- [x] F083:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆数组分配，不保证零填充。
- [x] F083:M003 `inline void __cdecl operator delete(void* pv)`：同堆释放。
- [x] F083:M004 `inline void __cdecl operator delete[](void* pv)`：同堆数组释放。
- [x] F083:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：原样返地址，不清零。
- [x] F083:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

- S01/F082：PCH、计量、排序模板使用（不另计实例）；S02/F083：计量 extern、友元、前置声明及生成数据字段，布局归 Q20。原 WpfGfx 类限定名搜索，F083:47–55 生成本体在 Q51/F097 `marshal_generated.cpp:7653 ProcessUpdate、7753 RegisterNotifiers、7763 UnRegisterNotifiers`，不计。包与更新合同回链 [M02/Q15 B03](../m02-composition/q15-b01-transport.md#q15-b03-update-contract)。
- 候选限 `WpfGfxShape/Code` 搜 `GeneratedGuidelineSetResource`，命中 `GeneratedVisualTargetResources.cs:93–95` 及工厂，不证明排序/动态调度/失败退化和 snapping 消费。沿现有 B03 待证及目标绘制链核空/畸形/超限、转化失败再取、排序数值和回调寿命，不判缺实现。
- 资源类 12 定义、`DoublePair` 1 定义，组共 13 定义、2 支持片。资源类部分，`DoublePair` 显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
